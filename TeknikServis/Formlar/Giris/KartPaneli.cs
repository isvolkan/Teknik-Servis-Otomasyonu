using TeknikServis.Siniflar;

namespace TeknikServis.Formlar.Giris
{
    /// <summary>
    /// Giriş ekranındaki seçenek kartı: Tab ile odaklanır, Space ile tıklanır (Enter'ı form işler),
    /// odaktayken kenarında odak çizgisi çizer.
    /// </summary>
    public sealed class KartPaneli : Panel
    {
        bool secili;

        /// <summary>Seçili kart: vurgu renginde 2 px kenarlık + çok açık vurgu zemini (üst şerit kalınlığını form ayarlar).</summary>
        public bool Secili
        {
            get => secili;
            set
            {
                if (secili == value) return;
                secili = value;
                BackColor = value ? SeciliZemin() : Tema.Yuzey;
                Invalidate();
            }
        }

        static Color SeciliZemin()
        {
            float o = Tema.Koyu ? 0.22f : 0.08f;
            Color v = Tema.Vurgu, y = Tema.Yuzey;
            return Color.FromArgb((int)(y.R + (v.R - y.R) * o), (int)(y.G + (v.G - y.G) * o), (int)(y.B + (v.B - y.B) * o));
        }

        public KartPaneli()
        {
            SetStyle(ControlStyles.Selectable, true);
            // zemin + kenarlık tek seferde (bellekte) boyanır: seçili görünüm yarım kare kalmaz
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            TabStop = true;
        }

        /// <summary>Klavyeyle tıklama (Enter/Space).</summary>
        public void Etkinlestir() => OnClick(EventArgs.Empty);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                Etkinlestir();
            }
            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (secili)
            {
                // kenarlık içeri çizilir (2 px); odak çizgisinden ayrı: odak noktalı ve içeride
                using var kalem = new Pen(Tema.Vurgu, 2f) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
                e.Graphics.DrawRectangle(kalem, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
            if (Focused && ShowFocusCues)
            {
                var r = ClientRectangle;
                r.Inflate(-7, -7);
                ControlPaint.DrawFocusRectangle(e.Graphics, r, Tema.Yazi, BackColor);
            }
        }
    }
}
