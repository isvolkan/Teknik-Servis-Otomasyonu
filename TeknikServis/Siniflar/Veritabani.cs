using System.Data;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// SQLite veritabanı erişimi. Dosya exe'nin yanında (teknikservis.db) durur;
    /// yoksa ilk açılışta tablolar kurulur ve örnek veri yüklenir.
    /// </summary>
    public static class Veritabani
    {
        public static readonly string DosyaYolu = Path.Combine(AppContext.BaseDirectory, "teknikservis.db");

        // Fotoğrafların kopyalandığı klasör (veritabanında yalnız dosya adı tutulur)
        public static readonly string FotoKlasoru = Path.Combine(AppContext.BaseDirectory, "Fotograflar");

        // Tarihler metin olarak bu biçimde saklanır
        public const string TarihBicimi = "yyyy-MM-dd HH:mm:ss";

        private static string BaglantiMetni => new SqliteConnectionStringBuilder
        {
            DataSource = DosyaYolu,
            ForeignKeys = true
        }.ToString();

        /// <summary>Açık bir bağlantı döndürür (foreign_keys açık).</summary>
        public static SqliteConnection Baglanti()
        {
            var baglanti = new SqliteConnection(BaglantiMetni);
            baglanti.Open();
            return baglanti;
        }

        // Yalnız testler: Hazirla göçten sonra hata versin diye (üretimde hep null)
        internal static Action HazirlaKancasi;

        /// <summary>Son Hazirla'nın kullanıcıya söylemesi gereken (yarıda kalmış geri yükleme geri alındı); yoksa null.</summary>
        public static string AcilisBildirimi { get; private set; }

        // Örnek veri burada kurulur; bitince veritabanı tek adımda yerine geçer
        internal static readonly string KurulumKlasoru = Path.Combine(AppContext.BaseDirectory, "kurulum.gecici");
        internal static string KurulumDosyasi => Path.Combine(KurulumKlasoru, "teknikservis.db");
        internal static string KurulumFotoKlasoru => Path.Combine(KurulumKlasoru, "Fotograflar");

        /// <summary>
        /// Veritabanı yoksa ya da kurulumu yarım kaldıysa örnek veriyle kurar; varsa şemasını güncel sürüme getirir (Goc).
        /// Yarıda kalmış sıfırlama ya da geri yükleme varsa önce o geri alınır.
        /// </summary>
        public static void Hazirla()
        {
            AcilisBildirimi = null;
            using var kilit = Kilitle(60);
            AcilisBildirimi = Yedekleme.YarimKalaniGeriAl();
            HazirlaKilitli();
        }

        // Kilit çağıranda
        internal static void HazirlaKilitli()
        {
            Directory.CreateDirectory(FotoKlasoru);
            GorselKatalogu.Cikar();
            YazilabilirDenetle();

            bool dosyaVar = File.Exists(DosyaYolu);
            if (!dosyaVar || KurulumuYarimMi())
            {
                try
                {
                    GeciciKur();
                    SqliteConnection.ClearAllPools();
                    DosyaIslemleri.KlasorKopyala(KurulumFotoKlasoru, FotoKlasoru);
                    Yedekleme.GunlukDosyalariniSil(); // silinmiş veritabanından kalan günlük yenisine uygulanmasın
                    File.Move(KurulumDosyasi, DosyaYolu, overwrite: dosyaVar);
                }
                finally
                {
                    DosyaIslemleri.KlasorSil(KurulumKlasoru);
                }
            }
            else
            {
                using var baglanti = Baglanti();
                SemaKur(baglanti, Goc.GuncelSurum);
            }
            HazirlaKancasi?.Invoke();
            GorselKatalogu.Gecir();
        }

        /// <summary>
        /// Kurulum, yedek, sıfırlama ve geri yükleme aynı klasördeki programlar arasında sırayla yapılır.
        /// Kilit dosyası açık tutulur; süreç kapanınca kendiliğinden bırakılır.
        /// </summary>
        internal static IDisposable Kilitle(int saniye)
        {
            var son = DateTime.UtcNow.AddSeconds(saniye);
            while (true)
            {
                try
                {
                    return new FileStream(DosyaYolu + ".kilit", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                }
                catch (UnauthorizedAccessException ex)
                {
                    throw new InvalidOperationException("Program klasörüne yazılamıyor (salt okunur ya da korumalı): " + AppContext.BaseDirectory +
                        "\nProgramı yazma izni olan bir klasöre kopyalayın.", ex);
                }
                catch (IOException ex)
                {
                    if (DateTime.UtcNow > son)
                        throw new InvalidOperationException("Programın başka bir kopyası şu anda veriyi hazırlıyor. Biraz sonra yeniden deneyin.", ex);
                    Thread.Sleep(50);
                }
            }
        }

        /// <summary>Örnek veriyle dolu veritabanını ve fotoğraflarını geçici klasörde kurar; canlı veriye dokunmaz.</summary>
        internal static void GeciciKur()
        {
            DosyaIslemleri.KlasorSil(KurulumKlasoru);
            Directory.CreateDirectory(KurulumFotoKlasoru);
            using var baglanti = new SqliteConnection(new SqliteConnectionStringBuilder
                { DataSource = KurulumDosyasi, ForeignKeys = true, Pooling = false }.ToString());
            baglanti.Open();
            SemaKur(baglanti, Goc.GuncelSurum);
            OrnekVeri.Yukle(baglanti, KurulumFotoKlasoru);
        }

        /// <summary>Tabloları kurar ve göç adımlarını verilen sürüme kadar uygular.</summary>
        internal static void SemaKur(SqliteConnection baglanti, int surum)
        {
            Goc.SurumDenetle(baglanti); // yeni sürüm veritabanına TabloSql bile dokunmasın
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = TabloSql;
                komut.ExecuteNonQuery();
            }
            Goc.Uygula(baglanti, Goc.Adimlar.Take(surum).ToList());
        }

        // Hiçbir tabloda kullanıcı verisi yok: 0 bayt dosya ya da yarıda kesilmiş kurulum. Kargo firmalarını göç ekler (ilk 5).
        private static bool KurulumuYarimMi()
        {
            using var baglanti = Baglanti();
            Goc.SurumDenetle(baglanti);
            using var komut = baglanti.CreateCommand();
            komut.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite~_%' ESCAPE '~'";
            var tablolar = new List<string>();
            using (var okuyucu = komut.ExecuteReader())
                while (okuyucu.Read()) tablolar.Add(okuyucu.GetString(0));
            foreach (string tablo in tablolar)
            {
                komut.CommandText = $"SELECT EXISTS (SELECT 1 FROM \"{tablo.Replace("\"", "\"\"")}\"" + (tablo == "KargoFirmalari" ? " WHERE FirmaID > 5)" : ")");
                if ((long)komut.ExecuteScalar() == 1) return false;
            }
            return true;
        }

        private static void YazilabilirDenetle()
        {
            if (!File.Exists(DosyaYolu)) return;
            try
            {
                using var dosya = new FileStream(DosyaYolu, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidOperationException("Veritabanı dosyası salt okunur, değişiklikler kaydedilemez:\n" + DosyaYolu +
                    "\n\nDosyanın özelliklerinden \"Salt okunur\" işaretini kaldırıp programı yeniden açın.", ex);
            }
        }

        /// <summary>INSERT/UPDATE/DELETE çalıştırır, etkilenen satır sayısını döndürür.</summary>
        public static int Calistir(string sql, params (string ad, object deger)[] parametreler)
        {
            using var baglanti = Baglanti();
            using var komut = KomutHazirla(baglanti, sql, parametreler);
            return komut.ExecuteNonQuery();
        }

        /// <summary>SELECT sonucunu DataTable olarak döndürür.</summary>
        public static DataTable Tablo(string sql, params (string ad, object deger)[] parametreler)
        {
            using var baglanti = Baglanti();
            using var komut = KomutHazirla(baglanti, sql, parametreler);
            using var okuyucu = komut.ExecuteReader();
            // Join'li sorgularda tekrar eden anahtar/UNIQUE sutunlari kisit hatasi vermesin
            var kume = new DataSet { EnforceConstraints = false };
            var tablo = new DataTable();
            kume.Tables.Add(tablo);
            tablo.Load(okuyucu);
            return tablo;
        }

        /// <summary>Tek değer döndüren sorgu (COUNT, MAX, tek alan...). Sonuç yoksa null.</summary>
        public static object Deger(string sql, params (string ad, object deger)[] parametreler)
        {
            using var baglanti = Baglanti();
            using var komut = KomutHazirla(baglanti, sql, parametreler);
            var sonuc = komut.ExecuteScalar();
            return sonuc == DBNull.Value ? null : sonuc;
        }

        /// <summary>INSERT çalıştırır ve eklenen satırın Id'sini döndürür.</summary>
        public static long Ekle(string sql, params (string ad, object deger)[] parametreler)
        {
            using var baglanti = Baglanti();
            using var komut = KomutHazirla(baglanti, sql + "; SELECT last_insert_rowid();", parametreler);
            return (long)komut.ExecuteScalar();
        }

        internal static SqliteCommand KomutHazirla(SqliteConnection baglanti, string sql, (string ad, object deger)[] parametreler,
                                                   SqliteTransaction islem = null)
        {
            var komut = baglanti.CreateCommand();
            komut.Transaction = islem;
            komut.CommandText = sql;
            foreach (var (ad, deger) in parametreler)
                komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
            return komut;
        }

        // Sürüm 0: ilk 15 tablo. Sonraki değişiklikler Goc.cs'deki adımlardadır;
        // bu metin değiştirilmez, yoksa yeni ve göç etmiş veritabanları ayrışır.
        private const string TabloSql = @"
CREATE TABLE IF NOT EXISTS Kullanicilar (
    KullaniciID  INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad      TEXT NOT NULL,
    KullaniciAdi TEXT NOT NULL UNIQUE,
    SifreHash    TEXT NOT NULL,
    Rol          TEXT NOT NULL CHECK (Rol IN ('Kabul','Teknisyen','Depo','Mudur')),
    Telefon      TEXT,
    FotoDosya    TEXT,
    TemaKoyu     INTEGER NOT NULL DEFAULT 0,
    AktifMi      INTEGER NOT NULL DEFAULT 1,
    KayitTarihi  TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Musteriler (
    MusteriID    INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad      TEXT NOT NULL,
    Telefon      TEXT NOT NULL,
    Eposta       TEXT,
    Adres        TEXT,
    KullaniciAdi TEXT UNIQUE,
    SifreHash    TEXT,
    FotoDosya    TEXT,
    TemaKoyu     INTEGER NOT NULL DEFAULT 0,
    KayitTarihi  TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS CihazTurleri (
    TurID   INTEGER PRIMARY KEY AUTOINCREMENT,
    TurAdi  TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Modeller (
    ModelID   INTEGER PRIMARY KEY AUTOINCREMENT,
    TurID     INTEGER NOT NULL REFERENCES CihazTurleri(TurID),
    Marka     TEXT NOT NULL,
    ModelAdi  TEXT NOT NULL,
    FotoDosya TEXT,
    UNIQUE (TurID, Marka, ModelAdi)
);

CREATE TABLE IF NOT EXISTS Cihazlar (
    CihazID   INTEGER PRIMARY KEY AUTOINCREMENT,
    MusteriID INTEGER NOT NULL REFERENCES Musteriler(MusteriID),
    ModelID   INTEGER NOT NULL REFERENCES Modeller(ModelID),
    SeriNo    TEXT NOT NULL,
    Renk      TEXT
);

CREATE TABLE IF NOT EXISTS ServisKayitlari (
    ServisID          INTEGER PRIMARY KEY AUTOINCREMENT,
    FisNo             TEXT NOT NULL UNIQUE,
    CihazID           INTEGER NOT NULL REFERENCES Cihazlar(CihazID),
    KabulEdenID       INTEGER NOT NULL REFERENCES Kullanicilar(KullaniciID),
    TeknisyenID       INTEGER REFERENCES Kullanicilar(KullaniciID),
    ArizaTanimi       TEXT NOT NULL,
    Aksesuarlar       TEXT,
    GorunurHasar      TEXT,
    AciliyorMu        INTEGER NOT NULL DEFAULT 1,
    OnKontrolNotu     TEXT,
    Durum             TEXT NOT NULL,
    IadeMi            INTEGER NOT NULL DEFAULT 0,
    GelisSekli        TEXT NOT NULL DEFAULT 'Elden' CHECK (GelisSekli IN ('Elden','Kargo')),
    KargoTakipNo      TEXT,
    GelisTarihi       TEXT NOT NULL,
    TeslimTarihi      TEXT,
    GarantiBitis      TEXT,
    GarantiKapsaminda INTEGER NOT NULL DEFAULT 0,
    Ucret             REAL
);

CREATE TABLE IF NOT EXISTS ServisFotograflari (
    FotoID    INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID  INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    FotoDosya TEXT NOT NULL,
    Aciklama  TEXT
);

CREATE TABLE IF NOT EXISTS ServisHareketleri (
    HareketID   INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID    INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    KullaniciID INTEGER REFERENCES Kullanicilar(KullaniciID),
    EskiDurum   TEXT,
    YeniDurum   TEXT NOT NULL,
    Aciklama    TEXT,
    Tarih       TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Teklifler (
    TeklifID INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    Secenek  TEXT NOT NULL,
    Aciklama TEXT NOT NULL,
    Tutar    REAL NOT NULL,
    Durum    TEXT NOT NULL DEFAULT 'Bekliyor' CHECK (Durum IN ('Bekliyor','Onaylandı','Reddedildi')),
    Tarih    TEXT NOT NULL,
    UNIQUE (ServisID, Secenek)
);

CREATE TABLE IF NOT EXISTS Parcalar (
    ParcaID       INTEGER PRIMARY KEY AUTOINCREMENT,
    ParcaAdi      TEXT NOT NULL,
    TurID         INTEGER NOT NULL REFERENCES CihazTurleri(TurID),
    UyumluModelID INTEGER REFERENCES Modeller(ModelID),
    StokMiktari   INTEGER NOT NULL DEFAULT 0,
    KritikStok    INTEGER NOT NULL DEFAULT 0,
    AlisFiyati    REAL NOT NULL DEFAULT 0,
    SatisFiyati   REAL NOT NULL DEFAULT 0,
    FotoDosya     TEXT
);

CREATE TABLE IF NOT EXISTS ParcaTalepleri (
    TalepID     INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID    INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    ParcaID     INTEGER NOT NULL REFERENCES Parcalar(ParcaID),
    Adet        INTEGER NOT NULL DEFAULT 1,
    TalepEdenID INTEGER NOT NULL REFERENCES Kullanicilar(KullaniciID),
    Durum       TEXT NOT NULL DEFAULT 'Bekliyor' CHECK (Durum IN ('Bekliyor','Verildi','Sipariş edildi')),
    Tedarikci   TEXT,
    TalepTarihi TEXT NOT NULL,
    SonucTarihi TEXT
);

CREATE TABLE IF NOT EXISTS Odemeler (
    OdemeID         INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID        INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    Tutar           REAL NOT NULL,
    OdemeTuru       TEXT NOT NULL CHECK (OdemeTuru IN ('Nakit','Kart')),
    OdemeTarihi     TEXT NOT NULL,
    AlanKullaniciID INTEGER NOT NULL REFERENCES Kullanicilar(KullaniciID)
);

CREATE TABLE IF NOT EXISTS Bildirimler (
    BildirimID INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID   INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    Mesaj      TEXT NOT NULL,
    Okundu     INTEGER NOT NULL DEFAULT 0,
    Tarih      TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Ayarlar (
    Anahtar TEXT PRIMARY KEY,
    Deger   TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Hizmetler (
    HizmetID  INTEGER PRIMARY KEY AUTOINCREMENT,
    TurID     INTEGER NOT NULL REFERENCES CihazTurleri(TurID),
    HizmetAdi TEXT NOT NULL,
    Ucret     REAL NOT NULL
);
";
    }
}
