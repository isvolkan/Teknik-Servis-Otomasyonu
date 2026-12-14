// Giriş ekranı kayma sahnesi: panelin ve kart bloğunun resmi tek bir kaplamada, aynı sürede/eğride kayar;
// bitince gerçek kontroller gösterilir. (teknik-servis-prototip\sonuc\KaymaPaneli.cs, yöntem (c); RAPOR.md)
// Tek kaplama + çift tamponlu çizim: blok ve panel aynı karede çizilir, titreme olmaz.
using System.Diagnostics;
using System.Drawing.Imaging;

namespace TeknikServis.Formlar.Giris
{
    public sealed class KaymaPaneli : IDisposable
    {
        public const int Sure = 200;

        sealed class Kaplama : Control
        {
            public Bitmap BlokResmi, PanelResmi;
            public int BlokX, BlokY, PanelGorunen;
            public Color Zemin;
            public Action<Point> Tiklandi;   // host koordinatında tıklama noktası

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if (e.Button == MouseButtons.Left) Tiklandi?.Invoke(new Point(Left + e.X, Top + e.Y));
            }

            public Kaplama()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                         ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
                TabStop = false;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                using (var b = new SolidBrush(Zemin)) e.Graphics.FillRectangle(b, ClientRectangle);
                if (BlokResmi != null) e.Graphics.DrawImageUnscaled(BlokResmi, BlokX, BlokY);
                if (PanelResmi != null && PanelGorunen > 0)
                    e.Graphics.DrawImage(PanelResmi,
                        new Rectangle(Width - PanelGorunen, 0, PanelGorunen, PanelResmi.Height),
                        new Rectangle(0, 0, PanelGorunen, PanelResmi.Height), GraphicsUnit.Pixel);
            }
        }

        readonly Control host;
        readonly Kaplama kaplama = new Kaplama();
        readonly System.Windows.Forms.Timer zamanlayici = new System.Windows.Forms.Timer { Interval = 1 };
        EventHandler tik;

        public bool Calisiyor { get; private set; }

        /// <summary>Kayma sürerken kaplamaya gelen sol tıklama (host koordinatı): tıklama yutulmaz, forma iletilir.</summary>
        public event Action<Point> Tiklandi;

        /// <summary>Kayma sırasında kart bloğunun resminin host koordinatındaki sol-üst noktası.</summary>
        public Point BlokKonumu => new Point(kaplama.Left + kaplama.BlokX, kaplama.Top + kaplama.BlokY);

        public KaymaPaneli(Control host)
        {
            this.host = host;
            kaplama.Visible = false;
            kaplama.Tiklandi = p => Tiklandi?.Invoke(p);
            host.Controls.Add(kaplama);
        }

        static double EaseOutCubic(double t) => 1 - Math.Pow(1 - t, 3);

        static Bitmap Resimle(Control k)
        {
            var bmp = new Bitmap(k.Width, k.Height, PixelFormat.Format32bppPArgb);
            k.DrawToBitmap(bmp, new Rectangle(Point.Empty, k.Size));
            return bmp;
        }

        /// <summary>
        /// bolge: kaplamanın kapladığı alan (host koordinatı). blok: kayan kart bloğu (bolgede, görünür).
        /// panel: sağdan giren/çıkan panel (açarken görünür ve ekran dışında, kapatırken yerinde görünür).
        /// ac=true: o 0→1 (blok blokKapaliX→blokAcikX, panel girer); ac=false: tersi.
        /// gercek: kayma bitince gerçek kontrollerin son hali yazılır, ardından kaplama kalkar; sonra: kaplama kalktıktan sonra.
        /// </summary>
        public void Oynat(Rectangle bolge, Control blok, int blokKapaliX, int blokAcikX, Control panel,
                          bool ac, Color zemin, Action gercek, Action sonra, int ms = Sure)
        {
            Calisiyor = true;
            kaplama.Zemin = zemin;
            kaplama.SetBounds(bolge.X, bolge.Y, bolge.Width, bolge.Height);
            kaplama.BlokResmi?.Dispose(); kaplama.PanelResmi?.Dispose();
            kaplama.BlokResmi = Resimle(blok);
            kaplama.PanelResmi = Resimle(panel);
            int blokY = blok.Top - bolge.Y;
            int w = panel.Width;

            void Ciz(double o)
            {
                kaplama.BlokX = blokKapaliX + (int)Math.Round((blokAcikX - blokKapaliX) * o) - bolge.X;
                kaplama.BlokY = blokY;
                kaplama.PanelGorunen = (int)Math.Round(w * o);
                kaplama.Invalidate(); kaplama.Update();
            }

            Ciz(ac ? 0 : 1);
            kaplama.Visible = true; kaplama.BringToFront(); kaplama.Update();

            var sw = Stopwatch.StartNew();
            tik = (s, e) =>
            {
                double t = Math.Min(1.0, sw.Elapsed.TotalMilliseconds / ms);
                double o = EaseOutCubic(t); if (!ac) o = 1 - o;
                Ciz(o);
                if (t < 1.0) return;
                zamanlayici.Stop(); zamanlayici.Tick -= tik;
                gercek();
                host.Update();                 // gerçek kontroller çizilsin, sonra resim kalksın
                kaplama.Visible = false;
                Calisiyor = false;
                sonra?.Invoke();
            };
            zamanlayici.Tick += tik; zamanlayici.Start();
        }

        public void Dispose()
        {
            zamanlayici.Stop();
            zamanlayici.Dispose();
            kaplama.BlokResmi?.Dispose(); kaplama.PanelResmi?.Dispose();
        }
    }
}
