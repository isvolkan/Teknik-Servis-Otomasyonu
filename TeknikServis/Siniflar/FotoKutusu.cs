namespace TeknikServis.Siniflar
{
    /// <summary>Kabul ekranlarındaki resim kutuları: dosyayı kilitlemeden yükler, yoksa yer tutucu çizer.</summary>
    public static class FotoKutusu
    {
        public const string DosyaSuzgeci = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

        /// <summary>Resim yokken kutunun ortasında yazılacak metni ayarlar.</summary>
        public static void YerTutucu(PictureBox kutu, string yazi)
        {
            kutu.SizeMode = PictureBoxSizeMode.Zoom;
            kutu.Paint += (s, e) =>
            {
                if (kutu.Image != null) return;
                TextRenderer.DrawText(e.Graphics, yazi, kutu.Font, kutu.ClientRectangle, Tema.Soluk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            };
        }

        /// <summary>Tam yoldaki resmi gösterir; dosya yoksa, bozuksa ya da okunamıyorsa kutu boş kalır.</summary>
        public static bool Goster(PictureBox kutu, string yol)
        {
            var eski = kutu.Image;
            kutu.Image = null;
            eski?.Dispose();
            if (!string.IsNullOrEmpty(yol) && File.Exists(yol))
            {
                try
                {
                    using var akis = new MemoryStream(File.ReadAllBytes(yol));
                    using var resim = Image.FromStream(akis);
                    kutu.Image = new Bitmap(resim);
                }
                catch (Exception h) when (FotoKabul.AcilamadiMi(h)) { /* bozuk ya da kilitli dosya: yer tutucu görünür */ }
            }
            kutu.Invalidate();
            return kutu.Image != null;
        }
    }
}
