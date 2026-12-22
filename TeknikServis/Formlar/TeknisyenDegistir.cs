using System.ComponentModel;
using Microsoft.Data.Sqlite;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Müdür: açık kaydın teknisyenini değiştirir.</summary>
    public partial class TeknisyenDegistir : Form
    {
        private readonly int servisId;
        private List<TeknisyenYuku> secenekler = new();

        public TeknisyenDegistir() : this(0) { }

        public TeknisyenDegistir(int servisId)
        {
            this.servisId = servisId;
            InitializeComponent();
        }

        private void TeknisyenDegistir_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || servisId <= 0) return;
            var r = Veritabani.Tablo(
                "SELECT s.FisNo, s.TeknisyenID, u.AdSoyad FROM ServisKayitlari s " +
                "LEFT JOIN Kullanicilar u ON u.KullaniciID = s.TeknisyenID WHERE s.ServisID = @s", ("@s", servisId)).Rows[0];
            lblBilgi.Text = $"{r["FisNo"]} · şu anki teknisyen: {r["AdSoyad"] as string ?? "yok"}";
            int simdiki = r["TeknisyenID"] == DBNull.Value ? 0 : Convert.ToInt32(r["TeknisyenID"]);
            secenekler = ServisIslemleri.AktifTeknisyenler().Where(x => x.Id != simdiki).ToList();
            foreach (var t in secenekler) lstTeknisyen.Items.Add($"{t.Ad} · {t.AcikIs} açık iş");
            if (secenekler.Count == 0)
            {
                lblHata.Text = "Başka aktif teknisyen yok.";
                btnKaydet.Enabled = false;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (lstTeknisyen.SelectedIndex < 0) { lblHata.Text = "Yeni teknisyeni seçin."; return; }
            try
            {
                ServisIslemleri.TeknisyenDegistir(servisId, secenekler[lstTeknisyen.SelectedIndex].Id, txtGerekce.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException)
            {
                lblHata.Text = HataBildirimi.Cevir(hata);
            }
        }
    }
}
