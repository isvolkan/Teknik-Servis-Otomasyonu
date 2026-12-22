using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Uygulama logosu: mavi yuvarlatılmış kalkan, kalın beyaz anahtar, küçük onay rozeti.
    /// Tek kaynak: her boyut (uygulama ikonu, açılış, giriş, fiş) bu çizimden üretilir;
    /// TeknikServis/logo.ico da <see cref="IcoBaytlari"/> ile üretilir (testi dosyayla karşılaştırır).
    /// </summary>
    public static class Logo
    {
        /// <summary>.ico içindeki boyutlar.</summary>
        public static readonly int[] IcoBoyutlari = { 16, 24, 32, 48, 64, 256 };

        // Kalkan: Tema.Vurgu'nun (#2563EB) koyusu → açığı; onay rozeti Tema'daki yeterli yeşilinin canlısı
        private static readonly Color Mavi1 = ColorTranslator.FromHtml("#3B82F6");
        private static readonly Color Mavi2 = ColorTranslator.FromHtml("#1D4ED8");
        private static readonly Color Yesil = ColorTranslator.FromHtml("#16A34A");

        /// <summary>İstenen kenar uzunluğunda (kare, şeffaf zeminli) logo üretir.</summary>
        public static Bitmap Bitmap(int boyut)
        {
            if (boyut < 8) throw new ArgumentOutOfRangeException(nameof(boyut), "Logo en az 8 px olmalı.");
            var bmp = new Bitmap(boyut, boyut, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            g.ScaleTransform(boyut, boyut); // bundan sonra koordinatlar 0..1

            // --- Kalkan ---
            using (var kalkan = KalkanYolu())
            {
                using var firca = new LinearGradientBrush(new RectangleF(0, 0, 1, 1), Mavi1, Mavi2, 60f);
                g.FillPath(firca, kalkan);
            }

            // --- Anahtar: sol alttan sağ üste, 45° ---
            var durum = g.Save(); // Graphics.Transform her okumada yeni Matrix üretir (sızar); Save/Restore üretmez
            g.TranslateTransform(0.5f, 0.47f);
            g.RotateTransform(45f);
            using (var anahtar = AnahtarYolu())
                g.FillPath(Brushes.White, anahtar); // FillPath kenar yumuşatır, FillRegion yumuşatmaz
            g.Restore(durum);

            // --- Onay rozeti: sağ altta, mavi halkalı yeşil daire + beyaz tik ---
            // Küçük boyutta (≤32 px) rozet büyür, tik kalınlaşır: 16 px'te de okunur
            bool kucuk = boyut <= 32;
            float rb = kucuk ? 0.46f : 0.40f, rk = kucuk ? 0.46f : 0.50f;
            var rozet = new RectangleF(rk, rk, rb, rb);
            using (var halka = new SolidBrush(Mavi2))
                g.FillEllipse(halka, rozet.X - 0.035f, rozet.Y - 0.035f, rozet.Width + 0.07f, rozet.Height + 0.07f);
            using (var yesil = new SolidBrush(Yesil))
                g.FillEllipse(yesil, rozet);
            using (var kalem = new Pen(Color.White, kucuk ? 0.10f : 0.075f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                float cx = rozet.X + rozet.Width / 2, cy = rozet.Y + rozet.Height / 2;
                g.DrawLines(kalem, new[]
                {
                    new PointF(cx - 0.10f, cy + 0.005f),
                    new PointF(cx - 0.025f, cy + 0.08f),
                    new PointF(cx + 0.11f, cy - 0.07f),
                });
            }
            return bmp;
        }

        /// <summary>Üstü düz yuvarlak köşeli, altı sivri kalkan.</summary>
        private static GraphicsPath KalkanYolu()
        {
            var y = new GraphicsPath();
            const float sol = 0.08f, sag = 0.92f, ust = 0.04f, r = 0.14f;
            y.AddArc(sol, ust, 2 * r, 2 * r, 180, 90);               // sol üst köşe
            y.AddArc(sag - 2 * r, ust, 2 * r, 2 * r, 270, 90);       // sağ üst köşe
            y.AddBezier(sag, ust + r, sag, 0.66f, 0.72f, 0.86f, 0.5f, 0.97f); // sağ kenar → sivri uç
            y.AddBezier(0.5f, 0.97f, 0.28f, 0.86f, sol, 0.66f, sol, ust + r);  // sivri uç → sol kenar
            y.CloseFigure();
            return y;
        }

        /// <summary>
        /// Dik duran anahtar (merkez 0,0) tek kapalı yol olarak: kalın sap + yuvarlak baş + başın üstünde çatal aralığı.
        /// Dönüşle 45° yatar. Tek yol olduğu için FillPath ile kenarı yumuşak çizilir.
        /// </summary>
        private static GraphicsPath AnahtarYolu()
        {
            const float yaricap = 0.20f, merkezY = -0.20f;   // baş
            const float yarimSap = 0.075f, sapAlt = 0.48f;   // sap yarı genişliği ve alt ucu
            const float aralikAlt = -0.23f;                  // çatal aralığının tabanı
            float a = (float)(Math.Acos(yarimSap / yaricap) * 180 / Math.PI); // sapın başla kesiştiği açı

            var y = new GraphicsPath();
            // sağ üstteki aralık duvarından başa gir, sağdan aşağı sapa kadar dön
            y.AddArc(-yaricap, merkezY - yaricap, 2 * yaricap, 2 * yaricap, -a, 2 * a);
            // sapın sağ kenarı, yuvarlak alt uç, sol kenar
            y.AddArc(-yarimSap, sapAlt - 2 * yarimSap, 2 * yarimSap, 2 * yarimSap, 0, 180);
            // başın sol yarısı: sol sap kenarından sol aralık duvarına
            y.AddArc(-yaricap, merkezY - yaricap, 2 * yaricap, 2 * yaricap, 180 - a, 2 * a);
            // çatal aralığı
            y.AddLine(-yarimSap, aralikAlt, yarimSap, aralikAlt);
            y.CloseFigure();
            return y;
        }

        /// <summary>
        /// Pencere / görev çubuğu simgesi; çağıranın sahipliğindedir. Çok boyutlu .ico akışından yüklenir,
        /// böylece Windows başlık (16), görev çubuğu ve yüksek DPI için uygun kareyi kendisi seçer.
        /// </summary>
        public static Icon Simge()
        {
            using var akis = new MemoryStream(IcoBaytlari());
            return new Icon(akis);
        }

        /// <summary>Tüm <see cref="IcoBoyutlari"/> boyutlarını (PNG sıkıştırmalı) içeren .ico dosya içeriği.</summary>
        public static byte[] IcoBaytlari()
        {
            var png = new List<byte[]>();
            foreach (int b in IcoBoyutlari)
            {
                using var bmp = Bitmap(b);
                using var ms = new MemoryStream();
                bmp.Save(ms, ImageFormat.Png);
                png.Add(ms.ToArray());
            }

            using var cikti = new MemoryStream();
            using var w = new BinaryWriter(cikti);
            w.Write((ushort)0); w.Write((ushort)1); w.Write((ushort)png.Count); // ICONDIR
            int ofset = 6 + 16 * png.Count;
            for (int i = 0; i < png.Count; i++)
            {
                int b = IcoBoyutlari[i];
                w.Write((byte)(b >= 256 ? 0 : b)); w.Write((byte)(b >= 256 ? 0 : b));
                w.Write((byte)0); w.Write((byte)0);
                w.Write((ushort)1); w.Write((ushort)32);
                w.Write(png[i].Length); w.Write(ofset);
                ofset += png[i].Length;
            }
            foreach (var p in png) w.Write(p);
            w.Flush();
            return cikti.ToArray();
        }
    }
}
