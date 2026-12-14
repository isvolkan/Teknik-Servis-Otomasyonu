using System.ComponentModel;
using System.Data;
using Microsoft.Data.Sqlite;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Teslim ve ödeme ekranı (Kabul).</summary>
    public partial class TeslimOdeme : UserControl
    {
        private readonly int istenenId;
        private int seciliId;
        private bool dolduruluyor;

        public TeslimOdeme()
        {
            InitializeComponent();
        }

        /// <summary>Belirli bir kayıt seçili olarak açar (servis detayından).</summary>
        public TeslimOdeme(int servisId) : this()
        {
            istenenId = servisId;
        }

        private void TeslimOdeme_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Yardimci.TabloBicimle(dgvHazir);
            Yardimci.TabloBicimle(dgvKalemler);
            Listele(istenenId);
            // İstenen kayıt listede yoksa (ör. zaten teslim edilmiş) yine detayını göster
            if (istenenId > 0 && seciliId != istenenId) Goster(istenenId);
        }

        // id > 0: o satırı seçer; 0: ilk satır; -1: hiçbirini seçmez
        private void Listele(int id)
        {
            var t = Veritabani.Tablo(
                "SELECT s.ServisID + 0 AS ServisID, s.FisNo || '' AS FisNo, m.AdSoyad || '' AS AdSoyad, " +
                "mo.Marka || ' ' || mo.ModelAdi AS Cihaz, s.IadeMi + 0 AS IadeMi " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "JOIN Modeller mo ON mo.ModelID = c.ModelID WHERE s.Durum = @d ORDER BY s.GelisTarihi",
                ("@d", Durumlar.TeslimeHazir));

            dolduruluyor = true;
            dgvHazir.Rows.Clear();
            DataGridViewRow secilecek = null;
            foreach (DataRow r in t.Rows)
            {
                var satir = dgvHazir.Rows[dgvHazir.Rows.Add(r["FisNo"], r["AdSoyad"], r["Cihaz"],
                    Convert.ToInt64(r["IadeMi"]) == 1 ? "İade" : "Teslim")];
                satir.Tag = Convert.ToInt32(r["ServisID"]);
                if ((int)satir.Tag == id) secilecek = satir;
            }
            if (id == 0 && dgvHazir.Rows.Count > 0) secilecek = dgvHazir.Rows[0];
            if (secilecek != null) dgvHazir.CurrentCell = secilecek.Cells[0];
            else dgvHazir.ClearSelection();
            dolduruluyor = false;

            lblListe.Text = $"Teslime hazır kayıtlar ({t.Rows.Count})";
            Goster(secilecek?.Tag is int s ? s : 0);
        }

        private void Goster(int id)
        {
            seciliId = id;
            dgvKalemler.Rows.Clear();
            if (id <= 0)
            {
                lblBaslik.Text = dgvHazir.Rows.Count == 0 ? "Teslim bekleyen kayıt yok" : "Kayıt seçin";
                lblBilgi.Text = lblNot.Text = "";
                lblTutar.Text = Yardimci.Para(0);
                btnTeslim.Enabled = btnFis.Enabled = rdoNakit.Enabled = rdoKart.Enabled = false;
                return;
            }

            var kayit = Veritabani.Tablo(
                "SELECT s.FisNo || '' AS FisNo, s.Durum || '' AS Durum, s.GelisTarihi || '' AS GelisTarihi, " +
                "s.ArizaTanimi || '' AS Ariza, COALESCE(s.Aksesuarlar, '-') AS Aksesuarlar, s.Ucret, " +
                "m.AdSoyad || '' AS AdSoyad, m.Telefon || '' AS Telefon, mo.Marka || ' ' || mo.ModelAdi AS Cihaz, c.SeriNo || '' AS SeriNo " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "JOIN Modeller mo ON mo.ModelID = c.ModelID WHERE s.ServisID = @s", ("@s", id));
            if (kayit.Rows.Count == 0)
            {
                lblBaslik.Text = "Kayıt bulunamadı";
                lblBilgi.Text = lblNot.Text = "";
                lblTutar.Text = Yardimci.Para(0);
                btnTeslim.Enabled = btnFis.Enabled = rdoNakit.Enabled = rdoKart.Enabled = false;
                return;
            }
            var r = kayit.Rows[0];

            string durum = (string)r["Durum"];
            bool hazir = durum == Durumlar.TeslimeHazir;
            bool bitti = durum == Durumlar.TeslimEdildi || durum == Durumlar.IadeEdildi;
            var hesap = KabulIslemleri.Hesapla(id);
            decimal tutar = bitti && r["Ucret"] != DBNull.Value ? Convert.ToDecimal(r["Ucret"]) : hesap.Tutar;

            lblBaslik.Text = $"{r["FisNo"]} · {r["Cihaz"]}";
            lblBilgi.Text = $"Müşteri: {r["AdSoyad"]} · {r["Telefon"]}\n" +
                            $"Seri no: {r["SeriNo"]} · Geliş: {Yardimci.Tarih(KabulIslemleri.TarihOku(r["GelisTarihi"]))}\n" +
                            $"Arıza: {r["Ariza"]}\nAksesuarlar: {r["Aksesuarlar"]}";

            dgvKalemler.Rows.Add(hesap.Aciklama, 1, Yardimci.Para(tutar));
            var parcalar = Veritabani.Tablo(
                "SELECT p.ParcaAdi || '' AS Parca, t.Adet + 0 AS Adet FROM ParcaTalepleri t " +
                "JOIN Parcalar p ON p.ParcaID = t.ParcaID WHERE t.ServisID = @s AND t.Durum = 'Verildi'", ("@s", id));
            foreach (DataRow p in parcalar.Rows)
                dgvKalemler.Rows.Add("Parça: " + p["Parca"], p["Adet"], "fiyata dahil");
            dgvKalemler.ClearSelection();

            lblTutar.Text = Yardimci.Para(tutar);
            lblNot.Text = hazir
                ? hesap.IadeMi ? "İade işlemi: garanti verilmez."
                    : $"Teslimde garanti bitişi: {Yardimci.Tarih(DateTime.Today.AddDays(KabulIslemleri.Ayar("GarantiGun", 90)))}"
                : bitti ? $"Bu kayıt kapanmış: {durum}." : $"Henüz teslime hazır değil: {durum}.";

            btnTeslim.Enabled = hazir;
            btnFis.Enabled = bitti;
            rdoNakit.Enabled = rdoKart.Enabled = hazir && tutar > 0;
        }

        private void dgvHazir_SelectionChanged(object sender, EventArgs e)
        {
            if (!dolduruluyor && dgvHazir.SelectedRows.Count > 0 && dgvHazir.SelectedRows[0].Tag is int id)
                Goster(id);
        }

        private void btnTeslim_Click(object sender, EventArgs e)
        {
            int id = seciliId;
            string tur = rdoKart.Checked ? "Kart" : "Nakit";
            string soru = rdoNakit.Enabled
                ? $"{lblTutar.Text} ({tur}) alınıp cihaz teslim edilsin mi?"
                : "Ücret alınmadan cihaz teslim edilsin mi?";
            if (MessageBox.Show(this, soru, "Teslim ve ödeme", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                KabulIslemleri.TeslimEt(id, tur, Oturum.Id);
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException)
            {
                MessageBox.Show(this, "Teslim yapılamadı: " + hata.Message, "Teslim ve ödeme",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Listele(0);
                return;
            }

            Listele(-1);
            Goster(id);
            if (MessageBox.Show(this, "Teslim tamamlandı. Teslim fişi yazdırılsın mı?", "Teslim ve ödeme",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                FisYazdir.TeslimFisi(id);
        }

        private void btnFis_Click(object sender, EventArgs e) => FisYazdir.TeslimFisi(seciliId);
    }
}
