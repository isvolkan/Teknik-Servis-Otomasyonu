using System.ComponentModel;
using System.Data;
using Microsoft.Data.Sqlite;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Teslim ve ödeme ekranı (Kabul): elden teslim ya da üç adımlı kargolu teslim.</summary>
    public partial class TeslimOdeme : UserControl
    {
        private readonly int istenenId;
        private int seciliId;
        private bool dolduruluyor;
        private KargoBilgisi kargo;   // seçili kaydın kargo bilgisi
        private decimal alinacak;     // ekranda gösterilen, şimdi alınacak tutar
        private bool darListe;        // dar pencere: fiş no ve cihaz müşteri hücresine yazılır

        private readonly ToolTip ipucu = new(); // kısaltılan metin ve tutarın tamamı
        private string kisiSatirlari, arizaSatiri, aksesuarSatiri;

        public TeslimOdeme()
        {
            InitializeComponent();
            Disposed += (_, _) => ipucu.Dispose();
        }

        /// <summary>Belirli bir kayıt seçili olarak açar (servis detayından).</summary>
        public TeslimOdeme(int servisId) : this()
        {
            istenenId = servisId;
        }

        private void TeslimOdeme_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Yardimci.TabloBicimle(dgvHazir);
            Yardimci.TabloBicimle(dgvKalemler);
            // Dar pencerede adet ve tutar içeriği kadar yer kaplar, kalan yer kalem adınındır
            void KalemleriYerlestir()
            {
                bool dar = dgvKalemler.Width < LogicalToDeviceUnits(480);
                colAdet.AutoSizeMode = colTutar.AutoSizeMode = dar ? DataGridViewAutoSizeColumnMode.AllCells : DataGridViewAutoSizeColumnMode.Fill;
            }
            dgvKalemler.SizeChanged += (_, _) => KalemleriYerlestir();
            KalemleriYerlestir();
            colFis.AutoSizeMode = colTur.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells; // "Kargo bekliyor" kırpılmasın
            colFis.DefaultCellStyle.Padding = colTur.DefaultCellStyle.Padding = new Padding(0, 0, 8, 0); // son harf kenara yapışmasın
            dgvHazir.CellFormatting += dgvHazir_CellFormatting;
            lblAsama.SizeChanged += (_, _) => { if (IsHandleCreated) BeginInvoke(DugmeleriYerlestir); }; // yerleşim bittikten sonra
            ListeBicimle();
            Listele(istenenId);
            // İstenen kayıt listede yoksa (ör. zaten teslim edilmiş) yine detayını göster
            if (istenenId > 0 && seciliId != istenenId) Goster(istenenId);
        }

        // id > 0: o satırı seçer; 0: ilk satır; -1: hiçbirini seçmez
        private void Listele(int id)
        {
            bool kargoyaVerilen = chkKargoyaVerilen.Checked;
            var t = kargoyaVerilen
                ? Veritabani.Tablo(
                    "SELECT s.ServisID + 0 AS ServisID, s.FisNo || '' AS FisNo, m.AdSoyad || '' AS AdSoyad, " +
                    "mo.Marka || ' ' || mo.ModelAdi AS Cihaz, 'Kargoda' AS Tur " +
                    "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                    "JOIN Modeller mo ON mo.ModelID = c.ModelID " +
                    "WHERE s.DonusSekli = @k AND s.DonusTakipNo IS NOT NULL AND s.Durum IN (@t, @i) " +
                    "ORDER BY s.TeslimTarihi DESC LIMIT 200",
                    ("@k", DonusSekli.Kargo), ("@t", Durumlar.TeslimEdildi), ("@i", Durumlar.IadeEdildi))
                : Veritabani.Tablo(
                    "SELECT s.ServisID + 0 AS ServisID, s.FisNo || '' AS FisNo, m.AdSoyad || '' AS AdSoyad, " +
                    "mo.Marka || ' ' || mo.ModelAdi AS Cihaz, " +
                    "CASE WHEN s.DonusSekli = @k AND s.DonusOdemeTarihi IS NOT NULL THEN 'Kargo bekliyor' " +
                    "     WHEN s.DonusSekli = @k THEN 'Kargo · ödeme' WHEN s.IadeMi = 1 THEN 'İade' ELSE 'Teslim' END AS Tur " +
                    "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                    "JOIN Modeller mo ON mo.ModelID = c.ModelID WHERE s.Durum = @d ORDER BY s.GelisTarihi",
                    ("@d", Durumlar.TeslimeHazir), ("@k", DonusSekli.Kargo));

            dolduruluyor = true;
            dgvHazir.Rows.Clear();
            DataGridViewRow secilecek = null;
            foreach (DataRow r in t.Rows)
            {
                var satir = dgvHazir.Rows[dgvHazir.Rows.Add(r["FisNo"], r["AdSoyad"], r["Cihaz"], r["Tur"])];
                satir.Tag = Convert.ToInt32(r["ServisID"]);
                if ((int)satir.Tag == id) secilecek = satir;
            }
            if (id == 0 && dgvHazir.Rows.Count > 0) secilecek = dgvHazir.Rows[0];
            if (secilecek != null) dgvHazir.CurrentCell = secilecek.Cells[colMusteri.Index]; // müşteri sütunu dar ekranda da görünür
            else Yardimci.SatirSec(dgvHazir, _ => false);
            dolduruluyor = false;

            lblListe.Text = kargoyaVerilen ? $"Kargoya verilenler ({t.Rows.Count})" : $"Teslime hazır kayıtlar ({t.Rows.Count})";
            Goster(secilecek?.Tag is int s ? s : 0);
        }

        private string servisAciklama;

        private void Goster(int id)
        {
            seciliId = id;
            kargo = null;
            dgvKalemler.Rows.Clear();
            if (id <= 0)
            {
                Bosalt(dgvHazir.Rows.Count == 0
                    ? chkKargoyaVerilen.Checked ? "Kargoya verilen kayıt yok" : "Teslim bekleyen kayıt yok"
                    : "Kayıt seçin");
                return;
            }

            var kayit = Veritabani.Tablo(
                "SELECT s.FisNo || '' AS FisNo, s.Durum || '' AS Durum, s.GelisTarihi || '' AS GelisTarihi, " +
                "s.ArizaTanimi || '' AS Ariza, COALESCE(s.Aksesuarlar, '-') AS Aksesuarlar, s.Ucret, " +
                "m.AdSoyad || '' AS AdSoyad, m.Telefon || '' AS Telefon, mo.Marka || ' ' || mo.ModelAdi AS Cihaz, c.SeriNo || '' AS SeriNo " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "JOIN Modeller mo ON mo.ModelID = c.ModelID WHERE s.ServisID = @s", ("@s", id));
            if (kayit.Rows.Count == 0)
            {
                Bosalt("Kayıt bulunamadı");
                return;
            }
            var r = kayit.Rows[0];
            kargo = KargoIslemleri.Oku(id);

            string durum = (string)r["Durum"];
            bool hazir = durum == Durumlar.TeslimeHazir;
            bool bitti = durum == Durumlar.TeslimEdildi || durum == Durumlar.IadeEdildi;
            var hesap = KabulIslemleri.Hesapla(id);
            decimal tutar = bitti && r["Ucret"] != DBNull.Value ? Convert.ToDecimal(r["Ucret"]) : hesap.Tutar;

            lblBaslik.Text = $"{r["FisNo"]} · {r["Cihaz"]}";
            kisiSatirlari = $"Müşteri: {r["AdSoyad"]} · {r["Telefon"]}\n" +
                            $"Seri no: {r["SeriNo"]} · Geliş: {Yardimci.Tarih(KabulIslemleri.TarihOku(r["GelisTarihi"]))} · " +
                            $"{KargoIslemleri.GelisMetni(kargo)}\n";
            arizaSatiri = $"Arıza: {r["Ariza"]}";
            aksesuarSatiri = $"Aksesuarlar: {r["Aksesuarlar"]}";
            BilgiYaz();

            servisAciklama = hesap.Aciklama;
            dgvKalemler.Rows.Add(hesap.Aciklama, 1, Yardimci.Para(tutar));
            var parcalar = Veritabani.Tablo(
                "SELECT p.ParcaAdi || '' AS Parca, t.Adet + 0 AS Adet FROM ParcaTalepleri t " +
                "JOIN Parcalar p ON p.ParcaID = t.ParcaID WHERE t.ServisID = @s AND t.Durum = 'Verildi'", ("@s", id));
            foreach (DataRow p in parcalar.Rows)
                dgvKalemler.Rows.Add("Parça: " + p["Parca"], p["Adet"], "fiyata dahil");
            dgvKalemler.ClearSelection();

            lblNot.Text = hazir
                ? hesap.IadeMi ? "İade işlemi: garanti verilmez."
                    : GarantiIslemleri.GarantiBitisi(id, DateTime.Now, false) is { } bitis
                        ? $"Teslimde garanti bitişi: {Yardimci.Tarih(KabulIslemleri.TarihOku(bitis))}"
                          + (hesap.Garantide ? " (önceki garantinin tarihi, bu onarımla uzamaz)" : "")
                        : "Teslimde garanti verilmez."
                : bitti ? $"Bu kayıt kapanmış: {durum}." : $"Henüz teslime hazır değil: {durum}.";

            KargoDoldur();
            Guncelle();
        }

        private void pnlDetay_Resize(object sender, EventArgs e) => BilgiYaz();

        // Uzun arıza aksesuarları görünmez kılmasın: sığmazsa ikisi de tek satır, tamamı ipucunda
        private void BilgiYaz()
        {
            if (string.IsNullOrEmpty(arizaSatiri)) return;
            string metin = kisiSatirlari + arizaSatiri + "\n" + aksesuarSatiri, tamami = null;
            using (var olcu = new Label { Font = lblBilgi.Font, UseCompatibleTextRendering = lblBilgi.UseCompatibleTextRendering, Text = metin })
                if (olcu.GetPreferredSize(new Size(lblBilgi.Width, 0)).Height > lblBilgi.Height)
                {
                    tamami = metin;
                    metin = kisiSatirlari + UzunMetin.TekSatir(arizaSatiri, lblBilgi.Font, lblBilgi.Width) + "\n" +
                            UzunMetin.TekSatir(aksesuarSatiri, lblBilgi.Font, lblBilgi.Width);
                }
            if (lblBilgi.Text != metin) lblBilgi.Text = metin;
            ipucu.SetToolTip(lblBilgi, tamami);
        }

        // Büyük tutar yanındaki garanti notunun üstüne binmez, yazısı küçülür
        private void TutarYaz(decimal tutar) =>
            TutarYazisi.Sigdir(lblTutar, lblNot.Left - lblTutar.Left, 24F, 12F, "", tutar, ipucu);

        private void Bosalt(string baslik)
        {
            lblBaslik.Text = baslik;
            arizaSatiri = null;
            lblBilgi.Text = lblNot.Text = lblAsama.Text = "";
            TutarYaz(0);
            alinacak = 0;
            btnTeslim.Enabled = btnFis.Enabled = rdoNakit.Enabled = rdoKart.Enabled = rdoHavale.Enabled = false;
            btnFis.Visible = false;
            btnTeslim.Visible = true;
            lblTeslimSekli.Visible = pnlTeslimSekli.Visible = pnlKargo.Visible = false;
            foreach (var c in new Control[] { btnKargoHazirla, btnOdemeAlindi, txtTakipNo, btnKargoyaVer, btnTakipDuzelt, btnGeriDondu })
                c.Visible = false;
        }

        // Dar pencerede (1024) liste daralır, fiş no ve cihaz müşteri adının üstüne ve altına yazılır;
        // detay paneli yatay kaydırmasız kalır
        private void TeslimOdeme_Resize(object sender, EventArgs e)
        {
            const int kenar = 20, ara = 16, detayEnAz = 472;
            int liste = Math.Clamp(ClientSize.Width - 2 * kenar - ara - detayEnAz, 280, 480);
            // "Kargoya verilenler" kutusu başlığın sağına sığmıyorsa başlığın altına iner, liste aşağı kayar
            bool altSatir = lblListe.Right + 8 + chkKargoyaVerilen.Width > 20 + liste;
            chkKargoyaVerilen.Location = altSatir ? new Point(20, 40) : new Point(20 + liste - chkKargoyaVerilen.Width, 16);
            int ust = altSatir ? 68 : 42;
            dgvHazir.SetBounds(20, ust, liste, ClientSize.Height - ust - 20);
            darListe = liste < 400;
            ListeBicimle();
            pnlDetay.Left = dgvHazir.Right + ara;
            pnlDetay.Width = ClientSize.Width - pnlDetay.Left - kenar;
        }

        private void ListeBicimle()
        {
            colFis.Visible = colCihaz.Visible = !darListe;
            colMusteri.HeaderText = darListe ? "Kayıt" : "Müşteri";
            colMusteri.DefaultCellStyle.WrapMode = darListe ? DataGridViewTriState.True : DataGridViewTriState.NotSet;
            dgvHazir.AutoSizeRowsMode = darListe ? DataGridViewAutoSizeRowsMode.AllCells : DataGridViewAutoSizeRowsMode.None;
            if (!darListe)
                foreach (DataGridViewRow satir in dgvHazir.Rows) satir.Height = dgvHazir.RowTemplate.Height;
        }

        private void dgvHazir_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (!darListe || e.RowIndex < 0 || e.ColumnIndex != colMusteri.Index) return;
            var hucreler = dgvHazir.Rows[e.RowIndex].Cells;
            e.Value = $"{hucreler[colFis.Index].Value}\n{e.Value}\n{hucreler[colCihaz.Index].Value}";
            e.FormattingApplied = true;
        }

        private void dgvHazir_SelectionChanged(object sender, EventArgs e)
        {
            if (!dolduruluyor && dgvHazir.SelectedRows.Count > 0 && dgvHazir.SelectedRows[0].Tag is int id)
                Goster(id);
        }

        private void chkKargoyaVerilen_CheckedChanged(object sender, EventArgs e)
        {
            if (!dolduruluyor) Listele(0);
        }

        // ---------- elden teslim ----------

        private string SeciliOdemeTuru() =>
            rdoHavale.Checked ? OdemeTuru.Havale : rdoKart.Checked ? OdemeTuru.Kart : OdemeTuru.Nakit;

        private void btnTeslim_Click(object sender, EventArgs e)
        {
            int id = seciliId;
            string tur = SeciliOdemeTuru();
            string soru = alinacak > 0
                ? $"{Yardimci.Para(alinacak)} ({tur}) alınıp cihaz elden teslim edilsin mi?"
                : "Ücret alınmadan cihaz elden teslim edilsin mi?";
            if (MessageBox.Show(this, soru, "Teslim ve ödeme", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                KabulIslemleri.TeslimEt(id, tur, Oturum.Id);
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException)
            {
                MessageBox.Show(this, "Teslim yapılamadı: " + HataBildirimi.Cevir(hata), "Teslim ve ödeme",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Listele(id);
                if (seciliId != id) Goster(id);
                return;
            }

            Listele(-1);
            Goster(id);
            FisSor(id);
        }

        private void FisSor(int id)
        {
            if (MessageBox.Show(this, "Teslim tamamlandı. Teslim fişi yazdırılsın mı?", "Teslim ve ödeme",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                FisYazdir.TeslimFisi(id);
        }

        private void btnFis_Click(object sender, EventArgs e) => FisYazdir.TeslimFisi(seciliId);

        #region Kargolu teslim

        // Seçili kaydın kargo alanlarını doldurur: firma geliş firmasından, ücret tarifeden, adres müşteriden
        private void KargoDoldur()
        {
            dolduruluyor = true;
            rdoTeslimKargo.Checked = kargo.DonusSekli == DonusSekli.Kargo
                                     || (kargo.DonusSekli == null && kargo.GelisSekli == "Kargo");
            rdoTeslimElden.Checked = !rdoTeslimKargo.Checked;

            cmbKargoFirma.Items.Clear();
            foreach (var f in KargoFirmalari.Listele())
                if (f.Aktif || f.FirmaId == kargo.DonusFirmaId)
                    cmbKargoFirma.Items.Add(new ListeOgesi(f.FirmaId, f.Ad));
            var firmalar = cmbKargoFirma.Items.Cast<ListeOgesi>().ToList();
            cmbKargoFirma.SelectedItem =
                firmalar.FirstOrDefault(f => f.Id == kargo.DonusFirmaId)
                ?? firmalar.FirstOrDefault(f => f.Ad == kargo.GelisFirma)
                ?? firmalar.FirstOrDefault();

            nudKargoUcret.Value = kargo.DonusFirmaId != null ? kargo.KargoUcreti
                : cmbKargoFirma.SelectedItem is ListeOgesi secili ? KargoIslemleri.Ucret(kargo.ServisId, secili.Id) : 0;
            txtAdres.Text = kargo.DonusAdres ?? kargo.MusteriAdres ?? "";
            chkAdresKaydet.Visible = string.IsNullOrWhiteSpace(kargo.MusteriAdres);
            txtTakipNo.Text = kargo.Asama == KargoAsamasi.KargoyaVerildi ? kargo.DonusTakipNo : "";
            dolduruluyor = false;
        }

        // Teslim şekline ve kargo aşamasına göre tutar, kalemler ve düğmeler
        private void Guncelle()
        {
            if (kargo == null) return;
            bool hazir = kargo.Durum == Durumlar.TeslimeHazir;
            bool bitti = kargo.Durum == Durumlar.TeslimEdildi || kargo.Durum == Durumlar.IadeEdildi;
            var asama = kargo.Asama;
            bool kargoModu = rdoTeslimKargo.Checked;
            bool duzenlenebilir = hazir && asama is KargoAsamasi.Yok or KargoAsamasi.OdemeBekliyor;

            // Para: kargo ücreti ödemeden önce ekrandaki değer, sonra kayıttaki değer (tek model: KargoIslemleri.Para)
            decimal? ekrandakiKargo = !kargoModu ? 0 : duzenlenebilir ? (kargo.Garantide ? 0 : nudKargoUcret.Value) : null;
            var para = KargoIslemleri.Para(kargo, ekrandakiKargo);

            lblTeslimSekli.Visible = pnlTeslimSekli.Visible = hazir || asama == KargoAsamasi.KargoyaVerildi;
            // Kargo ücreti alındıysa (bu ya da önceki gönderimde) elden teslime dönülmez; kural KabulIslemleri.TeslimEt ile aynı
            pnlTeslimSekli.Enabled = hazir && para.OdenenKargo == 0
                                     && (duzenlenebilir || (asama == KargoAsamasi.KargoBekliyor && kargo.KargoUcreti == 0));
            pnlKargo.Visible = kargoModu && (hazir || asama == KargoAsamasi.KargoyaVerildi);
            // Ödemeden sonra firma ve ücret kilitli; adres kargoya verilene kadar düzeltilebilir
            pnlKargo.Enabled = duzenlenebilir || asama == KargoAsamasi.KargoBekliyor;
            cmbKargoFirma.Enabled = chkAdresKaydet.Enabled = duzenlenebilir;
            nudKargoUcret.Enabled = duzenlenebilir && !kargo.Garantide;
            txtAdres.Enabled = duzenlenebilir || asama == KargoAsamasi.KargoBekliyor;

            var firma = cmbKargoFirma.SelectedItem as ListeOgesi;
            decimal tarife = firma != null ? KargoIslemleri.Ucret(kargo.ServisId, firma.Id) : 0;
            lblTarife.Text = firma == null ? "Aktif kargo firması yok"
                : kargo.Garantide ? "Garanti kapsamında: ücretsiz"
                : $"Tarife: {Yardimci.Para(tarife)} ({(kargo.TasimaSinifi == TasimaSinifi.Kucuk ? "küçük" : "büyük")} paket)";

            bool odendi = asama == KargoAsamasi.KargoBekliyor && para.OdemeAlindi; // ödendi, kargoya verilmeyi bekliyor
            if (bitti)
            {
                alinacak = 0;
                lblTutarBaslik.Text = "Tahsil edilen";
                TutarYaz(para.Genel);
            }
            else if (odendi)
            {
                alinacak = para.Alinacak;
                lblTutarBaslik.Text = "Ödendi";
                TutarYaz(para.Genel);
            }
            else
            {
                alinacak = para.Alinacak;
                lblTutarBaslik.Text = "Alınacak tutar";
                TutarYaz(alinacak);
            }

            // Kalem dökümü lblTutar ile aynı toplamı verir. Kapanmış ya da ödemesi alınmış kayıtta tahsil edilen
            // (servis + bütün kargolar); açık kayıtta alınacak: servis satırı kalan bedeli, kargo satırı bekleyen ücreti yazar, daha önce ödenen ekte görünür
            foreach (var satir in dgvKalemler.Rows.Cast<DataGridViewRow>().Where(s => s.Tag as string == "kargo").ToList())
                dgvKalemler.Rows.Remove(satir);
            string Odenen(decimal odenen) => bitti || odenen <= 0 ? "" : odendi ? " (ödendi)" : $" ({Yardimci.Para(odenen)} ödendi)";
            decimal odenenServis = para.ServisTutari - para.ServisKalani;
            if (dgvKalemler.Rows.Count > 0)
            {
                dgvKalemler.Rows[0].Cells[0].Value = servisAciklama + Odenen(odenenServis);
                dgvKalemler.Rows[0].Cells[2].Value = Yardimci.Para(bitti || odendi ? para.ServisTutari : para.ServisKalani);
            }
            string firmaAdi = firma?.Ad ?? kargo.DonusFirma;
            if (kargoModu && firmaAdi != null || para.OdenenKargo > 0)
            {
                string aciklama = $"Kargo · {firmaAdi}" + (kargo.Garantide ? " (garanti)" : "") + Odenen(para.OdenenKargo);
                int i = dgvKalemler.Rows.Add(aciklama, 1, Yardimci.Para(bitti || odendi ? para.ToplamKargo : para.BekleyenKargo));
                dgvKalemler.Rows[i].Tag = "kargo";
            }
            colTutar.MinimumWidth = colTutar.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true); // tutar "…" ile kesilmez
            dgvKalemler.ClearSelection();

            // Ödemeyle onaylanacak değerler kayıttakinden farklıysa önce bildirim güncellenir (müşteriye bildirilen tutar alınır)
            bool degisti = asama == KargoAsamasi.OdemeBekliyor && kargoModu
                           && (firma?.Id != kargo.DonusFirmaId || para.BekleyenKargo != kargo.KargoUcreti
                               || txtAdres.Text.Trim() != (kargo.DonusAdres ?? ""));

            // Ödeme türü: kargoda yalnız kart / havale, eldende üçü de
            lblOdeme.Visible = rdoNakit.Visible = rdoKart.Visible = rdoHavale.Visible = hazir;
            bool odemeVar = hazir && alinacak > 0 && (!kargoModu || duzenlenebilir);
            rdoNakit.Enabled = odemeVar && !kargoModu;
            rdoKart.Enabled = rdoHavale.Enabled = odemeVar;
            if (kargoModu && rdoNakit.Checked) rdoKart.Checked = true;

            btnTeslim.Visible = !kargoModu && hazir;
            btnTeslim.Enabled = hazir;
            btnTeslim.Text = alinacak > 0 ? "Teslim et ve ödemeyi al" : "Teslim et";
            btnKargoHazirla.Visible = btnOdemeAlindi.Visible = kargoModu && duzenlenebilir;
            btnKargoHazirla.Text = asama == KargoAsamasi.OdemeBekliyor ? "1 · Bildirimi güncelle" : "1 · Müşteriye toplamı bildir";
            btnOdemeAlindi.Enabled = asama == KargoAsamasi.OdemeBekliyor && !degisti;
            txtTakipNo.Visible = kargoModu && asama is KargoAsamasi.KargoBekliyor or KargoAsamasi.KargoyaVerildi;
            btnKargoyaVer.Visible = kargoModu && asama == KargoAsamasi.KargoBekliyor;
            btnTakipDuzelt.Visible = btnGeriDondu.Visible = kargoModu && asama == KargoAsamasi.KargoyaVerildi;
            btnFis.Visible = btnFis.Enabled = bitti;

            lblAsama.Text = !kargoModu ? ""
                : asama switch
                {
                    KargoAsamasi.Yok when hazir && firma == null => "Önce Ayarlar > Kargo tarifesi'nden bir firmayı aktif edin.",
                    KargoAsamasi.Yok when hazir => "Firma, ücret ve adresi kontrol edip müşteriye bildirin.",
                    KargoAsamasi.OdemeBekliyor when degisti => "Değişiklik var: ödeme almadan önce 1 · Bildirimi güncelle'ye basın.",
                    KargoAsamasi.OdemeBekliyor => "Ödeme bekleniyor · " + KargoIslemleri.DonusMetni(kargo),
                    KargoAsamasi.KargoBekliyor => para.OdemeAlindi
                        ? "Kargo bekliyor · ödeme alındı, takip no girip kargoya verin"
                        : "Kargo bekliyor · ödenecek tutar yok, takip no girip kargoya verin",
                    KargoAsamasi.KargoyaVerildi => KargoIslemleri.DonusMetni(kargo),
                    _ => "",
                };
            AltiYerlestir(kargoModu && (hazir || asama == KargoAsamasi.KargoyaVerildi), hazir && kargo.MusteriAdres is null or "");
        }

        // Ödeme satırı ve düğmeler üstteki bloğun hemen altına gelir: 1024×768'de elden teslim düğmesi kesilmez
        private void AltiYerlestir(bool kargoGorunur, bool adresKutusu)
        {
            int ust = pnlKargo.Top + 6;
            if (kargoGorunur)
            {
                pnlKargo.Height = (adresKutusu ? chkAdresKaydet.Bottom : txtAdres.Bottom) + 2;
                ust = pnlKargo.Bottom + 4;
            }
            rdoNakit.Top = rdoKart.Top = rdoHavale.Top = ust;
            lblOdeme.Top = ust + 2;
            lblAsama.Top = ust + 28;
            lblAsama.Visible = kargoGorunur; // elden teslimde boş, düğme onun yerine çıkar
            asamaGorunur = kargoGorunur;
            DugmeleriYerlestir();
        }

        private bool asamaGorunur;

        // Aşama notu çoğunlukla tek satır; boyu metne ve genişliğe göre, yoksa 768 px yükseklikte düğmeler kesiliyor
        private void DugmeleriYerlestir()
        {
            lblAsama.Height = TextRenderer.MeasureText(lblAsama.Text, lblAsama.Font, new Size(lblAsama.Width, int.MaxValue),
                                                       TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + 2;
            int dugme = asamaGorunur ? lblAsama.Bottom + 2 : lblAsama.Top + 8;
            foreach (var c in new Control[] { btnTeslim, btnKargoHazirla, btnOdemeAlindi, btnKargoyaVer, btnTakipDuzelt, btnGeriDondu })
                c.Top = dugme;
            txtTakipNo.Top = dugme + 4;
        }

        private void rdoTeslimSekli_CheckedChanged(object sender, EventArgs e)
        {
            if (!dolduruluyor && ((RadioButton)sender).Checked) Guncelle();
        }

        private void cmbKargoFirma_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dolduruluyor || kargo == null) return;
            if (cmbKargoFirma.SelectedItem is ListeOgesi f)
            {
                dolduruluyor = true;
                nudKargoUcret.Value = KargoIslemleri.Ucret(kargo.ServisId, f.Id);
                dolduruluyor = false;
            }
            Guncelle();
        }

        private void nudKargoUcret_ValueChanged(object sender, EventArgs e)
        {
            if (!dolduruluyor) Guncelle();
        }

        private void txtAdres_TextChanged(object sender, EventArgs e)
        {
            if (!dolduruluyor) Guncelle();
        }

        // Bir kargo adımını çalıştırır; hata olursa gösterir, sonra kaydı yeniden yükler
        private bool KargoAdimi(Action adim)
        {
            int id = seciliId;
            bool tamam = true;
            try
            {
                adim();
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(hata), "Kargolu teslim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tamam = false;
            }
            Listele(id);
            if (seciliId != id) Goster(id);
            return tamam;
        }

        private bool KargoUcretiUygun()
        {
            if (SayiKutusu.IlkHata(nudKargoUcret) is not { } hata) return true;
            MessageBox.Show(this, hata, "Kargolu teslim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        // Adım 1: firma, ücret, adres kaydedilir; müşteriye toplam ve ödeme yolu bildirilir
        private void btnKargoHazirla_Click(object sender, EventArgs e)
        {
            if (cmbKargoFirma.SelectedItem is not ListeOgesi firma)
            {
                MessageBox.Show(this, "Önce bir kargo firması seçin.", "Kargolu teslim");
                return;
            }
            if (!KargoUcretiUygun()) return;
            KargoAdimi(() => KargoIslemleri.Hazirla(seciliId, firma.Id, nudKargoUcret.Value, txtAdres.Text,
                                                    chkAdresKaydet.Visible && chkAdresKaydet.Checked, Oturum.Id));
        }

        // Adım 2: ödeme alındı (kart / havale); durum Teslime hazır kalır, aşama "Kargo bekliyor"
        private void btnOdemeAlindi_Click(object sender, EventArgs e)
        {
            if (!KargoUcretiUygun()) return;
            string tur = rdoHavale.Checked ? OdemeTuru.Havale : OdemeTuru.Kart;
            if (alinacak > 0 && MessageBox.Show(this, $"{Yardimci.Para(alinacak)} ({tur}) alındı mı?", "Kargolu teslim",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            decimal onaylanan = alinacak;
            KargoAdimi(() => KargoIslemleri.OdemeAl(seciliId, tur, Oturum.Id, onaylanan));
        }

        // Adım 3: takip no zorunlu; kayıt Teslim edildi (iade ise İade edildi) olur
        private void btnKargoyaVer_Click(object sender, EventArgs e)
        {
            int id = seciliId;
            string adres = txtAdres.Text;
            if (KargoAdimi(() => KargoIslemleri.KargoyaVer(id, txtTakipNo.Text, Oturum.Id, adres)))
                FisSor(id);
        }

        // Takip no yanlış girildiyse: eski → yeni Düzeltme notu, müşteriye yeni numara bildirilir
        private void btnTakipDuzelt_Click(object sender, EventArgs e)
        {
            string yeni = txtTakipNo.Text.Trim();
            if (MessageBox.Show(this, $"Takip no {kargo.DonusTakipNo} → {yeni} olarak düzeltilsin mi?", "Kargolu teslim",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            KargoAdimi(() => KargoIslemleri.TakipNoDuzelt(seciliId, yeni, Oturum.Id));
        }

        // Kargo servise geri döndü: kayıt Teslime hazır'a döner ve hazır listesinde seçilir
        private void btnGeriDondu_Click(object sender, EventArgs e)
        {
            int id = seciliId;
            using var pencere = new KargoGeriDondu(id);
            if (pencere.ShowDialog(this) != DialogResult.OK) return;
            dolduruluyor = true;
            chkKargoyaVerilen.Checked = false;
            dolduruluyor = false;
            Listele(id);
        }

        #endregion
    }
}
