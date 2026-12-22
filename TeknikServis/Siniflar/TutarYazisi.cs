namespace TeknikServis.Siniflar
{
    /// <summary>Dar yerde tutar: önce yazı küçülür, yine sığmazsa kısa biçime geçilir. Kırpılmış sayı gösterilmez.</summary>
    internal static class TutarYazisi
    {
        /// <summary>"353,13 bin ₺", "12,35 Mn ₺", "1 Mr ₺"; bin liranın altı <see cref="Yardimci.Para"/> gibi.</summary>
        public static string Kisa(decimal tutar)
        {
            if (Math.Abs(tutar) < 1000) return Yardimci.Para(tutar);
            decimal sayi = tutar;
            string birim = "";
            foreach (string ad in new[] { "bin", "Mn", "Mr" })
            {
                sayi = tutar / (ad == "bin" ? 1_000m : ad == "Mn" ? 1_000_000m : 1_000_000_000m);
                birim = ad;
                if (Math.Abs(Math.Round(sayi, 2, MidpointRounding.AwayFromZero)) < 1000) break;
            }
            return sayi.ToString("#,0.##", Yardimci.Turkce) + " " + birim + " ₺";
        }

        /// <summary>
        /// Tutarı verilen genişliğe sığan en büyük yazıyla (enBuyuk → enKucuk punto) tam yazar;
        /// en küçükte de sığmazsa kısa biçimi yazar, tam tutar ipucunda kalır. O da sığmazsa en küçük yazıyla yine yazar: etikette eski tutar kalmaz.
        /// </summary>
        public static void Sigdir(Label etiket, int genislik, float enBuyuk, float enKucuk, string onEk, decimal tutar, ToolTip ipucu)
        {
            string tam = onEk + Yardimci.Para(tutar);
            foreach (bool kisa in new[] { false, true })
                for (float punto = enBuyuk; punto >= enKucuk; punto--)
                {
                    string metin = kisa ? onEk + Kisa(tutar) : tam;
                    var yazi = new Font(etiket.Font.FontFamily, punto, etiket.Font.Style);
                    bool sigar = TextRenderer.MeasureText(metin, yazi).Width <= genislik;
                    if (!sigar && (!kisa || punto - 1 >= enKucuk))
                    {
                        yazi.Dispose();
                        continue;
                    }
                    if (etiket.Font.SizeInPoints != punto) etiket.Font = yazi;
                    else yazi.Dispose();
                    if (etiket.Text != metin) etiket.Text = metin;
                    ipucu.SetToolTip(etiket, sigar && metin == tam ? null : tam);
                    return;
                }
        }
    }
}
