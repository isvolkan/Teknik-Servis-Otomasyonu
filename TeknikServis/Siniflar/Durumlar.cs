namespace TeknikServis.Siniflar
{
    /// <summary>Servis kaydının alabileceği 9 durum.</summary>
    public static class Durumlar
    {
        public const string KabulEdildi = "Kabul edildi";
        public const string OnKontrol = "Ön kontrol";
        public const string TeklifBekliyor = "Teklif bekliyor";
        public const string Tamirde = "Tamirde";
        public const string ParcaBekliyor = "Parça bekliyor";
        public const string SonKontrol = "Son kontrol";
        public const string TeslimeHazir = "Teslime hazır";
        public const string TeslimEdildi = "Teslim edildi";
        public const string IadeEdildi = "İade edildi";

        public static readonly string[] Hepsi =
        {
            KabulEdildi, OnKontrol, TeklifBekliyor, Tamirde, ParcaBekliyor,
            SonKontrol, TeslimeHazir, TeslimEdildi, IadeEdildi
        };

        public const string IadeEki = " · iade";

        /// <summary>Ekranda görünen durum: onarılmadan dönecek kayıtta "Teslime hazır · iade". Kayıttaki değer değişmez.</summary>
        public static string Metin(string durum, bool iadeMi) => durum + (iadeMi && durum != IadeEdildi ? IadeEki : "");
    }
}
