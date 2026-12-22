namespace TeknikServis.Siniflar
{
    // Veritabanındaki CHECK kısıtlarıyla birebir aynı değerler (Goc.cs). Değer eklemek tablo yenileme göçü ister.

    /// <summary>ServisKayitlari.GarantiDurumu; NULL = garanti söz konusu değil.</summary>
    public static class GarantiDurumu
    {
        public const string Aday = "Aday";
        public const string Kapsamda = "Kapsamda";
        public const string Disi = "Disi";

        public static readonly string[] Hepsi = { Aday, Kapsamda, Disi };
    }

    /// <summary>Odemeler.OdemeTuru.</summary>
    public static class OdemeTuru
    {
        public const string Nakit = "Nakit";
        public const string Kart = "Kart";
        public const string Havale = "Havale";

        public static readonly string[] Hepsi = { Nakit, Kart, Havale };
    }

    /// <summary>ServisNotlari.Tur.</summary>
    public static class NotTuru
    {
        public const string Not = "Not";
        public const string GeriGonderme = "Geri gönderme";
        public const string Duzeltme = "Düzeltme";
        public const string Garanti = "Garanti";
        public const string Sistem = "Sistem";

        public static readonly string[] Hepsi = { Not, GeriGonderme, Duzeltme, Garanti, Sistem };
    }

    /// <summary>ServisKayitlari.DonusSekli; NULL = henüz teslim edilmedi.</summary>
    public static class DonusSekli
    {
        public const string Elden = "Elden";
        public const string Kargo = "Kargo";

        public static readonly string[] Hepsi = { Elden, Kargo };
    }

    /// <summary>CihazTurleri.TasimaSinifi: kargo ücreti firmanın bu sınıftaki fiyatından gelir.</summary>
    public static class TasimaSinifi
    {
        public const string Kucuk = "Kucuk";
        public const string Buyuk = "Buyuk";

        public static readonly string[] Hepsi = { Kucuk, Buyuk };

        public static string Etiket(string sinif) => sinif == Kucuk ? "Küçük paket" : "Büyük paket";
    }

    /// <summary>Odemeler.Kalem (Surum2): kargo ücreti ciroda ayrı satırdır, teknisyen cirosuna girmez.</summary>
    public static class OdemeKalemi
    {
        public const string Servis = "Servis";
        public const string Kargo = "Kargo";

        public static readonly string[] Hepsi = { Servis, Kargo };
    }

    /// <summary>ParcaTalepleri.Durum (Surum3). Söküldü: stoğa dönen takılı parça; İptal: parça verilmeden kapanan talep.</summary>
    public static class TalepDurumu
    {
        public const string Bekliyor = "Bekliyor";
        public const string Verildi = "Verildi";
        public const string SiparisEdildi = "Sipariş edildi";
        public const string TedarikEdilemiyor = "Tedarik edilemiyor";
        public const string Sokuldu = "Söküldü";
        public const string Iptal = "İptal";

        public static readonly string[] Hepsi = { Bekliyor, Verildi, SiparisEdildi, TedarikEdilemiyor, Sokuldu, Iptal };
    }

    /// <summary>StokSiparisleri.Durum (Surum7).</summary>
    public static class StokSiparisDurumu
    {
        public const string SiparisEdildi = "Sipariş edildi";
        public const string Geldi = "Geldi";
        public const string Iptal = "İptal";

        public static readonly string[] Hepsi = { SiparisEdildi, Geldi, Iptal };
    }
}
