using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Yeni müşteri hesabı (cihaz gerekmez). Kayıt Musteriler tablosuna eklenir.</summary>
    public partial class UyeOl : Form
    {
        public UyeOl()
        {
            InitializeComponent();
            Tema.Uygula(this);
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

            DialogResult = DialogResult.OK;
        }
    }
}
