using System.Data;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Ekranlar
{
    /// <summary>Siparişler ekranı (Depo): tedarikçiden beklenen parçalar ve geldi işaretleme.</summary>
    public partial class Siparisler : UserControl
    {
        public Siparisler()
        {
            InitializeComponent();
            TabloyuKur();
        }

        private void Siparisler_Load(object sender, EventArgs e)
        {
            Yardimci.TabloBicimle(dgvSiparisler);
            ListeyiYukle();
        }

        private void TabloyuKur()
        {
            dgvSiparisler.Columns.Clear();
            dgvSiparisler.AutoGenerateColumns = false;

            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "FisNo", HeaderText = "Fiş no", Width = 126 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cihaz", HeaderText = "Cihaz", Width = 165 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "ParcaAdi", HeaderText = "Parça", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            var colAdet = new DataGridViewTextBoxColumn { Name = "Adet", HeaderText = "Adet", Width = 58 };
            colAdet.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAdet.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSiparisler.Columns.Add(colAdet);

            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tedarikci", HeaderText = "Tedarikçi", Width = 175 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "SiparisTarihi", HeaderText = "Sipariş tarihi", Width = 104 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Sure", HeaderText = "Süre", Width = 92 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "TalepEden", HeaderText = "Teknisyen", Width = 125 });
        }

        private void ListeyiYukle()
        {
            dgvSiparisler.Rows.Clear();

            DataTable dt = Veritabani.Tablo(
                "SELECT t.TalepID, t.ServisID, s.FisNo, " +
                "       m.Marka || ' ' || m.ModelAdi AS Cihaz, " +
                "       p.ParcaAdi, t.Adet, IFNULL(t.Tedarikci, '—') AS Tedarikci, " +
                "       t.TalepTarihi, k.AdSoyad AS TalepEden " +
                "FROM ParcaTalepleri t " +
                "JOIN ServisKayitlari s ON s.ServisID = t.ServisID " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Modeller m ON m.ModelID = c.ModelID " +
                "JOIN Parcalar p ON p.ParcaID = t.ParcaID " +
                "JOIN Kullanicilar k ON k.KullaniciID = t.TalepEdenID " +
                "WHERE t.Durum = 'Sipariş edildi' " +
                "ORDER BY t.TalepTarihi ASC");

            foreach (DataRow r in dt.Rows)
            {
                int talepId = Convert.ToInt32(r["TalepID"]);
                int servisId = Convert.ToInt32(r["ServisID"]);
                string parcaAdi = r["ParcaAdi"].ToString();

                int idx = dgvSiparisler.Rows.Add(
                    r["FisNo"].ToString(),
                    r["Cihaz"].ToString(),
                    parcaAdi,
                    Convert.ToInt32(r["Adet"]),
                    r["Tedarikci"].ToString(),
                    TarihMetni(r["TalepTarihi"]),
                    GunFarkiMetni(r["TalepTarihi"]),
                    r["TalepEden"].ToString()
                );
                dgvSiparisler.Rows[idx].Tag = new SiparisSatir(talepId, servisId, parcaAdi);
            }

            lblOzet.Text = dt.Rows.Count == 0
                ? "Bekleyen parça siparişi yok"
                : $"{dt.Rows.Count} açık sipariş · çift tık: Servis Detayı";

            ButonlariGuncelle();
        }

        private void ButonlariGuncelle()
        {
            bool secili = dgvSiparisler.CurrentRow?.Tag is SiparisSatir;
            btnDetay.Enabled = secili;
            btnGeldi.Enabled = secili;
        }

        private void dgvSiparisler_SelectionChanged(object sender, EventArgs e) => ButonlariGuncelle();

        private void btnGeldi_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow?.Tag is not SiparisSatir satir) return;

            var onay = MessageBox.Show(
                $"'{satir.ParcaAdi}' geldi olarak işaretlensin mi?\n\n" +
                "Parça stoğa eklenip bu talebe verilecek. Kayıtta başka açık sipariş kalmadıysa durum Tamirde olur.",
                "Sipariş geldi onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                ServisIslemleri.Geldi(satir.TalepId);
                lblBilgi.Text = $"'{satir.ParcaAdi}' geldi ve teknisyene verildi.";
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ListeyiYukle();
        }

        private void btnDetay_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow?.Tag is SiparisSatir satir)
                Gezinti.ServisDetayiAc(satir.ServisId);
        }

        private void dgvSiparisler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSiparisler.Rows[e.RowIndex].Tag is SiparisSatir satir)
                Gezinti.ServisDetayiAc(satir.ServisId);
        }

        private sealed record SiparisSatir(int TalepId, int ServisId, string ParcaAdi);
    }
}
