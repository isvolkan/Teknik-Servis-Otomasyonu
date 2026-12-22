using System.Data;
using System.Globalization;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Gösterge paneli (Müdür): özet kartlar, 6 aylık ciro, teknisyen ve marka tabloları.</summary>
    public partial class GostergePaneli : UserControl
    {
        private static readonly CultureInfo Turkce = Yardimci.Turkce;

        private readonly ToolTip ipucu = new();
        private decimal ciro, kargoCirosu;

        public GostergePaneli()
        {
            InitializeComponent();
            Disposed += (_, _) => ipucu.Dispose();
        }

        private void GostergePaneli_Load(object sender, EventArgs e)
        {
            var bugun = DateTime.Today;
            var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);

            lblKayit.Text = RaporSorgulari.KayitSayisi(ayBasi, ayBasi.AddMonths(1)).ToString();
            ciro = RaporSorgulari.Ciro(ayBasi, ayBasi.AddMonths(1));
            // Ciro kargo ücretlerini de içerir; kargo payı ayrı satırda (Raporlar'daki Servis / Kargo ayrımıyla aynı kaynak)
            kargoCirosu = RaporSorgulari.KargoCirosu(ayBasi, ayBasi.AddMonths(1));
            CiroYaz();
            double? gun = RaporSorgulari.OrtalamaTamirGunu();
            lblSure.Text = gun.HasValue ? gun.Value.ToString("0.#", Turkce) + " gün" : "—";
            lblHazir.Text = RaporSorgulari.TeslimeHazirSayisi().ToString();
            grafik.Veriler = RaporSorgulari.SonAltiAyCiro(bugun);

            TabloHazirla(dgvTeknisyen);
            foreach (DataRow r in RaporSorgulari.TeknisyenOzeti(ayBasi).Rows)
                dgvTeknisyen.Rows.Add(r["Teknisyen"], r["Acik"], r["Biten"],
                    r["OrtGun"] == DBNull.Value ? "—" : Convert.ToDouble(r["OrtGun"]).ToString("0.#", Turkce));
            Yardimci.SutunlariYerlestir(dgvTeknisyen);
            dgvTeknisyen.SizeChanged += (_, _) => Yardimci.SutunlariYerlestir(dgvTeknisyen);

            TabloHazirla(dgvMarka);
            foreach (var (marka, kayit, pay) in RaporSorgulari.MarkaOzeti(5))
                dgvMarka.Rows.Add(marka, kayit, "%" + pay);

            int kritik = RaporSorgulari.KritikStokSayisi();
            lblKritik.Text = kritik > 0 ? $"⚠ Kritik stok: {kritik} parça" : "Kritik stokta parça yok";
            lblKritik.Tag = kritik > 0 ? "hata" : "soluk";
            lblKritik.ForeColor = kritik > 0 ? Tema.Hata : Tema.Soluk;
            lblDonem.Text = $"Dönem: {bugun.ToString("MMMM yyyy", Turkce)} · {Yardimci.Tarih(bugun)}";

            // Tema ekran eklendikten sonra uygulanır; seçim vurgusu ondan sonra temizlenir
            BeginInvoke(() => { dgvTeknisyen.ClearSelection(); dgvMarka.ClearSelection(); });
        }

        private void pnlKart2_Resize(object sender, EventArgs e) => CiroYaz();

        private void CiroYaz()
        {
            int en = pnlKart2.ClientSize.Width;
            TutarYazisi.Sigdir(lblCiro, en - lblCiro.Padding.Horizontal, 22F, 12F, "", ciro, ipucu);
            TutarYazisi.Sigdir(lblCiroKargo, en - lblCiroKargo.Padding.Horizontal, 10F, 9F, "Kargo: ", kargoCirosu, ipucu);
        }

        private static void TabloHazirla(DataGridView tablo)
        {
            Yardimci.TabloBicimle(tablo);
            tablo.Rows.Clear();
            // İlk sütun ad, diğerleri sayı: sağa yaslı
            foreach (DataGridViewColumn sutun in tablo.Columns)
            {
                sutun.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (sutun.Index == 0) continue;
                sutun.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                sutun.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            ExcelAktar.Kaydet(this, RaporSorgulari.AylikKayitCiro(buAy.AddMonths(-5), DateTime.Today),
                              FormattableString.Invariant($"son-6-ay-ozet_{DateTime.Today:yyyyMMdd}"));
        }
    }
}
