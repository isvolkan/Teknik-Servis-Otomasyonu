using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Kargolu dönüşün aşaması. Yeni durum yoktur: aşama kayıttan türetilir.
    /// Yok: kargo söz konusu değil · OdemeBekliyor: Teslime hazır, kargo seçildi, ödeme bekleniyor ·
    /// KargoBekliyor: ödeme alındı, takip no bekleniyor · KargoyaVerildi: teslim/iade edildi, takip no var.
    /// </summary>
    public enum KargoAsamasi { Yok, OdemeBekliyor, KargoBekliyor, KargoyaVerildi }

    /// <summary>Bir servis kaydının kargo bilgisi (geliş ve dönüş).</summary>
    public record KargoBilgisi(
        long ServisId, string FisNo, string Durum, bool Iade, bool Garantide, string TasimaSinifi,
        string GelisSekli, string GelisFirma, string GelisTakipNo,
        string DonusSekli, long? DonusFirmaId, string DonusFirma, string DonusTakipNo, string DonusAdres,
        decimal KargoUcreti, string DonusOdemeTarihi, long MusteriId, string MusteriAdres)
    {
        public KargoAsamasi Asama =>
            DonusSekli != global::TeknikServis.Siniflar.DonusSekli.Kargo ? KargoAsamasi.Yok
            : (Durum == Durumlar.TeslimEdildi || Durum == Durumlar.IadeEdildi) && DonusTakipNo != null ? KargoAsamasi.KargoyaVerildi
            : Durum != Durumlar.TeslimeHazir ? KargoAsamasi.Yok
            : DonusOdemeTarihi == null ? KargoAsamasi.OdemeBekliyor
            : KargoAsamasi.KargoBekliyor;
    }

    /// <summary>
    /// Bir kaydın kargolu dönüşteki para durumu; teslim ekranı, detay, Cihazlarım ve iş kuralları aynı sayıyı buradan okur.
    /// ServisTutari: teslimden önce Hesapla, sonra kayıttaki Ucret · OdenenServis / OdenenKargo: Odemeler kalemleri ·
    /// BekleyenKargo: bu gönderim için henüz alınmamış kargo ücreti · OdemeAlindi: bu gönderimin ödemesi gerçekten alındı
    /// (ücretsiz gönderimde DonusOdemeTarihi dolu olsa da ödeme yoktur).
    /// </summary>
    public record KargoParasi(decimal ServisTutari, decimal OdenenServis, decimal OdenenKargo, decimal BekleyenKargo, bool OdemeAlindi)
    {
        public decimal ServisKalani => Math.Max(0, ServisTutari - OdenenServis);
        /// <summary>Şimdi alınacak tutar: kalan servis bedeli + bekleyen kargo.</summary>
        public decimal Alinacak => ServisKalani + BekleyenKargo;
        /// <summary>Bütün gönderimlerin kargo ücreti (alınmış + bekleyen).</summary>
        public decimal ToplamKargo => OdenenKargo + BekleyenKargo;
        /// <summary>Servis bedeli ve bütün kargo ücretleri.</summary>
        public decimal Genel => ServisTutari + ToplamKargo;
    }

    /// <summary>
    /// Geliş ve dönüş kargosu. Dönüş üç adımdır, her adım tek transaction:
    /// (1) Hazirla: firma, ücret, adres; müşteriye toplam ve ödeme yolu bildirilir ·
    /// (2) OdemeAl: kart / havale (nakit yok); durum Teslime hazır kalır, aşama "Kargo bekliyor" ·
    /// (3) KargoyaVer: takip no zorunlu, kayıt Teslim edildi (ya da İade edildi) olur.
    /// Gerekçe ve düzeltmeler ServisNotlari'na yazılır; ServisHareketleri'ne yalnız müşteriye uygun metin gider.
    /// </summary>
    public static class KargoIslemleri
    {
        private static readonly Regex TakipNoKalibi = new("^[A-Za-z0-9]{6,20}$", RegexOptions.CultureInvariant);
        private static readonly Regex IbanKalibi = new("^TR[0-9]{24}$", RegexOptions.CultureInvariant);

        // ---------------- Doğrulama ----------------

        /// <summary>Takip no: yalnız harf ve rakam, 6–20 karakter. Uygunsa kırpılmış hali, değilse hata.</summary>
        public static string TakipNoDogrula(string takipNo)
        {
            takipNo = takipNo?.Trim() ?? "";
            if (!TakipNoKalibi.IsMatch(takipNo))
                throw new InvalidOperationException("Takip no yalnız harf ve rakamdan oluşmalı, 6–20 karakter olmalı.");
            return takipNo.ToUpperInvariant();
        }

        /// <summary>
        /// Yeni kayıttaki geliş bilgisi: Kargo seçildiyse aktif bir firma zorunlu; takip no isteğe bağlı,
        /// verildiyse biçimi denetlenir. Elden gelişte firma ve takip no silinir.
        /// kayitliFirmaId: düzeltilen kayıttaki firma; sonradan pasifleşmiş olsa da kalabilir.
        /// </summary>
        public static void GelisDogrula(KayitBilgisi b, long? kayitliFirmaId = null)
        {
            if (b.GelisSekli != "Kargo")
            {
                b.GelisSekli = "Elden";
                b.GelisKargoFirmaId = null;
                b.KargoTakipNo = null;
                return;
            }
            if (b.GelisKargoFirmaId is not long firmaId ||
                (firmaId != kayitliFirmaId && KargoFirmalari.Bul(firmaId) is not { Aktif: true }))
                throw new InvalidOperationException("Kargoyla gelen cihaz için aktif bir kargo firması seçin.");
            b.KargoTakipNo = string.IsNullOrWhiteSpace(b.KargoTakipNo) ? null : TakipNoDogrula(b.KargoTakipNo);
        }

        // ---------------- Okuma ----------------

        public static KargoBilgisi Oku(long servisId)
        {
            var t = Veritabani.Tablo(
                "SELECT s.ServisID, s.FisNo, s.Durum, s.IadeMi, s.GarantiKapsaminda, s.GarantiDurumu, tr.TasimaSinifi, " +
                "s.GelisSekli, gf.Ad AS GelisFirma, s.KargoTakipNo, s.DonusSekli, s.DonusKargoFirmaID, df.Ad AS DonusFirma, " +
                "s.DonusTakipNo, s.DonusAdres, s.KargoUcreti, s.DonusOdemeTarihi, c.MusteriID, m.Adres " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "JOIN Modeller mo ON mo.ModelID = c.ModelID JOIN CihazTurleri tr ON tr.TurID = mo.TurID " +
                "LEFT JOIN KargoFirmalari gf ON gf.FirmaID = s.GelisKargoFirmaID " +
                "LEFT JOIN KargoFirmalari df ON df.FirmaID = s.DonusKargoFirmaID WHERE s.ServisID = @s", ("@s", servisId));
            if (t.Rows.Count == 0) throw new InvalidOperationException("Servis kaydı bulunamadı.");
            var r = t.Rows[0];
            return new KargoBilgisi(
                servisId, (string)r["FisNo"], (string)r["Durum"], Convert.ToInt64(r["IadeMi"]) == 1,
                Convert.ToInt64(r["GarantiKapsaminda"]) == 1 || r["GarantiDurumu"] as string == GarantiDurumu.Kapsamda,
                (string)r["TasimaSinifi"],
                (string)r["GelisSekli"], r["GelisFirma"] as string, r["KargoTakipNo"] as string,
                r["DonusSekli"] as string, r["DonusKargoFirmaID"] == DBNull.Value ? null : Convert.ToInt64(r["DonusKargoFirmaID"]),
                r["DonusFirma"] as string, r["DonusTakipNo"] as string, r["DonusAdres"] as string,
                r["KargoUcreti"] == DBNull.Value ? 0 : Convert.ToDecimal(r["KargoUcreti"]), r["DonusOdemeTarihi"] as string,
                Convert.ToInt64(r["MusteriID"]), r["Adres"] as string);
        }

        /// <summary>Tarifeden kargo ücreti: cihaz türünün taşıma sınıfı × firma. Garanti kapsamında 0.</summary>
        public static decimal Ucret(long servisId, long firmaId)
        {
            var k = Oku(servisId);
            if (k.Garantide) return 0;
            var firma = KargoFirmalari.Bul(firmaId) ?? throw new InvalidOperationException("Kargo firması bulunamadı.");
            return firma.Ucret(k.TasimaSinifi);
        }

        /// <summary>Servis bedelinden henüz ödenmemiş kısım (kargo hariç).</summary>
        public static decimal ServisKalani(long servisId)
        {
            decimal odenen = Convert.ToDecimal(Veritabani.Deger(
                "SELECT IFNULL(SUM(Tutar), 0) FROM Odemeler WHERE ServisID = @s AND Kalem = @k",
                ("@s", servisId), ("@k", OdemeKalemi.Servis)));
            return Math.Max(0, KabulIslemleri.Hesapla((int)servisId).Tutar - odenen);
        }

        /// <summary>Bu kayıtta alınmış kargo ödemelerinin toplamı.</summary>
        public static decimal OdenenKargo(long servisId) => Convert.ToDecimal(Veritabani.Deger(
            "SELECT IFNULL(SUM(Tutar), 0) FROM Odemeler WHERE ServisID = @s AND Kalem = @k",
            ("@s", servisId), ("@k", OdemeKalemi.Kargo)));

        /// <summary>
        /// Kaydın para durumu. ekrandakiKargo verilirse (teslim ekranında henüz kaydedilmemiş ücret) bekleyen kargo odur;
        /// verilmezse yalnız "Ödeme bekliyor" aşamasında kayıttaki kargo ücreti bekler.
        /// </summary>
        public static KargoParasi Para(KargoBilgisi k, decimal? ekrandakiKargo = null)
        {
            bool bitti = k.Durum == Durumlar.TeslimEdildi || k.Durum == Durumlar.IadeEdildi;
            decimal servis = bitti
                ? Convert.ToDecimal(Veritabani.Deger("SELECT IFNULL(Ucret, 0) FROM ServisKayitlari WHERE ServisID = @s", ("@s", k.ServisId)))
                : KabulIslemleri.Hesapla((int)k.ServisId).Tutar;
            decimal odenenServis = Convert.ToDecimal(Veritabani.Deger(
                "SELECT IFNULL(SUM(Tutar), 0) FROM Odemeler WHERE ServisID = @s AND Kalem = @k",
                ("@s", k.ServisId), ("@k", OdemeKalemi.Servis)));
            decimal bekleyen = ekrandakiKargo ?? (k.Asama == KargoAsamasi.OdemeBekliyor ? k.KargoUcreti : 0);
            // DonusOdemeTarihi'ni OdemeAl ödemelerle aynı anda yazar. Ücretsiz yollar (Hazirla toplam 0, ücretsiz GeriDondu)
            // ödeme yazmaz; ücretli kayıtta (KargoUcreti > 0) "Kargo bekliyor" yalnız OdemeAl'dan gelir. Ücretsiz geri dönüş
            // önceki ödemeyle aynı saniyeye düşerse geri dönüş geçişi (teslim/iade → Teslime hazır) ayırt eder.
            bool alindi = k.DonusOdemeTarihi != null && (k.KargoUcreti > 0 || Convert.ToInt64(Veritabani.Deger(
                "SELECT EXISTS (SELECT 1 FROM Odemeler WHERE ServisID = @s AND OdemeTarihi = @t) " +
                "AND NOT EXISTS (SELECT 1 FROM ServisHareketleri WHERE ServisID = @s AND Tarih = @t AND YeniDurum = @h " +
                "AND EskiDurum IN (@te, @ie))",
                ("@s", k.ServisId), ("@t", k.DonusOdemeTarihi), ("@h", Durumlar.TeslimeHazir),
                ("@te", Durumlar.TeslimEdildi), ("@ie", Durumlar.IadeEdildi))) == 1);
            return new KargoParasi(servis, odenenServis, OdenenKargo(k.ServisId), bekleyen, alindi);
        }

        // ---------------- Müşteriye ve personele görünen metinler ----------------

        /// <summary>"Kargoyla geldi · Yurtiçi · takip no ABC123" ya da "Elden geldi".</summary>
        public static string GelisMetni(string gelisSekli, string firma, string takipNo) =>
            gelisSekli != "Kargo" ? "Elden geldi"
            : "Kargoyla geldi" + (firma != null ? " · " + KisaAd(firma) : "") + (takipNo != null ? " · takip no " + takipNo : "");

        public static string GelisMetni(KargoBilgisi k) => GelisMetni(k.GelisSekli, k.GelisFirma, k.GelisTakipNo);

        /// <summary>Ödeme yolu metni: "kart / IBAN TR.." (IBAN ayarlanmamışsa "kart / havale").</summary>
        public static string OdemeYolu()
        {
            string iban = Iban();
            return iban.Length > 0 ? "kart / IBAN " + iban : "kart / havale";
        }

        /// <summary>
        /// "Toplam 1.410 ₺ (onarım + kargo), ödeme: kart / IBAN …". Parantez yalnız istenen kalemleri sayar:
        /// servis bedeli ödenmişse "(kargo)", kargo ücretsizse "(onarım)" ya da "(inceleme)".
        /// </summary>
        public static string ToplamMetni(decimal servis, decimal kargo, bool iade)
        {
            string hizmet = iade ? "inceleme" : "onarım";
            string kalemler = servis > 0 && kargo > 0 ? hizmet + " + kargo" : kargo > 0 ? "kargo" : hizmet;
            return $"Toplam {Yardimci.Para(servis + kargo)} ({kalemler}), ödeme: {OdemeYolu()}";
        }

        public static string ToplamMetni(KargoParasi p, bool iade) => ToplamMetni(p.ServisKalani, p.BekleyenKargo, iade);

        /// <summary>"Kargo bekliyor" aşamasının metni: ödeme gerçekten alındıysa söyler, ücretsiz gönderimde söylemez.</summary>
        public static string KargoBekliyorMetni(KargoParasi p) =>
            p.OdemeAlindi ? "Ödeme alındı · kargo bekliyor" : "Ödenecek tutar yok · kargo bekliyor";

        /// <summary>Dönüş kargosunun müşteriye de gösterilen tek satırlık durumu; kargo yoksa null.</summary>
        public static string DonusMetni(KargoBilgisi k) => k.Asama switch
        {
            KargoAsamasi.OdemeBekliyor => ToplamMetni(Para(k), k.Iade),
            KargoAsamasi.KargoBekliyor => KargoBekliyorMetni(Para(k)),
            KargoAsamasi.KargoyaVerildi => KargoyaVerildiMetni(k.DonusFirma, k.DonusTakipNo),
            _ => null,
        };

        /// <summary>Detay ve Cihazlarım için dönüş satırı: firma adıyla birlikte; kargo yoksa null.</summary>
        public static string DonusSatiri(KargoBilgisi k) => k.Asama switch
        {
            KargoAsamasi.Yok => null,
            KargoAsamasi.KargoyaVerildi => DonusMetni(k),
            _ => $"Kargoyla gönderilecek · {KisaAd(k.DonusFirma)} · {DonusMetni(k)}",
        };

        public static string KargoyaVerildiMetni(string firma, string takipNo) =>
            $"Kargoya verildi · {KisaAd(firma)} · takip no {takipNo}";

        // "Yurtiçi Kargo" → "Yurtiçi" (satırda "Kargoya verildi" zaten yazıyor)
        private static string KisaAd(string firma) =>
            firma == null ? "" : Regex.Replace(firma, @"\s+Kargo$", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        // ---------------- IBAN (Ayarlar 'IBAN') ----------------

        public static string Iban() =>
            Veritabani.Deger("SELECT Deger FROM Ayarlar WHERE Anahtar = 'IBAN'") as string ?? "";

        /// <summary>
        /// IBAN'ı denetleyip 4'lü gruplarla kaydeder; boşsa ayarı kaldırır. Ekran açılırken okunan IBAN (acilis)
        /// verilirse ve o arada değişmişse kaydetmez.
        /// </summary>
        public static void IbanKaydet(string iban, string acilis = null)
        {
            ServisIslemleri.RolKontrol(Rol.Mudur);
            iban = Regex.Replace(GirdiDenetimi.Temizle(iban), @"\s+", "").ToUpperInvariant();
            if (iban.Length > 0)
            {
                if (!IbanKalibi.IsMatch(iban))
                    throw new InvalidOperationException("IBAN, TR ve 24 rakamdan oluşmalı (toplam 26 karakter).");
                // Mod 97 (ISO 13616): "TR" 2927 sayılır ve denetim basamaklarıyla sona alınır
                decimal hesapNo = decimal.Parse(iban[4..], CultureInfo.InvariantCulture);
                int denetim = int.Parse(iban[2..4], CultureInfo.InvariantCulture);
                if ((hesapNo % 97 * 1_000_000 + 292700 + denetim) % 97 != 1)
                    throw new InvalidOperationException("IBAN hatalı: rakamları kontrol edin.");
            }
            string bicimli = string.Join(" ", Enumerable.Range(0, (iban.Length + 3) / 4)
                .Select(i => iban.Substring(i * 4, Math.Min(4, iban.Length - i * 4))));
            Yazma.Islem((b, t) =>
            {
                using var oku = Veritabani.KomutHazirla(b, "SELECT Deger FROM Ayarlar WHERE Anahtar = 'IBAN'", Array.Empty<(string, object)>(), t);
                string simdi = oku.ExecuteScalar() as string ?? "";
                if (acilis != null && acilis != simdi)
                    throw new InvalidOperationException($"IBAN siz düzenlerken değişti (şu anki değer: {(simdi == "" ? "boş" : simdi)}). " +
                                                        "Kaydedilmedi; ekranı yeniden açın.");
                using var yaz = Veritabani.KomutHazirla(b, iban.Length == 0
                    ? "DELETE FROM Ayarlar WHERE Anahtar = 'IBAN'"
                    : "INSERT INTO Ayarlar (Anahtar, Deger) VALUES ('IBAN', @d) ON CONFLICT(Anahtar) DO UPDATE SET Deger = excluded.Deger",
                    new (string, object)[] { ("@d", bicimli) }, t);
                yaz.ExecuteNonQuery();
            });
        }

        // Kayıttaki ya da müşterideki eski adres olduğu gibi kullanılabilir; kurallar yeni yazılana uygulanır
        private static string AdresDogrula(string alan, string adres, string bosIletisi, KargoBilgisi k)
        {
            string temiz = GirdiDenetimi.Temizle(adres), kayitli = GirdiDenetimi.Temizle(k.DonusAdres), musteri = GirdiDenetimi.Temizle(k.MusteriAdres);
            string sonuc = GirdiDenetimi.Zorunlu(alan, adres, GirdiDenetimi.AdresSiniri, bosIletisi, temiz == kayitli ? k.DonusAdres : k.MusteriAdres);
            if (temiz != kayitli && temiz != musteri && GirdiDenetimi.AdresHatasi(adres) is { } hata) throw new InvalidOperationException(hata);
            return sonuc;
        }

        // ---------------- Dönüş: üç adım ----------------

        /// <summary>
        /// Adım 1: kargolu teslimi hazırlar. Firma, ücret (tarifeden; kayıt için değiştirilebilir, garantide 0) ve adres
        /// yazılır; müşteriye toplam ve ödeme yolu bildirilir. Ödenecek bir şey yoksa doğrudan "Kargo bekliyor" olur.
        /// Ödeme alınmadan önce tekrar çağrılabilir (firma / adres / ücret değişikliği).
        /// </summary>
        public static void Hazirla(long servisId, long firmaId, decimal ucret, string adres, bool adresiMusteriyeKaydet,
                                   long kullaniciId)
        {
            ServisIslemleri.RolKontrol(Rol.Kabul);
            var k = Oku(servisId);
            if (k.Durum != Durumlar.TeslimeHazir)
                throw new InvalidOperationException("Kargo yalnız \"Teslime hazır\" kayıtta hazırlanır.");
            if (k.Asama == KargoAsamasi.KargoBekliyor)
                throw new InvalidOperationException("Ödeme alındı; cihazı kargoya verip takip no girin.");
            var firma = KargoFirmalari.Bul(firmaId);
            if (firma is not { Aktif: true })
                throw new InvalidOperationException("Aktif bir kargo firması seçin.");
            adres = AdresDogrula("Kargo adresi", adres, "Kargo adresi zorunlu.", k);
            if (ucret < 0) throw new InvalidOperationException("Kargo ücreti negatif olamaz.");
            decimal tarife = k.Garantide ? 0 : firma.Ucret(k.TasimaSinifi);
            if (k.Garantide) ucret = 0; // garantili işte kargo ücretsiz

            decimal servisKalani = ServisKalani(servisId);
            decimal toplam = servisKalani + ucret;
            string simdi = Yardimci.VeritabaniTarihi(DateTime.Now);
            string musteriMetni = toplam > 0
                ? $"Cihazınız {firma.Ad} ile gönderilecek. {ToplamMetni(servisKalani, ucret, k.Iade)}"
                : $"Cihazınız {firma.Ad} ile gönderilecek, ödenecek tutar yok.";

            using var baglanti = Veritabani.Baglanti();
            using var islem = Yazma.Baslat(baglanti);
            long degisen = Convert.ToInt64(Deger(baglanti, islem,
                "UPDATE ServisKayitlari SET DonusSekli = 'Kargo', DonusKargoFirmaID = @f, DonusAdres = @a, KargoUcreti = @u, " +
                "DonusOdemeTarihi = @o WHERE ServisID = @s AND Durum = @d AND DonusOdemeTarihi IS NULL; SELECT changes()",
                ("@f", firmaId), ("@a", adres), ("@u", ucret), ("@o", toplam == 0 ? simdi : null), ("@s", servisId),
                ("@d", Durumlar.TeslimeHazir)));
            if (degisen != 1) throw new InvalidOperationException("Kayıt bu arada değişti; ekranı yenileyin.");

            if (adresiMusteriyeKaydet)
                Deger(baglanti, islem, "UPDATE Musteriler SET Adres = @a WHERE MusteriID = @m AND IFNULL(TRIM(Adres), '') = ''",
                      ("@a", adres), ("@m", k.MusteriId));
            if (ucret != tarife)
                ServisNotlari.Ekle(servisId, kullaniciId, NotTuru.Not,
                    $"Kargo ücreti tarifeden farklı girildi: tarife {Yardimci.Para(tarife)}, kayıt {Yardimci.Para(ucret)}.",
                    islem: islem);
            Hareket(baglanti, islem, servisId, kullaniciId, Durumlar.TeslimeHazir, Durumlar.TeslimeHazir, musteriMetni, simdi);
            Bildirim(baglanti, islem, servisId, musteriMetni, simdi);
            islem.Commit();
        }

        /// <summary>
        /// Adım 2: kargolu teslimin ödemesi (kart ya da havale; nakit alınmaz). Kalan servis bedeli ve kargo ücreti
        /// ayrı kalem olarak yazılır. Durum Teslime hazır kalır, aşama "Kargo bekliyor" olur.
        /// </summary>
        public static void OdemeAl(long servisId, string odemeTuru, long kullaniciId, decimal? onaylanan = null)
        {
            ServisIslemleri.RolKontrol(Rol.Kabul);
            if (odemeTuru == OdemeTuru.Nakit)
                throw new InvalidOperationException("Kargolu teslimde nakit alınmaz; kart ya da havale seçin.");
            if (!OdemeTuru.Hepsi.Contains(odemeTuru))
                throw new InvalidOperationException($"Geçersiz ödeme türü: {odemeTuru}");

            // Yazma sırası okumadan önce alınır: tutar ve aşama, ödeme yazılana kadar başka bilgisayarda değişemez
            using var baglanti = Veritabani.Baglanti();
            using var islem = Yazma.Baslat(baglanti);
            var k = Oku(servisId);
            if (k.Asama != KargoAsamasi.OdemeBekliyor)
                throw new InvalidOperationException("Bu kayıtta ödeme bekleyen kargo yok.");

            decimal servis = ServisKalani(servisId);
            if (onaylanan is decimal ekran && ekran != servis + k.KargoUcreti)
                throw new InvalidOperationException(
                    $"Ekrandaki tutar ({Yardimci.Para(ekran)}) kayıttaki tutarla ({Yardimci.Para(servis + k.KargoUcreti)}) aynı değil; " +
                    "önce 1 · Bildirimi güncelle'ye basın.");
            string simdi = Yardimci.VeritabaniTarihi(DateTime.Now);
            long degisen = Convert.ToInt64(Deger(baglanti, islem,
                "UPDATE ServisKayitlari SET DonusOdemeTarihi = @o WHERE ServisID = @s AND Durum = @d AND DonusSekli = 'Kargo' " +
                "AND DonusOdemeTarihi IS NULL; SELECT changes()",
                ("@o", simdi), ("@s", servisId), ("@d", Durumlar.TeslimeHazir)));
            if (degisen != 1) throw new InvalidOperationException("Bu kaydın ödemesi zaten alınmış.");

            if (servis > 0) Odeme(baglanti, islem, servisId, servis, odemeTuru, OdemeKalemi.Servis, simdi, kullaniciId);
            if (k.KargoUcreti > 0) Odeme(baglanti, islem, servisId, k.KargoUcreti, odemeTuru, OdemeKalemi.Kargo, simdi, kullaniciId);
            string tur = odemeTuru == OdemeTuru.Kart ? "kart" : "havale";
            Hareket(baglanti, islem, servisId, kullaniciId, Durumlar.TeslimeHazir, Durumlar.TeslimeHazir,
                    $"Ödeme alındı ({Yardimci.Para(servis + k.KargoUcreti)}, {tur}), cihaz kargoya verilecek", simdi);
            islem.Commit();
        }

        /// <summary>
        /// Adım 3: takip no zorunlu; kayıt Teslim edildi (iadede İade edildi) olur ve müşteriye bildirilir.
        /// adres verilir ve kayıttakinden farklıysa (ödemeden sonra fark edilen adres hatası) aynı transaction'da düzeltilir;
        /// eski → yeni ServisNotlari'na "Düzeltme" olarak yazılır. Firma ve ücret bu adımda değişmez.
        /// </summary>
        public static void KargoyaVer(long servisId, string takipNo, long kullaniciId, string adres = null)
        {
            ServisIslemleri.RolKontrol(Rol.Kabul);
            takipNo = TakipNoDogrula(takipNo);
            var k = Oku(servisId);
            if (k.Asama != KargoAsamasi.KargoBekliyor)
                throw new InvalidOperationException(k.Asama == KargoAsamasi.OdemeBekliyor
                    ? "Önce ödemeyi alın." : "Bu kayıt kargoya verilmeyi beklemiyor.");
            if (adres != null) adres = AdresDogrula("Kargo adresi", adres, "Kargo adresi boş olamaz.", k);
            string yeniAdres = adres != null && adres != k.DonusAdres ? adres : null;

            var hesap = KabulIslemleri.Hesapla((int)servisId);
            var an = DateTime.Now;
            string simdi = Yardimci.VeritabaniTarihi(an);
            string yeni = hesap.IadeMi ? Durumlar.IadeEdildi : Durumlar.TeslimEdildi;
            string garanti = GarantiIslemleri.GarantiBitisi(servisId, an, hesap.IadeMi);

            using var baglanti = Veritabani.Baglanti();
            using var islem = Yazma.Baslat(baglanti);
            long degisen = Convert.ToInt64(Deger(baglanti, islem,
                "UPDATE ServisKayitlari SET Durum = @y, DonusTakipNo = @n, TeslimTarihi = @t, Ucret = @u, GarantiBitis = @g, " +
                "DonusAdres = IFNULL(@a, DonusAdres) " +
                "WHERE ServisID = @s AND Durum = @d AND DonusSekli = 'Kargo' AND DonusOdemeTarihi IS NOT NULL; SELECT changes()",
                ("@y", yeni), ("@n", takipNo), ("@t", simdi), ("@u", hesap.Tutar), ("@g", garanti), ("@a", yeniAdres),
                ("@s", servisId), ("@d", Durumlar.TeslimeHazir)));
            if (degisen != 1) throw new InvalidOperationException("Kayıt bu arada değişti; ekranı yenileyin.");
            if (yeniAdres != null)
                ServisNotlari.Ekle(servisId, kullaniciId, NotTuru.Duzeltme,
                    $"Kargo adresi kargoya verilirken düzeltildi: \"{k.DonusAdres}\" → \"{yeniAdres}\"", islem: islem);

            Hareket(baglanti, islem, servisId, kullaniciId, Durumlar.TeslimeHazir, yeni,
                    $"Cihaz kargoya verildi · {k.DonusFirma} · takip no {takipNo}", simdi);
            Bildirim(baglanti, islem, servisId, $"Cihazınız kargoya verildi, takip no {takipNo} ({k.DonusFirma}).", simdi);
            islem.Commit();
        }

        // ---------------- Teslimden sonra ----------------

        /// <summary>Teslim edilmiş kargolu kayıtta takip no düzeltmesi; eski → yeni ServisNotlari'na "Düzeltme" olarak yazılır.</summary>
        public static void TakipNoDuzelt(long servisId, string yeniTakipNo, long kullaniciId)
        {
            ServisIslemleri.RolKontrol(Rol.Kabul);
            yeniTakipNo = TakipNoDogrula(yeniTakipNo);
            var k = Oku(servisId);
            if (k.Asama != KargoAsamasi.KargoyaVerildi)
                throw new InvalidOperationException("Takip no yalnız kargoya verilmiş kayıtta düzeltilir.");
            if (k.DonusTakipNo == yeniTakipNo)
                throw new InvalidOperationException("Yeni takip no eskisiyle aynı.");

            using var baglanti = Veritabani.Baglanti();
            using var islem = Yazma.Baslat(baglanti);
            long degisen = Convert.ToInt64(Deger(baglanti, islem,
                "UPDATE ServisKayitlari SET DonusTakipNo = @y WHERE ServisID = @s AND DonusTakipNo = @e; SELECT changes()",
                ("@y", yeniTakipNo), ("@s", servisId), ("@e", k.DonusTakipNo)));
            if (degisen != 1) throw new InvalidOperationException("Kayıt bu arada değişti; ekranı yenileyin.");
            ServisNotlari.Ekle(servisId, kullaniciId, NotTuru.Duzeltme,
                $"Dönüş takip no düzeltildi: {k.DonusTakipNo} → {yeniTakipNo}", islem: islem);
            Bildirim(baglanti, islem, servisId, $"Kargo takip numaranız güncellendi: {yeniTakipNo} ({k.DonusFirma}).",
                     Yardimci.VeritabaniTarihi(DateTime.Now));
            islem.Commit();
        }

        /// <summary>
        /// Kargo servise geri döndü: kayıt Teslime hazır'a döner, adres düzeltilir, cihaz yeniden gönderilir.
        /// Müşterinin adres hatasıysa (ve iş garantili değilse) yeni kargo ücreti alınır (aşama "Ödeme bekliyor");
        /// değilse ücretsiz yeniden gönderilir (aşama "Kargo bekliyor"). Gerekçe ServisNotlari'na yazılır.
        /// </summary>
        public static void GeriDondu(long servisId, bool musteriHatasi, string yeniAdres, string gerekce, long kullaniciId)
        {
            ServisIslemleri.RolKontrol(Rol.Kabul);
            var k = Oku(servisId);
            if (k.Asama != KargoAsamasi.KargoyaVerildi)
                throw new InvalidOperationException("Yalnız kargoya verilmiş kayıt geri dönmüş olarak işaretlenir.");
            yeniAdres = AdresDogrula("Gönderim adresi", yeniAdres, "Yeniden gönderim adresi zorunlu.", k);
            gerekce = GirdiDenetimi.Zorunlu("Gerekçe", gerekce, GirdiDenetimi.GerekceSiniri, "Geri dönüşün gerekçesini yazın.");

            bool ucretli = musteriHatasi && !k.Garantide;
            decimal yeniUcret = ucretli && k.DonusFirmaId is long f ? Ucret(servisId, f) : 0;
            string simdi = Yardimci.VeritabaniTarihi(DateTime.Now);

            using var baglanti = Veritabani.Baglanti();
            using var islem = Yazma.Baslat(baglanti);
            long degisen = Convert.ToInt64(Deger(baglanti, islem,
                "UPDATE ServisKayitlari SET Durum = @hazir, DonusTakipNo = NULL, TeslimTarihi = NULL, GarantiBitis = NULL, " +
                "DonusAdres = @a, KargoUcreti = @u, DonusOdemeTarihi = @o " +
                "WHERE ServisID = @s AND Durum = @eski AND DonusTakipNo = @n; SELECT changes()",
                ("@hazir", Durumlar.TeslimeHazir), ("@a", yeniAdres), ("@u", yeniUcret),
                ("@o", ucretli && yeniUcret > 0 ? null : simdi), ("@s", servisId), ("@eski", k.Durum), ("@n", k.DonusTakipNo)));
            if (degisen != 1) throw new InvalidOperationException("Kayıt bu arada değişti; ekranı yenileyin.");

            string kimin = musteriHatasi ? "müşteri adres hatası" : "kargo / servis kaynaklı";
            string ucretMetni = ucretli ? $"yeni kargo ücreti {Yardimci.Para(yeniUcret)}"
                : musteriHatasi ? "garantili iş, yeniden gönderim ücretsiz" : "yeniden gönderim ücretsiz";
            ServisNotlari.Ekle(servisId, kullaniciId, NotTuru.Duzeltme,
                $"Kargo geri döndü ({kimin}). Eski takip no {k.DonusTakipNo}. Adres: \"{k.DonusAdres}\" → \"{yeniAdres}\". " +
                $"{char.ToUpper(ucretMetni[0], Yardimci.Turkce) + ucretMetni[1..]}. Gerekçe: {gerekce}", islem: islem);
            Hareket(baglanti, islem, servisId, kullaniciId, k.Durum, Durumlar.TeslimeHazir,
                    "Kargo servise geri döndü, cihaz yeniden gönderilecek", simdi);
            if (ucretli && yeniUcret > 0)
                Bildirim(baglanti, islem, servisId,
                    $"Kargonuz servise geri döndü. Yeniden gönderim için {Yardimci.Para(yeniUcret)} kargo ücreti, ödeme: {OdemeYolu()}",
                    simdi);
            else
                Bildirim(baglanti, islem, servisId, "Kargonuz servise geri döndü; cihazınız ücretsiz olarak yeniden gönderilecek.", simdi);
            islem.Commit();
        }

        // ---------------- Yardımcılar ----------------

        private static void Odeme(SqliteConnection b, SqliteTransaction i, long servisId, decimal tutar, string tur,
                                  string kalem, string tarih, long kullaniciId) =>
            Deger(b, i, "INSERT INTO Odemeler (ServisID, Tutar, OdemeTuru, OdemeTarihi, AlanKullaniciID, Kalem) " +
                        "VALUES (@s, @t, @tu, @z, @a, @k)",
                  ("@s", servisId), ("@t", tutar), ("@tu", tur), ("@z", tarih), ("@a", kullaniciId), ("@k", kalem));

        private static void Hareket(SqliteConnection b, SqliteTransaction i, long servis, long kullanici,
                                    string eski, string yeni, string aciklama, string tarih) =>
            Deger(b, i, "INSERT INTO ServisHareketleri (ServisID, KullaniciID, EskiDurum, YeniDurum, Aciklama, Tarih) " +
                        "VALUES (@s, @k, @e, @y, @a, @t)",
                  ("@s", servis), ("@k", kullanici), ("@e", eski), ("@y", yeni), ("@a", aciklama), ("@t", tarih));

        private static void Bildirim(SqliteConnection b, SqliteTransaction i, long servis, string mesaj, string tarih) =>
            Deger(b, i, "INSERT INTO Bildirimler (ServisID, Mesaj, Okundu, Tarih) VALUES (@s, @m, 0, @t)",
                  ("@s", servis), ("@m", mesaj), ("@t", tarih));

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
