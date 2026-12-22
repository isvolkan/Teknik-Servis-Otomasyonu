using System.ComponentModel;
using System.Drawing.Printing;

namespace TeknikServis.Siniflar
{
    /// <summary>Kabul ve teslim fişinin baskısı: sığmayan içerik sonraki sayfaya geçer, tutar bölümü ve imza bölünmez.</summary>
    [DesignerCategory("Code")]
    internal sealed class FisBelgesi : PrintDocument
    {
        private const int EtiketEni = 140, SatirArasi = 8, ImzaBoslugu = 50;

        private readonly string baslik;
        private readonly List<(string etiket, string deger)> satirlar;
        private List<List<(string etiket, string deger, float boy)>> sayfalar;
        private int sayfa;

        public FisBelgesi(string baslik, List<(string etiket, string deger)> satirlar)
        {
            DocumentName = this.baslik = baslik;
            this.satirlar = satirlar;
        }

        // Önizleme ve baskı aynı belgeyi kullanır: her baskı ilk sayfadan başlar
        protected override void OnBeginPrint(PrintEventArgs e)
        {
            sayfalar = null;
            sayfa = 0;
            base.OnBeginPrint(e);
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            var g = e.Graphics;
            using var buyuk = new Font("Segoe UI", 18F, FontStyle.Bold);
            using var kalin = new Font("Segoe UI", 11F, FontStyle.Bold);
            using var duz = new Font("Segoe UI", 11F);
            float x = e.MarginBounds.Left, y = e.MarginBounds.Top, genislik = e.MarginBounds.Width;

            using (var logo = Logo.Bitmap(128)) g.DrawImage(logo, x, y, 48, 48);
            g.DrawString("TeknikServis Pro", buyuk, Brushes.Black, x + 56, y);
            y += buyuk.GetHeight(g) + 4;
            g.DrawString(baslik + " · " + Yardimci.Tarih(DateTime.Today), duz, Brushes.Black, x + 56, y);
            y += duz.GetHeight(g) + 8;
            g.DrawLine(Pens.Black, x, y, x + genislik, y);
            y += 12;

            sayfalar ??= Bol(g, duz, genislik, e.MarginBounds.Bottom - y);
            foreach (var (etiket, deger, boy) in sayfalar[sayfa])
            {
                float sol = etiket == "" ? 0 : EtiketEni;
                if (etiket != "") g.DrawString(etiket, kalin, Brushes.Black, x, y);
                g.DrawString(deger, duz, Brushes.Black, new RectangleF(x + sol, y, genislik - sol, boy + 2));
                y += boy + SatirArasi;
            }

            bool son = sayfa == sayfalar.Count - 1;
            if (son)
            {
                y += ImzaBoslugu;
                g.DrawString("Teslim eden: ______________", duz, Brushes.Black, x, y);
                g.DrawString("Teslim alan: ______________", duz, Brushes.Black, x + genislik / 2, y);
            }
            if (sayfalar.Count > 1)
                g.DrawString($"{satirlar[0].deger} · Sayfa {sayfa + 1}/{sayfalar.Count}", duz, Brushes.Black, x, e.MarginBounds.Bottom + 16);

            sayfa++;
            e.HasMorePages = !son;
        }

        private List<List<(string, string, float)>> Bol(Graphics g, Font yazi, float genislik, float kapasite)
        {
            var sonuc = new List<List<(string, string, float)>> { new() };
            float dolu = 0;
            void YeniSayfa() { sonuc.Add(new()); dolu = 0; }

            float En(string etiket) => genislik - (etiket == "" ? 0 : EtiketEni);
            float Boy(string etiket, string deger) => g.MeasureString(deger, yazi, (int)En(etiket)).Height;
            float satirBoyu = yazi.GetHeight(g), imza = ImzaBoslugu + satirBoyu;

            // Tutar bölümü (tutarı olmayan fişte son satır) imzayla aynı sayfada durur
            int sonBolum = satirlar.FindIndex(s => s.etiket == "Tutar");
            if (sonBolum < 0) sonBolum = satirlar.Count - 1;
            float sonBoy = imza + satirlar.Skip(sonBolum).Sum(s => Boy(s.etiket, s.deger) + SatirArasi);

            using var tamSatir = new StringFormat(StringFormatFlags.LineLimit) { Trimming = StringTrimming.Word };
            for (int i = 0; i < satirlar.Count; i++)
            {
                if (i == sonBolum && dolu > 0 && sonBoy <= kapasite && dolu + sonBoy > kapasite) YeniSayfa();
                string etiket = satirlar[i].etiket, kalan = satirlar[i].deger;
                while (true)
                {
                    float boy = Boy(etiket, kalan);
                    if (dolu + boy <= kapasite)
                    {
                        sonuc[^1].Add((etiket, kalan, boy));
                        dolu += boy + SatirArasi;
                        break;
                    }
                    // Kısa değer bölünmez, uzun metin sayfaya sığan son satırdan bölünür
                    int sigan = 0, satir = 0;
                    if (boy > 3.5F * satirBoyu || dolu == 0)
                        g.MeasureString(kalan, yazi, new SizeF((int)En(etiket), Math.Max(0, kapasite - dolu)), tamSatir, out sigan, out satir);
                    if (dolu > 0 && satir < 2)
                    {
                        YeniSayfa();
                        continue;
                    }
                    if (sigan <= 0) sigan = kalan.Length; // tek satırın bile sığmadığı kağıt
                    string parca = kalan[..sigan].TrimEnd();
                    sonuc[^1].Add((etiket, parca, Boy(etiket, parca)));
                    kalan = kalan[sigan..].TrimStart();
                    if (kalan == "")
                    {
                        dolu = kapasite;
                        break;
                    }
                    YeniSayfa();
                    etiket = etiket == "" ? "" : " "; // etiket bir kez yazılır, metin aynı hizada sürer
                }
            }
            if (dolu > 0 && dolu + imza > kapasite) YeniSayfa();
            return sonuc;
        }
    }
}
