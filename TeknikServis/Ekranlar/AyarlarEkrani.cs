using System.Globalization;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Ayarlar (Müdür): garanti süresi, inceleme ücreti, fiyat listesi, demo verisine sıfırlama ve yedek geri yükleme.</summary>
    public partial class AyarlarEkrani : UserControl
    {
        private int seciliHizmet; // 0: seçim yok
        private long seciliKargo; // 0: seçim yok

        // Kullanıcının düzenlemeye başladığı değerler; yalnız bunlardan farklı olanlar yazılır
        private Alan[] ilkAyarlar, ilkHizmet;
        private KargoFirmasi ilkKargo;
        private string ilkIban;

        public AyarlarEkrani()
        {
            InitializeComponent();
        }

        private void AyarlarEkrani_Load(object sender, EventArgs e)
        {
            // Sekme başlıkları gizlenir (koyu temada boyanamıyor); yerine üstteki düğmeler kullanılır
            tabFiyat.Appearance = TabAppearance.FlatButtons;
            tabFiyat.SizeMode = TabSizeMode.Fixed;
            tabFiyat.ItemSize = new Size(0, 1);
            // Sekme denetimi sayfaların çevresini hep beyaz çizer (koyu temada kalın çerçeve): yalnız sayfa alanı görünsün
            void CerceveyiGizle() => tabFiyat.Region = new Region(tabFiyat.DisplayRectangle);
            tabFiyat.SizeChanged += (_, _) => CerceveyiGizle();
            CerceveyiGizle();

            nudGaranti.Value = AyarOku("GarantiGun", 90);
            nudInceleme.Value = AyarOku("IncelemeUcreti", 250);
            chkKatalog.Checked = GorselKatalogu.OtomatikAcikMi();
            AyarlariOku();

            cmbTur.DisplayMember = "TurAdi";
            cmbTur.ValueMember = "TurID";
            cmbTur.DataSource = Veritabani.Tablo("SELECT TurID, TurAdi FROM CihazTurleri ORDER BY TurID");

            Yardimci.TabloBicimle(dgvHizmet);
            Yardimci.TabloBicimle(dgvParca);
            HizmetleriListele();
            ParcalariListele();
            KargoTarifesiniKur();
            cmbYedek.Format += (s, e) => e.Value = e.ListItem is Yedek y ? y.Etiket : e.Value;
            YedekleriListele();
            // Tema ekran eklendikten sonra uygulanır; seçim vurgusu ondan sonra temizlenir
            BeginInvoke(Temizle);
        }

        private static decimal AyarOku(string anahtar, decimal varsayilan)
        {
            var deger = Veritabani.Deger("SELECT Deger FROM Ayarlar WHERE Anahtar = @a", ("@a", anahtar)) as string;
            return decimal.TryParse(deger, NumberStyles.Number, CultureInfo.InvariantCulture, out var sayi)
                ? sayi
                : varsayilan;
        }

        // Alan.Sutun burada ayarın anahtarıdır
        private Alan[] Ayarlar() => new Alan[]
        {
            new("GarantiGun", "Garanti süresi", nudGaranti.AlanDegeri.ToString("0", CultureInfo.InvariantCulture)),
            new("IncelemeUcreti", "İnceleme ücreti", nudInceleme.AlanDegeri.ToString("0", CultureInfo.InvariantCulture)),
            new(GorselKatalogu.AyarAnahtari, "Katalog görseli ayarı", chkKatalog.Checked ? "1" : "0", true)
        };

        // Eski: tablodaki değer; ayar tabloda henüz yoksa ekrandaki varsayılan
        private void AyarlariOku() => ilkAyarlar = Ayarlar().Select(a => a with
            { Eski = Veritabani.Deger("SELECT Deger FROM Ayarlar WHERE Anahtar = @a", ("@a", a.Sutun)) ?? a.Deger }).ToArray();

        // Fiyat listesi ve ayarlarda ortak: kural hatası iletiyle gösterilir
        private bool Dene(Action islem, string baslik)
        {
            try
            {
                islem();
                return true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(ex), baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        // Hatalı yazılmış sayı kutusu varsa nedenini gösterir; hiçbir şey kaydedilmez
        private bool SayilarUygun(string baslik, params SayiKutusu[] kutular)
        {
            if (SayiKutusu.IlkHata(kutular) is not { } hata) return true;
            MessageBox.Show(this, hata, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void btnAyarKaydet_Click(object sender, EventArgs e)
        {
            if (!SayilarUygun("Ayarlar", nudGaranti, nudInceleme)) return;
            if (!Dene(() => Yazma.Islem((b, t) =>
                {
                    foreach (var (ilk, yeni) in ilkAyarlar.Zip(Ayarlar()).Where(x => !Equals(x.First.Deger, x.Second.Deger)))
                    {
                        using var ekle = Veritabani.KomutHazirla(b, "INSERT OR IGNORE INTO Ayarlar (Anahtar, Deger) VALUES (@a, @d)",
                                                                 new (string, object)[] { ("@a", ilk.Sutun), ("@d", ilk.Eski) }, t);
                        ekle.ExecuteNonQuery();
                        Yazma.Guncelle(b, t, "Ayarlar", "Anahtar", ilk.Sutun, new[] { yeni with { Sutun = "Deger", Eski = ilk.Eski } });
                    }
                }), "Ayarlar")) return;
            AyarlariOku();
            if (chkKatalog.Checked) GorselKatalogu.Gecir();
            lblDurum.Text = $"✓ Kaydedildi: {nudGaranti.Value:0} gün, {Yardimci.Para(nudInceleme.Value)}";
        }

        // ---------------- Sekmeler ----------------

        private void btnSekmeHizmet_Click(object sender, EventArgs e) => SekmeSec(0);

        private void btnSekmeParca_Click(object sender, EventArgs e) => SekmeSec(1);

        private void btnSekmeKargo_Click(object sender, EventArgs e) => SekmeSec(2);

        private void SekmeSec(int sira)
        {
            tabFiyat.SelectedIndex = sira;
            btnSekmeHizmet.Tag = sira == 0 ? "vurgu" : null;
            btnSekmeParca.Tag = sira == 1 ? "vurgu" : null;
            btnSekmeKargo.Tag = sira == 2 ? "vurgu" : null;
            Tema.Uygula(this);
            if (sira == 0) Temizle();
            else if (sira == 2) KargoTemizle();
            else dgvParca.ClearSelection();
        }

        // ---------------- İşçilik tarifesi ----------------

        private void HizmetleriListele()
        {
            dgvHizmet.DataSource = Veritabani.Tablo(
                "SELECT h.HizmetID, h.TurID, t.TurAdi || '' AS TurAdi, h.HizmetAdi, h.Ucret FROM Hizmetler h " +
                "JOIN CihazTurleri t ON t.TurID = h.TurID ORDER BY t.TurID, h.HizmetAdi");
            dgvHizmet.Columns["HizmetID"].Visible = false;
            dgvHizmet.Columns["TurID"].Visible = false;
            Sutun(dgvHizmet, "TurAdi", "Tür", 70);
            Sutun(dgvHizmet, "HizmetAdi", "Hizmet adı", 180);
            Sutun(dgvHizmet, "Ucret", "Ücret", 50, sag: true);
            Temizle();
        }

        private void ParcalariListele()
        {
            // Seçili olmayan sekmede sütunlar sonradan oluşabilir; biçim bağlama bitince verilir
            dgvParca.DataBindingComplete += (s, e) => ParcaSutunlari();
            dgvParca.DataSource = Veritabani.Tablo(
                "SELECT t.TurAdi || '' AS TurAdi, p.ParcaAdi, IFNULL(m.Marka || ' ' || m.ModelAdi, 'Genel') AS Model, p.SatisFiyati " +
                "FROM Parcalar p JOIN CihazTurleri t ON t.TurID = p.TurID " +
                "LEFT JOIN Modeller m ON m.ModelID = p.UyumluModelID ORDER BY t.TurID, p.ParcaAdi");
            ParcaSutunlari();
        }

        private void ParcaSutunlari()
        {
            Sutun(dgvParca, "TurAdi", "Tür", 70);
            Sutun(dgvParca, "ParcaAdi", "Parça", 150);
            Sutun(dgvParca, "Model", "Uyumlu model", 120);
            Sutun(dgvParca, "SatisFiyati", "Satış fiyatı", 60, sag: true);
        }

        private static void Sutun(DataGridView tablo, string ad, string baslik, float agirlik, bool sag = false)
        {
            var sutun = tablo.Columns[ad];
            if (sutun == null) return;
            sutun.HeaderText = baslik;
            sutun.FillWeight = agirlik;
            if (!sag) return;
            sutun.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            sutun.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void dgvPara_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var tablo = (DataGridView)sender;
            if (e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            if (tablo.Columns[e.ColumnIndex].Name is not ("Ucret" or "SatisFiyati")) return;
            e.Value = Yardimci.Para(Convert.ToDecimal(e.Value));
            e.FormattingApplied = true;
        }

        private void dgvHizmet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var satir = dgvHizmet.Rows[e.RowIndex];
            seciliHizmet = Convert.ToInt32(satir.Cells["HizmetID"].Value);
            cmbTur.SelectedValue = satir.Cells["TurID"].Value;
            txtHizmet.Text = (string)satir.Cells["HizmetAdi"].Value;
            nudUcret.Value = Convert.ToDecimal(satir.Cells["Ucret"].Value);
            btnGuncelle.Enabled = btnSil.Enabled = true;
            ilkHizmet = HizmetAlanlari();
        }

        private Alan[] HizmetAlanlari() => new Alan[]
        {
            new("TurID", "Cihaz türü", cmbTur.SelectedValue, true), new("HizmetAdi", "Hizmet adı", GirdiDenetimi.Temizle(txtHizmet.Text)),
            new("Ucret", "Ücret", nudUcret.AlanDegeri)
        };

        private void Temizle()
        {
            seciliHizmet = 0;
            txtHizmet.Clear();
            nudUcret.Value = 0;
            btnGuncelle.Enabled = btnSil.Enabled = false;
            dgvHizmet.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e) => Temizle();

        private bool GirisUygun()
        {
            if (!SayilarUygun("Fiyat listesi", nudUcret)) return false;
            if (cmbTur.SelectedValue != null && !GirdiDenetimi.Bos(txtHizmet.Text) && nudUcret.Value > 0) return true;
            MessageBox.Show(this, "Tür seçin, hizmet adını yazın ve 0'dan büyük bir ücret girin.", "Fiyat listesi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!GirisUygun()) return;
            if (Dene(() => Yazma.Calistir("INSERT INTO Hizmetler (TurID, HizmetAdi, Ucret) VALUES (@t, @a, @u)",
                    ("@t", cmbTur.SelectedValue), ("@a", GirdiDenetimi.Temizle(txtHizmet.Text)), ("@u", nudUcret.Value)), "Fiyat listesi"))
                HizmetleriListele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliHizmet == 0 || !GirisUygun()) return;
            if (Dene(() => Yazma.Guncelle("Hizmetler", "HizmetID", seciliHizmet, Yazma.Degisen(ilkHizmet, HizmetAlanlari())), "Fiyat listesi"))
                HizmetleriListele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliHizmet == 0) return;
            if (MessageBox.Show(this, $"\"{txtHizmet.Text}\" fiyat listesinden silinsin mi?", "Fiyat listesi",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (Dene(() => Yazma.Calistir("DELETE FROM Hizmetler WHERE HizmetID = @id", ("@id", seciliHizmet)), "Fiyat listesi"))
                HizmetleriListele();
        }

        #region Kargo tarifesi

        private void KargoTarifesiniKur()
        {
            Yardimci.TabloBicimle(dgvKargo);
            // Seçili olmayan sekmede sütunlar sonradan oluşabilir; biçim bağlama bitince verilir
            dgvKargo.DataBindingComplete += (s, e) => KargoSutunlari();
            txtIban.Text = ilkIban = KargoIslemleri.Iban();
            KargoListele();
        }

        private void KargoListele()
        {
            dgvKargo.DataSource = Veritabani.Tablo(
                "SELECT FirmaID, Ad, UcretKucuk, UcretBuyuk, CASE WHEN Aktif = 1 THEN 'Aktif' ELSE 'Pasif' END AS Durum, " +
                "(SELECT COUNT(*) FROM ServisKayitlari s WHERE s.GelisKargoFirmaID = f.FirmaID OR s.DonusKargoFirmaID = f.FirmaID) AS Kullanim " +
                "FROM KargoFirmalari f ORDER BY Aktif DESC, Ad");
            KargoSutunlari();
            KargoTemizle();
        }

        private void KargoSutunlari()
        {
            if (dgvKargo.Columns["FirmaID"] is { } id) id.Visible = false;
            Sutun(dgvKargo, "Ad", "Firma", 150);
            Sutun(dgvKargo, "UcretKucuk", TasimaSinifi.Etiket(TasimaSinifi.Kucuk), 70, sag: true);
            Sutun(dgvKargo, "UcretBuyuk", TasimaSinifi.Etiket(TasimaSinifi.Buyuk), 70, sag: true);
            Sutun(dgvKargo, "Durum", "Durum", 50);
            Sutun(dgvKargo, "Kullanim", "Kullanılan kayıt", 60, sag: true);
        }

        private void dgvKargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            if (dgvKargo.Columns[e.ColumnIndex].Name is "UcretKucuk" or "UcretBuyuk")
            {
                e.Value = Yardimci.Para(Convert.ToDecimal(e.Value));
                e.FormattingApplied = true;
            }
            else if (dgvKargo.Columns[e.ColumnIndex].Name == "Durum" && (string)e.Value == "Pasif")
                e.CellStyle.ForeColor = Tema.Soluk;
        }

        private void dgvKargo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var firma = KargoFirmalari.Bul(Convert.ToInt64(dgvKargo.Rows[e.RowIndex].Cells["FirmaID"].Value));
            if (firma == null) return;
            ilkKargo = firma;
            seciliKargo = firma.FirmaId;
            txtKargoAd.Text = firma.Ad;
            nudKargoKucuk.Value = firma.UcretKucuk;
            nudKargoBuyuk.Value = firma.UcretBuyuk;
            btnKargoPasif.Text = firma.Aktif ? "Pasif yap" : "Aktif yap";
            btnKargoGuncelle.Enabled = btnKargoSil.Enabled = btnKargoPasif.Enabled = true;
        }

        private void KargoTemizle()
        {
            seciliKargo = 0;
            txtKargoAd.Clear();
            nudKargoKucuk.Value = nudKargoBuyuk.Value = 0;
            btnKargoPasif.Text = "Pasif yap";
            btnKargoGuncelle.Enabled = btnKargoSil.Enabled = btnKargoPasif.Enabled = false;
            dgvKargo.ClearSelection();
        }

        private void btnKargoTemizle_Click(object sender, EventArgs e) => KargoTemizle();

        // Kargo işlemleri ortak: hata mesajı gösterilir, başarılıysa liste yenilenir
        private void KargoIslem(Action islem, string bitti)
        {
            if (!Dene(islem, "Kargo tarifesi")) return;
            KargoListele();
            lblDurum.Text = "✓ " + bitti;
        }

        private void btnKargoEkle_Click(object sender, EventArgs e)
        {
            if (!SayilarUygun("Kargo tarifesi", nudKargoKucuk, nudKargoBuyuk)) return;
            KargoIslem(() => KargoFirmalari.Ekle(txtKargoAd.Text, nudKargoKucuk.Value, nudKargoBuyuk.Value),
                $"Kargo firması eklendi: {txtKargoAd.Text.Trim()}");
        }

        private void btnKargoGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKargo == 0 || !SayilarUygun("Kargo tarifesi", nudKargoKucuk, nudKargoBuyuk)) return;
            KargoIslem(() => KargoFirmalari.Guncelle(ilkKargo with
                { Ad = txtKargoAd.Text, UcretKucuk = nudKargoKucuk.Value, UcretBuyuk = nudKargoBuyuk.Value }, ilkKargo),
                $"Kargo tarifesi güncellendi: {txtKargoAd.Text.Trim()}");
        }

        private void btnKargoSil_Click(object sender, EventArgs e)
        {
            if (KargoFirmalari.Bul(seciliKargo) is not { } firma) return;
            if (KargoFirmalari.KullanildiMi(firma.FirmaId))
            {
                // Kullanılmış firma silinmez; eski kayıtlar firmayı göstermeye devam eder
                if (!firma.Aktif)
                {
                    MessageBox.Show(this, $"\"{firma.Ad}\" servis kayıtlarında kullanıldığı için silinemez; zaten pasif.",
                                    "Kargo tarifesi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show(this, $"\"{firma.Ad}\" servis kayıtlarında kullanıldığı için silinemez.\nPasif yapılsın mı? " +
                                          "(Yeni kayıtlarda seçilemez, eski kayıtlar bozulmaz.)", "Kargo tarifesi",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                KargoIslem(() => KargoFirmalari.AktifYap(firma.FirmaId, false), $"Pasif yapıldı: {firma.Ad}");
                return;
            }
            if (MessageBox.Show(this, $"\"{firma.Ad}\" kargo tarifesinden silinsin mi?", "Kargo tarifesi",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            KargoIslem(() => KargoFirmalari.Sil(firma.FirmaId), $"Silindi: {firma.Ad}");
        }

        private void btnKargoPasif_Click(object sender, EventArgs e)
        {
            if (KargoFirmalari.Bul(seciliKargo) is not { } firma) return;
            KargoIslem(() => KargoFirmalari.AktifYap(firma.FirmaId, !firma.Aktif),
                       (firma.Aktif ? "Pasif yapıldı: " : "Aktif yapıldı: ") + firma.Ad);
        }

        private void btnIbanKaydet_Click(object sender, EventArgs e)
        {
            if (!Dene(() => KargoIslemleri.IbanKaydet(txtIban.Text, ilkIban), "Kargo tarifesi")) return;
            txtIban.Text = ilkIban = KargoIslemleri.Iban();
            lblDurum.Text = txtIban.Text.Length > 0 ? "✓ IBAN kaydedildi" : "✓ IBAN kaldırıldı";
        }

        #endregion

        // ---------------- Veri ve yedek ----------------

        private void YedekleriListele()
        {
            cmbYedek.DataSource = Yedekleme.Listele();
            btnGeriYukle.Enabled = cmbYedek.Items.Count > 0;
        }

        private void btnDemoSifirla_Click(object sender, EventArgs e)
        {
            const string baslik = "Demo verisine sıfırla";
            if (MessageBox.Show(this,
                    "Tüm servis kayıtları, müşteriler, stok, kullanıcılar ve fotoğraflar silinip örnek veri kurulacak.\n" +
                    "Önce Yedekler klasörüne otomatik yedek alınır.\n\nDevam edilsin mi?",
                    baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if (MessageBox.Show(this, "Emin misiniz? Sıfırlamadan sonra program yeniden başlatılır.",
                    baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            Yedek yedek;
            try
            {
                Cursor = Cursors.WaitCursor;
                yedek = Yedekleme.DemoyaSifirla();
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                HataGoster("Sıfırlama tamamlanamadı: " + HataBildirimi.Cevir(ex) + (ex is YedekHatasi ? "" :
                    "\n\nÖnceki veri Yedekler klasöründeyse \"Yedeği geri yükle\" ile dönebilirsiniz."), ex, baslik);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            MessageBox.Show(this, $"Örnek veri kuruldu. Önceki veri yedeklendi: {yedek.Ad}\nProgram yeniden başlatılıyor.",
                baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Yedekleme.YenidenBaslat();
        }

        private void btnGeriYukle_Click(object sender, EventArgs e)
        {
            const string baslik = "Yedeği geri yükle";
            if (cmbYedek.SelectedItem is not Yedek yedek) return;
            if (MessageBox.Show(this,
                    $"Mevcut veri, {cmbYedek.Text} tarihli yedekle değiştirilecek.\n" +
                    "Mevcut durum önce yedeklenir. Ardından program yeniden başlatılır.\n\nDevam edilsin mi?",
                    baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            Yedek oncesi;
            try
            {
                Cursor = Cursors.WaitCursor;
                oncesi = Yedekleme.GeriYukle(yedek);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                HataGoster("Geri yükleme tamamlanamadı: " + HataBildirimi.Cevir(ex), ex, baslik);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            MessageBox.Show(this, $"Yedek yüklendi. Önceki durum yedeklendi: {oncesi.Ad}\nProgram yeniden başlatılıyor.",
                baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
            Yedekleme.YenidenBaslat();
        }

        // Yedek işlemi hatası: önceki durum geri konamadıysa veri tutarsız olabilir, program yeniden açılır
        private void HataGoster(string mesaj, Exception ex, string baslik)
        {
            MessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (ex is YedekHatasi { YenidenBaslatilmali: true }) Yedekleme.YenidenBaslat();
            else YedekleriListele();
        }
    }
}
