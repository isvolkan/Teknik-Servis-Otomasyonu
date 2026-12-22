using TeknikServis.Siniflar;

namespace TeknikServis.Formlar.Giris
{
    /// <summary>Yeni müşteri hesabı paneli (eski UyeOl formunun UserControl karşılığı). Oturum'a yazmaz.</summary>
    public partial class UyeOlPaneli : UserControl, IGirisPaneli
    {
        public event EventHandler<GirisSonucuEventArgs> GirisBasarili;
        public event EventHandler KapatIstendi;

        public UyeOlPaneli()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        public Button VarsayilanDugme => btnKaydet;

        public string Baslik => lblBaslik.Text;

        public void PaneleGirildi()
        {
            lblHata.Text = "";
            AutoScrollPosition = new Point(0, 0);
            txtAdSoyad.Focus();
        }

        public void PaneldenCikildi()
        {
            txtSifre.Clear();
            txtSifre2.Clear();
            lblHata.Text = "";
        }

        /// <summary>Başarılı kayıttan sonra tüm alanları boşaltır (eski form her açılışta sıfırdı).</summary>
        public void Sifirla()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtFisNo.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            txtSifre2.Clear();
            lblHata.Text = "";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            lblHata.Text = "";
            string hata = UyelikIslemleri.UyeOl(new UyelikBilgisi(txtAdSoyad.Text, txtTelefon.Text, txtKullaniciAdi.Text,
                                                                  txtSifre.Text, txtSifre2.Text,
                                                                  txtFisNo.Text, txtEposta.Text, txtAdres.Text));
            if (hata != null)
            {
                lblHata.Text = hata;
                return;
            }

            GirisBasarili?.Invoke(this, new GirisSonucuEventArgs(GirisTuru.UyeOlundu));
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            KapatIstendi?.Invoke(this, EventArgs.Empty);
        }
    }
}
