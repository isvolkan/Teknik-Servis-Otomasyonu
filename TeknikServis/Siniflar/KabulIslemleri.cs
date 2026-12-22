using System.Data;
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
        public long? GelisKargoFirmaId; // GelisSekli = "Kargo" iken zorunlu (KargoIslemleri.GelisDogrula)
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
            int.TryParse(Veritabani.Deger("SELECT Deger FROM Ayarlar WHERE Anahtar = @a", ("@a", anahtar)) as string, NumberStyles.Integer, CultureInfo.InvariantCulture, out int s)
                ? s : varsayilan;

        /// <summary>Aynı seri no + model yalnız başka bir müşteri adına kayıtlıysa o müşterinin adı, değilse null.</summary>
        public static string CihazBaskasinda(string seriNo, long modelId, long musteriId) =>
            Veritabani.Deger(
                "SELECT m.AdSoyad FROM Cihazlar c JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "WHERE c.SeriNo = @s COLLATE NOCASE AND c.ModelID = @mo " +
                "AND NOT EXISTS (SELECT 1 FROM Cihazlar k WHERE k.SeriNo = c.SeriNo COLLATE NOCASE AND k.ModelID = c.ModelID AND k.MusteriID = @mu) " +
                "ORDER BY c.CihazID DESC LIMIT 1",
                ("@s", seriNo.Trim()), ("@mo", modelId), ("@mu", musteriId)) as string;

        /// <summary>Bu seri nolu cihazın kapanmamış son kaydının fiş no'su; seri no boşsa ya da açık kayıt yoksa null.</summary>
        public static string AcikKayit(string seriNo) =>
            string.IsNullOrWhiteSpace(seriNo) ? null : Veritabani.Deger(
                "SELECT FisNo FROM ServisKayitlari WHERE " + ServisIslemleri.AcikKayit +
                " AND CihazID IN (SELECT CihazID FROM Cihazlar WHERE SeriNo = @s COLLATE NOCASE) ORDER BY ServisID DESC LIMIT 1",
                ("@s", seriNo.Trim())) as string;

        /// <summary>Cihaz (gerekirse), servis kaydı, fotoğraflar ve ilk hareketi tek seferde yazar.</summary>
        public static (int servisId, string fisNo) KayitEkle(KayitBilgisi b)
        {
            ServisIslemleri.RolKontrol(Rol.Kabul);
            if (SeriNoKurali.Hata(b.SeriNo) is string seriHatasi) throw new InvalidOperationException(seriHatasi);
            KargoIslemleri.GelisDogrula(b);
            b.Ariza = GirdiDenetimi.Zorunlu("Arıza açıklaması", b.Ariza, GirdiDenetimi.NotSiniri, "Arıza açıklaması boş olamaz.");
            b.Aksesuarlar = GirdiDenetimi.Sinirla("Aksesuar bilgisi", b.Aksesuarlar, GirdiDenetimi.NotSiniri);
            b.GorunurHasar = GirdiDenetimi.Sinirla("Görünür hasar", b.GorunurHasar, GirdiDenetimi.NotSiniri);
            b.OnKontrolNotu = GirdiDenetimi.Sinirla("Ön kontrol notu", b.OnKontrolNotu, GirdiDenetimi.NotSiniri);
            string simdi = Yardimci.VeritabaniTarihi(DateTime.Now);
            var kopyalanan = new List<string>();

            using var baglanti = Veritabani.Baglanti();
            using var islem = Yazma.Baslat(baglanti);
            try
            {
                ServisIslemleri.AktifTeknisyenAdi(baglanti, islem, b.TeknisyenId);
                long cihazId = ServisIslemleri.CihazSec(baglanti, islem, b.MusteriId, b.ModelId, b.SeriNo.Trim())
                    ?? (long)Deger(baglanti, islem,
                        "INSERT INTO Cihazlar (MusteriID, ModelID, SeriNo) VALUES (@mu, @mo, @s); SELECT last_insert_rowid()",
                        ("@mu", b.MusteriId), ("@mo", b.ModelId), ("@s", b.SeriNo.Trim()));

                // Sıradaki fiş no: SRV-YYYY-NNNN
                string onEk = $"SRV-{DateTime.Today.Year}-";
                long sira = Convert.ToInt64(Deger(baglanti, islem,
                    "SELECT COALESCE(MAX(CAST(substr(FisNo, 10) AS INTEGER)), 0) + 1 FROM ServisKayitlari WHERE FisNo LIKE @o",
                    ("@o", onEk + "%")));
                string fisNo = onEk + sira.ToString("0000");

                long servisId = (long)Deger(baglanti, islem,
                    "INSERT INTO ServisKayitlari (FisNo, CihazID, KabulEdenID, TeknisyenID, ArizaTanimi, Aksesuarlar, GorunurHasar, " +
                    "AciliyorMu, OnKontrolNotu, Durum, GelisSekli, KargoTakipNo, GelisTarihi, GarantiKapsaminda, GelisKargoFirmaID) " +
                    "VALUES (@f, @c, @k, @t, @a, @ak, @h, @ac, @o, @d, @g, @kn, @gt, @gk, @gf); SELECT last_insert_rowid()",
                    ("@f", fisNo), ("@c", cihazId), ("@k", b.KabulEdenId), ("@t", b.TeknisyenId), ("@a", b.Ariza),
                    ("@ak", b.Aksesuarlar), ("@h", b.GorunurHasar), ("@ac", b.AciliyorMu ? 1 : 0), ("@o", b.OnKontrolNotu),
                    ("@d", Durumlar.KabulEdildi), ("@g", b.GelisSekli),
                    ("@kn", b.GelisSekli == "Kargo" ? b.KargoTakipNo : null), ("@gt", simdi), ("@gk", 0),
                    ("@gf", b.GelisKargoFirmaId));

                int n = 0;
                foreach (string yol in b.FotoYollari)
                {
                    string dosya = $"{fisNo}_{++n}_{Guid.NewGuid().ToString("N")[..6]}{Path.GetExtension(yol).ToLowerInvariant()}";
                    string hedef = Path.Combine(Veritabani.FotoKlasoru, dosya);
                    FotoKabul.Kopyala(yol, hedef);
                    kopyalanan.Add(hedef);
                    Deger(baglanti, islem, "INSERT INTO ServisFotograflari (ServisID, FotoDosya, Aciklama) VALUES (@s, @f, @a)",
                          ("@s", servisId), ("@f", dosya), ("@a", "Ön kontrol fotoğrafı " + n));
                }

                GarantiIslemleri.YenidenDegerlendir(baglanti, islem, servisId);

                Hareket(baglanti, islem, servisId, b.KabulEdenId, null, Durumlar.KabulEdildi,
                        "Cihaz kabul edildi, kabul fişi verildi", simdi);
                islem.Commit();
                return ((int)servisId, fisNo);
            }
            catch
            {
                // İşlem geri alınır; kopyalanan fotoğraflar da silinir
                foreach (string dosya in kopyalanan) DosyaIslemleri.Sil(dosya);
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
            {
                decimal inceleme = garantide ? 0 : satir["Ucret"] == DBNull.Value ? Ayar("IncelemeUcreti", 250) : Convert.ToDecimal(satir["Ucret"]);
                return new(inceleme, true, garantide,
                           garantide ? "İade (garanti kapsamında, inceleme ücreti yok)"
                           : inceleme > 0 ? "İade: inceleme ücreti" : "İade: ücret alınmaz");
            }

            // Onaylı kalemler: ilk teklif + ek teklifler. Garantide ilk iş ücretsiz, yalnız ek kalemler ücretlidir.
            var kalemler = Veritabani.Tablo(
                "SELECT Aciklama, Tutar FROM Teklifler WHERE ServisID = @s AND Durum = 'Onaylandı' AND (EkNo > 0 OR @g = 0) " +
                "ORDER BY EkNo, Secenek", ("@s", servisId), ("@g", garantide ? 1 : 0)).Rows.Cast<DataRow>().ToList();
            decimal toplam = kalemler.Sum(k => Convert.ToDecimal(k["Tutar"]));
            string aciklama = string.Join(" + ", kalemler.Select(k => (string)k["Aciklama"]));
            if (garantide)
                return new(toplam, false, true, kalemler.Count == 0 ? "Garanti kapsamında, ücretsiz"
                                                                    : "Garanti kapsamında ücretsiz + ek iş: " + aciklama);
            if (kalemler.Count == 0)
                return new(satir["Ucret"] == DBNull.Value ? 0 : Convert.ToDecimal(satir["Ucret"]), false, false, "Servis ücreti");
            return new(toplam, false, false, aciklama);
        }

        /// <summary>
        /// Elden teslim: ödemeyi alır ve cihazı teslim (ya da iade) eder. Kayıt "Teslime hazır" değilse hata verir.
        /// Servis bedelinin daha önce ödenmiş kısmı (geri dönen kargo) yeniden alınmaz. Kargolu teslim KargoIslemleri'ndedir.
        /// </summary>
        public static void TeslimEt(int servisId, string odemeTuru, long kullaniciId)
        {
            ServisIslemleri.RolKontrol(Rol.Kabul);
            if (!OdemeTuru.Hepsi.Contains(odemeTuru))
                throw new InvalidOperationException($"Geçersiz ödeme türü: {odemeTuru}");

            // Yazma sırası okumadan önce alınır: kargo ve ödeme bilgisi teslim yazılana kadar değişemez
            using var baglanti = Veritabani.Baglanti();
            using var islem = Yazma.Baslat(baglanti);
            var kargo = KargoIslemleri.Oku(servisId);
            var para = KargoIslemleri.Para(kargo);
            // Kargo ücreti alınmışsa (bu ya da önceki gönderimde) elden teslime dönülmez: alınan ücret sahipsiz kalırdı.
            if (para.OdenenKargo > 0 || kargo.Asama == KargoAsamasi.KargoBekliyor && kargo.KargoUcreti > 0)
                throw new InvalidOperationException("Bu kaydın kargo ücreti alındı; cihazı kargoya verip takip no girin.");
            var hesap = Hesapla(servisId);
            decimal alinacak = para.ServisKalani;
            var an = DateTime.Now;
            string simdi = Yardimci.VeritabaniTarihi(an);
            string yeni = hesap.IadeMi ? Durumlar.IadeEdildi : Durumlar.TeslimEdildi;
            string garanti = GarantiIslemleri.GarantiBitisi(servisId, an, hesap.IadeMi);

            object guncellenen = Deger(baglanti, islem,
                "UPDATE ServisKayitlari SET Durum = @d, TeslimTarihi = @t, Ucret = @u, GarantiBitis = @g, DonusSekli = 'Elden', " +
                "DonusKargoFirmaID = NULL, DonusAdres = NULL, KargoUcreti = NULL, DonusOdemeTarihi = NULL " +
                "WHERE ServisID = @s AND Durum = @eski; SELECT changes()",
                ("@d", yeni), ("@t", simdi), ("@u", hesap.Tutar), ("@g", garanti), ("@s", servisId),
                ("@eski", Durumlar.TeslimeHazir));
            if (Convert.ToInt64(guncellenen) != 1)
                throw new InvalidOperationException("Bu kayıt artık \"Teslime hazır\" durumunda değil.");

            if (alinacak > 0)
                Deger(baglanti, islem,
                    "INSERT INTO Odemeler (ServisID, Tutar, OdemeTuru, OdemeTarihi, AlanKullaniciID, Kalem) VALUES (@s, @t, @tu, @z, @a, @k)",
                    ("@s", servisId), ("@t", alinacak), ("@tu", odemeTuru), ("@z", simdi), ("@a", kullaniciId),
                    ("@k", OdemeKalemi.Servis));

            string aciklama = alinacak == 0 && para.OdenenServis > 0
                    ? (hesap.IadeMi ? "İnceleme ücreti daha önce alındı, cihaz iade edildi" : "Ödeme daha önce alındı, cihaz teslim edildi")
                : alinacak == 0 ? (hesap.IadeMi ? "Cihaz ücretsiz iade edildi" : "Cihaz ücretsiz teslim edildi")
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
