using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Personel ekle/düzenle diyaloğu. Yeni kayıtta şifre belirlenir, düzenlemede istenirse sıfırlanır.</summary>
    public partial class PersonelDuzenle : Form
    {
        private readonly int? duzenlenenId;
        private string eskiFoto;     // kayıtlı dosya adı
        private string yeniFotoYolu; // seçilen, henüz kopyalanmamış dosya
        private Image onizleme;

        /// <summary>Kaydedilen personelin kimliği.</summary>
        public int KullaniciId { get; private set; }

        public PersonelDuzenle() : this(null) { }

        public PersonelDuzenle(int? kullaniciId)
        {
            duzenlenenId = kullaniciId;
            InitializeComponent();
        }

        private void PersonelDuzenle_Load(object sender, EventArgs e)
        {
            Text = duzenlenenId == null ? "Yeni personel" : "Personel düzenle";
            cmbRol.SelectedIndex = 0;

            if (duzenlenenId == null)
            {
                chkSifirla.Visible = false;
            }
            else
            {
                var t = Veritabani.Tablo(
                    "SELECT AdSoyad, KullaniciAdi, Rol, Telefon, FotoDosya FROM Kullanicilar WHERE KullaniciID = @id",
                    ("@id", duzenlenenId.Value));
                if (t.Rows.Count == 0)
                {
                    MessageBox.Show("Personel kaydı bulunamadı.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    return;
                }
                var r = t.Rows[0];
                txtAd.Text = (string)r["AdSoyad"];
                txtKullanici.Text = (string)r["KullaniciAdi"];
                cmbRol.SelectedIndex = (int)Enum.Parse<Rol>((string)r["Rol"]);
                txtTelefon.Text = r["Telefon"] as string ?? "";
                eskiFoto = r["FotoDosya"] as string;
                onizleme = MudurFoto.Yukle(eskiFoto);
                // Müdür kendi rolünü değiştirip yetkisiz kalmasın
                cmbRol.Enabled = duzenlenenId.Value != Oturum.Id;
            }

            // Baş harf ve rol rengi yazdıkça güncellensin
            txtAd.TextChanged += (s, ev) => pnlFoto.Invalidate();
            cmbRol.SelectedIndexChanged += (s, ev) => pnlFoto.Invalidate();
            SifreAlanlariniAyarla();
            Tema.Uygula(this);
        }

        private void SifreAlanlariniAyarla()
        {
            bool acik = duzenlenenId == null || chkSifirla.Checked;
            txtSifre.Enabled = acik;
            txtSifreTekrar.Enabled = acik;
            if (!acik)
            {
                txtSifre.Clear();
                txtSifreTekrar.Clear();
            }
        }

        private void chkSifirla_CheckedChanged(object sender, EventArgs e) => SifreAlanlariniAyarla();

        private void pnlFoto_Paint(object sender, PaintEventArgs e)
        {
            var rol = (Rol)Math.Max(0, cmbRol.SelectedIndex);
            MudurFoto.DaireCiz(e.Graphics, onizleme, txtAd.Text, Tema.RolRengi(rol),
                               new Rectangle(1, 1, pnlFoto.Width - 3, pnlFoto.Height - 3));
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            string yol = MudurFoto.Sec(this);
            if (yol == null) return;
            yeniFotoYolu = yol;
            onizleme?.Dispose();
            onizleme = MudurFoto.Oku(yol);
            pnlFoto.Invalidate();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string kullanici = txtKullanici.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            bool sifreYazilacak = duzenlenenId == null || chkSifirla.Checked;

            if (ad.Length == 0 || kullanici.Length == 0) { Uyar("Ad soyad ve kullanıcı adı boş olamaz."); return; }
            if (sifreYazilacak && txtSifre.Text.Length < 4) { Uyar("Şifre en az 4 karakter olmalı."); return; }
            if (sifreYazilacak && txtSifre.Text != txtSifreTekrar.Text) { Uyar("Şifreler aynı değil."); return; }

            long ayni = Convert.ToInt64(Veritabani.Deger(
                "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ka COLLATE NOCASE AND KullaniciID <> @id",
                ("@ka", kullanici), ("@id", duzenlenenId ?? 0)));
            if (ayni > 0) { Uyar("Bu kullanıcı adı başka bir personelde kayıtlı."); return; }

            string foto = eskiFoto;
            if (yeniFotoYolu != null)
            {
                try { foto = MudurFoto.Kopyala(yeniFotoYolu, "personel"); }
                catch (Exception h) when (h is IOException or UnauthorizedAccessException)
                {
                    Uyar("Fotoğraf kopyalanamadı: " + h.Message);
                    return;
                }
            }

            string rol = ((Rol)cmbRol.SelectedIndex).ToString();
            if (duzenlenenId == null)
            {
                KullaniciId = (int)Veritabani.Ekle(
                    "INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, SifreHash, Rol, Telefon, FotoDosya, TemaKoyu, AktifMi, KayitTarihi) " +
                    "VALUES (@ad, @ka, @s, @r, @t, @f, 0, 1, @kt)",
                    ("@ad", ad), ("@ka", kullanici), ("@s", Guvenlik.Ozet(txtSifre.Text)), ("@r", rol),
                    ("@t", telefon), ("@f", foto), ("@kt", Yardimci.VeritabaniTarihi(DateTime.Now)));
            }
            else
            {
                KullaniciId = duzenlenenId.Value;
                Veritabani.Calistir(
                    "UPDATE Kullanicilar SET AdSoyad = @ad, KullaniciAdi = @ka, Rol = @r, Telefon = @t, FotoDosya = @f " +
                    "WHERE KullaniciID = @id",
                    ("@ad", ad), ("@ka", kullanici), ("@r", rol), ("@t", telefon), ("@f", foto), ("@id", KullaniciId));
                if (sifreYazilacak)
                    Veritabani.Calistir("UPDATE Kullanicilar SET SifreHash = @s WHERE KullaniciID = @id",
                                        ("@s", Guvenlik.Ozet(txtSifre.Text)), ("@id", KullaniciId));
            }

            DialogResult = DialogResult.OK;
        }

        private void Uyar(string mesaj) =>
            MessageBox.Show(this, mesaj, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
