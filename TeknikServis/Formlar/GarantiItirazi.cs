using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Müdür "garanti dışı" kararını kapsama çevirirken gerekçe yazar.</summary>
    public partial class GarantiItirazi : Form
    {
        public GarantiItirazi()
        {
            InitializeComponent();
        }

        /// <summary>Diyaloğu açar; vazgeçilirse null döner.</summary>
        public static string Sor(IWin32Window sahip)
        {
            using var dlg = new GarantiItirazi();
            return dlg.ShowDialog(sahip) == DialogResult.OK ? dlg.txtGerekce.Text.Trim() : null;
        }

        private void GarantiItirazi_Load(object sender, EventArgs e) => Tema.Uygula(this);

        private void btnTamam_Click(object sender, EventArgs e)
        {
            if (GirdiDenetimi.Bos(txtGerekce.Text))
            {
                lblHata.Text = "Gerekçe yazın.";
                txtGerekce.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
