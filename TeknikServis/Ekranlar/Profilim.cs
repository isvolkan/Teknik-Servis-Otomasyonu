using System.Data;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Ekranlar
{
    /// <summary>Profilim ekranı (tüm personel rolleri ve üye müşteri): fotoğraf, bilgiler, şifre ve tema.
    /// Personel yalnız fotoğrafını ve temasını değiştirir; adı, telefonu ve şifreyi müdür Personel ekranından değiştirir.</summary>
    public partial class Profilim : UserControl
    {
        private string fotoDosya;
        private DataRow acilis;     // hesabın ekran açılırken okunan satırı
        private Alan[] ilkAlanlar;
        private string kayitliAd, kayitliTelefon;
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

            if (Oturum.PersonelMi) PersonelIcinKilitle();
            ProfiliYukle();
            yukleniyor = false;
        }

        private void PersonelIcinKilitle()
        {
            lblBilgilerBaslik.Text = Oturum.Rol == Rol.Mudur
                ? "Bilgilerim (Personel ekranından değiştirilir)"
                : "Bilgilerim (değişiklik için müdüre başvurun)";
            lblKullaniciAdi.Text = "Kullanıcı adı";
            txtAdSoyad.ReadOnly = txtTelefon.ReadOnly = true;
            txtAdSoyad.TabStop = txtTelefon.TabStop = false;
            pnlSifre.Visible = false;
            pnlTema.Top = pnlSifre.Top; // şifre kartının yeri boş kalmasın
        }

        private void ProfiliYukle()
        {
            string sql = Oturum.PersonelMi
                ? "SELECT AdSoyad, KullaniciAdi, Telefon, FotoDosya, TemaKoyu FROM Kullanicilar WHERE KullaniciID = @id"
                : "SELECT AdSoyad, KullaniciAdi, Telefon, FotoDosya, TemaKoyu FROM Musteriler WHERE MusteriID = @id";

            DataTable dt = Veritabani.Tablo(sql, ("@id", Oturum.Id));
            if (dt.Rows.Count == 0) return;

            DataRow r = acilis = dt.Rows[0];
            string ad = r["AdSoyad"]?.ToString() ?? Oturum.Ad;
            txtAdSoyad.Text = kayitliAd = ad;
            txtKullaniciAdi.Text = r["KullaniciAdi"]?.ToString() ?? "";
            txtTelefon.Text = kayitliTelefon = r["Telefon"]?.ToString() ?? "";
            fotoDosya = r["FotoDosya"] == DBNull.Value ? null : r["FotoDosya"].ToString();
            bool koyu = Convert.ToInt32(r["TemaKoyu"]) == 1;

            lblAdGorunen.Text = ad;
            lblRolGorunen.Text = Oturum.RolAdi(Oturum.Rol);
            rbKoyu.Checked = koyu;
            rbAcik.Checked = !koyu;

            AvatariGuncelle(ad);
            ilkAlanlar = Alanlar();
        }

        // Tema burada yok: seçildiği anda kaydedilir
        private Alan[] Alanlar() => Oturum.PersonelMi ? new Alan[] { new("FotoDosya", "Fotoğraf", fotoDosya, true) } : new Alan[]
        {
            new("AdSoyad", "Ad soyad", GirdiDenetimi.Temizle(txtAdSoyad.Text)), new("Telefon", "Telefon", GirdiDenetimi.Temizle(txtTelefon.Text)),
            new("FotoDosya", "Fotoğraf", fotoDosya, true)
        };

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
                Filter = "Resim dosyaları|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (sec.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string onEk = Oturum.PersonelMi ? $"personel_{Oturum.Id}" : $"musteri_{Oturum.Id}";
                fotoDosya = FotoKopyala(sec.FileName, onEk);
                AvatariGuncelle(txtAdSoyad.Text.Trim());
                MesajGoster("Fotoğraf seçildi. Değişiklikleri kaydetmek için 'Kaydet'e tıklayın.", hata: false);
            }
            catch (InvalidOperationException ex)
            {
                MesajGoster(ex.Message, hata: true);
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
            try
            {
                Yazma.Calistir(sql, ("@k", koyu ? 1 : 0), ("@id", Oturum.Id));
            }
            catch (InvalidOperationException hata)
            {
                MesajGoster(HataBildirimi.Cevir(hata), hata: true);
            }

            Tema.Uygula(this);
            Gezinti.TemayiUygula(); // menü vurgusu, avatar ve tema düğmesi de güncellenir
            lblAvatarBuyuk.BackColor = Tema.Vurgu;
            lblAvatarBuyuk.ForeColor = Color.White;
            FindForm()?.Refresh();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (Oturum.PersonelMi)
            {
                if (Yaz("Kullanicilar", "KullaniciID", Yazma.Degisen(ilkAlanlar, Alanlar(), acilis)))
                    MesajGoster("Profil fotoğrafınız kaydedildi.", hata: false);
                return;
            }

            string ad = GirdiDenetimi.Temizle(txtAdSoyad.Text);
            string tel = GirdiDenetimi.Temizle(txtTelefon.Text);
            if (GirdiDenetimi.AdHatasi(ad, kayitliAd) is { } adHatasi)
            {
                MesajGoster(adHatasi, hata: true);
                txtAdSoyad.Focus();
                return;
            }
            if (GirdiDenetimi.TelefonHatasi(tel, kayitliTelefon) is { } telefonHatasi)
            {
                MesajGoster(telefonHatasi, hata: true);
                txtTelefon.Focus();
                return;
            }

            // Şifre değişikliği istenmiş mi?
            string eski = txtEskiSifre.Text;
            string yeni = txtYeniSifre.Text;
            string yeni2 = txtYeniSifre2.Text;
            bool sifreDegisiyor = eski.Length > 0 || yeni.Length > 0 || yeni2.Length > 0;
            var degisen = Yazma.Degisen(ilkAlanlar, Alanlar(), acilis);

            if (sifreDegisiyor)
            {
                // Eski şifre, pencere açıldığındaki değil şu anki kayda göre doğrulanır
                string kayitliHash = Veritabani.Deger("SELECT SifreHash FROM Musteriler WHERE MusteriID = @id", ("@id", Oturum.Id)) as string ?? "";
                if (!Guvenlik.Dogrula(eski, kayitliHash))
                {
                    MesajGoster("Eski şifre doğru değil.", hata: true);
                    txtEskiSifre.Focus();
                    return;
                }
                if (GirdiDenetimi.SifreHatasi(yeni, "Yeni şifre") is { } sifreHatasi)
                {
                    MesajGoster(sifreHatasi, hata: true);
                    txtYeniSifre.Focus();
                    return;
                }
                if (yeni != yeni2)
                {
                    MesajGoster("Yeni şifre ve tekrarı eşleşmiyor.", hata: true);
                    txtYeniSifre2.Focus();
                    return;
                }
                degisen = degisen.Append(new Alan("SifreHash", "Şifre", Guvenlik.Ozet(yeni), true) { Eski = kayitliHash }).ToArray();
            }

            if (!Yaz("Musteriler", "MusteriID", degisen)) return;
            kayitliAd = ad;
            kayitliTelefon = tel;
            lblAdGorunen.Text = ad;
            AvatariGuncelle(ad);
            txtEskiSifre.Clear();
            txtYeniSifre.Clear();
            txtYeniSifre2.Clear();

            MesajGoster("Profil bilgileriniz kaydedildi.", hata: false);
        }

        private bool Yaz(string tablo, string idSutun, Alan[] degisen)
        {
            try
            {
                Yazma.Guncelle(tablo, idSutun, Oturum.Id, degisen);
            }
            catch (InvalidOperationException hata)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(hata), "Profilim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            foreach (var alan in degisen.Where(a => acilis.Table.Columns.Contains(a.Sutun)))
                acilis[alan.Sutun] = alan.Deger ?? DBNull.Value;
            ilkAlanlar = Alanlar();
            Gezinti.UstBilgiyiYenile();
            return true;
        }

        private void MesajGoster(string metin, bool hata)
        {
            lblMesaj.Tag = hata ? "hata" : "soluk";
            lblMesaj.ForeColor = hata ? Tema.Hata : Tema.Vurgu;
            lblMesaj.Text = metin;
        }
    }
}
