using TeknikServis.Siniflar;

namespace TeknikServis.Formlar.Giris
{
    /// <summary>Yeni müşteri hesabı paneli (eski UyeOl formunun UserControl karşılığı). Oturum'a yazmaz.</summary>
    public partial class UyeOlPaneli : UserControl, IGirisPaneli
    {
        public event EventHandler<GirisSonucuEventArgs> GirisBasarili;
        public event EventHandler KapatIstendi;

        public UyeOlPaneli()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        public Button VarsayilanDugme => btnKaydet;

        public string Baslik => lblBaslik.Text;

        public void PaneleGirildi()
        {
            lblHata.Text = "";
            AutoScrollPosition = new Point(0, 0);
            txtAdSoyad.Focus();
        }

        public void PaneldenCikildi()
        {
            txtSifre.Clear();
            txtSifre2.Clear();
            lblHata.Text = "";
        }

        /// <summary>Başarılı kayıttan sonra tüm alanları boşaltır (eski form her açılışta sıfırdı).</summary>
        public void Sifirla()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            txtSifre2.Clear();
            lblHata.Text = "";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();

            string hata = null;
            if (ad.Length == 0 || telefon.Length == 0 || kullaniciAdi.Length == 0 || txtSifre.Text.Length == 0)
                hata = "Tüm alanları doldurun.";
            else if (Yardimci.TelefonRakam(telefon).Length < 10)
                hata = "Telefon numarası geçersiz.";
            else if (txtSifre.Text.Length < 4)
                hata = "Şifre en az 4 karakter olmalı.";
            else if (txtSifre.Text != txtSifre2.Text)
                hata = "Şifreler aynı değil.";
            else if (Convert.ToInt64(Veritabani.Deger("SELECT COUNT(*) FROM Musteriler WHERE KullaniciAdi = @ka",
                                                       ("@ka", kullaniciAdi))) > 0)
                hata = "Bu kullanıcı adı alınmış.";

            if (hata != null)
            {
                lblHata.Text = hata;
                return;
            }

            Veritabani.Calistir(
                "INSERT INTO Musteriler (AdSoyad, Telefon, KullaniciAdi, SifreHash, TemaKoyu, KayitTarihi) " +
                "VALUES (@ad, @tel, @ka, @s, 0, @t)",
                ("@ad", ad), ("@tel", telefon), ("@ka", kullaniciAdi),
                ("@s", Guvenlik.Ozet(txtSifre.Text)), ("@t", Yardimci.VeritabaniTarihi(DateTime.Now)));

            GirisBasarili?.Invoke(this, new GirisSonucuEventArgs(GirisTuru.UyeOlundu));
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            KapatIstendi?.Invoke(this, EventArgs.Empty);
        }
    }
}
