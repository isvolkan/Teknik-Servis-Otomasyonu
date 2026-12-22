namespace TeknikServis.Siniflar
{
    /// <summary>Kullanıcının seçtiği tarih aralığının denetimi: geçerliyse null, değilse ekranda gösterilecek ileti.</summary>
    internal static class TarihAraligi
    {
        public const int RaporEnCokYil = 10;

        public static string SiraHatasi(DateTime bas, DateTime bitis) =>
            bas.Date > bitis.Date ? "Başlangıç tarihi bitiş tarihinden sonra olamaz." : null;

        public static string RaporHatasi(DateTime bas, DateTime bitis) =>
            SiraHatasi(bas, bitis)
            ?? (bas.Year + RaporEnCokYil <= DateTime.MaxValue.Year && bitis.Date > bas.Date.AddYears(RaporEnCokYil)
                ? $"Rapor aralığı en çok {RaporEnCokYil} yıl olabilir. Başlangıç ya da bitiş tarihini değiştirin."
                : null);
    }
}
