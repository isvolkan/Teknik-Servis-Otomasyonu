using System.Data;
using System.Globalization;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>
    /// Servis detayı: tüm rollerin ortak ekranı. Üstte fiş no ve durum; cihaz/müşteri, ön kontrol, fotoğraflar,
    /// teklifler, parça talepleri, ödemeler ve durum geçmişi. Alttaki butonlar role ve duruma göre değişir.
    /// </summary>
    public partial class ServisDetayi : UserControl
    {
        /// <summary>Gösterilen servis kaydı (Designer'da 0).</summary>
        public int ServisId { get; }

        // Kaydın o anki bilgileri (Yukle doldurur)
        private string durum = "";
        private bool iadeMi;
        private bool atananBenim; // oturumdaki teknisyen bu kayda mı atanmış
        private string fisNo = "";
        private int fotoSayisi;

        // Fotoğraf kutularındaki dosyalar (tıklayınca büyük gösterilir)
        private PictureBox[] fotoKutulari;
        private Label[] fotoYazilari;
        private readonly (string dosya, string aciklama)[] fotolar = new (string, string)[3 * ServisIslemleri.EnFazlaFoto]; // Kabul + Teknisyen + SonKontrol

        // Normal akışın sırası (zaman çizelgesinde henüz gelinmemiş adımları göstermek için)
        private static readonly string[] NormalAkis =
        {
            Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor, Durumlar.Tamirde,
            Durumlar.SonKontrol, Durumlar.TeslimeHazir, Durumlar.TeslimEdildi
        };
        private static readonly string[] IadeAkisi =
        {
            Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor, Durumlar.TeslimeHazir, Durumlar.IadeEdildi
        };

        public ServisDetayi()
        {
            InitializeComponent();
        }

        public ServisDetayi(int servisId) : this()
        {
            ServisId = servisId;
        }

        private void ServisDetayi_Load(object sender, EventArgs e)
        {
            if (DesignMode || ServisId <= 0) return;

            fotoKutulari = new[] { picFoto1, picFoto2, picFoto3, picFoto4, picFoto5, picFoto6, picFoto7, picFoto8,
                                   picFoto9, picFoto10, picFoto11, picFoto12 };
            fotoYazilari = new[] { lblFoto1, lblFoto2, lblFoto3, lblFoto4, lblFoto5, lblFoto6, lblFoto7, lblFoto8,
                                   lblFoto9, lblFoto10, lblFoto11, lblFoto12 };
            foreach (var g in new[] { dgvTeklifler, dgvTalepler, dgvOdemeler })
            {
                Yardimci.TabloBicimle(g);
                g.RowTemplate.Height = 30;
                g.ColumnHeadersHeight = 32;
                g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                g.CellFormatting += Tablo_CellFormatting;
                Yardimci.SatirlariSar(g);
            }
            dgvTalepler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvTalepler.SizeChanged += (s, a) => Yardimci.SutunlariYerlestir(dgvTalepler);
            dgvTeklifler.SelectionChanged += (s, a) => ButonlariAyarla();
            dgvTalepler.SelectionChanged += (s, a) => ButonlariAyarla();
            Disposed += (s, a) => ResimleriBirak();

            try
            {
                Yukle();
            }
            catch (Exception ex)
            {
                lblRolBilgi.Text = "Kayıt yüklenemedi: " + HataBildirimi.Cevir(ex);
            }
        }

        // ================= Yükleme =================

        private void Yukle()
        {
            var t = Veritabani.Tablo(
                "SELECT s.*, c.SeriNo, c.Renk, c.MusteriID, m.Marka, m.ModelAdi, m.FotoDosya AS ModelFoto, tr.TurAdi, " +
                "mu.AdSoyad AS Musteri, mu.Telefon, tk.AdSoyad AS Teknisyen, kb.AdSoyad AS KabulEden " +
                "FROM ServisKayitlari s " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Modeller m ON m.ModelID = c.ModelID " +
                "JOIN CihazTurleri tr ON tr.TurID = m.TurID " +
                "JOIN Musteriler mu ON mu.MusteriID = c.MusteriID " +
                "LEFT JOIN Kullanicilar tk ON tk.KullaniciID = s.TeknisyenID " +
                "LEFT JOIN Kullanicilar kb ON kb.KullaniciID = s.KabulEdenID " +
                "WHERE s.ServisID = @s", ("@s", ServisId));

            if (t.Rows.Count == 0 || !ErisimVar(t.Rows[0]))
            {
                lblFisNo.Text = "";
                lblDurum.Visible = false;
                pnlGovde.Visible = false;
                ButonlariGizle();
                lblRolBilgi.Text = "Kayıt bulunamadı.";
                return;
            }

            DataRow r = t.Rows[0];
            fisNo = r["FisNo"].ToString();
            durum = r["Durum"].ToString();
            iadeMi = Convert.ToInt64(r["IadeMi"]) == 1;
            atananBenim = r["TeknisyenID"] != DBNull.Value && Convert.ToInt32(r["TeknisyenID"]) == Oturum.Id;

            UstBilgi();
            GeriBandiGoster();
            CihazBilgisi(r);
            OnKontrolBilgisi(r);
            FotograflariYukle();
            TeklifleriYukle();
            TalepleriYukle();
            OdemeleriYukle(r);
            GecmisiYukle();
            NotlariYukle();
            ButonlariAyarla();
        }

        /// <summary>Müşteri yalnız kendi cihazını, hızlı sorguda yalnız o fişi görür.</summary>
        private bool ErisimVar(DataRow r)
        {
            if (Oturum.PersonelMi) return true;
            if (Oturum.HizliSorguMu) return Oturum.HizliSorguServisID == ServisId;
            return Convert.ToInt64(r["MusteriID"]) == Oturum.Id;
        }

        private void UstBilgi()
        {
            lblFisNo.Text = fisNo;
            lblFisNo.Left = lblBaslik.Right + 6;
            var (zemin, yazi) = Tema.DurumRengi(durum);
            lblDurum.Text = Durumlar.Metin(durum, iadeMi);
            lblDurum.BackColor = zemin;
            lblDurum.ForeColor = yazi;
            lblDurum.Width = TextRenderer.MeasureText(lblDurum.Text, lblDurum.Font).Width + 24;
            lblDurum.Left = lblFisNo.Right + 12;
        }

        private void CihazBilgisi(DataRow r)
        {
            string renk = Metin(r["Renk"]);
            lblCihaz.Text = $"{r["TurAdi"]} · {r["Marka"]} {r["ModelAdi"]}";
            lblSeri.Text = Metin(r["SeriNo"]) + (renk.Length > 0 ? $" ({renk})" : "");
            lblMusteri.Text = Metin(r["Musteri"]);
            lblTelefon.Text = Metin(r["Telefon"]);
            lblTeknisyen.Text = Bos(Metin(r["Teknisyen"]), "Atanmadı");
            lblKabulEden.Text = Bos(Metin(r["KabulEden"]), "—");

            lblGelis.Text = Yardimci.Tarih(VtTarih(r["GelisTarihi"])) + " · " + KargoIslemleri.GelisMetni(KargoIslemleri.Oku(ServisId));

            if (Convert.ToInt64(r["GarantiKapsaminda"]) == 1)
                lblGaranti.Text = "Garanti kapsamında (ücretsiz)";
            else
                lblGaranti.Text = GarantiBitisMetni(r) ?? "Yok";

            picModel.Image = ServisResimleri.Yukle(Metin(r["ModelFoto"]))
                             ?? ServisResimleri.YerTutucu(116, 116, Ikon.Cihaz, Metin(r["TurAdi"]));
            GarantiGoster(r);
            CihazBilgiYerlestir();
        }

        private static string GarantiBitisMetni(DataRow r) =>
            r["GarantiBitis"] is string bitis && DateTime.TryParse(bitis, CultureInfo.InvariantCulture, DateTimeStyles.None, out var b)
                ? (b.Date >= DateTime.Today ? "Bitiş: " : "Bitti: ") + Yardimci.Tarih(b) : null;

        private void OnKontrolBilgisi(DataRow r)
        {
            lblAriza.Text = Bos(Metin(r["ArizaTanimi"]), "—");
            lblAksesuar.Text = Bos(Metin(r["Aksesuarlar"]), "Yok");
            lblHasar.Text = Bos(Metin(r["GorunurHasar"]), "Yok");
            lblAciliyor.Text = Convert.ToInt64(r["AciliyorMu"]) == 1 ? "Evet" : "Hayır";
            // Ön kontrol notu iç nottur: müşteriye satırı da metni de yok
            lblOnNot.Text = Oturum.PersonelMi ? Bos(Metin(r["OnKontrolNotu"]), "—") : "";
            OnKontrolYerlestir();
            // Uzun metinler kesilirse tamamı ipucunda görünsün
            var ipucu = new ToolTip();
            foreach (var l in new[] { lblAriza, lblAksesuar, lblHasar, lblOnNot, lblCihaz, lblGelis })
                ipucu.SetToolTip(l, l.Text);
            Disposed += (s, e) => ipucu.Dispose();
        }

        private void tlpCihazBilgi_Resize(object sender, EventArgs e) => CihazBilgiYerlestir();

        private string cihazYerlesimi; // son uygulanan düzen: sütun sayısı ve satırların kaç satır metin tuttuğu

        // Değerlerden biri iki sütunlu düzende kesilecekse (dar pencere) bilgiler tek sütunda alt alta dizilir;
        // hücresine yine sığmayan metin (kargo firması ve takip no) sarılır, satırı o kadar uzar
        private void CihazBilgiYerlestir()
        {
            if (fisNo == null) return; // kayıt yüklenmedi
            const float solOran = 0.605F;
            int kalan = tlpCihazBilgi.Right - LogicalToDeviceUnits(144 + 64 + 84); // iki sütunlu düzenin genişliği
            bool Sigar(float en, params Label[] degerler) => degerler.All(l =>
                TextRenderer.MeasureText(l.Text, l.Font).Width + l.Margin.Horizontal <= (int)en);
            bool tekSutun = !Sigar(kalan * solOran, lblCihaz, lblSeri, lblGaranti)
                            || !Sigar(kalan * (1 - solOran), lblMusteri, lblTelefon, lblTeknisyen, lblKabulEden);
            int resim = LogicalToDeviceUnits(tekSutun ? 76 : 116), sag = tlpCihazBilgi.Right;
            int sol = picModel.Left + resim + LogicalToDeviceUnits(12);
            float solEn = tekSutun ? sag - sol - LogicalToDeviceUnits(84) : kalan * solOran;
            int SatirSayisi(Label l, float en)
            {
                int Boy(string metin) => TextRenderer.MeasureText(metin, l.Font, new Size((int)en - l.Margin.Horizontal, 0),
                                                                  TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height;
                return Math.Clamp((int)Math.Ceiling(Boy(l.Text) / (float)Boy("A")), 1, 4);
            }
            var solSatirlar = new[] { lblCihaz, lblSeri, lblGelis, lblGaranti }.OrderBy(l => tlpCihazBilgi.GetRow(l)).Select(l => SatirSayisi(l, solEn));
            var satirlar = (tekSutun ? solSatirlar.Concat(new[] { lblMusteri, lblTelefon, lblTeknisyen, lblKabulEden }.Select(l => SatirSayisi(l, solEn)))
                                     : solSatirlar).ToList();
            string yerlesim = string.Join(",", satirlar);
            if (yerlesim == cihazYerlesimi) return;
            cihazYerlesimi = yerlesim;

            var sagdakiler = new[] { (lblMusteriAd, lblMusteri), (lblTelefonAd, lblTelefon), (lblTeknisyenAd, lblTeknisyen), (lblKabulEdenAd, lblKabulEden) };
            tlpCihazBilgi.SuspendLayout();
            tlpCihazBilgi.RowCount = tekSutun ? 8 : 4;
            tlpCihazBilgi.RowStyles.Clear();
            foreach (int n in satirlar)
                tlpCihazBilgi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F * n / satirlar.Sum()));
            for (int i = 0; i < sagdakiler.Length; i++)
            {
                tlpCihazBilgi.SetCellPosition(sagdakiler[i].Item1, new TableLayoutPanelCellPosition(tekSutun ? 0 : 2, tekSutun ? i + 4 : i));
                tlpCihazBilgi.SetCellPosition(sagdakiler[i].Item2, new TableLayoutPanelCellPosition(tekSutun ? 1 : 3, tekSutun ? i + 4 : i));
            }
            tlpCihazBilgi.ColumnStyles[0].Width = LogicalToDeviceUnits(tekSutun ? 84 : 64);
            tlpCihazBilgi.ColumnStyles[1].Width = tekSutun ? 100F : solOran * 100;
            tlpCihazBilgi.ColumnStyles[2].Width = tekSutun ? 0 : LogicalToDeviceUnits(84);
            tlpCihazBilgi.ColumnStyles[3].Width = tekSutun ? 0 : (1 - solOran) * 100;
            tlpCihazBilgi.Height = LogicalToDeviceUnits((tekSutun ? 24 : 30) * satirlar.Sum());
            pnlCihaz.Height = tlpCihazBilgi.Height + LogicalToDeviceUnits(56);
            picModel.Size = new Size(resim, resim);
            tlpCihazBilgi.ResumeLayout();
            tlpCihazBilgi.SetBounds(sol, 0, sag - sol, 0, BoundsSpecified.X | BoundsSpecified.Width);
        }

        private void TeklifleriYukle()
        {
            dgvTeklifler.DataSource = Veritabani.Tablo(
                "SELECT TeklifID, Secenek AS \"Seçenek\", Aciklama AS \"Açıklama\", Tutar, " +
                $"CASE WHEN GarantiIptali = 1 THEN '{GarantiIptaliMetni}' ELSE Durum END AS \"Yanıt\", " +
                "strftime('%d.%m.%Y', Tarih) AS \"Tarih\" FROM Teklifler WHERE ServisID = @s ORDER BY EkNo, Secenek", ("@s", ServisId));
            Sutunlar(dgvTeklifler, ("TeklifID", 0), ("Açıklama", 100));
            IcerikKadar(dgvTeklifler, "Seçenek", "Tutar", "Yanıt", "Tarih");
            // İptal metni uzundur: içeriği kadar yer alırsa açıklamayı ezer, sarılır
            if (dgvTeklifler.Rows.Cast<DataGridViewRow>().Any(s => s.Cells["Yanıt"].Value as string == GarantiIptaliMetni))
            {
                var yanit = dgvTeklifler.Columns["Yanıt"];
                yanit.AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                yanit.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                yanit.FillWeight = 130;
            }
            lblTeklifYok.Visible = dgvTeklifler.Rows.Count == 0;

            // Müşteri için ilk bekleyen seçenek seçili gelsin
            SatirSec(dgvTeklifler, "Yanıt", "Bekliyor");
            TeklifBasligi();
        }

        private const string GarantiIptaliMetni = "İptal (garanti kapsamına alındı)";

        /// <summary>Müşteriye karar ipucu: ek işte onay sonrası toplam, birden çok seçenekte tablodan seçim.</summary>
        private void TeklifBasligi()
        {
            if (Oturum.PersonelMi || durum != Durumlar.TeklifBekliyor) return;
            if (EkTeklifBekliyor())
                lblTeklifBaslik.Text = "Teklifler · " + EkToplamMetni();
            else if (dgvTeklifler.Rows.Cast<DataGridViewRow>().Count(s => s.Cells["Yanıt"].Value as string == "Bekliyor") > 1)
                lblTeklifBaslik.Text = "Teklifler · tablodan bir seçenek seçin";
        }

        private string EkToplamMetni() => "Onaylarsanız toplam " + Yardimci.Para(ServisIslemleri.EkOnayToplami(ServisId));

        private void TalepleriYukle()
        {
            dgvTalepler.DataSource = Veritabani.Tablo(
                "SELECT t.TalepID, p.ParcaAdi AS \"Parça\", t.Adet, p.StokMiktari AS \"Stok\", IFNULL(u.AdSoyad, '') || char(10) || strftime('%d.%m.%Y', t.TalepTarihi) AS \"İsteyen\", " +
                "t.Durum AS \"Talep\", IFNULL(t.Tedarikci, '') AS \"Tedarikçi\" " +
                "FROM ParcaTalepleri t JOIN Parcalar p ON p.ParcaID = t.ParcaID " +
                "LEFT JOIN Kullanicilar u ON u.KullaniciID = t.TalepEdenID " +
                "WHERE t.ServisID = @s AND (@p = 1 OR t.Durum <> @yok) ORDER BY t.TalepID",
                ("@s", ServisId), ("@p", Oturum.PersonelMi ? 1 : 0), ("@yok", TalepDurumu.TedarikEdilemiyor));
            // Tarih, isteyenin altında: 1024'te yedi sütun sığmıyor (Senaryo E3, AKE1)
            Sutunlar(dgvTalepler, ("TalepID", 0), ("Parça", 96), ("Adet", 46), ("Stok", 46), ("İsteyen", 84), ("Talep", 74), ("Tedarikçi", 100));
            // Stok, isteyen ve tedarikçi depo bilgisidir
            if (!Oturum.PersonelMi)
                foreach (string ad in new[] { "Stok", "İsteyen", "Tedarikçi" })
                    dgvTalepler.Columns[ad].Visible = false;
            dgvTalepler.Columns["Tedarikçi"].Tag = "serbest"; // dar kartta önce tedarikçi kısılır, parça adı okunur kalır
            Yardimci.SutunlariYerlestir(dgvTalepler);
            lblTalepYok.Visible = dgvTalepler.Rows.Count == 0;

            // Depo için işlem bekleyen ilk talep seçili gelsin
            if (!SatirSec(dgvTalepler, "Talep", "Bekliyor"))
                SatirSec(dgvTalepler, "Talep", "Sipariş edildi");
        }

        private void OdemeleriYukle(DataRow r)
        {
            dgvOdemeler.DataSource = Veritabani.Tablo(
                "SELECT strftime('%d.%m.%Y %H:%M', o.OdemeTarihi) AS \"Tarih\", o.Tutar, o.Kalem, o.OdemeTuru AS \"Ödeme türü\", " +
                "u.AdSoyad AS \"Alan\" FROM Odemeler o LEFT JOIN Kullanicilar u ON u.KullaniciID = o.AlanKullaniciID " +
                "WHERE o.ServisID = @s ORDER BY o.OdemeID", ("@s", ServisId));
            Sutunlar(dgvOdemeler, ("Alan", 100));
            IcerikKadar(dgvOdemeler, "Tarih", "Tutar", "Kalem", "Ödeme türü");
            lblOdemeYok.Visible = dgvOdemeler.Rows.Count == 0;

            string ucret = r["Ucret"] == DBNull.Value ? "—" : Yardimci.Para(Convert.ToDecimal(r["Ucret"]));
            // Vazgeçme ve onarılamama 0 ₺ iadedir; inceleme ücreti yalnız teklif reddinde alınır
            bool inceleme = iadeMi && r["Ucret"] != DBNull.Value && Convert.ToDecimal(r["Ucret"]) > 0;
            lblUcret.Text = (inceleme ? "İnceleme ücreti: " : "Ücret: ") + ucret;
            KargoDonusuGoster();
        }

        #region Kargo dönüşü
        // Müşteri de görür: "Geliş: Kargoyla geldi · Yurtiçi" / "Dönüş: Kargoya verildi · Yurtiçi · takip no …"
        // (iç notlar burada yok)
        private void KargoDonusuGoster()
        {
            var k = KargoIslemleri.Oku(ServisId);
            string satir = KargoIslemleri.DonusSatiri(k);
            lblKargoDonus.Text = "Geliş: " + KargoIslemleri.GelisMetni(k) + "\n" + (satir != null ? "Dönüş: " + satir
                : k.DonusSekli == DonusSekli.Elden ? "Dönüş: elden teslim" : "Dönüş: henüz belirlenmedi");
            // Bütün gönderimlerin kargosu (alınmış + bekleyen): teslim ekranı ve fişle aynı model
            decimal kargo = KargoIslemleri.Para(k).ToplamKargo;
            if (kargo > 0) lblUcret.Text += " · kargo " + Yardimci.Para(kargo);
        }
        #endregion

        /// <summary>Zaman çizelgesi: yapılan adımlar (tarih, kim, açıklama) + akışta kalan adımlar soluk.</summary>
        private void GecmisiYukle()
        {
            var t = Veritabani.Tablo(
                "SELECT h.EskiDurum, h.YeniDurum, h.Aciklama, h.Tarih, u.AdSoyad, u.Rol " +
                "FROM ServisHareketleri h LEFT JOIN Kullanicilar u ON u.KullaniciID = h.KullaniciID " +
                "WHERE h.ServisID = @s ORDER BY h.Tarih, h.HareketID", ("@s", ServisId));

            flpGecmis.SuspendLayout();
            foreach (Control eski in flpGecmis.Controls.Cast<Control>().ToList()) eski.Dispose();
            flpGecmis.Controls.Clear();

            foreach (DataRow h in t.Rows)
            {
                string kim = h["AdSoyad"] == DBNull.Value
                    ? "Müşteri"
                    : h["AdSoyad"] + (Enum.TryParse<Rol>(h["Rol"].ToString(), out var rol) ? " · " + Oturum.RolAdi(rol) : "");
                DateTime tarih = VtTarih(h["Tarih"]);
                if (garantiTeklifsiz && h["EskiDurum"] as string == Durumlar.OnKontrol && h["YeniDurum"] as string is Durumlar.Tamirde or Durumlar.ParcaBekliyor)
                    GecmisSatiri(Durumlar.TeklifBekliyor, AtlandiMetni, "", yapildi: false);
                string aciklama = Metin(h["Aciklama"]);
                // Eski kayıtlarda hareket metninde tedarikçi adı var
                if (!Oturum.PersonelMi && aciklama.StartsWith(ServisIslemleri.SiparisHareketi, StringComparison.Ordinal))
                    aciklama = ServisIslemleri.SiparisHareketi;
                GecmisSatiri(h["YeniDurum"].ToString(), $"{kim} · {Yardimci.Tarih(tarih)} {tarih:HH:mm}", aciklama, yapildi: true);
            }

            // Akışta sonraki adımlar (kapanmış kayıtta yok)
            string[] akis = iadeMi ? IadeAkisi : NormalAkis;
            string konum = durum == Durumlar.ParcaBekliyor ? Durumlar.Tamirde : durum;
            int sira = Array.IndexOf(akis, konum);
            if (sira >= 0)
                foreach (string sonraki in akis.Skip(sira + 1))
                    GecmisSatiri(sonraki, garantiTeklifsiz && sonraki == Durumlar.TeklifBekliyor ? AtlandiMetni : "—", "", yapildi: false);

            flpGecmis.ResumeLayout();
            flpGecmis_Resize(flpGecmis, EventArgs.Empty);
        }

        private void GecmisSatiri(string adim, string kimZaman, string aciklama, bool yapildi)
        {
            var satir = new Panel { Height = aciklama.Length > 0 ? 66 : 48, Margin = new Padding(0, 0, 0, 4), Tag = "yuzey" };

            var (zemin, _) = Tema.DurumRengi(adim);
            var nokta = new Label { Location = new Point(4, 6), Size = new Size(12, 12), Tag = "sabit",
                                    BackColor = yapildi ? zemin : Tema.Cizgi };
            Yardimci.Yuvarla(nokta);

            var baslik = new Label { AutoSize = true, Location = new Point(24, 2), Text = adim,
                                     Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), Tag = yapildi ? null : "soluk" };
            var alt = new Label { AutoSize = false, AutoEllipsis = true, Location = new Point(24, 23), Height = 20,
                                  Text = kimZaman, Font = new Font("Segoe UI", 9F), Tag = "soluk",
                                  Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            satir.Controls.Add(nokta);
            satir.Controls.Add(baslik);
            satir.Controls.Add(alt);
            if (aciklama.Length > 0)
            {
                var ack = new Label { AutoSize = false, AutoEllipsis = true, Location = new Point(24, 42), Height = 20,
                                      Text = aciklama, Font = new Font("Segoe UI", 9F),
                                      Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
                satir.Controls.Add(ack);
            }
            satir.Width = 300;
            foreach (Control k in satir.Controls)
                if (k.Anchor.HasFlag(AnchorStyles.Right)) k.Width = satir.Width - 30;
            flpGecmis.Controls.Add(satir);
            Tema.Uygula(satir);
        }

        private void flpGecmis_Resize(object sender, EventArgs e) => SatirlariBoyutla(flpGecmis);

        // ================= Butonlar (rol + durum) =================

        private Button[] TumButonlar => new[]
        {
            btnOnKontrol, btnSonKontrol, btnTeslim, btnTeklif, btnParcaIste, btnTamirBitti,
            btnOnayla, btnReddet, btnParcaVer, btnSiparis, btnGeldi, btnGarantiKarari
        }.Concat(AkisButonlari).ToArray();

        private void ButonlariGizle()
        {
            foreach (var b in TumButonlar) b.Visible = false;
        }

        /// <summary>Rolün butonlarını gösterir; yalnız o durumda izin verilenler etkin.</summary>
        private void ButonlariAyarla()
        {
            if (fotoKutulari == null) return; // yükleme bitmedi
            ButonlariGizle();
            string talep = SeciliDeger(dgvTalepler, "Talep");

            switch (Oturum.Rol)
            {
                case Rol.Kabul:
                    Goster(btnOnKontrol, durum == Durumlar.KabulEdildi);
                    Goster(btnSonKontrol, durum == Durumlar.SonKontrol);
                    Goster(btnTeslim, durum == Durumlar.TeslimeHazir);
                    break;
                case Rol.Teknisyen:
                    if (!atananBenim) break; // başka teknisyenin kaydı: işlem düğmesi yok
                    Goster(btnTeklif, durum == Durumlar.OnKontrol);
                    Goster(btnParcaIste, durum == Durumlar.Tamirde);
                    Goster(btnTamirBitti, durum == Durumlar.Tamirde);
                    break;
                case Rol.Musteri:
                    string secenek = SeciliDeger(dgvTeklifler, "Yanıt") == "Bekliyor" ? SeciliDeger(dgvTeklifler, "Seçenek") : null;
                    bool ek = secenek != null && EkTeklifBekliyor();
                    btnOnayla.Text = ek ? "Ek işi onayla" : secenek != null ? $"{secenek} seçeneğini onayla" : "Seçeneği onayla";
                    btnReddet.Text = ek ? "Ek işi reddet" : "Reddet";
                    if (durum != Durumlar.TeklifBekliyor || !BekleyenTeklifVar) break;
                    Goster(btnOnayla, secenek != null);
                    Goster(btnReddet, true);
                    break;
                case Rol.Mudur:
                    Goster(btnGarantiKarari, GarantiKarariDegisebilir);
                    btnGarantiKarari.Visible = GarantiKarariDegisebilir;
                    break;
                case Rol.Depo:
                    Goster(btnParcaVer, talep == "Bekliyor" && ServisIslemleri.TamirSuren.Contains(durum));
                    Goster(btnSiparis, talep == "Bekliyor" && ServisIslemleri.TamirSuren.Contains(durum));
                    Goster(btnGeldi, talep == "Sipariş edildi");
                    break;
            }
            BaslikDugmeleriniAyarla();
            AkisButonlariniAyarla(talep);

            lblRolBilgi.Text = Oturum.Rol == Rol.Mudur
                ? "Müdür · " + DurumAciklamasi()
                : $"{fisNo} · {DurumAciklamasi()}" + (Oturum.Rol == Rol.Depo ? " · talep tablosundan seçin" : "") +
                  (Oturum.Rol == Rol.Teknisyen && !atananBenim ? " · bu kayıt size atanmamış" : "");
            ButonCubuguBoyu();
        }

        private bool BekleyenTeklifVar =>
            dgvTeklifler.Rows.Cast<DataGridViewRow>().Any(r => r.Cells["Yanıt"].Value as string == "Bekliyor");

        private static void Goster(Button b, bool etkin)
        {
            b.Visible = true;
            b.Enabled = etkin;
        }

        private string DurumAciklamasi() => durum switch
        {
            Durumlar.KabulEdildi => "ön kontrol bekleniyor",
            Durumlar.OnKontrol => "teknisyen tamir seçeneklerini hazırlayacak",
            Durumlar.TeklifBekliyor => "müşteri yanıtı bekleniyor",
            Durumlar.Tamirde => "tamir sürüyor",
            Durumlar.ParcaBekliyor => "sipariş edilen parça bekleniyor",
            Durumlar.SonKontrol => "son kontrol bekleniyor",
            Durumlar.TeslimeHazir => HazirAciklamasi(),
            _ => "kayıt kapandı"
        };

        private string HazirAciklamasi()
        {
            var k = KargoIslemleri.Oku(ServisId);
            string metin = k.Asama switch
            {
                KargoAsamasi.OdemeBekliyor => "kargoyla gönderilecek, ödeme bekleniyor",
                KargoAsamasi.KargoBekliyor => "kargoya verilecek",
                _ when k.GelisSekli == "Kargo" && k.DonusSekli == null => "teslime hazır, dönüş şekli belirlenecek",
                _ => iadeMi ? "teslime hazır" : "müşteri teslim alacak"
            };
            return iadeMi ? $"{ServisIslemleri.IadeNedeni(ServisId)}, iade için {metin}" : metin;
        }

        /// <summary>İşlemi çalıştırır, sonra ekranı yeniden yükler; hata olursa gösterir.</summary>
        private void Calistir(string baslik, Action islem)
        {
            try
            {
                islem();
                Gezinti.Yenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), HataBildirimi.Cevir(ex), baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool Onay(string soru, string baslik) =>
            MessageBox.Show(FindForm(), soru, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        // ---- Kabul ----

        private void btnOnKontrol_Click(object sender, EventArgs e)
        {
            int kalan = ServisIslemleri.EnFazlaFoto - fotoSayisi;
            var secilen = kalan > 0
                ? FotoSec($"Ön kontrol fotoğrafı eklemek ister misiniz? (en fazla {kalan} tane daha)", "Ön kontrolü tamamla", kalan)
                : new List<string>();
            if (secilen == null) return;
            if (!Onay("Ön kontrol tamamlansın mı? Kayıt teknisyenin işlerine düşecek.", "Ön kontrolü tamamla")) return;
            Calistir("Ön kontrolü tamamla", () => ServisIslemleri.OnKontroluTamamla(ServisId, secilen));
        }

        private void btnSonKontrol_Click(object sender, EventArgs e)
        {
            var secilen = FotoSec($"Son kontrol fotoğrafı eklemek ister misiniz? (en fazla {ServisIslemleri.EnFazlaFoto} tane)",
                                  "Son kontrol tamam", ServisIslemleri.EnFazlaFoto);
            if (secilen == null) return;
            if (!Onay("Son test yapıldı mı? Kayıt teslime hazır olacak ve müşteriye bildirim gidecek.", "Son kontrol tamam")) return;
            Calistir("Son kontrol tamam", () => ServisIslemleri.SonKontrolTamam(ServisId, secilen));
        }

        /// <summary>Fotoğraf sorusu ve dosya seçimi. "Hayır" boş liste döndürür; "İptal" ya da kapatılan dosya penceresi null.</summary>
        private List<string> FotoSec(string soru, string baslik, int kalan)
        {
            var cevap = MessageBox.Show(FindForm(), soru, baslik, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (cevap == DialogResult.No) return new List<string>();
            if (cevap != DialogResult.Yes) return null;

            using var dlg = new OpenFileDialog
            {
                Title = $"Fotoğraf seç (en fazla {kalan})",
                Filter = "Resimler|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*",
                Multiselect = true
            };
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return null;
            if (dlg.FileNames.Length > kalan)
                MessageBox.Show(FindForm(), $"En fazla {kalan} fotoğraf eklenebilir; ilk {kalan} tanesi alındı.",
                                baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return dlg.FileNames.Take(kalan).ToList();
        }

        private void btnTeslim_Click(object sender, EventArgs e)
        {
            int id = ServisId;
            // Teslim ve ödeme ekranı bu kayıtla açılır
            Gezinti.EkranAc(() => new TeslimOdeme(id), "Teslim ve ödeme");
        }

        // ---- Teknisyen ----

        private void btnTeklif_Click(object sender, EventArgs e)
        {
            using var dlg = new TeklifHazirla(ServisId);
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Gezinti.Yenile();
        }

        private void btnParcaIste_Click(object sender, EventArgs e)
        {
            using var dlg = new ParcaIste(ServisId);
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Gezinti.Yenile();
        }

        private void btnTamirBitti_Click(object sender, EventArgs e)
        {
            long bekleyen = Convert.ToInt64(Veritabani.Deger(
                "SELECT COUNT(*) FROM ParcaTalepleri WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@s", ServisId)));
            string soru = bekleyen > 0
                ? $"Bu kayıtta karşılanmamış {bekleyen} parça talebi var ve iptal edilecek. Tamir bitti olarak işaretlensin mi?"
                : "Tamir bitti olarak işaretlensin mi? Kayıt son kontrole geçecek.";
            if (!Onay(soru, "Tamir bitti")) return;
            Calistir("Tamir bitti", () => ServisIslemleri.TamirBitti(ServisId));
        }

        // ---- Müşteri ----

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (dgvTeklifler.CurrentRow?.DataBoundItem is not DataRowView satir || satir["Yanıt"].ToString() != "Bekliyor")
            {
                MessageBox.Show(FindForm(), "Teklifler tablosundan onaylamak istediğiniz seçeneği seçin.", "Seçeneği onayla",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string secenek = satir["Seçenek"].ToString();
            string tutar = Yardimci.Para(Convert.ToDecimal(satir["Tutar"]));
            if (!Onay(EkTeklifBekliyor()
                    ? $"Ek iş ({satir["Açıklama"]}, {tutar}) onaylansın mı? Tutar önceki onayladığınız işe eklenecek. {EkToplamMetni()}."
                    : $"{secenek} seçeneği ({satir["Açıklama"]}, {tutar}) onaylansın mı? Diğer seçenekler reddedilecek.",
                      "Seçeneği onayla")) return;
            int teklifId = Convert.ToInt32(satir["TeklifID"]);
            Calistir("Seçeneği onayla", () => ServisIslemleri.SecenegiOnayla(ServisId, teklifId));
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            if (EkTeklifBekliyor())
            {
                if (Onay("Ek iş yapılmayacak, yalnız önceki onayladığınız iş tamamlanacak. Devam edilsin mi?", "Ek işi reddet"))
                    Calistir("Ek işi reddet", () => ServisIslemleri.Reddet(ServisId));
                return;
            }
            if (!Onay($"Tüm seçenekler reddedilecek ve cihaz onarılmadan iade edilecek. {GarantiIslemleri.RetUcretiMetni(ServisId)} Devam edilsin mi?", "Reddet")) return;
            Calistir("Reddet", () => ServisIslemleri.Reddet(ServisId));
        }

        // ---- Depo ----

        private int? SeciliTalepId() =>
            dgvTalepler.CurrentRow?.DataBoundItem is DataRowView satir ? Convert.ToInt32(satir["TalepID"]) : null;

        private void btnParcaVer_Click(object sender, EventArgs e)
        {
            if (SeciliTalepId() is not int id) return;
            Calistir("Parçayı ver", () => ServisIslemleri.ParcayiVer(id));
        }

        private void btnSiparis_Click(object sender, EventArgs e)
        {
            if (SeciliTalepId() is not int id) return;
            string tedarikci = TedarikciSor.Sor(this);
            if (tedarikci == null) return;
            Calistir("Sipariş et", () => ServisIslemleri.SiparisEt(id, tedarikci));
        }

        private void btnGeldi_Click(object sender, EventArgs e)
        {
            if (SeciliTalepId() is not int id) return;
            if (!Onay("Sipariş edilen parça geldi mi? " + (ServisIslemleri.SiparisStogaGider(ServisId)
                    ? "Bu kaydın tamiri sürmediği için parça stokta kalacak." : "Stoğa girip bu talebe verilecek."), "Geldi")) return;
            Calistir("Geldi", () => ServisIslemleri.Geldi(id));
        }

        // ================= Fotoğraflar =================

        private void picFoto_Click(object sender, EventArgs e)
        {
            int i = Array.IndexOf(fotoKutulari ?? Array.Empty<PictureBox>(), sender as PictureBox);
            if (i < 0 || fotolar[i].dosya == null) return;
            using var dlg = new FotoGoster(fotolar[i].dosya, fotolar[i].aciklama);
            dlg.ShowDialog(FindForm());
        }

        private void ResimleriBirak()
        {
            picModel.Image?.Dispose();
            foreach (var k in fotoKutulari ?? Array.Empty<PictureBox>())
                k.Image?.Dispose();
        }

        // ================= Tablo yardımcıları =================

        /// <summary>Sütun genişlik oranlarını verir; oranı 0 olan sütun gizlenir.</summary>
        private static void Sutunlar(DataGridView g, params (string ad, float oran)[] ayar)
        {
            foreach (var (ad, oran) in ayar)
            {
                var s = g.Columns[ad];
                if (s == null) continue;
                if (oran <= 0) { s.Visible = false; continue; }
                s.FillWeight = oran;
                s.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        /// <summary>Kısa değerli sütunlar içeriği kadar yer alır, kalan genişlik oranlı sütunlarındır.</summary>
        private static void IcerikKadar(DataGridView g, params string[] adlar)
        {
            foreach (string ad in adlar)
            {
                var s = g.Columns[ad];
                s.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                s.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                s.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private static bool SatirSec(DataGridView g, string sutun, string deger)
        {
            foreach (DataGridViewRow satir in g.Rows)
            {
                if (satir.DataBoundItem is DataRowView v && v[sutun].ToString() == deger)
                {
                    var hucre = satir.Cells.Cast<DataGridViewCell>().FirstOrDefault(h => h.Visible);
                    if (hucre != null) g.CurrentCell = hucre;
                    return true;
                }
            }
            g.ClearSelection();
            return false;
        }

        private static string SeciliDeger(DataGridView g, string sutun) =>
            g.CurrentRow?.DataBoundItem is DataRowView v && v.Row.Table.Columns.Contains(sutun) ? v[sutun].ToString() : null;

        /// <summary>Tutar sütunları "1.800 ₺"; teklif yanıtı ve talep durumu renkli etiket.</summary>
        private void Tablo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || sender is not DataGridView g) return;
            string ad = g.Columns[e.ColumnIndex].Name;

            if (ad == "Tutar" && e.Value != null && e.Value != DBNull.Value)
            {
                e.Value = Yardimci.Para(Convert.ToDecimal(e.Value));
                e.FormattingApplied = true;
            }
            else if (ad is "Yanıt" or "Talep")
            {
                string benzer = (e.Value as string) switch
                {
                    "Bekliyor" => Durumlar.TeklifBekliyor,
                    "Onaylandı" or "Verildi" => Durumlar.TeslimeHazir,
                    "Reddedildi" or GarantiIptaliMetni or TalepDurumu.TedarikEdilemiyor or TalepDurumu.Sokuldu or TalepDurumu.Iptal => Durumlar.IadeEdildi,
                    "Sipariş edildi" => Durumlar.ParcaBekliyor,
                    _ => null
                };
                if (benzer == null) return;
                var (zemin, yazi) = Tema.DurumRengi(benzer);
                e.CellStyle.BackColor = zemin;
                e.CellStyle.ForeColor = yazi;
                e.CellStyle.SelectionBackColor = zemin;
                e.CellStyle.SelectionForeColor = yazi;
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        // ================= Küçük yardımcılar =================

        private static string Metin(object deger) => deger == null || deger == DBNull.Value ? "" : deger.ToString().Trim();

        private static string Bos(string metin, string yerine) => string.IsNullOrWhiteSpace(metin) ? yerine : metin;

        private static DateTime VtTarih(object deger) =>
            DateTime.TryParseExact(Metin(deger), Veritabani.TarihBicimi, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t)
                ? t
                : DateTime.TryParse(Metin(deger), CultureInfo.InvariantCulture, DateTimeStyles.None, out t) ? t : DateTime.MinValue;
    }
}
