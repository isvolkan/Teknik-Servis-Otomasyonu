using TeknikServis.Siniflar;

namespace TeknikServis.Formlar.Giris
{
    /// <summary>Personel girişi paneli (eski PersonelGiris formunun UserControl karşılığı).</summary>
    public partial class PersonelGirisPaneli : UserControl, IGirisPaneli
    {
        public event EventHandler<GirisSonucuEventArgs> GirisBasarili;
        public event EventHandler KapatIstendi;

        public PersonelGirisPaneli()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        public Button VarsayilanDugme => btnGiris;

        public string Baslik => lblBaslik.Text;

        public void PaneleGirildi()
        {
            lblHata.Visible = false;
            txtKullaniciAdi.Focus();
        }

        public void PaneldenCikildi()
        {
            txtSifre.Clear();
            lblHata.Visible = false;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            bool bos = string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || txtSifre.Text.Length == 0;
            if (!bos && Dogrula(txtKullaniciAdi.Text, txtSifre.Text))
            {
                GirisBasarili?.Invoke(this, new GirisSonucuEventArgs(GirisTuru.Personel));
                return;
            }
            lblHata.Text = bos ? "Alanları doldurun." : "Kullanıcı adı veya şifre hatalı";
            lblHata.Visible = true;
            txtSifre.Clear();
            (bos && string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ? txtKullaniciAdi : txtSifre).Focus();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            KapatIstendi?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Kullanıcı adı + şifre doğruysa Oturum'u doldurur ve true döner.</summary>
        public static bool Dogrula(string kullaniciAdi, string sifre)
        {
            var tablo = Veritabani.Tablo(
                "SELECT KullaniciID, AdSoyad, SifreHash, Rol, TemaKoyu FROM Kullanicilar " +
                "WHERE KullaniciAdi = @ka AND AktifMi = 1", ("@ka", GirdiDenetimi.KayitliKullaniciAdi("Kullanicilar", kullaniciAdi)));
            if (tablo.Rows.Count == 0) return false;

            var satir = tablo.Rows[0];
            if (!Guvenlik.Dogrula(sifre, satir["SifreHash"].ToString())) return false;

            Oturum.PersonelGirisi(Convert.ToInt32(satir["KullaniciID"]), satir["AdSoyad"].ToString(),
                                  Enum.Parse<Rol>(satir["Rol"].ToString()), Convert.ToInt32(satir["TemaKoyu"]) == 1);
            return true;
        }
    }
}
