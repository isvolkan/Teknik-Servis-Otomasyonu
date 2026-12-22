using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Üye müşteri girişi (Musteriler tablosundaki kullanıcı adı + şifre).</summary>
    public partial class UyeGiris : Form
    {
        public UyeGiris()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            bool bos = string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || txtSifre.Text.Length == 0;
            if (!bos && Dogrula(txtKullaniciAdi.Text, txtSifre.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }
            lblHata.Text = bos ? "Alanları doldurun." : "Kullanıcı adı veya şifre hatalı";
            lblHata.Visible = true;
            txtSifre.Clear();
            (bos && string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ? txtKullaniciAdi : txtSifre).Focus();
        }

        /// <summary>Kullanıcı adı + şifre doğruysa Oturum'u müşteri olarak doldurur.</summary>
        public static bool Dogrula(string kullaniciAdi, string sifre)
        {
            string ka = GirdiDenetimi.KayitliKullaniciAdi("Musteriler", kullaniciAdi);
            if (ka == null) return false;

            var tablo = Veritabani.Tablo(
                "SELECT MusteriID, AdSoyad, SifreHash, TemaKoyu FROM Musteriler WHERE KullaniciAdi = @ka",
                ("@ka", ka));
            if (tablo.Rows.Count == 0) return false;

            var satir = tablo.Rows[0];
            if (!Guvenlik.Dogrula(sifre, satir["SifreHash"].ToString())) return false;

            Oturum.MusteriGirisi(Convert.ToInt32(satir["MusteriID"]), satir["AdSoyad"].ToString(),
                                 Convert.ToInt32(satir["TemaKoyu"]) == 1);
            return true;
        }
    }
}
