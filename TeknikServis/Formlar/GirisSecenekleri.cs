using TeknikServis.Formlar.Giris;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// İlk ekran: açılışta yalnız 4 kart (Personel girişi, Hızlı sorgu, Üye girişi, Üye ol).
    /// Karta tıklayınca ilgili panel aynı pencerede sağdan kayarak açılır, kart bloğu sola kayar.
    /// Giriş başarılı olursa DialogResult = OK döner ve Oturum doldurulmuş olur (Program.cs AnaForm'u açar).
    /// </summary>
    public partial class GirisSecenekleri : Form
    {
        private enum Durum { Kapali, Aciliyor, Acik, Kapaniyor }

        private Durum durum = Durum.Kapali;
        private IGirisPaneli aktif;      // Acik/Aciliyor/Kapaniyor iken gösterilen panel
        private IGirisPaneli istenen;    // kullanıcının son isteği (null = kapalı olsun); son istek kazanır
        private readonly Dictionary<KartPaneli, IGirisPaneli> kartPanel = new Dictionary<KartPaneli, IGirisPaneli>();
        private readonly Dictionary<IGirisPaneli, KartPaneli> panelKart = new Dictionary<IGirisPaneli, KartPaneli>();
        private readonly UyeOlPaneli uyeOlPaneli = new UyeOlPaneli();
        private readonly IButtonControl eskiAcceptButton;
        private readonly KaymaPaneli kayma;
        private readonly Bitmap logo;   // etikete atanan görsel: kendi başvurumuzdan Dispose edilir
        private readonly Icon simge;    // pencere simgesi (Form.Icon boşsa ortak DefaultIcon döner, ona dokunulmaz)

        public GirisSecenekleri()
        {
            InitializeComponent();

            // İkonlar (yazı tipi makinede hangisi varsa)
            lblLogoIkon.Text = "";
            logo = Logo.Bitmap(LogicalToDeviceUnits(64));
            lblLogoIkon.Image = logo;
            simge = Logo.Simge();
            Icon = simge;
            Disposed += (_, _) => { lblLogoIkon.Image = null; logo.Dispose(); simge.Dispose(); };
            IkonAyarla(lblPersonelIkon, Ikon.Personel);
            IkonAyarla(lblHizliIkon, Ikon.Ara);
            IkonAyarla(lblUyeIkon, Ikon.Uye);
            IkonAyarla(lblUyeOlIkon, Ikon.UyeEkle);

            lblTarih.Text = Yardimci.Tarih(DateTime.Today);

            // Kart ↔ panel eşlemesi
            PanelBagla(kartPersonel, new PersonelGirisPaneli());
            PanelBagla(kartHizli, new HizliSorguPaneli());
            PanelBagla(kartUye, new UyeGirisPaneli());
            PanelBagla(kartUyeOl, uyeOlPaneli);

            // Kartın her yerine tıklanabilsin
            Yardimci.TiklamaBagla(kartPersonel, kartPersonel_Click);
            Yardimci.TiklamaBagla(kartHizli, kartHizli_Click);
            Yardimci.TiklamaBagla(kartUye, kartUye_Click);
            Yardimci.TiklamaBagla(kartUyeOl, kartUyeOl_Click);

            eskiAcceptButton = AcceptButton;
            kayma = new KaymaPaneli(this);
            kayma.Tiklandi += KaymaTiklandi;
            Tema.Uygula(this);
            Yerlestir();
        }

        private void PanelBagla(KartPaneli kart, IGirisPaneli panel)
        {
            var kontrol = (Control)panel;
            kontrol.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            kontrol.Visible = false;
            kontrol.TabIndex = 4;
            Controls.Add(kontrol);
            panel.GirisBasarili += Panel_GirisBasarili;
            panel.KapatIstendi += Panel_KapatIstendi;
            kartPanel[kart] = panel;
            panelKart[panel] = kart;
        }

        private static void IkonAyarla(Label etiket, string ikon)
        {
            etiket.Font = Tema.IkonFontu(30F);
            etiket.Text = ikon;
        }

        // ---- Yerleşim ----

        private Rectangle Bolge => new Rectangle(0, pnlSerit.Bottom, ClientSize.Width, pnlDurum.Top - pnlSerit.Bottom);

        private int PanelGenisligi => ((Control)panelKart.Keys.First()).Width;

        /// <summary>Kart bloğunun sol kenarı: kapalıyken ekranın ortasında, panel açıkken kalan sol yarının ortasında.</summary>
        private int BlokX(bool panelAcik)
        {
            int alan = ClientSize.Width - (panelAcik ? PanelGenisligi : 0);
            return Math.Max(0, (alan - pnlBlok.Width) / 2);
        }

        private void Yerlestir()
        {
            var bolge = Bolge;
            pnlBlok.Location = new Point(BlokX(durum == Durum.Acik), bolge.Top + Math.Max(0, (bolge.Height - pnlBlok.Height) / 2));
            foreach (var p in panelKart.Keys)
            {
                var c = (Control)p;
                c.Height = bolge.Height;
                c.Top = bolge.Top;
                c.Left = (durum == Durum.Acik && p == aktif) ? ClientSize.Width - c.Width : ClientSize.Width;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Yerlestir();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (kayma != null && !kayma.Calisiyor) Yerlestir();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            kayma.Dispose();
            base.OnFormClosed(e);
        }

        // ---- Kart tıklamaları ----

        private void kartPersonel_Click(object sender, EventArgs e) => KartTiklandi(kartPersonel);
        private void kartHizli_Click(object sender, EventArgs e) => KartTiklandi(kartHizli);
        private void kartUye_Click(object sender, EventArgs e) => KartTiklandi(kartUye);
        private void kartUyeOl_Click(object sender, EventArgs e) => KartTiklandi(kartUyeOl);

        /// <summary>Kayma sırasında kaplamaya gelen tıklama: çizilen kart bloğundaki karta eşlenir, "son istek kazanır".</summary>
        private void KaymaTiklandi(Point p)
        {
            var b = kayma.BlokKonumu;
            var yerel = new Point(p.X - b.X, p.Y - b.Y);
            foreach (Control c in pnlBlok.Controls)
            {
                if (c is KartPaneli kart && kart.Bounds.Contains(yerel))
                {
                    KartTiklandi(kart);
                    return;
                }
            }
        }

        private void KartTiklandi(KartPaneli kart)
        {
            var panel = kartPanel[kart];
            istenen = istenen == panel ? null : panel;   // aynı karta tekrar tıklamak kapatır
            Uzlas();
        }

        private void Panel_KapatIstendi(object sender, EventArgs e)
        {
            istenen = null;
            Uzlas();
        }

        private void Panel_GirisBasarili(object sender, GirisSonucuEventArgs e)
        {
            if (e.AnaFormaGecilsin)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            // Üye ol: eski akış — bilgi mesajı, giriş ekranı açık kalır
            MessageBox.Show(this, "Hesabınız oluşturuldu. Üye girişi ile giriş yapabilirsiniz.",
                            "Üye ol", MessageBoxButtons.OK, MessageBoxIcon.Information);
            uyeOlPaneli.Sifirla();
            istenen = null;
            Uzlas();
        }

        // ---- Durum makinesi ----

        /// <summary>İstenen durumla gerçek durumu eşitler; animasyon sürerken bekler, bitince yeniden çağrılır.</summary>
        private void Uzlas()
        {
            if (durum == Durum.Aciliyor || durum == Durum.Kapaniyor) return;

            if (durum == Durum.Kapali)
            {
                if (istenen != null) Ac(istenen);
            }
            else if (istenen == null)
            {
                Kapat();
            }
            else if (istenen != aktif)
            {
                Degistir(istenen);
            }
        }

        private void Ac(IGirisPaneli panel)
        {
            durum = Durum.Aciliyor;
            aktif = panel;
            Isaretle(panelKart[panel], true);

            var c = (Control)panel;
            var bolge = Bolge;
            c.SetBounds(ClientSize.Width, bolge.Top, c.Width, bolge.Height);   // resim için ekran dışında göster
            c.Visible = true;
            c.PerformLayout();

            kayma.Oynat(bolge, pnlBlok, BlokX(false), BlokX(true), c, true, BackColor,
                gercek: () =>
                {
                    pnlBlok.Left = BlokX(true);
                    c.Left = ClientSize.Width - c.Width;
                    c.BringToFront();
                    durum = Durum.Acik;
                    AcceptButton = panel.VarsayilanDugme;
                },
                sonra: () =>
                {
                    panel.PaneleGirildi();
                    Uzlas();
                });
        }

        private void Kapat()
        {
            durum = Durum.Kapaniyor;
            var panel = aktif;
            var kart = panelKart[panel];
            var c = (Control)panel;
            AcceptButton = eskiAcceptButton;
            Isaretle(kart, false);
            kart.Focus();

            kayma.Oynat(Bolge, pnlBlok, BlokX(false), BlokX(true), c, false, BackColor,
                gercek: () =>
                {
                    panel.PaneldenCikildi();
                    c.Visible = false;
                    c.Left = ClientSize.Width;
                    pnlBlok.Left = BlokX(false);
                    aktif = null;
                    durum = Durum.Kapali;
                },
                sonra: () =>
                {
                    kart.Focus();   // odak tıklanan karta döner
                    Uzlas();
                });
        }

        /// <summary>Panel açıkken başka karta geçiş: kayma yok, yalnız içerik değişir.</summary>
        private void Degistir(IGirisPaneli yeni)
        {
            var eski = aktif;
            var eskiC = (Control)eski;
            var yeniC = (Control)yeni;

            AcceptButton = eskiAcceptButton;
            eski.PaneldenCikildi();
            Isaretle(panelKart[eski], false);

            CizimiDondur(true);
            SuspendLayout();
            eskiC.Visible = false;
            eskiC.Left = ClientSize.Width;
            yeniC.SetBounds(ClientSize.Width - yeniC.Width, Bolge.Top, yeniC.Width, Bolge.Height);
            yeniC.Visible = true;
            yeniC.BringToFront();
            aktif = yeni;
            Isaretle(panelKart[yeni], true);
            AcceptButton = yeni.VarsayilanDugme;
            ResumeLayout(true);

            CizimiDondur(false);   // tek seferde, yarım kare kalmadan çiz
            yeni.PaneleGirildi();
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr h, IntPtr rect, IntPtr rgn, uint flags);

        /// <summary>Geçiş boyunca çizimi dondurur; açarken tüm alt kontrolleri birlikte yeniden boyar.</summary>
        private void CizimiDondur(bool dondur)
        {
            if (!IsHandleCreated) return;
            const int WM_SETREDRAW = 0x000B;
            SendMessage(Handle, WM_SETREDRAW, dondur ? IntPtr.Zero : (IntPtr)1, IntPtr.Zero);
            if (!dondur)
            {
                // INVALIDATE | ERASE | ALLCHILDREN | UPDATENOW
                RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, 0x0001 | 0x0004 | 0x0080 | 0x0100);
            }
        }

        /// <summary>Seçili kartın üst çizgisi kalınlaşır; kart ayrıca vurgu kenarlığı ve açık zemin alır.</summary>
        private static void Isaretle(KartPaneli kart, bool secili)
        {
            kart.Secili = secili;
            foreach (Control alt in kart.Controls)
            {
                if (alt is Panel serit && (serit.Tag as string) == "serit")
                    serit.Height = secili ? 8 : 4;
            }
        }

        // ---- Klavye ----

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && durum != Durum.Kapali)
            {
                istenen = null;
                Uzlas();
                return true;
            }

            // Odaktaki kart Enter ile açılır (panel açıkken AcceptButton panelin düğmesine bağlı olduğundan burada yakalanır)
            if (keyData == Keys.Enter && ActiveControl is KartPaneli kart)
            {
                kart.Etkinlestir();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
