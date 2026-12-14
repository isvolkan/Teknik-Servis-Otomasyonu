using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Ön kontrol fotoğrafını büyük gösteren küçük pencere.</summary>
    public partial class FotoGoster : Form
    {
        public FotoGoster()
        {
            InitializeComponent();
        }

        public FotoGoster(string dosya, string aciklama) : this()
        {
            Tema.Uygula(this);
            lblAciklama.Text = string.IsNullOrWhiteSpace(aciklama) ? dosya : aciklama;
            picFoto.Image = ServisResimleri.Yukle(dosya)
                            ?? ServisResimleri.YerTutucu(640, 480, Ikon.Cihaz, "Fotoğraf bulunamadı");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            picFoto.Image?.Dispose();
            base.OnFormClosed(e);
        }

        private void btnKapat_Click(object sender, EventArgs e) => Close();
    }
}
