using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Eski servis fişini (fiş no + telefon eşleşirse) üye müşterinin hesabına bağlayan diyalog.
    /// </summary>
    public partial class FisimiEkle : Form
    {
        public FisimiEkle()
        {
            InitializeComponent();
        }

        private void FisimiEkle_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            lblHata.Text = "";
            bool baglandi = DepoMusteriYardimci.FisimiBagla(Oturum.Id, txtFisNo.Text, txtTelefon.Text);
            if (!baglandi)
            {
                // Güvenlik kuralı: hangi bilginin yanlış olduğu söylenmez
                lblHata.Text = "Kayıt bulunamadı";
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
