using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Açılış ekranı: ~1,5 sn görünür, bu sırada veritabanı hazırlanır.</summary>
    public partial class Acilis : Form
    {
        private bool kapandi;
        private readonly Bitmap logo;   // etikete atanan görsel: kendi başvurumuzdan Dispose edilir
        private readonly Icon simge;    // pencere simgesi (Form.Icon boşsa ortak DefaultIcon döner, ona dokunulmaz)

        /// <summary>Bekleme sırasında form kapatıldıysa artık dokunulmaz.</summary>
        private bool Kapandi => kapandi || IsDisposed;

        public Acilis()
        {
            InitializeComponent();
            lblIkon.Text = "";
            logo = Logo.Bitmap(LogicalToDeviceUnits(80));
            lblIkon.Image = logo;
            simge = Logo.Simge();
            Icon = simge;
            Disposed += (_, _) => { lblIkon.Image = null; logo.Dispose(); simge.Dispose(); };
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
                if (Veritabani.AcilisBildirimi != null)
                    MessageBox.Show(this, Veritabani.AcilisBildirimi, "TeknikServis Pro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                HataBildirimi.Gunlukle(ex);
                if (Kapandi) return;
                MessageBox.Show("Veritabanı hazırlanamadı:\n" + HataBildirimi.Cevir(ex), "TeknikServis Pro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
            }
        }
    }
}
