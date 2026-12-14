using TeknikServis.Siniflar;

namespace TeknikServis.Formlar.Giris
{
    /// <summary>Üye müşteri girişi paneli (eski UyeGiris formunun UserControl karşılığı).</summary>
    public partial class UyeGirisPaneli : UserControl, IGirisPaneli
    {
        public event EventHandler<GirisSonucuEventArgs> GirisBasarili;
        public event EventHandler KapatIstendi;

        public UyeGirisPaneli()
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
            if (Dogrula(txtKullaniciAdi.Text, txtSifre.Text))
            {
                GirisBasarili?.Invoke(this, new GirisSonucuEventArgs(GirisTuru.Uye));
                return;
            }
            lblHata.Visible = true;
            txtSifre.Clear();
            txtSifre.Focus();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            KapatIstendi?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Kullanıcı adı + şifre doğruysa Oturum'u müşteri olarak doldurur.</summary>
        public static bool Dogrula(string kullaniciAdi, string sifre)
        {
            string ka = (kullaniciAdi ?? "").Trim();
            if (ka.Length == 0) return false;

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
