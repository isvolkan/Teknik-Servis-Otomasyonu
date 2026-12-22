using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Şema sürümleri (PRAGMA user_version). Veritabani.TabloSql sürüm 0'ı kurar; her açılışta eksik adımlar
    /// sırayla uygulanır. Yeni veritabanı da aynı adımlardan geçer, böylece yeni ve göç etmiş şema hep aynıdır.
    /// Tüm adımlar ve sürüm numarası tek transaction'dadır: hata olursa hiçbiri kalmaz.
    /// Uygulanmış bir adım bir daha değiştirilmez; yeni değişiklik yeni adım olarak eklenir.
    /// </summary>
    public static class Goc
    {
        // Adimlar[i]: sürüm i → i+1
        internal static readonly string[] Adimlar = { Surum1, Surum2, Surum3, Surum4, Surum5, Surum6, Surum7 };

        public static int GuncelSurum => Adimlar.Length;

        public static int Surum(SqliteConnection baglanti)
        {
            using var komut = baglanti.CreateCommand();
            komut.CommandText = "PRAGMA user_version";
            return Convert.ToInt32(komut.ExecuteScalar());
        }

        /// <summary>Veritabanı bu programdan yeni bir sürümdeyse ya da sürümü eksiyse GocHatasi fırlatır; dokunmadan önce çağrılır.</summary>
        public static void SurumDenetle(SqliteConnection baglanti) => SurumDenetle(Surum(baglanti), GuncelSurum);

        private static void SurumDenetle(int surum, int program)
        {
            if (surum < 0)
                throw new GocHatasi($"Veritabanının sürüm numarası geçersiz ({surum}).", null);
            if (surum > program)
                throw new GocHatasi($"Veritabanı bu programdan yeni (sürüm {surum}, program {program}). Programın güncel sürümünü kullanın.", null);
        }

        /// <summary>Veritabanını güncel sürüme getirir. Hata olursa değişiklikler geri alınır ve GocHatasi fırlatılır.</summary>
        public static void Uygula(SqliteConnection baglanti) => Uygula(baglanti, Adimlar);

        // Testler sahte adım ekleyebilsin diye adım listesi parametre (üretimde hep Adimlar)
        internal static void Uygula(SqliteConnection baglanti, IReadOnlyList<string> adimlar)
        {
            int hedef = adimlar.Count;
            int eski = Surum(baglanti);
            SurumDenetle(eski, hedef);
            if (eski == hedef) return;

            // Tablo yenileme (yeni tablo, kopya, DROP, RENAME) başvurulan tablolarda yabancı anahtar kapalıyken yapılabilir.
            // PRAGMA foreign_keys transaction içinde etkisizdir: önce kapatılır, ihlal commit'ten önce foreign_key_check ile aranır,
            // transaction bittikten sonra yeniden açılır.
            Calistir(baglanti, null, "PRAGMA foreign_keys = OFF");
            try
            {
                using var islem = baglanti.BeginTransaction();
                try
                {
                    for (int s = eski; s < hedef; s++)
                        Calistir(baglanti, islem, adimlar[s]);
                    Calistir(baglanti, islem, $"PRAGMA user_version = {hedef}");

                    using (var kontrol = baglanti.CreateCommand())
                    {
                        kontrol.Transaction = islem;
                        kontrol.CommandText = "PRAGMA foreign_key_check";
                        using var okuyucu = kontrol.ExecuteReader();
                        if (okuyucu.Read())
                            throw new InvalidOperationException($"yabancı anahtar ihlali ({okuyucu.GetString(0)} tablosu)");
                    }
                    islem.Commit();
                }
                catch (Exception ex)
                {
                    islem.Rollback();
                    throw new GocHatasi($"Veritabanı güncellenemedi (sürüm {eski} → {hedef}); hiçbir değişiklik yapılmadı.\n{HataBildirimi.Cevir(ex)}", ex);
                }
            }
            finally
            {
                Calistir(baglanti, null, "PRAGMA foreign_keys = ON");
            }
        }

        private static void Calistir(SqliteConnection baglanti, SqliteTransaction islem, string sql)
        {
            using var komut = baglanti.CreateCommand();
            komut.Transaction = islem;
            komut.CommandText = sql;
            komut.ExecuteNonQuery();
        }

        // 0 → 1: kargo, personel notları, garanti, taşıma sınıfı, Havale/EFT
        private const string Surum1 = @"
CREATE TABLE KargoFirmalari (
    FirmaID    INTEGER PRIMARY KEY AUTOINCREMENT,
    Ad         TEXT NOT NULL UNIQUE,
    UcretKucuk REAL NOT NULL DEFAULT 0,
    UcretBuyuk REAL NOT NULL DEFAULT 0,
    Aktif      INTEGER NOT NULL DEFAULT 1
);
INSERT INTO KargoFirmalari (Ad, UcretKucuk, UcretBuyuk) VALUES
    ('Yurtiçi Kargo', 160, 450),
    ('Aras Kargo',    155, 430),
    ('MNG Kargo',     150, 420),
    ('PTT Kargo',     130, 380),
    ('Sürat Kargo',   145, 410);

CREATE TABLE ServisNotlari (
    NotID    INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    YazanID  INTEGER NOT NULL REFERENCES Kullanicilar(KullaniciID),
    AliciRol TEXT CHECK (AliciRol IN ('Kabul','Teknisyen','Depo','Mudur')),
    Tur      TEXT NOT NULL CHECK (Tur IN ('Not','Geri gönderme','Düzeltme','Garanti','Sistem')),
    Metin    TEXT NOT NULL,
    Tarih    TEXT NOT NULL,
    Okundu   INTEGER NOT NULL DEFAULT 0
);
CREATE INDEX IX_ServisNotlari_Servis ON ServisNotlari (ServisID);

CREATE TABLE ArizaKatalogu (
    ArizaID         INTEGER PRIMARY KEY AUTOINCREMENT,
    TurID           INTEGER NOT NULL REFERENCES CihazTurleri(TurID),
    Ad              TEXT NOT NULL,
    MusteriSikayeti TEXT,
    Teshis          TEXT,
    ParcaAdi        TEXT,
    IscilikAdi      TEXT
);

CREATE TABLE Odemeler_yeni (
    OdemeID         INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID        INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    Tutar           REAL NOT NULL,
    OdemeTuru       TEXT NOT NULL CHECK (OdemeTuru IN ('Nakit','Kart','Havale')),
    OdemeTarihi     TEXT NOT NULL,
    AlanKullaniciID INTEGER NOT NULL REFERENCES Kullanicilar(KullaniciID)
);
INSERT INTO Odemeler_yeni (OdemeID, ServisID, Tutar, OdemeTuru, OdemeTarihi, AlanKullaniciID)
    SELECT OdemeID, ServisID, Tutar, OdemeTuru, OdemeTarihi, AlanKullaniciID FROM Odemeler;
DROP TABLE Odemeler;
ALTER TABLE Odemeler_yeni RENAME TO Odemeler;

ALTER TABLE ServisKayitlari ADD COLUMN GelisKargoFirmaID INTEGER REFERENCES KargoFirmalari(FirmaID);
ALTER TABLE ServisKayitlari ADD COLUMN DonusSekli TEXT CHECK (DonusSekli IN ('Elden','Kargo'));
ALTER TABLE ServisKayitlari ADD COLUMN DonusKargoFirmaID INTEGER REFERENCES KargoFirmalari(FirmaID);
ALTER TABLE ServisKayitlari ADD COLUMN DonusTakipNo TEXT;
ALTER TABLE ServisKayitlari ADD COLUMN DonusAdres TEXT;
ALTER TABLE ServisKayitlari ADD COLUMN KargoUcreti REAL;
ALTER TABLE ServisKayitlari ADD COLUMN GarantiDurumu TEXT CHECK (GarantiDurumu IN ('Aday','Kapsamda','Disi'));
ALTER TABLE ServisKayitlari ADD COLUMN GarantiSebebi TEXT;
ALTER TABLE ServisKayitlari ADD COLUMN OncekiServisID INTEGER REFERENCES ServisKayitlari(ServisID);
UPDATE ServisKayitlari SET GarantiDurumu = 'Kapsamda' WHERE GarantiKapsaminda = 1;

ALTER TABLE ServisFotograflari ADD COLUMN Tur TEXT NOT NULL DEFAULT 'Kabul' CHECK (Tur IN ('Kabul','Teknisyen'));

ALTER TABLE CihazTurleri ADD COLUMN TasimaSinifi TEXT NOT NULL DEFAULT 'Buyuk' CHECK (TasimaSinifi IN ('Kucuk','Buyuk'));
UPDATE CihazTurleri SET TasimaSinifi = 'Kucuk' WHERE TurAdi IN ('Telefon','Tablet');
";

        // 1 → 2: dönüş kargosu. Kalem: ödeme servis mi kargo mu (ciroda ayrı satır,
        // teknisyen cirosuna girmez). DonusOdemeTarihi: kargolu teslimde ödemenin alındığı an (dolu = "Kargo bekliyor").
        private const string Surum2 = @"
ALTER TABLE Odemeler ADD COLUMN Kalem TEXT NOT NULL DEFAULT 'Servis' CHECK (Kalem IN ('Servis','Kargo'));
ALTER TABLE ServisKayitlari ADD COLUMN DonusOdemeTarihi TEXT;
";

        // 2 → 3: akış ekleri. EkNo: 0 = ilk teklif, 1, 2… = tamir sırasında verilen ek teklifler.
        // Söküldü: onarılamayan cihazdan çıkıp stoğa dönen parça; İptal: parça verilmeden kapanan talep.
        private const string Surum3 = @"
CREATE TABLE Teklifler_yeni (
    TeklifID INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    EkNo     INTEGER NOT NULL DEFAULT 0,
    Secenek  TEXT NOT NULL,
    Aciklama TEXT NOT NULL,
    Tutar    REAL NOT NULL,
    Durum    TEXT NOT NULL DEFAULT 'Bekliyor' CHECK (Durum IN ('Bekliyor','Onaylandı','Reddedildi')),
    Tarih    TEXT NOT NULL,
    UNIQUE (ServisID, EkNo, Secenek)
);
INSERT INTO Teklifler_yeni (TeklifID, ServisID, Secenek, Aciklama, Tutar, Durum, Tarih)
    SELECT TeklifID, ServisID, Secenek, Aciklama, Tutar, Durum, Tarih FROM Teklifler;
DROP TABLE Teklifler;
ALTER TABLE Teklifler_yeni RENAME TO Teklifler;

CREATE TABLE ParcaTalepleri_yeni (
    TalepID     INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID    INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    ParcaID     INTEGER NOT NULL REFERENCES Parcalar(ParcaID),
    Adet        INTEGER NOT NULL DEFAULT 1,
    TalepEdenID INTEGER NOT NULL REFERENCES Kullanicilar(KullaniciID),
    Durum       TEXT NOT NULL DEFAULT 'Bekliyor' CHECK (Durum IN
                ('Bekliyor','Verildi','Sipariş edildi','Tedarik edilemiyor','Söküldü','İptal')),
    Tedarikci   TEXT,
    TalepTarihi TEXT NOT NULL,
    SonucTarihi TEXT
);
INSERT INTO ParcaTalepleri_yeni (TalepID, ServisID, ParcaID, Adet, TalepEdenID, Durum, Tedarikci, TalepTarihi, SonucTarihi)
    SELECT TalepID, ServisID, ParcaID, Adet, TalepEdenID, Durum, Tedarikci, TalepTarihi, SonucTarihi FROM ParcaTalepleri;
DROP TABLE ParcaTalepleri;
ALTER TABLE ParcaTalepleri_yeni RENAME TO ParcaTalepleri;
";

        // 3 → 4: müdürün garanti kararı değişince iptal olan teklif, müşterinin reddettiğinden ayrılır.
        // Tamiri bitmiş kayıtta açık kalmış parça talebi kapanır (yeni sürümde "Tamir bitti" kapatır).
        private const string Surum4 = @"
ALTER TABLE Teklifler ADD COLUMN GarantiIptali INTEGER NOT NULL DEFAULT 0;
UPDATE Teklifler SET GarantiIptali = 1 WHERE Durum = 'Reddedildi' AND EkNo = 0
    AND ServisID IN (SELECT ServisID FROM ServisKayitlari WHERE GarantiDurumu = 'Kapsamda');
UPDATE ParcaTalepleri SET Durum = 'İptal', SonucTarihi = datetime('now', 'localtime') WHERE Durum = 'Bekliyor'
    AND ServisID IN (SELECT ServisID FROM ServisKayitlari WHERE Durum IN ('Son kontrol','Teslime hazır','Teslim edildi','İade edildi'));
";

        // 4 → 5: parça verilirken birim fiyatlar talebe yazılır; sonraki fiyat değişikliği geçmiş raporu değiştirmez.
        // Eskiden verilmiş taleplerin o günkü fiyatı bilinmiyor: göç anındaki fiyatla doldurulur.
        private const string Surum5 = @"
ALTER TABLE ParcaTalepleri ADD COLUMN BirimAlis REAL;
ALTER TABLE ParcaTalepleri ADD COLUMN BirimSatis REAL;
UPDATE ParcaTalepleri SET BirimAlis = (SELECT AlisFiyati FROM Parcalar p WHERE p.ParcaID = ParcaTalepleri.ParcaID),
    BirimSatis = (SELECT SatisFiyati FROM Parcalar p WHERE p.ParcaID = ParcaTalepleri.ParcaID)
    WHERE Durum IN ('Verildi','Söküldü');
";

        // 5 → 6: son kontrolde çekilen fotoğraflar (Tur = SonKontrol); CHECK değiştiği için tablo yeniden kurulur.
        private const string Surum6 = @"
CREATE TABLE ServisFotograflari_yeni (
    FotoID    INTEGER PRIMARY KEY AUTOINCREMENT,
    ServisID  INTEGER NOT NULL REFERENCES ServisKayitlari(ServisID),
    FotoDosya TEXT NOT NULL,
    Aciklama  TEXT,
    Tur       TEXT NOT NULL DEFAULT 'Kabul' CHECK (Tur IN ('Kabul','Teknisyen','SonKontrol'))
);
INSERT INTO ServisFotograflari_yeni (FotoID, ServisID, FotoDosya, Aciklama, Tur)
    SELECT FotoID, ServisID, FotoDosya, Aciklama, Tur FROM ServisFotograflari;
DROP TABLE ServisFotograflari;
ALTER TABLE ServisFotograflari_yeni RENAME TO ServisFotograflari;
";

        // 6 → 7: deponun stok için verdiği parça siparişleri. Servis kaydına bağlı değildir; teknisyen siparişleri ParcaTalepleri'nde kalır.
        private const string Surum7 = @"
CREATE TABLE StokSiparisleri (
    SiparisID      INTEGER PRIMARY KEY AUTOINCREMENT,
    ParcaID        INTEGER NOT NULL REFERENCES Parcalar(ParcaID),
    Adet           INTEGER NOT NULL CHECK (Adet > 0),
    Tedarikci      TEXT NOT NULL,
    SiparisVerenID INTEGER NOT NULL REFERENCES Kullanicilar(KullaniciID),
    Durum          TEXT NOT NULL DEFAULT 'Sipariş edildi' CHECK (Durum IN ('Sipariş edildi','Geldi','İptal')),
    SiparisTarihi  TEXT NOT NULL,
    SonucTarihi    TEXT
);
";
    }

    /// <summary>Göç başarısız oldu; veritabanı eski hâlinde bırakıldı.</summary>
    public class GocHatasi : Exception
    {
        public GocHatasi(string mesaj, Exception ic) : base(mesaj, ic) { }
    }
}
