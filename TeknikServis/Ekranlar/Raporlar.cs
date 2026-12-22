using System.Data;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Raporlar (Müdür): tarih aralığı + rapor türü, sonuç tabloda, Excel'e (CSV) aktarma.</summary>
    public partial class Raporlar : UserControl
    {
        private static readonly string[] DosyaAdlari =
            { "aylik-kayit-ciro", "teknisyen-performansi", "marka-tur-dagilimi", "parca-kullanimi" };

        private DataTable rapor;
        private string dosyaAdi;
        private bool hazir;

        public Raporlar()
        {
            InitializeComponent();
        }

        private void Raporlar_Load(object sender, EventArgs e)
        {
            // Varsayılan aralık: son 6 ay
            var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpBas.Value = buAy.AddMonths(-5);
            dtpBitis.Value = DateTime.Today;
            Yardimci.TabloBicimle(dgvRapor);
            dgvRapor.SizeChanged += (_, _) => Yardimci.SutunlariYerlestir(dgvRapor);
            cmbTur.SelectedIndex = 0;
            hazir = true;
            cmbTur.SelectedIndexChanged += (s, ev) => Goster();
            Goster();
            // Tema ekran eklendikten sonra uygulanır; seçim vurgusu ondan sonra temizlenir
            BeginInvoke(() => dgvRapor.ClearSelection());
        }

        private void btnGoster_Click(object sender, EventArgs e) => Goster();

        private void Goster()
        {
            if (!hazir) return;
            DateTime bas = dtpBas.Value.Date, bitis = dtpBitis.Value.Date;
            if (TarihAraligi.RaporHatasi(bas, bitis) is { } hata)
            {
                MessageBox.Show(this, hata, "Raporlar",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            rapor = cmbTur.SelectedIndex switch
            {
                1 => RaporSorgulari.TeknisyenPerformansi(bas, bitis),
                2 => RaporSorgulari.MarkaTurDagilimi(bas, bitis),
                3 => RaporSorgulari.ParcaKullanimi(bas, bitis),
                _ => RaporSorgulari.AylikKayitCiro(bas, bitis)
            };
            dosyaAdi = FormattableString.Invariant($"{DosyaAdlari[cmbTur.SelectedIndex]}_{bas:yyyyMMdd}-{bitis:yyyyMMdd}");
            dgvRapor.DataSource = rapor;

            // Sayı sütunları sağa yaslı
            foreach (DataGridViewColumn sutun in dgvRapor.Columns)
            {
                if (sutun.ValueType == typeof(string)) continue;
                sutun.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                sutun.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            Yardimci.SutunlariYerlestir(dgvRapor);
            dgvRapor.ClearSelection();
            btnExcel.Enabled = rapor.Rows.Count > 0;
            lblOzet.Text = $"{cmbTur.Text} · {Yardimci.Tarih(bas)} – {Yardimci.Tarih(bitis)} · " +
                           (rapor.Rows.Count == 0 ? "Bu aralıkta kayıt yok" : $"{rapor.Rows.Count} satır");
        }

        private void dgvRapor_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (rapor == null || e.ColumnIndex < 0 || e.Value is not decimal tutar) return;
            var sutun = rapor.Columns[dgvRapor.Columns[e.ColumnIndex].DataPropertyName];
            if (sutun?.ExtendedProperties.ContainsKey("para") != true) return;
            e.Value = Yardimci.Para(tutar);
            e.FormattingApplied = true;
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (rapor != null) ExcelAktar.Kaydet(this, rapor, dosyaAdi);
        }
    }
}
