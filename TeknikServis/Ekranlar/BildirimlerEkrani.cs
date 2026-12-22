using System.Data;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Ekranlar
{
    /// <summary>Bildirimler ekranı (Müşteri): okunmamışlar kalın, tıklayınca okundu + Servis Detayı.</summary>
    public partial class BildirimlerEkrani : UserControl
    {
        private Font kalin;

        public BildirimlerEkrani()
        {
            InitializeComponent();
            TabloyuKur();
        }

        private void BildirimlerEkrani_Load(object sender, EventArgs e)
        {
            Yardimci.TabloBicimle(dgvBildirimler);
            kalin = new Font(dgvBildirimler.Font, FontStyle.Bold);
            Disposed += (_, _) => kalin.Dispose();
            ListeyiYukle();
        }

        private void TabloyuKur()
        {
            dgvBildirimler.Columns.Clear();
            dgvBildirimler.AutoGenerateColumns = false;
            Yardimci.SatirlariSar(dgvBildirimler); // dar pencerede bildirim kesilmez, alt satıra iner

            dgvBildirimler.Columns.Add(new DataGridViewTextBoxColumn { Name = "OkunduDurum", HeaderText = "Durum", Width = 92 });
            dgvBildirimler.Columns.Add(new DataGridViewTextBoxColumn { Name = "FisNo", HeaderText = "Fiş no", Width = 128 });
            dgvBildirimler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cihaz", HeaderText = "Cihaz", Width = 175 });
            dgvBildirimler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Mesaj", HeaderText = "Bildirim", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvBildirimler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tarih", HeaderText = "Tarih", Width = 104 });
        }

        private void ListeyiYukle()
        {
            dgvBildirimler.Rows.Clear();

            DataTable dt = Veritabani.Tablo(
                "SELECT b.BildirimID, b.ServisID, s.FisNo, " +
                "       m.Marka || ' ' || m.ModelAdi AS Cihaz, " +
                "       b.Mesaj, b.Okundu, b.Tarih " +
                "FROM Bildirimler b " +
                "JOIN ServisKayitlari s ON s.ServisID = b.ServisID " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Modeller m ON m.ModelID = c.ModelID " +
                "WHERE c.MusteriID = @mid " +
                "ORDER BY b.Okundu ASC, b.Tarih DESC",
                ("@mid", Oturum.Id));

            int okunmamis = 0;
            foreach (DataRow r in dt.Rows)
            {
                int bildirimId = Convert.ToInt32(r["BildirimID"]);
                int servisId = Convert.ToInt32(r["ServisID"]);
                bool okundu = Convert.ToInt32(r["Okundu"]) == 1;
                if (!okundu) okunmamis++;

                int idx = dgvBildirimler.Rows.Add(
                    okundu ? "Okundu" : "Yeni",
                    r["FisNo"].ToString(),
                    r["Cihaz"].ToString(),
                    r["Mesaj"].ToString(),
                    TarihMetni(r["Tarih"])
                );
                dgvBildirimler.Rows[idx].Tag = new BildirimSatir(bildirimId, servisId, okundu);
                if (!okundu) dgvBildirimler.Rows[idx].DefaultCellStyle.Font = kalin;
            }

            lblOzet.Text = dt.Rows.Count == 0
                ? "Henüz bildiriminiz yok"
                : $"{dt.Rows.Count} bildirim · {okunmamis} okunmamış";
            btnTumunuOku.Enabled = okunmamis > 0;
        }

        private void dgvBildirimler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvBildirimler.Rows[e.RowIndex].Tag is not BildirimSatir s) return;

            if (!s.Okundu)
            {
                if (dgvBildirimler.Columns[e.ColumnIndex].Name == "OkunduDurum")
                {
                    e.CellStyle.ForeColor = Tema.Vurgu;
                }
            }
            else if (dgvBildirimler.Columns[e.ColumnIndex].Name == "OkunduDurum")
            {
                e.CellStyle.ForeColor = Tema.Soluk;
            }
        }

        private void dgvBildirimler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvBildirimler.Rows[e.RowIndex].Tag is not BildirimSatir satir) return;

            if (!satir.Okundu)
            {
                Yazma.Calistir("UPDATE Bildirimler SET Okundu = 1 WHERE BildirimID = @id", ("@id", satir.BildirimId));
                Gezinti.UstBilgiyiYenile();
            }
            Gezinti.ServisDetayiAc(satir.ServisId);
        }

        private void btnTumunuOku_Click(object sender, EventArgs e)
        {
            Yazma.Calistir(
                "UPDATE Bildirimler SET Okundu = 1 " +
                "WHERE Okundu = 0 AND ServisID IN (" +
                "  SELECT s.ServisID FROM ServisKayitlari s " +
                "  JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "  WHERE c.MusteriID = @mid)",
                ("@mid", Oturum.Id));
            Gezinti.UstBilgiyiYenile();
            ListeyiYukle();
        }

        private sealed record BildirimSatir(int BildirimId, int ServisId, bool Okundu);
    }
}
