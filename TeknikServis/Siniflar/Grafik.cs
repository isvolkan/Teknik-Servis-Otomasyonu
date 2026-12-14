using System.ComponentModel;

namespace TeknikServis.Siniflar
{
    /// <summary>GDI+ ile çizilen basit çubuk grafik. Renkler her boyamada Tema'dan okunur.</summary>
    public class CubukGrafik : Control
    {
        private List<(string etiket, decimal deger)> veriler = new();

        public CubukGrafik()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<(string etiket, decimal deger)> Veriler
        {
            get => veriler;
            set { veriler = value ?? new(); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (veriler.Count == 0) return;

            var g = e.Graphics;
            using var kucuk = new Font("Segoe UI", 8.5F);
            int yaziBoyu = kucuk.Height + 4;
            int taban = Height - yaziBoyu - 8;             // çubukların oturduğu çizgi
            int enYuksek = Math.Max(0, taban - yaziBoyu);  // üstte tutar yazısına yer kalır
            decimal buyuk = Math.Max(1m, veriler.Max(v => v.deger));
            float dilim = (float)Width / veriler.Count;
            int cubukEni = Math.Max(6, Math.Min(46, (int)(dilim * 0.5f)));
            const TextFormatFlags orta = TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding;

            using var firca = new SolidBrush(Tema.Vurgu);
            using var kalem = new Pen(Tema.Cizgi);
            for (int i = 0; i < veriler.Count; i++)
            {
                var (etiket, deger) = veriler[i];
                int x = (int)(i * dilim);
                // Sıfır değer de görünsün diye ince bir taban çubuğu çizilir
                int boy = Math.Max(2, (int)(enYuksek * (deger / buyuk)));
                g.FillRectangle(firca, x + (int)((dilim - cubukEni) / 2), taban - boy, cubukEni, boy);
                TextRenderer.DrawText(g, Yardimci.Para(deger), kucuk,
                    new Rectangle(x, taban - boy - yaziBoyu, (int)dilim, yaziBoyu), Tema.Soluk, orta);
                TextRenderer.DrawText(g, etiket, kucuk,
                    new Rectangle(x, taban + 6, (int)dilim, yaziBoyu), Tema.Yazi, orta);
            }
            g.DrawLine(kalem, 0, taban, Width, taban);
        }
    }
}
