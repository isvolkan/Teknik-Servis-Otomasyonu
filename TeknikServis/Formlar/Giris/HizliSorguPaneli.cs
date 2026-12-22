using TeknikServis.Siniflar;

namespace TeknikServis.Formlar.Giris
{
    /// <summary>
    /// Giriş ekranında sağdan açılan hızlı sorgu paneli.
    /// Fiş no + telefon eşleşirse Oturum'u hızlı sorgu modunda doldurup GirisBasarili yükseltir.
    /// </summary>
    public partial class HizliSorguPaneli : UserControl, IGirisPaneli
    {
        public event EventHandler<GirisSonucuEventArgs> GirisBasarili;
        public event EventHandler KapatIstendi;

        public Button VarsayilanDugme => btnSorgula;
        public string Baslik => lblSorguBaslik.Text;

        public HizliSorguPaneli()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        public void PaneleGirildi()
        {
            lblSonuc.Visible = false;
            txtFisNo.Focus();
        }

        public void PaneldenCikildi()
        {
            lblSonuc.Visible = false;
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            KapatIstendi?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Fiş no + telefon birlikte tutarsa yalnız o kaydın detayı açılır.</summary>
        private void btnSorgula_Click(object sender, EventArgs e)
        {
            lblSonuc.Visible = false;
            if (string.IsNullOrWhiteSpace(txtFisNo.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                lblSonuc.Text = "Alanları doldurun.";
                lblSonuc.Visible = true;
                return;
            }
            int? servisId = HizliSorguBul(txtFisNo.Text, txtTelefon.Text, out string musteriAdi);
            if (servisId == null)
            {
                // Hangisinin yanlış olduğu söylenmez
                lblSonuc.Text = "Kayıt bulunamadı";
                lblSonuc.Visible = true;
                return;
            }

            Oturum.HizliSorgu(servisId.Value, musteriAdi);
            GirisBasarili?.Invoke(this, new GirisSonucuEventArgs(GirisTuru.HizliSorgu));
        }

        /// <summary>Fiş no ve telefon aynı kayda aitse ServisID döner; değilse null.</summary>
        public static int? HizliSorguBul(string fisNo, string telefon, out string musteriAdi)
        {
            musteriAdi = "";
            string fis = (fisNo ?? "").Trim().ToUpperInvariant();
            string tel = Yardimci.TelefonRakam(telefon);
            if (fis.Length == 0 || tel.Length < 10) return null;

            var tablo = Veritabani.Tablo(
                "SELECT s.ServisID, m.AdSoyad, m.Telefon FROM ServisKayitlari s " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "WHERE s.FisNo = @fis", ("@fis", fis));

            if (tablo.Rows.Count == 0) return null;
            var satir = tablo.Rows[0];
            if (Yardimci.TelefonRakam(satir["Telefon"].ToString()) != tel) return null;

            musteriAdi = satir["AdSoyad"].ToString();
            return Convert.ToInt32(satir["ServisID"]);
        }
    }
}
