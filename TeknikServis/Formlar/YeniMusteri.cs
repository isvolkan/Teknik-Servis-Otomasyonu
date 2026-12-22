using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Kabul sırasında hızlı müşteri ekleme penceresi.</summary>
    public partial class YeniMusteri : Form
    {
        public long MusteriId { get; private set; }

        public YeniMusteri()
        {
            InitializeComponent();
        }

        private void YeniMusteri_Load(object sender, EventArgs e) => Tema.Uygula(this);

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = GirdiDenetimi.Temizle(txtAd.Text), telefon = GirdiDenetimi.Temizle(txtTelefon.Text);
            if (GirdiDenetimi.MusteriHatasi(ad, telefon, txtEposta.Text, txtAdres.Text) is { } hata)
            {
                lblHata.Text = hata;
                return;
            }
            if (!GirdiDenetimi.AyniTelefonOnayi(this, telefon)) return;

            try
            {
                MusteriId = Yazma.Ekle(
                    "INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres, KayitTarihi) VALUES (@a, @t, @e, @ad, @k)",
                    ("@a", ad), ("@t", telefon), ("@e", GirdiDenetimi.BosIseNull(txtEposta.Text)), ("@ad", GirdiDenetimi.BosIseNull(txtAdres.Text)),
                    ("@k", Yardimci.VeritabaniTarihi(DateTime.Now)));
            }
            catch (InvalidOperationException ex)
            {
                lblHata.Text = HataBildirimi.Cevir(ex);
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
