using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Kullanıcının yazdığı metinlerin ortak kuralları. "Hatasi" ile biten metotlar geçerli girdide null, değilse
    /// gösterilecek iletiyi verir. "eski" verilirse değişmemiş değer yeniden sınanmaz: eski uzun ya da bozuk kayıt düzenlenebilir kalır.
    /// </summary>
    public static class GirdiDenetimi
    {
        public const int AdSiniri = 100, AdresSiniri = 300, NotSiniri = 1000, GerekceSiniri = 500;

        private static readonly Regex EpostaKalibi =
            new(@"^[^\s@'"",;<>()]+@[^\s@'"",;<>().]+(\.[^\s@'"",;<>().]+)+$", RegexOptions.CultureInvariant);

        private static readonly Regex TelefonKalibi =
            new(@"^(?:(?:0|90|0090)?[1-9]\d{9}|\+900?[1-9]\d{9}|\+(?!0|90)\d{8,15})$", RegexOptions.CultureInvariant);

        /// <summary>
        /// Görünmez ve denetim karakterlerini atar, baştaki ve sondaki boşluğu kırpar; null boş metin olur.
        /// Satır sonu, sekme ve birleşik emojilerin bağlayıcısı kalır.
        /// </summary>
        public static string Temizle(string metin)
        {
            if (string.IsNullOrEmpty(metin)) return "";
            var harfler = metin.EnumerateRunes().ToList();
            var sonuc = new StringBuilder(metin.Length);
            int onceki = 0;
            for (int i = 0; i < harfler.Count; i++)
            {
                var harf = harfler[i];
                if (Gorunmez(harf))
                {
                    bool baglayici = harf.Value == 0x200D && Simge(onceki) && i + 1 < harfler.Count && Simge(harfler[i + 1].Value);
                    bool bayrakEki = harf.Value is >= 0xE0020 and <= 0xE007F && onceki is 0x1F3F4 or >= 0xE0020 and <= 0xE007E;
                    if (!baglayici && !bayrakEki) continue;
                }
                sonuc.Append(harf.ToString());
                onceki = harf.Value;
            }
            return sonuc.ToString().Trim();
        }

        private static bool Gorunmez(Rune harf) => harf.Value is not ('\t' or '\r' or '\n') &&
            (Rune.GetUnicodeCategory(harf) is UnicodeCategory.Control or UnicodeCategory.Format
             || harf.Value is 0x034F or 0x115F or 0x1160 or 0x2800 or 0x3164 or 0xFFA0);

        // Emoji parçası: simgeler, ten rengi ve emoji görünüm seçicisi
        private static bool Simge(int kod) => kod is 0xFE0F or >= 0x2190 and <= 0x2BFF or >= 0x1F000 and <= 0x1FAFF;

        public static bool Bos(string metin) => Temizle(metin).Length == 0;

        public static string BosIseNull(string metin) => Temizle(metin) is { Length: > 0 } dolu ? dolu : null;

        private static int GorunurHarf(string metin) => Temizle(metin).EnumerateRunes().Count(h =>
            !Rune.IsWhiteSpace(h) && Rune.GetUnicodeCategory(h) is not (UnicodeCategory.NonSpacingMark or UnicodeCategory.EnclosingMark));

        private static bool Degismedi(string metin, string eski) => eski != null && Temizle(metin) == Temizle(eski);

        // ---------------- Uzunluk ----------------

        public static string UzunlukHatasi(string alan, string metin, int sinir, string eski = null) =>
            Temizle(metin).Length <= sinir || Degismedi(metin, eski) ? null
            : $"{alan} en çok {sinir} karakter olabilir.";

        /// <summary>Temizlenmiş metin; sınırı aşarsa hata (sessizce kesilmez).</summary>
        public static string Sinirla(string alan, string metin, int sinir, string eski = null)
        {
            string hata = UzunlukHatasi(alan, metin, sinir, eski);
            if (hata != null) throw new InvalidOperationException(hata);
            return Temizle(metin);
        }

        /// <summary>Zorunlu metin: görünür içeriği yoksa <paramref name="bosIletisi"/> ile hata.</summary>
        public static string Zorunlu(string alan, string metin, int sinir, string bosIletisi, string eski = null)
        {
            if (Bos(metin)) throw new InvalidOperationException(bosIletisi);
            return Sinirla(alan, metin, sinir, eski);
        }

        // ---------------- Kişi bilgileri ----------------

        public static string AdHatasi(string ad, string eski = null) =>
            Degismedi(ad, eski) && !Bos(ad) ? null
            : GorunurHarf(ad) < 2 ? "Ad soyad en az 2 karakter olmalıdır."
            : UzunlukHatasi("Ad soyad", ad, AdSiniri);

        /// <summary>
        /// "+" yoksa Türkiye numarasıdır: 0, 90 ya da 0090 sonrası 10 rakam. "+90" sonrası da 10 rakam (araya 0 yazılabilir).
        /// Başka ülke "+" ile yazılır, ülke koduyla 8–15 rakam.
        /// </summary>
        public static string TelefonHatasi(string telefon, string eski = null) =>
            Degismedi(telefon, eski) || TelefonYazimi(telefon) && TelefonKalibi.IsMatch(Regex.Replace(Temizle(telefon), "[ ()-]", "")) ? null
            : "Telefon numarası geçersiz. Rakamları kontrol edin (ör. 05xx xxx xx xx).";

        /// <summary>Yalnız telefon karakterleri (rakam, boşluk, + ( ) -) ve 8–15 rakam; numaranın doğruluğuna bakmaz.</summary>
        public static bool TelefonYazimi(string telefon)
        {
            telefon = Temizle(telefon);
            return telefon.Length <= 30 && telefon.All(c => char.IsAsciiDigit(c) || " +()-".Contains(c)) &&
                   telefon.Count(char.IsAsciiDigit) is >= 8 and <= 15;
        }

        public static string EpostaHatasi(string eposta, string eski = null)
        {
            eposta = Temizle(eposta);
            if (eposta.Length == 0 || Degismedi(eposta, eski)) return null;
            return eposta.Length <= AdSiniri && EpostaKalibi.IsMatch(eposta) ? null : "E-posta adresi geçersiz (ör. ad@site.com).";
        }

        /// <summary>Yeni müşteri penceresi ve Müşteriler ekranı.</summary>
        public static string MusteriHatasi(string ad, string telefon, string eposta, string adres,
                                           string eskiAd = null, string eskiEposta = null, string eskiAdres = null, string eskiTelefon = null)
        {
            if (Bos(ad) || Bos(telefon)) return "Ad soyad ve 10 haneli telefon zorunlu.";
            return AdHatasi(ad, eskiAd) ?? TelefonHatasi(telefon, eskiTelefon) ?? EpostaHatasi(eposta, eskiEposta)
                ?? UzunlukHatasi("Adres", adres, AdresSiniri, eskiAdres);
        }

        /// <summary>Aynı numara başka müşterideyse yine de kaydedilsin mi diye sorar (aile telefonu olabilir).</summary>
        public static bool AyniTelefonOnayi(IWin32Window sahip, string telefon, long haricId = 0)
        {
            string rakam = Yardimci.TelefonRakam(telefon);
            string ad = Veritabani.Tablo("SELECT AdSoyad, Telefon FROM Musteriler WHERE MusteriID <> @id ORDER BY MusteriID", ("@id", haricId))
                .Rows.Cast<DataRow>().FirstOrDefault(r => Yardimci.TelefonRakam(r["Telefon"] as string ?? "") == rakam)?["AdSoyad"] as string;
            return ad == null || MessageBox.Show(sahip, $"Bu numara {ad} adına kayıtlı. Yine de kaydedilsin mi?", "Aynı telefon",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        // ---------------- Hesap ----------------

        public static string SifreHatasi(string sifre, string alan = "Şifre") =>
            sifre.Length < 4 ? alan + " en az 4 karakter olmalı."
            : Bos(sifre) ? alan + " yalnız boşluktan oluşamaz." : null;

        /// <summary>Üye ol penceresi ve giriş ekranındaki üye ol paneli.</summary>
        public static string UyeHatasi(string ad, string telefon, string kullaniciAdi, string sifre, string sifreTekrar)
        {
            if (Bos(ad) || Bos(telefon) || Bos(kullaniciAdi) || sifre.Length == 0) return "Zorunlu alanları doldurun.";
            string hata = AdHatasi(ad) ?? TelefonHatasi(telefon) ?? UzunlukHatasi("Kullanıcı adı", kullaniciAdi, AdSiniri) ?? SifreHatasi(sifre);
            if (hata != null) return hata;
            if (sifre != sifreTekrar) return "Şifreler aynı değil.";
            return KullaniciAdiAlindi("Musteriler", kullaniciAdi) ? "Bu kullanıcı adı alınmış." : null;
        }

        /// <summary>Kullanıcı adı aynı tabloda kayıtlı mı; büyük/küçük harf ve İ/i/I/ı farkı aynı ad sayılır.</summary>
        public static bool KullaniciAdiAlindi(string tablo, string kullaniciAdi, long haricId = 0) =>
            Veritabani.Tablo($"SELECT KullaniciAdi FROM {tablo} WHERE KullaniciAdi IS NOT NULL AND " +
                             (tablo == "Musteriler" ? "MusteriID" : "KullaniciID") + " <> @id", ("@id", haricId))
                .Rows.Cast<DataRow>().Any(r => TrArama.Ayni(r[0] as string, Temizle(kullaniciAdi)));

        /// <summary>
        /// Girişte yazılan ada uyan kayıtlı kullanıcı adı: önce birebir, yoksa büyük/küçük harf ve İ/i/I/ı farkıyla.
        /// Yalnız harf farkıyla ayrılan eski iki hesap varsa hangisi olduğu bilinemez, birebir yazım gerekir (null).
        /// </summary>
        public static string KayitliKullaniciAdi(string tablo, string yazilan)
        {
            yazilan = Temizle(yazilan);
            if (yazilan.Length == 0) return null;
            var uyanlar = Veritabani.Tablo($"SELECT KullaniciAdi FROM {tablo} WHERE KullaniciAdi IS NOT NULL")
                .Rows.Cast<DataRow>().Select(r => (string)r[0]).Where(ad => TrArama.Ayni(ad, yazilan)).ToList();
            return uyanlar.Contains(yazilan) ? yazilan : uyanlar.Count == 1 ? uyanlar[0] : null;
        }

        /// <summary>Kargo adresi en az 5 karakter ve en az bir harf içerir ("123" adres değildir).</summary>
        public static string AdresHatasi(string adres) =>
            GorunurHarf(adres) >= 5 && Temizle(adres).Any(char.IsLetter) ? null
            : "Adres eksik görünüyor; mahalle, sokak ve numarayı yazın.";

        // ---------------- Katalog ----------------

        /// <summary>Aynı türde aynı marka ve model (Türkçe harf farkı sayılmaz) var mı.</summary>
        public static bool ModelVar(long turId, string marka, string model, long haricId = 0) =>
            Veritabani.Tablo("SELECT Marka, ModelAdi FROM Modeller WHERE TurID = @t AND ModelID <> @id", ("@t", turId), ("@id", haricId))
                .Rows.Cast<DataRow>().Any(r => TrArama.Ayni(r[0] as string, Temizle(marka)) && TrArama.Ayni(r[1] as string, Temizle(model)));

        /// <summary>Aynı ad, tür ve uyumlu modelde başka parça var mı.</summary>
        public static bool ParcaVar(string ad, int turId, int? modelId, int haricId = 0) =>
            Veritabani.Tablo("SELECT ParcaAdi FROM Parcalar WHERE TurID = @t AND UyumluModelID IS @m AND ParcaID <> @id",
                             ("@t", turId), ("@m", modelId), ("@id", haricId))
                .Rows.Cast<DataRow>().Any(r => TrArama.Ayni(r[0] as string, Temizle(ad)));
    }
}
