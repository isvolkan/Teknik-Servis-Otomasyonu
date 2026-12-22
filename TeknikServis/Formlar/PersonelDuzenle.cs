using System.Data;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Personel ekle/düzenle diyaloğu. Yeni kayıtta şifre belirlenir, düzenlemede istenirse sıfırlanır.</summary>
    public partial class PersonelDuzenle : Form
    {
        private readonly int? duzenlenenId;
        private string eskiAd, eskiKullanici, eskiTelefon;
        private string eskiFoto;     // kayıtlı dosya adı
        private string yeniFotoYolu; // seçilen, henüz kopyalanmamış dosya
        private Image onizleme;

        /// <summary>Kaydedilen personelin kimliği.</summary>
        public int KullaniciId { get; private set; }

        private DataRow acilis; // düzenlenen kaydın pencere açılırken okunan satırı
        private Alan[] ilkAlanlar;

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
                var r = acilis = t.Rows[0];
                txtAd.Text = eskiAd = (string)r["AdSoyad"];
                txtKullanici.Text = eskiKullanici = (string)r["KullaniciAdi"];
                cmbRol.SelectedIndex = (int)Enum.Parse<Rol>((string)r["Rol"]);
                txtTelefon.Text = eskiTelefon = r["Telefon"] as string ?? "";
                eskiFoto = r["FotoDosya"] as string;
                onizleme = MudurFoto.Yukle(eskiFoto);
                // Müdür kendi rolünü değiştirip yetkisiz kalmasın
                cmbRol.Enabled = duzenlenenId.Value != Oturum.Id;
                ilkAlanlar = Alanlar(eskiFoto);
            }

            // Baş harf ve rol rengi yazdıkça güncellensin
            txtAd.TextChanged += (s, ev) => pnlFoto.Invalidate();
            cmbRol.SelectedIndexChanged += (s, ev) => pnlFoto.Invalidate();
            SifreAlanlariniAyarla();
            Tema.Uygula(this);
        }

        private Alan[] Alanlar(string foto) => new Alan[]
        {
            new("AdSoyad", "Ad soyad", GirdiDenetimi.Temizle(txtAd.Text)), new("KullaniciAdi", "Kullanıcı adı", GirdiDenetimi.Temizle(txtKullanici.Text)),
            new("Rol", "Rol", ((Rol)cmbRol.SelectedIndex).ToString()), new("Telefon", "Telefon", GirdiDenetimi.Temizle(txtTelefon.Text)),
            new("FotoDosya", "Fotoğraf", foto, true)
        };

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
            string ad = GirdiDenetimi.Temizle(txtAd.Text);
            string kullanici = GirdiDenetimi.Temizle(txtKullanici.Text);
            string telefon = GirdiDenetimi.Temizle(txtTelefon.Text);
            bool sifreYazilacak = duzenlenenId == null || chkSifirla.Checked;

            if (ad.Length == 0 || kullanici.Length == 0) { Uyar("Ad soyad ve kullanıcı adı boş olamaz."); return; }
            string girdiHatasi = GirdiDenetimi.AdHatasi(ad, eskiAd) ?? GirdiDenetimi.TelefonHatasi(telefon, eskiTelefon)
                ?? GirdiDenetimi.UzunlukHatasi("Kullanıcı adı", kullanici, GirdiDenetimi.AdSiniri, eskiKullanici)
                ?? (sifreYazilacak ? GirdiDenetimi.SifreHatasi(txtSifre.Text) : null);
            if (girdiHatasi != null) { Uyar(girdiHatasi); return; }
            if (sifreYazilacak && txtSifre.Text != txtSifreTekrar.Text) { Uyar("Şifreler aynı değil."); return; }

            if (kullanici != eskiKullanici && GirdiDenetimi.KullaniciAdiAlindi("Kullanicilar", kullanici, duzenlenenId ?? 0))
            {
                Uyar("Bu kullanıcı adı başka bir personelde kayıtlı.");
                return;
            }

            var yeniRol = (Rol)cmbRol.SelectedIndex;
            IsAktarimi aktarim = null;
            if (duzenlenenId is int id && acilis["Rol"] as string == Rol.Teknisyen.ToString() && yeniRol != Rol.Teknisyen &&
                !IsAktar.Sor(this, id, ad, out aktarim)) return;

            string foto = eskiFoto;
            string kopya = null; // yalnız bu kayıt için kopyalanan dosya (hata olursa silinir)
            if (yeniFotoYolu != null)
            {
                try { foto = kopya = MudurFoto.Kopyala(yeniFotoYolu, "personel"); }
                catch (InvalidOperationException h)
                {
                    Uyar(h.Message);
                    return;
                }
            }

            try
            {
                if (duzenlenenId == null)
                {
                    KullaniciId = (int)Yazma.Ekle(
                        "INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, SifreHash, Rol, Telefon, FotoDosya, TemaKoyu, AktifMi, KayitTarihi) " +
                        "VALUES (@ad, @ka, @s, @r, @t, @f, 0, 1, @kt)",
                        ("@ad", ad), ("@ka", kullanici), ("@s", Guvenlik.Ozet(txtSifre.Text)), ("@r", yeniRol.ToString()),
                        ("@t", telefon), ("@f", foto), ("@kt", Yardimci.VeritabaniTarihi(DateTime.Now)));
                }
                else
                {
                    KullaniciId = duzenlenenId.Value;
                    var degisen = Yazma.Degisen(ilkAlanlar, Alanlar(foto), acilis);
                    if (sifreYazilacak)
                        degisen = degisen.Append(new Alan("SifreHash", "Şifre", Guvenlik.Ozet(txtSifre.Text), true)).ToArray();
                    ServisIslemleri.PersonelGuncelle(KullaniciId, degisen, aktarim);
                }
            }
            catch (Exception h)
            {
                if (kopya != null)
                    try { DosyaIslemleri.Sil(Path.Combine(Veritabani.FotoKlasoru, kopya)); } catch { /* önemsiz */ }
                if (h is not InvalidOperationException) throw;
                Uyar(HataBildirimi.Cevir(h));
                return;
            }

            DialogResult = DialogResult.OK;
        }

        private void Uyar(string mesaj) =>
            MessageBox.Show(this, mesaj, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
