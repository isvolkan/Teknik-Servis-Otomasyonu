using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Personel (Kabul, Teknisyen, Depo, Müdür) girişi.</summary>
    public partial class PersonelGiris : Form
    {
        public PersonelGiris()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (Dogrula(txtKullaniciAdi.Text, txtSifre.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }
            lblHata.Visible = true;
            txtSifre.Clear();
            txtSifre.Focus();
        }

        /// <summary>Kullanıcı adı + şifre doğruysa Oturum'u doldurur ve true döner.</summary>
        public static bool Dogrula(string kullaniciAdi, string sifre)
        {
            var tablo = Veritabani.Tablo(
                "SELECT KullaniciID, AdSoyad, SifreHash, Rol, TemaKoyu FROM Kullanicilar " +
                "WHERE KullaniciAdi = @ka AND AktifMi = 1", ("@ka", (kullaniciAdi ?? "").Trim()));
            if (tablo.Rows.Count == 0) return false;

            var satir = tablo.Rows[0];
            if (!Guvenlik.Dogrula(sifre, satir["SifreHash"].ToString())) return false;

            Oturum.PersonelGirisi(Convert.ToInt32(satir["KullaniciID"]), satir["AdSoyad"].ToString(),
                                  Enum.Parse<Rol>(satir["Rol"].ToString()), Convert.ToInt32(satir["TemaKoyu"]) == 1);
            return true;
        }
    }
}
