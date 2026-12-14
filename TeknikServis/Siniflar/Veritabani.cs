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

        /// <summary>Veritabanı yoksa oluşturur ve örnek veriyi yükler.</summary>
        public static void Hazirla()
        {
            Directory.CreateDirectory(FotoKlasoru);
            GorselKatalogu.Cikar();
            bool yeni = !File.Exists(DosyaYolu);

            using var baglanti = Baglanti();
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText = TabloSql;
                komut.ExecuteNonQuery();
            }

            if (!yeni)
            {
                GorselKatalogu.Gecir();
                return;
            }
            try
            {
                OrnekVeri.Yukle();
            }
            catch
            {
                // Yarım kalmış veritabanı bırakma; bir sonraki açılışta baştan kurulsun
                baglanti.Close();
                SqliteConnection.ClearAllPools();
                File.Delete(DosyaYolu);
                throw;
            }
            GorselKatalogu.Gecir();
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

        private static SqliteCommand KomutHazirla(SqliteConnection baglanti, string sql, (string ad, object deger)[] parametreler)
        {
            var komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            foreach (var (ad, deger) in parametreler)
                komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
            return komut;
        }

        // 15 tablonun tanımı (PROJE-PLANI.md "Veritabanı" bölümü)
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
