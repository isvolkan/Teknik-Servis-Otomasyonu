using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Parça siparişinde tedarikçi firma adını soran küçük diyalog.</summary>
    public partial class TedarikciSor : Form
    {
        public TedarikciSor()
        {
            InitializeComponent();
        }

        /// <summary>Diyaloğu açar; vazgeçilirse null döner.</summary>
        public static string Sor(IWin32Window sahip)
        {
            using var dlg = new TedarikciSor();
            return dlg.ShowDialog(sahip) == DialogResult.OK ? dlg.txtTedarikci.Text.Trim() : null;
        }

        private void TedarikciSor_Load(object sender, EventArgs e) => Tema.Uygula(this);

        private void btnTamam_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTedarikci.Text))
            {
                lblHata.Text = "Tedarikçi adını girin.";
                txtTedarikci.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
