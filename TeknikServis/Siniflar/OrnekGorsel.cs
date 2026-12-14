using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace TeknikServis.Siniflar
{
    /// <summary>Örnek veri için GDI+ ile ürün görseli ve baş harfli avatar üretir (Fotograflar/ altına PNG).</summary>
    public static class OrnekGorsel
    {
        /// <summary>Model görseli: tür silueti + marka/model yazısı.</summary>
        public static void Model(string dosya, string tur, string marka, string ad) =>
            Ciz(dosya, 640, 420, g =>
            {
                Zemin(g, 640, 420, tur);
                Siluet(g, tur, new RectangleF(170, 35, 300, 260));
                Yazi(g, marka, 22F, FontStyle.Regular, new RectangleF(0, 308, 640, 40));
                Yazi(g, ad, 34F, FontStyle.Bold, new RectangleF(0, 345, 640, 60));
            });

        /// <summary>Parça görseli: tür silueti ve sağ altta dişli rozeti.</summary>
        public static void Parca(string dosya, string tur) =>
            Ciz(dosya, 240, 180, g =>
            {
                Zemin(g, 240, 180, tur);
                Siluet(g, tur, new RectangleF(50, 20, 140, 140));
                using var rozet = new SolidBrush(Tema.Renk("#F59E0B"));
                g.FillEllipse(rozet, 160, 108, 60, 60);
                using var kalem = new Pen(Color.White, 9F) { DashStyle = DashStyle.Dot };
                g.DrawEllipse(kalem, 175, 123, 30, 30);
                using var ic = new SolidBrush(Color.White);
                g.FillEllipse(ic, 180, 128, 20, 20);
                g.FillEllipse(rozet, 186, 134, 8, 8);
            });

        /// <summary>Renkli zeminde baş harfler.</summary>
        public static void Avatar(string dosya, string adSoyad, string renk) =>
            Ciz(dosya, 256, 256, g =>
            {
                var alan = new Rectangle(0, 0, 256, 256);
                var ana = Tema.Renk(renk);
                using var firca = new LinearGradientBrush(alan, ControlPaint.Light(ana, 0.4F), ana, 60F);
                g.FillRectangle(firca, alan);
                Yazi(g, Yardimci.BasHarfler(adSoyad), 72F, FontStyle.Bold, alan);
            });

        private static void Ciz(string dosya, int genislik, int yukseklik, Action<Graphics> cizim)
        {
            using var resim = new Bitmap(genislik, yukseklik);
            using (var g = Graphics.FromImage(resim))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                cizim(g);
            }
            Directory.CreateDirectory(Veritabani.FotoKlasoru);
            resim.Save(Path.Combine(Veritabani.FotoKlasoru, dosya), ImageFormat.Png);
        }

        private static void Zemin(Graphics g, int genislik, int yukseklik, string tur)
        {
            var (ust, alt) = tur switch
            {
                "Telefon" => ("#3B82F6", "#1E3A8A"),
                "Televizyon" => ("#8B5CF6", "#4C1D95"),
                "Laptop" => ("#14B8A6", "#134E4A"),
                "Tablet" => ("#F472B6", "#831843"),
                _ => ("#FB923C", "#7C2D12")
            };
            var alan = new Rectangle(0, 0, genislik, yukseklik);
            using var firca = new LinearGradientBrush(alan, Tema.Renk(ust), Tema.Renk(alt), 60F);
            g.FillRectangle(firca, alan);
        }

        private static void Yazi(Graphics g, string metin, float punto, FontStyle stil, RectangleF alan)
        {
            // Piksel birimi: ekran ölçeklemesinden etkilenmesin
            using var yazi = new Font("Segoe UI", punto, stil, GraphicsUnit.Pixel);
            using var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(metin, yazi, Brushes.White, alan, bicim);
        }

        // Siluet 100x100'lük bir tuvale çizilir, hedef alana ölçeklenir
        private static void Siluet(Graphics g, string tur, RectangleF hedef)
        {
            var eski = g.Save();
            float olcek = Math.Min(hedef.Width, hedef.Height) / 100F;
            g.TranslateTransform(hedef.X + (hedef.Width - 100 * olcek) / 2, hedef.Y + (hedef.Height - 100 * olcek) / 2);
            g.ScaleTransform(olcek, olcek);

            using var govde = new SolidBrush(Tema.Renk("#F8FAFC"));
            using var koyu = new SolidBrush(Tema.Renk("#1F2937"));
            using var ekran = new LinearGradientBrush(new RectangleF(0, 0, 100, 100),
                Tema.Renk("#38BDF8"), Tema.Renk("#312E81"), 45F);

            switch (tur)
            {
                case "Telefon":
                    Kutu(g, govde, 28, 2, 44, 96, 9);
                    Kutu(g, ekran, 31, 7, 38, 84, 5);
                    Kutu(g, koyu, 42, 9, 16, 4, 2);
                    break;
                case "Televizyon":
                    Kutu(g, govde, 0, 14, 100, 60, 3);
                    Kutu(g, ekran, 3, 17, 94, 54, 2);
                    g.FillRectangle(govde, 45, 74, 10, 9);
                    Kutu(g, govde, 28, 82, 44, 5, 2);
                    break;
                case "Laptop":
                    Kutu(g, govde, 14, 18, 72, 52, 4);
                    Kutu(g, ekran, 18, 22, 64, 44, 2);
                    g.FillPolygon(govde, new PointF[] { new(14, 70), new(86, 70), new(100, 82), new(0, 82) });
                    Kutu(g, koyu, 40, 74, 20, 4, 1);
                    break;
                case "Tablet":
                    Kutu(g, govde, 17, 6, 66, 88, 8);
                    Kutu(g, ekran, 22, 12, 56, 74, 3);
                    g.FillEllipse(koyu, 48, 88, 4, 4);
                    break;
                default: // küçük ev aleti: fritöz benzeri gövde
                    Kutu(g, govde, 20, 8, 60, 84, 22);
                    Kutu(g, koyu, 31, 18, 38, 18, 5);
                    g.FillEllipse(ekran, 43, 21, 12, 12);
                    Kutu(g, koyu, 26, 48, 48, 3, 1);
                    Kutu(g, koyu, 39, 59, 22, 9, 4);
                    Kutu(g, koyu, 28, 91, 10, 6, 2);
                    Kutu(g, koyu, 62, 91, 10, 6, 2);
                    break;
            }
            g.Restore(eski);
        }

        private static void Kutu(Graphics g, Brush firca, float x, float y, float en, float boy, float r)
        {
            float c = r * 2;
            using var yol = new GraphicsPath();
            yol.AddArc(x, y, c, c, 180, 90);
            yol.AddArc(x + en - c, y, c, c, 270, 90);
            yol.AddArc(x + en - c, y + boy - c, c, c, 0, 90);
            yol.AddArc(x, y + boy - c, c, c, 90, 90);
            yol.CloseFigure();
            g.FillPath(firca, yol);
        }
    }
}
