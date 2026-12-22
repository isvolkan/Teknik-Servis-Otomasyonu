using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Yeni müşteri hesabı (cihaz gerekmez). Kayıt Musteriler tablosuna eklenir.</summary>
    public partial class UyeOl : Form
    {
        public UyeOl()
        {
            InitializeComponent();
            Tema.Uygula(this);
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

            DialogResult = DialogResult.OK;
        }
    }
}
