using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>Açılır listelerde Id + görünen ad.</summary>
    public record ListeOgesi(long Id, string Ad)
    {
        public override string ToString() => Ad;
    }

    /// <summary>Yeni kayıt ekranından toplanan bilgiler.</summary>
    public class KayitBilgisi
    {
        public long MusteriId, ModelId, TeknisyenId, KabulEdenId;
        public string SeriNo, Ariza, Aksesuarlar, GorunurHasar, OnKontrolNotu, GelisSekli = "Elden", KargoTakipNo;
        public bool AciliyorMu;
        public List<string> FotoYollari = new(); // seçilen dosyaların tam yolu
    }

    /// <summary>Teslimde alınacak tutarın dökümü.</summary>
    public record TeslimHesabi(decimal Tutar, bool IadeMi, bool Garantide, string Aciklama);

    /// <summary>Kabul personelinin transaction gerektiren işlemleri.</summary>
    public static class KabulIslemleri
    {
        /// <summary>Veritabanı tarih metnini okur; boş ya da bozuksa DateTime.MinValue.</summary>
        public static DateTime TarihOku(object deger) =>
            DateTime.TryParse(Convert.ToString(deger), CultureInfo.InvariantCulture, DateTimeStyles.None, out var tarih)
                ? tarih : DateTime.MinValue;

        public static int Ayar(string anahtar, int varsayilan) =>
            int.TryParse(Veritabani.Deger("SELECT Deger FROM Ayarlar WHERE Anahtar = @a", ("@a", anahtar)) as string, out int s)
                ? s : varsayilan;

        /// <summary>Bu seri no için süren garanti varsa (teslim tarihi, garanti bitişi), yoksa null.</summary>
        public static (DateTime teslim, DateTime bitis)? SurenGaranti(string seriNo)
        {
            var t = Veritabani.Tablo(
                "SELECT s.TeslimTarihi, s.GarantiBitis FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "WHERE c.SeriNo = @s COLLATE NOCASE AND s.TeslimTarihi IS NOT NULL AND s.GarantiBitis IS NOT NULL " +
                "ORDER BY s.TeslimTarihi DESC LIMIT 1", ("@s", seriNo.Trim()));
            if (t.Rows.Count == 0) return null;
            var bitis = TarihOku(t.Rows[0]["GarantiBitis"]);
            if (bitis.Date <= DateTime.Today) return null;
            return (TarihOku(t.Rows[0]["TeslimTarihi"]), bitis);
        }

        /// <summary>Aynı seri no + model başka bir müşteri adına kayıtlıysa o müşterinin adı, değilse null.</summary>
        public static string CihazBaskasinda(string seriNo, long modelId, long musteriId) =>
            Veritabani.Deger(
                "SELECT m.AdSoyad FROM Cihazlar c JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "WHERE c.SeriNo = @s COLLATE NOCASE AND c.ModelID = @mo AND c.MusteriID <> @mu " +
                "ORDER BY c.CihazID DESC LIMIT 1",
                ("@s", seriNo.Trim()), ("@mo", modelId), ("@mu", musteriId)) as string;

        /// <summary>Cihaz (gerekirse), servis kaydı, fotoğraflar ve ilk hareketi tek seferde yazar.</summary>
        public static (int servisId, string fisNo) KayitEkle(KayitBilgisi b)
        {
            bool garantide = SurenGaranti(b.SeriNo) != null;
            string simdi = Yardimci.VeritabaniTarihi(DateTime.Now);
            var kopyalanan = new List<string>();

            using var baglanti = Veritabani.Baglanti();
            using var islem = baglanti.BeginTransaction();
            try
            {
                // Aynı seri no'lu cihaz varsa o kullanılır (sahibi değiştiyse yeni müşteriye geçer)
                object cihaz = Deger(baglanti, islem,
                    "SELECT CihazID FROM Cihazlar WHERE SeriNo = @s COLLATE NOCASE AND ModelID = @m ORDER BY CihazID DESC LIMIT 1",
                    ("@s", b.SeriNo.Trim()), ("@m", b.ModelId));
                long cihazId;
                if (cihaz == null)
                {
                    cihazId = (long)Deger(baglanti, islem,
                        "INSERT INTO Cihazlar (MusteriID, ModelID, SeriNo) VALUES (@mu, @mo, @s); SELECT last_insert_rowid()",
                        ("@mu", b.MusteriId), ("@mo", b.ModelId), ("@s", b.SeriNo.Trim()));
                }
                else
                {
                    cihazId = (long)cihaz;
                    Deger(baglanti, islem, "UPDATE Cihazlar SET MusteriID = @mu WHERE CihazID = @c",
                          ("@mu", b.MusteriId), ("@c", cihazId));
                }

                // Sıradaki fiş no: SRV-YYYY-NNNN
                string onEk = $"SRV-{DateTime.Today.Year}-";
                long sira = Convert.ToInt64(Deger(baglanti, islem,
                    "SELECT COALESCE(MAX(CAST(substr(FisNo, 10) AS INTEGER)), 0) + 1 FROM ServisKayitlari WHERE FisNo LIKE @o",
                    ("@o", onEk + "%")));
                string fisNo = onEk + sira.ToString("0000");

                long servisId = (long)Deger(baglanti, islem,
                    "INSERT INTO ServisKayitlari (FisNo, CihazID, KabulEdenID, TeknisyenID, ArizaTanimi, Aksesuarlar, GorunurHasar, " +
                    "AciliyorMu, OnKontrolNotu, Durum, GelisSekli, KargoTakipNo, GelisTarihi, GarantiKapsaminda) " +
                    "VALUES (@f, @c, @k, @t, @a, @ak, @h, @ac, @o, @d, @g, @kn, @gt, @gk); SELECT last_insert_rowid()",
                    ("@f", fisNo), ("@c", cihazId), ("@k", b.KabulEdenId), ("@t", b.TeknisyenId), ("@a", b.Ariza),
                    ("@ak", b.Aksesuarlar), ("@h", b.GorunurHasar), ("@ac", b.AciliyorMu ? 1 : 0), ("@o", b.OnKontrolNotu),
                    ("@d", Durumlar.KabulEdildi), ("@g", b.GelisSekli),
                    ("@kn", b.GelisSekli == "Kargo" ? b.KargoTakipNo : null), ("@gt", simdi), ("@gk", garantide ? 1 : 0));

                int n = 0;
                foreach (string yol in b.FotoYollari)
                {
                    string dosya = $"{fisNo}_{++n}_{Guid.NewGuid().ToString("N")[..6]}{Path.GetExtension(yol).ToLowerInvariant()}";
                    string hedef = Path.Combine(Veritabani.FotoKlasoru, dosya);
                    File.Copy(yol, hedef);
                    kopyalanan.Add(hedef);
                    Deger(baglanti, islem, "INSERT INTO ServisFotograflari (ServisID, FotoDosya) VALUES (@s, @f)",
                          ("@s", servisId), ("@f", dosya));
                }

                Hareket(baglanti, islem, servisId, b.KabulEdenId, null, Durumlar.KabulEdildi,
                        "Cihaz kabul edildi, kabul fişi verildi", simdi);
                islem.Commit();
                return ((int)servisId, fisNo);
            }
            catch
            {
                // İşlem geri alınır; kopyalanan fotoğraflar da silinir
                foreach (string dosya in kopyalanan) File.Delete(dosya);
                throw;
            }
        }

        /// <summary>Teslimde alınacak tutar: onaylanan teklif; iadede inceleme ücreti; garantide 0.</summary>
        public static TeslimHesabi Hesapla(int servisId)
        {
            var t = Veritabani.Tablo(
                "SELECT IadeMi, GarantiKapsaminda, Ucret FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId));
            if (t.Rows.Count == 0) throw new InvalidOperationException("Servis kaydı bulunamadı.");
            var satir = t.Rows[0];
            bool iade = Convert.ToInt64(satir["IadeMi"]) == 1;
            bool garantide = Convert.ToInt64(satir["GarantiKapsaminda"]) == 1;

            if (iade)
                return new(garantide ? 0 : Ayar("IncelemeUcreti", 250), true, garantide,
                           garantide ? "İade (garanti kapsamında, inceleme ücreti yok)" : "İade: inceleme ücreti");
            if (garantide)
                return new(0, false, true, "Garanti kapsamında, ücretsiz");

            object teklif = Veritabani.Deger(
                "SELECT SUM(Tutar) FROM Teklifler WHERE ServisID = @s AND Durum = 'Onaylandı'", ("@s", servisId));
            object tutar = teklif ?? (satir["Ucret"] == DBNull.Value ? 0 : satir["Ucret"]);
            string aciklama = Veritabani.Deger(
                "SELECT Aciklama FROM Teklifler WHERE ServisID = @s AND Durum = 'Onaylandı' ORDER BY Secenek LIMIT 1",
                ("@s", servisId)) as string;
            return new(Convert.ToDecimal(tutar), false, false, aciklama ?? "Servis ücreti");
        }

        /// <summary>Ödemeyi alır ve cihazı teslim (ya da iade) eder. Kayıt "Teslime hazır" değilse hata verir.</summary>
        public static void TeslimEt(int servisId, string odemeTuru, long kullaniciId)
        {
            var hesap = Hesapla(servisId);
            var an = DateTime.Now;
            string simdi = Yardimci.VeritabaniTarihi(an);
            string yeni = hesap.IadeMi ? Durumlar.IadeEdildi : Durumlar.TeslimEdildi;
            string garanti = hesap.IadeMi ? null
                : an.AddDays(Ayar("GarantiGun", 90)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            using var baglanti = Veritabani.Baglanti();
            using var islem = baglanti.BeginTransaction();

            object guncellenen = Deger(baglanti, islem,
                "UPDATE ServisKayitlari SET Durum = @d, TeslimTarihi = @t, Ucret = @u, GarantiBitis = @g " +
                "WHERE ServisID = @s AND Durum = @eski; SELECT changes()",
                ("@d", yeni), ("@t", simdi), ("@u", hesap.Tutar), ("@g", garanti), ("@s", servisId),
                ("@eski", Durumlar.TeslimeHazir));
            if (Convert.ToInt64(guncellenen) != 1)
                throw new InvalidOperationException("Bu kayıt artık \"Teslime hazır\" durumunda değil.");

            if (hesap.Tutar > 0)
                Deger(baglanti, islem,
                    "INSERT INTO Odemeler (ServisID, Tutar, OdemeTuru, OdemeTarihi, AlanKullaniciID) VALUES (@s, @t, @tu, @z, @a)",
                    ("@s", servisId), ("@t", hesap.Tutar), ("@tu", odemeTuru), ("@z", simdi), ("@a", kullaniciId));

            string aciklama = hesap.Tutar == 0 ? (hesap.IadeMi ? "Cihaz ücretsiz iade edildi" : "Cihaz ücretsiz teslim edildi")
                : hesap.IadeMi ? "İnceleme ücreti alındı, cihaz iade edildi" : "Ödeme alındı, cihaz teslim edildi";
            Hareket(baglanti, islem, servisId, kullaniciId, Durumlar.TeslimeHazir, yeni, aciklama, simdi);
            islem.Commit();
        }

        private static void Hareket(SqliteConnection b, SqliteTransaction i, long servis, long kullanici,
                                    string eski, string yeni, string aciklama, string tarih) =>
            Deger(b, i, "INSERT INTO ServisHareketleri (ServisID, KullaniciID, EskiDurum, YeniDurum, Aciklama, Tarih) " +
                        "VALUES (@s, @k, @e, @y, @a, @t)",
                  ("@s", servis), ("@k", kullanici), ("@e", eski), ("@y", yeni), ("@a", aciklama), ("@t", tarih));

        private static object Deger(SqliteConnection baglanti, SqliteTransaction islem, string sql,
                                    params (string ad, object deger)[] parametreler)
        {
            using var komut = baglanti.CreateCommand();
            komut.Transaction = islem;
            komut.CommandText = sql;
            foreach (var (ad, deger) in parametreler)
                komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
            return komut.ExecuteScalar();
        }
    }
}
