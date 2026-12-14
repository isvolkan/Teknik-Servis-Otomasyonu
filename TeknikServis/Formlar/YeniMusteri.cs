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
            string ad = txtAd.Text.Trim(), telefon = txtTelefon.Text.Trim();
            if (ad.Length == 0 || Yardimci.TelefonRakam(telefon).Length != 10)
            {
                lblHata.Text = "Ad soyad ve 10 haneli telefon zorunlu.";
                return;
            }

            MusteriId = Veritabani.Ekle(
                "INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres, KayitTarihi) VALUES (@a, @t, @e, @ad, @k)",
                ("@a", ad), ("@t", telefon), ("@e", Bos(txtEposta.Text)), ("@ad", Bos(txtAdres.Text)),
                ("@k", Yardimci.VeritabaniTarihi(DateTime.Now)));
            DialogResult = DialogResult.OK;
        }

        private static string Bos(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }
}
