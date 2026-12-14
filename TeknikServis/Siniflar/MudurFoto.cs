using System.Drawing.Drawing2D;

namespace TeknikServis.Siniflar
{
    /// <summary>Müdür ekranlarının fotoğraf yardımcıları (kopyalama, kilitsiz yükleme, çizim).</summary>
    public static class MudurFoto
    {
        public const string DosyaFiltresi = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

        /// <summary>Resim seçtirir; vazgeçilirse ya da dosya resim değilse null.</summary>
        public static string Sec(IWin32Window sahip)
        {
            using var pencere = new OpenFileDialog { Filter = DosyaFiltresi, Title = "Fotoğraf seç" };
            if (pencere.ShowDialog(sahip) != DialogResult.OK) return null;
            using var deneme = Oku(pencere.FileName);
            if (deneme != null) return pencere.FileName;
            MessageBox.Show(sahip, "Seçilen dosya resim olarak açılamadı.", "Fotoğraf",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        /// <summary>Dosyayı Fotograflar/ klasörüne benzersiz adla kopyalar, dosya adını döndürür.</summary>
        public static string Kopyala(string kaynakYol, string onEk)
        {
            Directory.CreateDirectory(Veritabani.FotoKlasoru);
            string ad = $"{onEk}_{Guid.NewGuid():N}{Path.GetExtension(kaynakYol).ToLowerInvariant()}";
            File.Copy(kaynakYol, Path.Combine(Veritabani.FotoKlasoru, ad));
            return ad;
        }

        /// <summary>Kayıtlı fotoğrafı yükler (dosya kilitlenmez); yoksa null.</summary>
        public static Image Yukle(string dosyaAdi) =>
            string.IsNullOrWhiteSpace(dosyaAdi) ? null : Oku(Path.Combine(Veritabani.FotoKlasoru, dosyaAdi));

        public static Image Oku(string yol)
        {
            try
            {
                if (!File.Exists(yol)) return null;
                using var akis = new MemoryStream(File.ReadAllBytes(yol));
                using var resim = Image.FromStream(akis);
                return new Bitmap(resim);
            }
            catch (Exception h) when (h is ArgumentException or IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>Resmi oranını koruyarak alana çizer; resim yoksa yer tutucu çizer.</summary>
        public static void Ciz(Graphics g, Image resim, Rectangle alan)
        {
            if (resim != null)
            {
                double oran = Math.Min((double)alan.Width / resim.Width, (double)alan.Height / resim.Height);
                int en = Math.Max(1, (int)(resim.Width * oran));
                int boy = Math.Max(1, (int)(resim.Height * oran));
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(resim, alan.X + (alan.Width - en) / 2, alan.Y + (alan.Height - boy) / 2, en, boy);
                return;
            }

            using var zemin = new SolidBrush(Tema.Zemin);
            using var cizgi = new Pen(Tema.Cizgi);
            g.FillRectangle(zemin, alan);
            g.DrawRectangle(cizgi, alan.X, alan.Y, alan.Width - 1, alan.Height - 1);
            using var ikon = Tema.IkonFontu(Math.Max(10F, alan.Height / 5F));
            // Segoe ikon yazı tipindeki "resim" simgesi
            TextRenderer.DrawText(g, "", ikon, alan, Tema.Soluk,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>Daire içinde fotoğraf; fotoğraf yoksa baş harfler.</summary>
        public static void DaireCiz(Graphics g, Image resim, string adSoyad, Color renk, Rectangle alan)
        {
            var durum = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var yol = new GraphicsPath();
            yol.AddEllipse(alan);
            if (resim != null)
            {
                g.SetClip(yol);
                int kenar = Math.Min(resim.Width, resim.Height);
                var kaynak = new Rectangle((resim.Width - kenar) / 2, (resim.Height - kenar) / 2, kenar, kenar);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(resim, alan, kaynak, GraphicsUnit.Pixel);
            }
            else
            {
                using var firca = new SolidBrush(renk);
                g.FillPath(firca, yol);
                using var yazi = new Font("Segoe UI Semibold", Math.Max(8F, alan.Height / 4F), FontStyle.Bold);
                TextRenderer.DrawText(g, Yardimci.BasHarfler(adSoyad), yazi, alan, Color.White,
                                      TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            g.Restore(durum);
        }
    }
}
