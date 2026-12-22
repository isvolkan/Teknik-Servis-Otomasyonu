using System.Data;

namespace TeknikServis.Siniflar
{
    /// <summary>Kargo firması ve taşıma sınıfına göre tarifesi.</summary>
    public record KargoFirmasi(long FirmaId, string Ad, decimal UcretKucuk, decimal UcretBuyuk, bool Aktif)
    {
        public decimal Ucret(string tasimaSinifi) => tasimaSinifi == TasimaSinifi.Kucuk ? UcretKucuk : UcretBuyuk;
    }

    /// <summary>KargoFirmalari tablosu. Kullanılmış firma silinmez, pasif yapılır.</summary>
    public static class KargoFirmalari
    {
        public static List<KargoFirmasi> Listele(bool yalnizAktif = false)
        {
            var tablo = Veritabani.Tablo(
                "SELECT FirmaID, Ad, UcretKucuk, UcretBuyuk, Aktif FROM KargoFirmalari " +
                "WHERE @a = 0 OR Aktif = 1 ORDER BY Ad", ("@a", yalnizAktif ? 1 : 0));
            return tablo.Rows.Cast<DataRow>().Select(r => new KargoFirmasi(
                Convert.ToInt64(r["FirmaID"]), (string)r["Ad"], Convert.ToDecimal(r["UcretKucuk"]),
                Convert.ToDecimal(r["UcretBuyuk"]), Convert.ToInt64(r["Aktif"]) == 1)).ToList();
        }

        public static long Ekle(string ad, decimal ucretKucuk, decimal ucretBuyuk)
        {
            ServisIslemleri.RolKontrol(Rol.Mudur);
            ad = Dogrula(ad, ucretKucuk, ucretBuyuk);
            AdBos(ad, 0);
            return Yazma.Ekle("INSERT INTO KargoFirmalari (Ad, UcretKucuk, UcretBuyuk, Aktif) VALUES (@a, @k, @b, 1)",
                                   ("@a", ad), ("@k", ucretKucuk), ("@b", ucretBuyuk));
        }

        /// <summary>Ad, ücretler ve aktiflik birlikte yazılır.</summary>
        public static void Guncelle(KargoFirmasi firma, KargoFirmasi acilis = null)
        {
            ServisIslemleri.RolKontrol(Rol.Mudur);
            string ad = Dogrula(firma.Ad, firma.UcretKucuk, firma.UcretBuyuk);
            AdBos(ad, firma.FirmaId);
            var alanlar = Alanlar(firma with { Ad = ad });
            Yazma.Guncelle("KargoFirmalari", "FirmaID", firma.FirmaId, acilis == null ? alanlar : Yazma.Degisen(Alanlar(acilis), alanlar));
        }

        private static Alan[] Alanlar(KargoFirmasi f) => new Alan[]
        {
            new("Ad", "Firma adı", f.Ad), new("UcretKucuk", "Küçük cihaz ücreti", f.UcretKucuk),
            new("UcretBuyuk", "Büyük cihaz ücreti", f.UcretBuyuk), new("Aktif", "Durum", f.Aktif ? 1 : 0, true)
        };

        /// <summary>Firma bir servis kaydında (geliş ya da dönüş) kullanıldı mı?</summary>
        public static bool KullanildiMi(long firmaId) => Convert.ToInt64(Veritabani.Deger(
            "SELECT EXISTS (SELECT 1 FROM ServisKayitlari WHERE GelisKargoFirmaID = @f OR DonusKargoFirmaID = @f)",
            ("@f", firmaId))) == 1;

        /// <summary>Kullanılmamış firmayı siler. Kullanılmış firma silinmez (eski kayıtlar bozulmasın); pasif yapılmalı.</summary>
        public static void Sil(long firmaId)
        {
            ServisIslemleri.RolKontrol(Rol.Mudur);
            if (KullanildiMi(firmaId))
                throw new InvalidOperationException("Bu firma servis kayıtlarında kullanıldı; silinemez, pasif yapılabilir.");
            if (Yazma.Calistir("DELETE FROM KargoFirmalari WHERE FirmaID = @f", ("@f", firmaId)) == 0)
                throw new InvalidOperationException("Kargo firması bulunamadı.");
        }

        /// <summary>Firmayı aktif ya da pasif yapar (pasif firma yeni kayıtlarda seçilemez).</summary>
        public static void AktifYap(long firmaId, bool aktif)
        {
            ServisIslemleri.RolKontrol(Rol.Mudur);
            if (Yazma.Calistir("UPDATE KargoFirmalari SET Aktif = @a WHERE FirmaID = @f",
                               ("@a", aktif ? 1 : 0), ("@f", firmaId)) == 0)
                throw new InvalidOperationException("Kargo firması bulunamadı.");
        }

        public static KargoFirmasi Bul(long firmaId) => Listele().FirstOrDefault(f => f.FirmaId == firmaId);

        private static string Dogrula(string ad, decimal ucretKucuk, decimal ucretBuyuk)
        {
            ad = GirdiDenetimi.Zorunlu("Firma adı", ad, GirdiDenetimi.AdSiniri, "Firma adını yazın.");
            if (ucretKucuk < 0 || ucretBuyuk < 0) throw new InvalidOperationException("Ücret negatif olamaz.");
            return ad;
        }

        /// <summary>
        /// Aynı adda başka firma varsa anlaşılır hata (UNIQUE kısıtına çarpmadan önce). Karşılaştırma arama kutularıyla
        /// aynı Türkçe katlamayla yapılır (TrArama): "Çiçek Kargo" ile "çiçek kargo", "IŞIK" ile "ışık" aynı addır.
        /// </summary>
        internal static void AdBos(string ad, long haricId)
        {
            if (Listele().Any(f => f.FirmaId != haricId && TrArama.Ayni(f.Ad, ad)))
                throw new InvalidOperationException($"\"{ad}\" adında bir kargo firması zaten var.");
        }
    }
}
