using System.Data;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Ekranlar
{
    /// <summary>Parça talepleri ekranı (Depo): bekleyen talepler, stoktan verme ve tedarikçiden sipariş.</summary>
    public partial class ParcaTalepleri : UserControl
    {
        public ParcaTalepleri()
        {
            InitializeComponent();
            TabloyuKur();
        }

        private void ParcaTalepleri_Load(object sender, EventArgs e)
        {
            Yardimci.TabloBicimle(dgvTalepler);
            dgvTalepler.SizeChanged += (_, _) => Yardimci.SutunlariYerlestir(dgvTalepler);
            ListeyiYukle();
        }

        private void TabloyuKur()
        {
            dgvTalepler.Columns.Clear();
            dgvTalepler.AutoGenerateColumns = false;
            Yardimci.SatirlariSar(dgvTalepler); // dar pencerede metin kesilmez, alt satıra iner

            dgvTalepler.Columns.Add(new DataGridViewTextBoxColumn { Name = "FisNo", HeaderText = "Fiş no", FillWeight = 114 });
            dgvTalepler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cihaz", HeaderText = "Cihaz", FillWeight = 100 });
            dgvTalepler.Columns.Add(new DataGridViewTextBoxColumn { Name = "ParcaAdi", HeaderText = "Parça", FillWeight = 130 });

            var colAdet = new DataGridViewTextBoxColumn { Name = "Adet", HeaderText = "Adet", FillWeight = 50 };
            colAdet.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAdet.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvTalepler.Columns.Add(colAdet);

            dgvTalepler.Columns.Add(new DataGridViewTextBoxColumn { Name = "TalepEden", HeaderText = "Teknisyen", FillWeight = 75 });
            dgvTalepler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tarih", HeaderText = "Talep tarihi", FillWeight = 96 });
            dgvTalepler.Columns.Add(new DataGridViewTextBoxColumn { Name = "StokDurumu", HeaderText = "Stok durumu", FillWeight = 116 });
            dgvTalepler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Not", HeaderText = "Not", FillWeight = 84 });
            foreach (string ad in new[] { "FisNo", "Adet", "Tarih" })
                dgvTalepler.Columns[ad].DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            foreach (string ad in new[] { "Cihaz", "ParcaAdi" })
                dgvTalepler.Columns[ad].Tag = "serbest";
        }

        // islenen: az önce işlem yapılan talep; yalnız o (hâlâ listedeyse) seçilir. null: ilk satır
        private void ListeyiYukle(int? islenen = null)
        {
            dgvTalepler.Rows.Clear();
            var notlar = ServisIslemleri.NotEtiketleri();

            DataTable dt = Veritabani.Tablo(
                "SELECT t.TalepID, t.ServisID, s.FisNo, " +
                "       m.Marka || ' ' || m.ModelAdi AS Cihaz, " +
                "       p.ParcaAdi, t.Adet, p.StokMiktari, " +
                "       IFNULL(k.AdSoyad, '—') AS TalepEden, t.TalepTarihi " +
                "FROM ParcaTalepleri t " +
                "JOIN ServisKayitlari s ON s.ServisID = t.ServisID " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Modeller m ON m.ModelID = c.ModelID " +
                "JOIN Parcalar p ON p.ParcaID = t.ParcaID " +
                "LEFT JOIN Kullanicilar k ON k.KullaniciID = s.TeknisyenID " +
                "WHERE t.Durum = 'Bekliyor' " +
                "ORDER BY t.TalepTarihi ASC");

            foreach (DataRow r in dt.Rows)
            {
                int talepId = Convert.ToInt32(r["TalepID"]);
                int servisId = Convert.ToInt32(r["ServisID"]);
                int adet = Convert.ToInt32(r["Adet"]);
                int stok = Convert.ToInt32(r["StokMiktari"]);
                bool yeterli = stok >= adet;

                string stokMetin = yeterli ? $"Yeterli (stok: {stok})" : $"Yetersiz (stok: {stok})";
                int idx = dgvTalepler.Rows.Add(
                    r["FisNo"].ToString(),
                    r["Cihaz"].ToString(),
                    r["ParcaAdi"].ToString(),
                    adet,
                    r["TalepEden"].ToString(),
                    TarihMetni(r["TalepTarihi"]),
                    stokMetin,
                    notlar.GetValueOrDefault(servisId, "")
                );
                dgvTalepler.Rows[idx].Tag = new TalepSatir(talepId, servisId, yeterli);
            }

            Yardimci.SutunlariYerlestir(dgvTalepler);
            if (islenen != null) Yardimci.SatirSec(dgvTalepler, tag => (tag as TalepSatir)?.TalepId == islenen);

            lblOzet.Text = dt.Rows.Count == 0
                ? "Bekleyen parça talebi yok"
                : $"{dt.Rows.Count} bekleyen talep";

            ButonlariGuncelle();
        }

        private void ButonlariGuncelle()
        {
            // SelectionChanged anında CurrentRow eski satırı gösterir
            bool secili = dgvTalepler.SelectedRows.Count > 0 && dgvTalepler.SelectedRows[0].Tag is TalepSatir;
            btnDetay.Enabled = secili;
            btnSiparisEt.Enabled = secili;
            btnParcaVer.Enabled = secili;
            btnTedarikYok.Enabled = secili;
        }

        private void dgvTalepler_SelectionChanged(object sender, EventArgs e) => ButonlariGuncelle();

        private void dgvTalepler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvTalepler.Columns[e.ColumnIndex].Name != "StokDurumu") return;
            if (dgvTalepler.Rows[e.RowIndex].Tag is not TalepSatir s) return;

            if (s.Yeterli)
            {
                e.CellStyle.BackColor = Tema.YeterliZemin;
                e.CellStyle.ForeColor = Tema.YeterliYazi;
            }
            else
            {
                var (kz, ky) = KritikRenkleri();
                e.CellStyle.BackColor = kz;
                e.CellStyle.ForeColor = ky;
            }
            e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void btnParcaVer_Click(object sender, EventArgs e)
        {
            if (dgvTalepler.CurrentRow?.Tag is not TalepSatir satir) return;
            Calistir(satir.TalepId, "Parça verilemedi", "Parça verildi ve stoktan düşüldü.",
                     () => ServisIslemleri.ParcayiVer(satir.TalepId));
        }

        private void btnSiparisEt_Click(object sender, EventArgs e)
        {
            if (dgvTalepler.CurrentRow?.Tag is not TalepSatir satir) return;

            string tedarikci = TedarikciSor.Sor(this);
            if (tedarikci == null) return;
            Calistir(satir.TalepId, "Sipariş oluşturulamadı", $"Sipariş oluşturuldu ({tedarikci}).",
                     () => ServisIslemleri.SiparisEt(satir.TalepId, tedarikci));
        }

        private void btnTedarikYok_Click(object sender, EventArgs e)
        {
            if (dgvTalepler.CurrentRow?.Tag is not TalepSatir satir) return;
            if (!TedarikYokOnayi(FindForm(), satir.TalepId)) return;
            if (!GerekceSor.Sor(FindForm(), "Tedarik edilemiyor",
                                $"{dgvTalepler.CurrentRow.Cells["ParcaAdi"].Value}: talep kapanır, teknisyene not gider.",
                                g => ServisIslemleri.TedarikEdilemiyor(satir.TalepId, g))) return;
            lblBilgi.Text = "Talep kapatıldı, teknisyene not yazıldı.";
            ListeyiYukle(satir.TalepId);
        }

        /// <summary>Depo işlemini çalıştırır; kural hatasını mesajla gösterir, listeyi tazeler.</summary>
        private void Calistir(int talepId, string hataBasligi, string basariMetni, Action islem)
        {
            try
            {
                islem();
                lblBilgi.Text = basariMetni;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(HataBildirimi.Cevir(ex), hataBasligi, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ListeyiYukle(talepId);
        }

        private void btnDetay_Click(object sender, EventArgs e)
        {
            if (dgvTalepler.CurrentRow?.Tag is TalepSatir satir)
                Gezinti.ServisDetayiAc(satir.ServisId);
        }

        private void dgvTalepler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTalepler.Rows[e.RowIndex].Tag is TalepSatir satir)
                Gezinti.ServisDetayiAc(satir.ServisId);
        }

        private sealed record TalepSatir(int TalepId, int ServisId, bool Yeterli);
    }
}
