using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Servis fotoğrafını büyük gösteren küçük pencere.</summary>
    public partial class FotoGoster : Form
    {
        public FotoGoster()
        {
            InitializeComponent();
        }

        public FotoGoster(string dosya, string aciklama) : this()
        {
            Tema.Uygula(this);
            if (Veritabani.Deger("SELECT 1 FROM ServisFotograflari WHERE FotoDosya = @d AND Tur = 'Teknisyen'", ("@d", dosya)) != null)
                Text = "Teknisyen fotoğrafı";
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
