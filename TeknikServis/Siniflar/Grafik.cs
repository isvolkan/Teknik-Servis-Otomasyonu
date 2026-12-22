using System.ComponentModel;

namespace TeknikServis.Siniflar
{
    /// <summary>GDI+ ile çizilen basit çubuk grafik. Renkler her boyamada Tema'dan okunur.</summary>
    public class CubukGrafik : Control
    {
        private List<(string etiket, decimal deger)> veriler = new();

        private readonly ToolTip ipucu = new();
        private int ipucuDilimi = -1;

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

        /// <summary>
        /// Çubukların üstündeki tutarlar ve yazı boyu. Biri dilimine sığmazsa hepsi kısa biçime, o da sığmazsa iki satıra
        /// geçer (sayı üstte, birim altta), en son yazı küçülür; tutar hiçbir genişlikte kırpılmaz.
        /// </summary>
        internal (string[] yazilar, float punto) Etiketler(int dilim)
        {
            bool Sigar(string[] yazilar, float punto)
            {
                using var yazi = new Font("Segoe UI", punto);
                return yazilar.All(y => TextRenderer.MeasureText(y, yazi, Size.Empty, TextFormatFlags.NoPadding).Width <= dilim - 4);
            }
            var tam = veriler.Select(v => Yardimci.Para(v.deger)).ToArray();
            if (Sigar(tam, 8.5F)) return (tam, 8.5F);
            var kisa = veriler.Select(v => TutarYazisi.Kisa(v.deger)).ToArray();
            if (Sigar(kisa, 8.5F)) return (kisa, 8.5F);
            var ikiSatir = kisa.Select(k => k[..k.IndexOf(' ')] + "\n" + k[(k.IndexOf(' ') + 1)..]).ToArray();
            float kucuk = 8.5F;
            while (kucuk > 5F && !Sigar(ikiSatir, kucuk)) kucuk -= 0.5F;
            return (ikiSatir, kucuk);
        }

        // Kısa yazılan tutarın tamamı ipucunda
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (veriler.Count == 0 || Width == 0) return;
            int dilim = Math.Clamp(e.X * veriler.Count / Width, 0, veriler.Count - 1);
            if (dilim == ipucuDilimi) return;
            ipucuDilimi = dilim;
            ipucu.SetToolTip(this, $"{veriler[dilim].etiket}: {Yardimci.Para(veriler[dilim].deger)}");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) ipucu.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (veriler.Count == 0) return;

            var g = e.Graphics;
            using var kucuk = new Font("Segoe UI", 8.5F);
            int yaziBoyu = kucuk.Height + 4;
            int taban = Height - yaziBoyu - 8;             // çubukların oturduğu çizgi
            decimal buyuk = Math.Max(1m, veriler.Max(v => v.deger));
            float dilim = (float)Width / veriler.Count;
            var (tutarlar, punto) = Etiketler((int)dilim);
            using var tutarYazisi = new Font("Segoe UI", punto);
            int tutarBoyu = tutarYazisi.Height * (tutarlar[0].Contains('\n') ? 2 : 1) + 4;
            int enYuksek = Math.Max(0, taban - tutarBoyu);  // üstte tutar yazısına yer kalır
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
                TextRenderer.DrawText(g, tutarlar[i], tutarYazisi,
                    new Rectangle(x, taban - boy - tutarBoyu, (int)dilim, tutarBoyu), Tema.Soluk, orta);
                TextRenderer.DrawText(g, etiket, kucuk,
                    new Rectangle(x, taban + 6, (int)dilim, yaziBoyu), Tema.Yazi, orta);
            }
            g.DrawLine(kalem, 0, taban, Width, taban);
        }
    }
}
