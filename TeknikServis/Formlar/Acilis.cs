using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Açılış ekranı: ~1,5 sn görünür, bu sırada veritabanı hazırlanır.</summary>
    public partial class Acilis : Form
    {
        private bool kapandi;

        /// <summary>Bekleme sırasında form kapatıldıysa artık dokunulmaz.</summary>
        private bool Kapandi => kapandi || IsDisposed;

        public Acilis()
        {
            InitializeComponent();
            lblIkon.Font = Tema.IkonFontu(36F);
            lblIkon.Text = Ikon.Arac;
            Tema.Uygula(this);
            BackColor = Tema.Yuzey;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            kapandi = true;
            base.OnFormClosed(e);
        }

        private async void Acilis_Shown(object sender, EventArgs e)
        {
            var bekleme = Task.Delay(1500);
            try
            {
                lblDurum.Text = "Veritabanı hazırlanıyor…";
                await Task.Run(Veritabani.Hazirla);
                if (Kapandi) return;
                lblDurum.Text = "Hazır";
                await bekleme;
                if (Kapandi) return;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                if (Kapandi) return;
                MessageBox.Show("Veritabanı hazırlanamadı:\n" + ex.Message, "TeknikServis Pro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
            }
        }
    }
}
