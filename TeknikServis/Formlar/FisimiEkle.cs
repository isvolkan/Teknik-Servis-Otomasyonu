using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Eski servis fişini (fiş no, telefon ve ad soyad tutarsa) üyenin hesabıyla birleştiren diyalog.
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
            if (!UyelikIslemleri.FisimiEkle(txtFisNo.Text, txtTelefon.Text))
            {
                lblHata.Text = UyelikIslemleri.KayitYok;
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
