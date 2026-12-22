namespace TeknikServis.Siniflar
{
    /// <summary>Yeni kayıtta ve seri no düzeltmesinde seri no biçimi.</summary>
    public static class SeriNoKurali
    {
        /// <summary>Geçerliyse null; değilse kullanıcıya gösterilecek ileti.</summary>
        public static string Hata(string seriNo)
        {
            string seri = (seriNo ?? "").Trim();
            bool gecerli = seri.All(c => char.IsLetterOrDigit(c) || "-/._ ".Contains(c)) && seri.Count(char.IsLetterOrDigit) >= 3;
            return gecerli ? null : "Seri no en az 3 harf ya da rakam içermeli; yalnız harf, rakam, boşluk ve - / . _ yazılabilir.";
        }
    }
}
