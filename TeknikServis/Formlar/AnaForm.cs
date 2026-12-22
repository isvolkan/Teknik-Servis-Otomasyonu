using System.Runtime.InteropServices;
using TeknikServis.Ekranlar;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Ana pencere: solda role göre menü, sağda seçilen ekran (UserControl).
    /// Yeni pencere açılmaz; menüye tıklayınca içerik paneli değişir.
    /// </summary>
    public partial class AnaForm : Form
    {
        /// <summary>Menüdeki bir öğe: başlık, ikon ve ekranı oluşturan metot.</summary>
        public record MenuOgesi(string Baslik, string Ikon, Func<UserControl> Olustur);

        /// <summary>Çıkış düğmesiyle kapandıysa true (giriş ekranına dönülür).</summary>
        public bool CikisYapildi { get; private set; }

        /// <summary>O an açık olan ana pencere (Gezinti bunu kullanır); yoksa null.</summary>
        internal static AnaForm Aktif { get; private set; }

        // Menü yazı tipleri bir kez oluşturulur, her boyamada yeniden kullanılır
        private static readonly Font MenuFontu = new Font("Segoe UI", 10.5F);
        private static readonly Font MenuFontuKalin = new Font("Segoe UI", 10.5F, FontStyle.Bold);

        private readonly Dictionary<Button, MenuOgesi> menuDugmeleri = new();
        private Button seciliDugme;
        private Func<UserControl> ekranOlustur; // Yenile için: açık ekranı yeniden üretir
        private readonly Icon simge = Logo.Simge(); // Form.Icon boşsa ortak DefaultIcon döner, ona dokunulmaz
        private int okunmamisBildirim;          // üye müşterinin menü rozeti
        // Bildirim, ekran değişmeden de doğabilir (ör. servis detayında onay): rozet kısa aralıkla tazelenir
        private readonly System.Windows.Forms.Timer rozetZamanlayici = new() { Interval = 2000 };

        public AnaForm()
        {
            InitializeComponent();
            Icon = simge;
            rozetZamanlayici.Tick += (_, _) => RozetiYenile();
            CizimiDurdur.IlkGosterimiBirlestir(this);
            Disposed += (_, _) => { simge.Dispose(); rozetZamanlayici.Dispose(); };
        }

        /// <summary>Menüde vurgulanan öğenin başlığı (test ve durum çubuğu için).</summary>
        public string SeciliMenuBasligi =>
            seciliDugme != null && menuDugmeleri.TryGetValue(seciliDugme, out var oge) ? oge.Baslik : null;

        private void AnaForm_Load(object sender, EventArgs e)
        {
            Aktif = this;

            Tema.Koyu = Oturum.KoyuTema;
            Tema.Vurgu = Tema.RolRengi(Oturum.Rol);

            // Profil alanı (ad ve avatar UstBilgiyiYenile'de doldurulur)
            Yardimci.Yuvarla(lblAvatar);
            lblRol.Text = Oturum.HizliSorguMu ? "Hızlı sorgu" : Oturum.RolAdi(Oturum.Rol);
            lblTarih.Text = DateTime.Today.ToString("dd MMMM yyyy, dddd", new System.Globalization.CultureInfo("tr-TR"));

            // Alt düğmelerin ikonları
            btnTema.Paint += (s, ev) => IkonCiz(btnTema, ev, Tema.Koyu ? Ikon.Gunes : Ikon.Ay);
            btnCikis.Paint += (s, ev) => IkonCiz(btnCikis, ev, Ikon.Cikis);

            MenuyuKur();
            TemayiUygula();
            UstBilgiyiYenile();
            if (!Oturum.PersonelMi && !Oturum.HizliSorguMu) rozetZamanlayici.Start();

            if (flpMenu.Controls.Count > 0)
                EkranAc((Button)flpMenu.Controls[0]);
        }

        /// <summary>Oturumdaki role göre menü öğeleri.</summary>
        public static List<MenuOgesi> MenuOgeleri()
        {
            if (Oturum.HizliSorguMu)
            {
                int id = Oturum.HizliSorguServisID.Value;
                return new() { new("Servis detayı", Ikon.Detay, () => new ServisDetayi(id)) };
            }

            var liste = Oturum.Rol switch
            {
                Rol.Kabul => new List<MenuOgesi>
                {
                    new("Yeni kayıt", Ikon.Ekle, () => new YeniKayit()),
                    new("Servis listesi", Ikon.Liste, () => new ServisListesi()),
                    new("Teslim ve ödeme", Ikon.Odeme, () => new TeslimOdeme()),
                    new("Müşteriler", Ikon.Kisiler, () => new MusteriListesi()),
                },
                Rol.Teknisyen => new List<MenuOgesi>
                {
                    new("İşlerim", Ikon.Is, () => new Islerim()),
                },
                Rol.Depo => new List<MenuOgesi>
                {
                    new("Stok", Ikon.Kutu, () => new Stok()),
                    new("Parça talepleri", Ikon.Talep, () => new ParcaTalepleri()),
                    new("Siparişler", Ikon.Kamyon, () => new Siparisler()),
                },
                Rol.Mudur => new List<MenuOgesi>
                {
                    new("Gösterge paneli", Ikon.Gosterge, () => new GostergePaneli()),
                    new("Tüm kayıtlar", Ikon.Liste, () => new TumKayitlar()),
                    new("Personel", Ikon.Kisiler, () => new PersonelYonetimi()),
                    new("Model kataloğu", Ikon.Katalog, () => new ModelKatalogu()),
                    new("Ayarlar", Ikon.Ayar, () => new AyarlarEkrani()),
                    new("Raporlar", Ikon.Rapor, () => new Raporlar()),
                },
                _ => new List<MenuOgesi> // Üye müşteri
                {
                    new("Cihazlarım", Ikon.Cihaz, () => new Cihazlarim()),
                    new("Bildirimler", Ikon.Zil, () => new BildirimlerEkrani()),
                },
            };
            liste.Add(new("Profilim", Ikon.Profil, () => new Profilim()));
            return liste;
        }

        private void MenuyuKur()
        {
            flpMenu.Controls.Clear();
            menuDugmeleri.Clear();
            foreach (var oge in MenuOgeleri())
            {
                var dugme = new Button
                {
                    Text = oge.Baslik,
                    Size = new Size(240, 46),
                    Margin = Padding.Empty,
                    Padding = new Padding(52, 0, 0, 0),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = MenuFontu,
                    Cursor = Cursors.Hand
                };
                dugme.Click += (s, e) => EkranAc((Button)s);
                dugme.Paint += (s, e) => IkonCiz((Button)s, e, oge.Ikon);
                if (oge.Baslik == "Bildirimler")
                    dugme.Paint += (s, e) => RozetCiz((Button)s, e, okunmamisBildirim);
                menuDugmeleri[dugme] = oge;
                flpMenu.Controls.Add(dugme);
            }
        }

        /// <summary>Menü öğesinin ekranını sağ panelde açar.</summary>
        private void EkranAc(Button dugme)
        {
            var oge = menuDugmeleri[dugme];
            seciliDugme = dugme;
            Goster(oge.Olustur(), oge.Baslik, oge.Olustur);
        }

        /// <summary>Ekranı içerik paneline koyar, öncekini kapatır. Dışarıdan Gezinti ile çağrılır.</summary>
        internal void Goster(UserControl ekran, string baslik, Func<UserControl> yenidenOlustur)
        {
            // Yeni ekran kurulurken çizilmez: eski ekranın parçaları, yarım kutular ve kaydırma çubuğu görünüp kaymasın
            using (new CizimiDurdur(pnlIcerik))
                IcerigiDegistir(ekran);

            ekranOlustur = yenidenOlustur;
            lblEkranBaslik.Text = baslik;

            // Menü dışından (ör. detaydaki "Teslim et") açılan ekranın menüde karşılığı varsa vurgu ona geçer
            var karsilik = menuDugmeleri.FirstOrDefault(m => m.Value.Baslik == baslik).Key;
            if (karsilik != null) seciliDugme = karsilik;
            MenuSeciminiBoya();

            // Başlık ve menü vurgusu içerikle aynı anda değişsin
            pnlUst.Update();
            flpMenu.Update();

            // Odağı taşıyan kontrol eski sayfayla gittiyse klavye boşta kalmasın
            if (ActiveForm == this && !ContainsFocus) seciliDugme?.Focus();
        }

        private void IcerigiDegistir(UserControl ekran)
        {
            var eskiler = pnlIcerik.Controls.Cast<Control>().Where(k => k != ekran).ToList();

            ekran.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(ekran);
            foreach (var eski in eskiler)
            {
                pnlIcerik.Controls.Remove(eski);
                // Çağrı eski ekranın kendi olayından (buton, tablo çift tıklaması) gelmiş olabilir:
                // olay bitmeden Dispose edilmesin diye sıraya alınır.
                if (IsHandleCreated) BeginInvoke(new Action(eski.Dispose));
                else eski.Dispose();
            }

            Tema.Uygula(ekran);
        }

        /// <summary>Açık ekranı aynı başlıkla yeniden oluşturur.</summary>
        internal void EkraniYenile()
        {
            if (ekranOlustur != null)
                Goster(ekranOlustur(), lblEkranBaslik.Text, ekranOlustur);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (Aktif == this) Aktif = null;
            base.OnFormClosed(e);
        }

        /// <summary>Profil adı/avatarı ve okunmamış bildirim rozetini veritabanından tazeler.</summary>
        public void UstBilgiyiYenile()
        {
            string ad = Oturum.Ad, foto = null;
            if (!Oturum.HizliSorguMu)
            {
                var t = Veritabani.Tablo(Oturum.PersonelMi
                        ? "SELECT AdSoyad, FotoDosya FROM Kullanicilar WHERE KullaniciID = @id"
                        : "SELECT AdSoyad, FotoDosya FROM Musteriler WHERE MusteriID = @id",
                    ("@id", Oturum.Id));
                if (t.Rows.Count > 0)
                {
                    ad = t.Rows[0]["AdSoyad"] as string ?? ad;
                    foto = t.Rows[0]["FotoDosya"] as string;
                }
            }

            lblAd.Text = ad;
            Text = "TeknikServis Pro — " + lblRol.Text + " · " + ad;

            var eski = lblAvatar.Image;
            using (var resim = DepoMusteriYardimci.FotoYukle(foto))
                lblAvatar.Image = resim == null ? null : new Bitmap(resim, lblAvatar.Size);
            lblAvatar.Text = lblAvatar.Image == null ? Yardimci.BasHarfler(ad) : "";
            eski?.Dispose();

            RozetiYenile();
        }

        /// <summary>Menüdeki okunmamış bildirim sayısını veritabanından okuyup rozeti yeniden çizer.</summary>
        public void RozetiYenile()
        {
            okunmamisBildirim = Oturum.PersonelMi || Oturum.HizliSorguMu ? 0 : Convert.ToInt32(Veritabani.Deger(
                "SELECT COUNT(*) FROM Bildirimler b JOIN ServisKayitlari s ON s.ServisID = b.ServisID " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID WHERE b.Okundu = 0 AND c.MusteriID = @id",
                ("@id", Oturum.Id)) ?? 0L);
            foreach (var dugme in menuDugmeleri.Keys) dugme.Invalidate();
        }

        /// <summary>Rozetteki sayı.</summary>
        public int OkunmamisBildirim => okunmamisBildirim;

        /// <summary>Menü düğmesinin sağına okunmamış sayısı rozeti çizer.</summary>
        private static void RozetCiz(Button dugme, PaintEventArgs e, int sayi)
        {
            if (sayi <= 0) return;
            int cap = dugme.LogicalToDeviceUnits(22);
            var alan = new Rectangle(dugme.Width - cap - dugme.LogicalToDeviceUnits(16), (dugme.Height - cap) / 2, cap, cap);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var firca = new SolidBrush(Tema.Hata))
                e.Graphics.FillEllipse(firca, alan);
            using var yazi = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, sayi > 99 ? "99" : sayi.ToString(), yazi, alan, Color.White,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        public void TemayiUygula()
        {
            Tema.Uygula(this);
            lblAvatar.BackColor = Tema.Vurgu;
            btnTema.Text = Tema.Koyu ? "Açık tema" : "Koyu tema";
            MenuSeciminiBoya();
            BaslikCubugunuBoya();
        }

        private void MenuSeciminiBoya()
        {
            foreach (var dugme in menuDugmeleri.Keys)
            {
                bool secili = dugme == seciliDugme;
                dugme.FlatStyle = FlatStyle.Flat;
                dugme.FlatAppearance.BorderSize = 0;
                dugme.FlatAppearance.MouseOverBackColor = secili ? Tema.Vurgu : Tema.MenuCizgi;
                dugme.BackColor = secili ? Tema.Vurgu : Tema.Menu;
                dugme.ForeColor = secili ? Color.White : Tema.MenuYazi;
                dugme.Font = secili ? MenuFontuKalin : MenuFontu;
            }
        }

        /// <summary>Düğmenin solunda ikon karakterini çizer.</summary>
        private static void IkonCiz(Button dugme, PaintEventArgs e, string ikon)
        {
            using var yaziTipi = Tema.IkonFontu(13F);
            var alan = new Rectangle(14, 0, 28, dugme.Height);
            TextRenderer.DrawText(e.Graphics, ikon, yaziTipi, alan, dugme.ForeColor,
                                  TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        /// <summary>Ay/güneş: temayı anında değiştirir ve tercihi kaydeder.</summary>
        private void btnTema_Click(object sender, EventArgs e)
        {
            Tema.Koyu = !Tema.Koyu;
            Oturum.KoyuTema = Tema.Koyu;
            TemayiUygula();
            Refresh();

            if (Oturum.HizliSorguMu) return; // hesabı yok, kaydedilmez
            string sql = Oturum.PersonelMi
                ? "UPDATE Kullanicilar SET TemaKoyu = @k WHERE KullaniciID = @id"
                : "UPDATE Musteriler SET TemaKoyu = @k WHERE MusteriID = @id";
            try
            {
                Yazma.Calistir(sql, ("@k", Tema.Koyu ? 1 : 0), ("@id", Oturum.Id));
            }
            catch (InvalidOperationException hata)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(hata), "Tema", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            CikisYapildi = true;
            Close();
        }

        // Koyu temada Windows başlık çubuğunu da koyu yapar (Windows 10 20H1+ / 11)
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int deger, int boyut);

        private void BaslikCubugunuBoya()
        {
            try
            {
                int koyu = Tema.Koyu ? 1 : 0;
                DwmSetWindowAttribute(Handle, 20, ref koyu, sizeof(int));
            }
            catch (DllNotFoundException) { /* eski Windows: önemli değil */ }
        }
    }
}
