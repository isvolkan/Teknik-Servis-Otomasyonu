using System.Data;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Ekranlar
{
    /// <summary>Profilim ekranı (tüm personel rolleri ve üye müşteri): fotoğraf, bilgiler, şifre ve tema.</summary>
    public partial class Profilim : UserControl
    {
        private string fotoDosya;
        private string kayitliSifreHash;
        private bool yukleniyor;

        public Profilim()
        {
            InitializeComponent();
        }

        private void Profilim_Load(object sender, EventArgs e)
        {
            yukleniyor = true;
            Yardimci.Yuvarla(lblAvatarBuyuk);
            Yardimci.Yuvarla(picAvatar);
            lblAvatarBuyuk.BackColor = Tema.Vurgu;
            lblAvatarBuyuk.ForeColor = Color.White;

            ProfiliYukle();
            yukleniyor = false;
        }

        private void ProfiliYukle()
        {
            string sql = Oturum.PersonelMi
                ? "SELECT AdSoyad, KullaniciAdi, Telefon, FotoDosya, TemaKoyu, SifreHash FROM Kullanicilar WHERE KullaniciID = @id"
                : "SELECT AdSoyad, KullaniciAdi, Telefon, FotoDosya, TemaKoyu, SifreHash FROM Musteriler WHERE MusteriID = @id";

            DataTable dt = Veritabani.Tablo(sql, ("@id", Oturum.Id));
            if (dt.Rows.Count == 0) return;

            DataRow r = dt.Rows[0];
            string ad = r["AdSoyad"]?.ToString() ?? Oturum.Ad;
            txtAdSoyad.Text = ad;
            txtKullaniciAdi.Text = r["KullaniciAdi"]?.ToString() ?? "";
            txtTelefon.Text = r["Telefon"]?.ToString() ?? "";
            fotoDosya = r["FotoDosya"] == DBNull.Value ? null : r["FotoDosya"].ToString();
            kayitliSifreHash = r["SifreHash"]?.ToString() ?? "";
            bool koyu = Convert.ToInt32(r["TemaKoyu"]) == 1;

            lblAdGorunen.Text = ad;
            lblRolGorunen.Text = Oturum.RolAdi(Oturum.Rol);
            rbKoyu.Checked = koyu;
            rbAcik.Checked = !koyu;

            AvatariGuncelle(ad);
        }

        private void AvatariGuncelle(string adSoyad)
        {
            picAvatar.Image?.Dispose();
            Image img = FotoYukle(fotoDosya);
            if (img != null)
            {
                picAvatar.Image = img;
                picAvatar.Visible = true;
                lblAvatarBuyuk.Visible = false;
            }
            else
            {
                picAvatar.Image = null;
                picAvatar.Visible = false;
                lblAvatarBuyuk.Text = Yardimci.BasHarfler(adSoyad);
                lblAvatarBuyuk.BackColor = Tema.Vurgu;
                lblAvatarBuyuk.ForeColor = Color.White;
                lblAvatarBuyuk.Visible = true;
            }
        }

        private void btnFotoDegistir_Click(object sender, EventArgs e)
        {
            using var sec = new OpenFileDialog
            {
                Title = "Profil fotoğrafı seç",
                Filter = "Resim dosyaları|*.png;*.jpg;*.jpeg;*.bmp;*.webp"
            };
            if (sec.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string onEk = Oturum.PersonelMi ? $"personel_{Oturum.Id}" : $"musteri_{Oturum.Id}";
                fotoDosya = FotoKopyala(sec.FileName, onEk);
                AvatariGuncelle(txtAdSoyad.Text.Trim());
                MesajGoster("Fotoğraf seçildi. Değişiklikleri kaydetmek için 'Kaydet'e tıklayın.", hata: false);
            }
            catch (Exception ex)
            {
                MesajGoster("Fotoğraf yüklenemedi: " + ex.Message, hata: true);
            }
        }

        private void TemaSecimiDegisti(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            if (sender is RadioButton rb && !rb.Checked) return;

            bool koyu = rbKoyu.Checked;
            Tema.Koyu = koyu;
            Oturum.KoyuTema = koyu;

            string sql = Oturum.PersonelMi
                ? "UPDATE Kullanicilar SET TemaKoyu = @k WHERE KullaniciID = @id"
                : "UPDATE Musteriler SET TemaKoyu = @k WHERE MusteriID = @id";
            Veritabani.Calistir(sql, ("@k", koyu ? 1 : 0), ("@id", Oturum.Id));

            Tema.Uygula(this);
            Gezinti.TemayiUygula(); // menü vurgusu, avatar ve tema düğmesi de güncellenir
            lblAvatarBuyuk.BackColor = Tema.Vurgu;
            lblAvatarBuyuk.ForeColor = Color.White;
            FindForm()?.Refresh();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAdSoyad.Text.Trim();
            string tel = txtTelefon.Text.Trim();
            if (ad.Length < 2)
            {
                MesajGoster("Ad soyad en az 2 karakter olmalıdır.", hata: true);
                txtAdSoyad.Focus();
                return;
            }

            // Şifre değişikliği istenmiş mi?
            string eski = txtEskiSifre.Text;
            string yeni = txtYeniSifre.Text;
            string yeni2 = txtYeniSifre2.Text;
            bool sifreDegisiyor = eski.Length > 0 || yeni.Length > 0 || yeni2.Length > 0;
            string yeniHash = kayitliSifreHash;

            if (sifreDegisiyor)
            {
                if (!Guvenlik.Dogrula(eski, kayitliSifreHash))
                {
                    MesajGoster("Eski şifre doğru değil.", hata: true);
                    txtEskiSifre.Focus();
                    return;
                }
                if (yeni.Length < 4)
                {
                    MesajGoster("Yeni şifre en az 4 karakter olmalıdır.", hata: true);
                    txtYeniSifre.Focus();
                    return;
                }
                if (yeni != yeni2)
                {
                    MesajGoster("Yeni şifre ve tekrarı eşleşmiyor.", hata: true);
                    txtYeniSifre2.Focus();
                    return;
                }
                yeniHash = Guvenlik.Ozet(yeni);
            }

            int koyu = rbKoyu.Checked ? 1 : 0;
            string tablo = Oturum.PersonelMi ? "Kullanicilar" : "Musteriler";
            string idSutun = Oturum.PersonelMi ? "KullaniciID" : "MusteriID";

            Veritabani.Calistir(
                $"UPDATE {tablo} SET AdSoyad = @ad, Telefon = @tel, FotoDosya = @foto, TemaKoyu = @tema, SifreHash = @sifre " +
                $"WHERE {idSutun} = @id",
                ("@ad", ad), ("@tel", tel), ("@foto", fotoDosya), ("@tema", koyu), ("@sifre", yeniHash), ("@id", Oturum.Id));

            kayitliSifreHash = yeniHash;
            lblAdGorunen.Text = ad;
            AvatariGuncelle(ad);
            Gezinti.UstBilgiyiYenile();
            txtEskiSifre.Clear();
            txtYeniSifre.Clear();
            txtYeniSifre2.Clear();

            MesajGoster("Profil bilgileriniz kaydedildi.", hata: false);
        }

        private void MesajGoster(string metin, bool hata)
        {
            lblMesaj.Tag = hata ? "hata" : "soluk";
            lblMesaj.ForeColor = hata ? Tema.Hata : Tema.Vurgu;
            lblMesaj.Text = metin;
        }
    }
}
