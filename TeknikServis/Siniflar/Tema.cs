using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Tüm renkler buradan gelir. Ekranlar renk yazmaz; Tema.Uygula(this) çağırır.
    ///
    /// Kontrollerin Tag değeriyle özel görünüm seçilir:
    ///   "menu"   : sol menü paneli (ve içindekiler)
    ///   "bar"    : üst başlık şeridi
    ///   "serit"  : rol renginde ince şerit
    ///   "yuzey"  : kart / kutu zemini
    ///   "vurgu"  : ana buton (rol renginde)
    ///   "soluk"  : ikincil (gri) yazı
    ///   "ikon"   : ikon yazısı (vurgu renginde)
    ///   "sabit"  : Uygula bu kontrolü ve içini değiştirmez
    /// </summary>
    public static class Tema
    {
        public static bool Koyu { get; set; }

        // Ana vurgu rengi: girişte nötr mavi, girişten sonra rol rengi
        public static Color Vurgu { get; set; } = Renk("#2563EB");

        // ---- Palet (açık = A, koyu = C) ----
        public static Color Bar => Koyu ? Renk("#020617") : Color.White;
        public static Color BarYazi => Koyu ? Renk("#E2E8F0") : Renk("#111827");
        public static Color Menu => Koyu ? Renk("#0B1120") : Renk("#1E293B");
        public static Color MenuYazi => Renk("#CBD5E1");
        public static Color MenuCizgi => Renk("#334155");
        public static Color MenuSeciliKenar => Renk("#93C5FD");
        public static Color Zemin => Koyu ? Renk("#0F172A") : Renk("#F3F4F6");
        public static Color Yuzey => Koyu ? Renk("#1E293B") : Color.White;
        public static Color Yazi => Koyu ? Renk("#E2E8F0") : Renk("#111827");
        public static Color Soluk => Koyu ? Renk("#94A3B8") : Renk("#6B7280");
        public static Color Cizgi => Koyu ? Renk("#334155") : Renk("#D1D5DB");
        public static Color TabloBaslik => Koyu ? Renk("#273449") : Renk("#F9FAFB");
        public static Color TabloBaslikYazi => Koyu ? Renk("#CBD5E1") : Renk("#374151");
        public static Color SeciliSatir => Koyu ? Renk("#1E3A6E") : Renk("#DBEAFE");
        public static Color YerTutucuZemin => Koyu ? Renk("#273449") : Renk("#F3F4F6");
        public static Color KritikZemin => Koyu ? Renk("#450A0A") : Renk("#FEE2E2");
        public static Color KritikYazi => Koyu ? Renk("#FECACA") : Renk("#991B1B");
        public static Color YeterliZemin => Koyu ? Renk("#14532D") : Renk("#DCFCE7");
        public static Color YeterliYazi => Koyu ? Renk("#BBF7D0") : Renk("#166534");
        public static Color UyariZemin => Koyu ? Renk("#422006") : Renk("#FEF3C7");
        public static Color UyariKenar => Koyu ? Renk("#D97706") : Renk("#F59E0B");
        public static Color UyariYazi => Koyu ? Renk("#FEF08A") : Renk("#78350F");
        public static Color Hata => Koyu ? Renk("#F87171") : Renk("#B91C1C");

        // ---- Yazı tipleri ----
        public static readonly Font YaziTipi = new Font("Segoe UI", 10F);
        public static readonly string IkonYaziTipiAdi = IkonFontuBul();

        public static Font IkonFontu(float boyut) => new Font(IkonYaziTipiAdi, boyut);

        // ---- Rol renkleri ----
        public static Color RolRengi(Rol rol) => rol switch
        {
            Rol.Kabul => Renk("#2563EB"),
            Rol.Teknisyen => Renk("#EA580C"),
            Rol.Depo => Renk("#16A34A"),
            Rol.Mudur => Renk("#7C3AED"),
            _ => Renk("#0D9488")
        };

        // ---- Durum etiket renkleri (zemin, yazı) ----
        public static (Color zemin, Color yazi) DurumRengi(string durum) => durum?.Split('\n')[0].Replace(Durumlar.IadeEki, "") switch
        {
            Durumlar.KabulEdildi => (Renk("#E5E7EB"), Renk("#374151")),
            Durumlar.OnKontrol => (Renk("#E0F2FE"), Renk("#0369A1")),
            Durumlar.TeklifBekliyor => (Renk("#FEF08A"), Renk("#713F12")),
            Durumlar.Tamirde => (Renk("#2563EB"), Color.White),
            Durumlar.ParcaBekliyor => (Renk("#FCD34D"), Renk("#78350F")),
            Durumlar.SonKontrol => (Renk("#EDE9FE"), Renk("#6D28D9")),
            Durumlar.TeslimeHazir => (Renk("#DCFCE7"), Renk("#166534")),
            Durumlar.TeslimEdildi => (Renk("#166534"), Color.White),
            Durumlar.IadeEdildi => (Renk("#FEE2E2"), Renk("#B91C1C")),
            _ => (Yuzey, Yazi)
        };

        public static Color Renk(string hex) => ColorTranslator.FromHtml(hex);

        /// <summary>Kontrolü ve içindeki tüm kontrolleri o anki temaya göre boyar.</summary>
        public static void Uygula(Control kontrol)
        {
            Uygula(kontrol, menuIcinde: false);
        }

        private static void Uygula(Control k, bool menuIcinde)
        {
            string etiket = k.Tag as string ?? "";
            if (etiket == "sabit") return;
            if (etiket == "menu") menuIcinde = true;
            KaydirmaCubuguTemasi(k);

            if (menuIcinde)
                MenuKontrolu(k, etiket);
            else
                IcerikKontrolu(k, etiket);

            foreach (Control alt in k.Controls)
                Uygula(alt, menuIcinde);
        }

        private static void MenuKontrolu(Control k, string etiket)
        {
            switch (k)
            {
                case Button b:
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderSize = 0;
                    b.FlatAppearance.MouseOverBackColor = MenuCizgi;
                    b.BackColor = Menu;
                    b.ForeColor = MenuYazi;
                    break;
                case Label l:
                    l.BackColor = Color.Transparent;
                    l.ForeColor = etiket == "soluk" ? Renk("#94A3B8") : MenuYazi;
                    break;
                default:
                    k.BackColor = etiket == "serit" ? MenuCizgi : Menu;
                    k.ForeColor = MenuYazi;
                    break;
            }
        }

        // ---- Kaydırma çubukları: koyu temada Windows'un koyu çubuğu (Windows 10 1809+ / 11) ----
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        private static void KaydirmaCubuguTemasi(Control k)
        {
            bool kaydirir = k is ScrollBar or ListBox or DataGridView or TextBox { Multiline: true } || k is ScrollableControl { AutoScroll: true };
            if (!kaydirir) return;
            if (k.IsHandleCreated) KaydirmaTemasiYaz(k);
            k.HandleCreated -= KaydirmaHandleOlustu;
            k.HandleCreated += KaydirmaHandleOlustu;
        }

        private static void KaydirmaHandleOlustu(object sender, EventArgs e) => KaydirmaTemasiYaz((Control)sender);

        private static void KaydirmaTemasiYaz(Control k)
        {
            try { SetWindowTheme(k.Handle, Koyu ? "DarkMode_Explorer" : k is TextBox ? null : "Explorer", null); }
            catch (DllNotFoundException) { /* eski Windows: varsayılan çubuk kalır */ }
            catch (EntryPointNotFoundException) { }
        }

        private static void ButonDurumuDegisti(object sender, EventArgs e) => ButonBoya((Button)sender);

        /// <summary>İçerik butonunu etiketine ve etkin olup olmamasına göre boyar; devre dışı buton soluk görünür.</summary>
        private static void ButonBoya(Button b)
        {
            bool vurgu = (b.Tag as string) == "vurgu";
            if (!b.Enabled)
            {
                b.BackColor = vurgu ? Karistir(Vurgu, Zemin, 0.6f) : Zemin;
                b.ForeColor = Soluk;
                b.FlatAppearance.BorderSize = vurgu ? 0 : 1;
                b.FlatAppearance.BorderColor = Cizgi;
            }
            else if (vurgu)
            {
                b.BackColor = Vurgu;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Vurgu, 0.05f);
            }
            else
            {
                b.BackColor = Yuzey;
                b.ForeColor = Yazi;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Cizgi;
                b.FlatAppearance.MouseOverBackColor = SeciliSatir;
            }
        }

        // Düz butonun kapalı yazısını WinForms kendi rengiyle çizer; koyu zeminde okunmadığı için üstüne yazılır
        private static void KapaliButonCiz(object sender, PaintEventArgs e)
        {
            var b = (Button)sender;
            if (b.Enabled || !Koyu) return;
            var alan = Rectangle.Inflate(b.ClientRectangle, -2, -2);
            using (var zemin = new SolidBrush(b.BackColor)) e.Graphics.FillRectangle(zemin, alan);
            TextRenderer.DrawText(e.Graphics, b.Text, b.Font, alan, Karistir(Yazi, b.BackColor, 0.3f),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        // ---- Açılır kutular: Windows koyu temayı bilmediği için koyuda kutuyu biz çizeriz ----
        private static readonly ConditionalWeakTable<ComboBox, KoyuKutu> koyuKutular = new();

        private static void KutuUygula(ComboBox c)
        {
            c.FlatStyle = FlatStyle.Flat;
            koyuKutular.GetValue(c, k => new KoyuKutu(k));
            c.Invalidate(true);
        }

        /// <summary>Açılır kutunun pencere iletilerini dinler; koyu temada çerçeveyi, oku ve seçili metni çizer.</summary>
        private sealed class KoyuKutu : NativeWindow
        {
            private const int WM_SETFOCUS = 0x7, WM_KILLFOCUS = 0x8, WM_ENABLE = 0xA, WM_PAINT = 0xF,
                WM_CTLCOLORSTATIC = 0x138, CB_SETCURSEL = 0x14E, WM_PRINTCLIENT = 0x318;

            [DllImport("user32.dll")] private static extern bool ValidateRect(IntPtr hwnd, IntPtr rect);
            [DllImport("gdi32.dll")] private static extern int SetBkColor(IntPtr dc, int renk);
            [DllImport("gdi32.dll")] private static extern int SetDCBrushColor(IntPtr dc, int renk);
            [DllImport("gdi32.dll")] private static extern IntPtr GetStockObject(int no);

            private readonly ComboBox kutu;

            public KoyuKutu(ComboBox kutu)
            {
                this.kutu = kutu;
                if (kutu.IsHandleCreated) AssignHandle(kutu.Handle);
                kutu.HandleCreated += (s, e) => AssignHandle(kutu.Handle);
                kutu.HandleDestroyed += (s, e) => ReleaseHandle();
            }

            protected override void WndProc(ref Message m)
            {
                if (!Koyu) { base.WndProc(ref m); return; }
                bool liste = kutu.DropDownStyle == ComboBoxStyle.DropDownList;
                switch (m.Msg)
                {
                    case WM_PAINT when m.WParam == IntPtr.Zero:
                        if (!liste) base.WndProc(ref m);
                        using (var g = Graphics.FromHwnd(Handle)) Ciz(g, liste);
                        if (liste) ValidateRect(Handle, IntPtr.Zero);
                        break;
                    case WM_PAINT or WM_PRINTCLIENT:
                        base.WndProc(ref m);
                        using (var g = Graphics.FromHdc(m.WParam)) Ciz(g, liste);
                        break;
                    case WM_CTLCOLORSTATIC:
                        // Kapalı, yazılabilir kutunun metin alanı
                        base.WndProc(ref m);
                        SetBkColor(m.WParam, ColorTranslator.ToWin32(Zemin));
                        SetDCBrushColor(m.WParam, ColorTranslator.ToWin32(Zemin));
                        m.Result = GetStockObject(18); // DC_BRUSH
                        break;
                    case WM_SETFOCUS or WM_KILLFOCUS or WM_ENABLE or CB_SETCURSEL:
                        // Windows bu iletilerde metni WM_PAINT beklemeden kendi rengiyle çizer
                        base.WndProc(ref m);
                        kutu.Invalidate();
                        break;
                    default:
                        base.WndProc(ref m);
                        break;
                }
            }

            private void Ciz(Graphics g, bool liste)
            {
                var alan = kutu.ClientRectangle;
                int okEni = SystemInformation.VerticalScrollBarWidth;
                var ok = new Rectangle(alan.Right - okEni - 1, 1, okEni, alan.Height - 2);
                Color zemin = kutu.Enabled ? Yuzey : Zemin, yazi = kutu.Enabled ? Yazi : Soluk;

                using (var f = new SolidBrush(zemin)) g.FillRectangle(f, alan);
                using (var kalem = new Pen(kutu.Focused ? Vurgu : Cizgi)) g.DrawRectangle(kalem, 0, 0, alan.Width - 1, alan.Height - 1);

                int x = ok.Left + ok.Width / 2, y = ok.Top + ok.Height / 2;
                using (var f = new SolidBrush(yazi)) g.FillPolygon(f, new[] { new Point(x - 4, y - 2), new Point(x + 5, y - 2), new Point(x, y + 3) });

                if (liste)
                    TextRenderer.DrawText(g, kutu.Text, kutu.Font, new Rectangle(2, 0, ok.Left - 2, alan.Height), yazi,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }
        }

        /// <summary>a rengini oran kadar b'ye yaklaştırır (0 = a, 1 = b).</summary>
        private static Color Karistir(Color a, Color b, float oran) => Color.FromArgb(
            (int)(a.R + (b.R - a.R) * oran), (int)(a.G + (b.G - a.G) * oran), (int)(a.B + (b.B - a.B) * oran));

        private static void IcerikKontrolu(Control k, string etiket)
        {
            switch (k)
            {
                case Button b:
                    b.FlatStyle = FlatStyle.Flat;
                    ButonBoya(b);
                    // Düz (flat) butonda WinForms devre dışı hâli zemine yansıtmaz; Enabled değişince yeniden boya
                    b.EnabledChanged -= ButonDurumuDegisti;
                    b.EnabledChanged += ButonDurumuDegisti;
                    b.Paint -= KapaliButonCiz;
                    b.Paint += KapaliButonCiz;
                    break;
                case LinkLabel baglanti:
                    baglanti.BackColor = Color.Transparent;
                    baglanti.LinkColor = baglanti.ActiveLinkColor = Koyu ? MenuSeciliKenar : Vurgu;
                    break;
                case Label l:
                    l.BackColor = Color.Transparent;
                    l.ForeColor = etiket switch
                    {
                        "soluk" => Soluk,
                        "ikon" => Vurgu,
                        "hata" => Hata,
                        _ => etiket == "bar" ? BarYazi : Yazi
                    };
                    break;
                case TextBox or ComboBox or ListBox or NumericUpDown or DateTimePicker:
                    k.BackColor = Yuzey;
                    k.ForeColor = Yazi;
                    if (k is TextBox t) t.BorderStyle = BorderStyle.FixedSingle;
                    if (k is ComboBox c) KutuUygula(c);
                    break;
                case CheckBox or RadioButton:
                    k.BackColor = Color.Transparent;
                    k.ForeColor = Yazi;
                    break;
                case DataGridView g:
                    TabloUygula(g);
                    break;
                case ProgressBar:
                    k.ForeColor = Vurgu;
                    break;
                default:
                    k.BackColor = etiket switch
                    {
                        "bar" => Bar,
                        "serit" => Vurgu,
                        "yuzey" => Yuzey,
                        _ => Zemin
                    };
                    k.ForeColor = etiket == "bar" ? BarYazi : Yazi;
                    break;
            }
        }

        /// <summary>DataGridView başlık, satır ve seçili satır renkleri.</summary>
        public static void TabloUygula(DataGridView g)
        {
            g.BackgroundColor = Yuzey;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Cizgi;
            g.EnableHeadersVisualStyles = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.RowHeadersVisible = false;

            g.ColumnHeadersDefaultCellStyle.BackColor = TabloBaslik;
            g.ColumnHeadersDefaultCellStyle.ForeColor = TabloBaslikYazi;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = TabloBaslik;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = TabloBaslikYazi;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);

            g.DefaultCellStyle.BackColor = Yuzey;
            g.DefaultCellStyle.ForeColor = Yazi;
            g.DefaultCellStyle.SelectionBackColor = SeciliSatir;
            g.DefaultCellStyle.SelectionForeColor = Yazi;
            g.AlternatingRowsDefaultCellStyle.BackColor = Yuzey;
            g.Invalidate();
        }

        /// <summary>
        /// Tablodaki durum sütununu renkli etiket gibi gösterir.
        /// Kullanım: Tema.DurumSutunuBoya(dataGridView1, "Durum");
        /// </summary>
        public static void DurumSutunuBoya(DataGridView g, string sutunAdi)
        {
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                if (g.Columns[e.ColumnIndex].Name != sutunAdi &&
                    g.Columns[e.ColumnIndex].DataPropertyName != sutunAdi) return;

                var (zemin, yazi) = DurumRengi(e.Value as string ?? "");
                e.CellStyle.BackColor = zemin;
                e.CellStyle.ForeColor = yazi;
                e.CellStyle.SelectionBackColor = zemin;
                e.CellStyle.SelectionForeColor = yazi;
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            };
        }

        // Windows 11'de Segoe Fluent Icons, yoksa Windows 10'daki Segoe MDL2 Assets
        private static string IkonFontuBul()
        {
            using var yazitipleri = new System.Drawing.Text.InstalledFontCollection();
            bool fluentVar = yazitipleri.Families.Any(f => f.Name == "Segoe Fluent Icons");
            return fluentVar ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";
        }
    }

    /// <summary>Sık kullanılan ikon karakterleri (Segoe Fluent Icons / MDL2 kodları).</summary>
    public static class Ikon
    {
        public const string Personel = "\uE77B";
        public const string Ara = "\uE721";
        public const string Uye = "\uE716";
        public const string UyeEkle = "\uE8FA";
        public const string Arac = "\uE90F";
        public const string Ekle = "\uE710";
        public const string Liste = "\uE8FD";
        public const string Odeme = "\uE8C7";
        public const string Kisiler = "\uE716";
        public const string Profil = "\uE77B";
        public const string Is = "\uE821";
        public const string Kutu = "\uE7B8";
        public const string Talep = "\uE8A5";
        public const string Kamyon = "\uE806";
        public const string Gosterge = "\uE9D2";
        public const string Katalog = "\uE8F1";
        public const string Ayar = "\uE713";
        public const string Rapor = "\uE9F9";
        public const string Cihaz = "\uE8EA";
        public const string Zil = "\uEA8F";
        public const string Detay = "\uE8A7";
        public const string Ay = "\uE708";
        public const string Gunes = "\uE706";
        public const string Cikis = "\uE7E8";
    }
}
