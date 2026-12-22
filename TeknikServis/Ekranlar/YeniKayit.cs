using System.Collections;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.Sqlite;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Yeni kayıt ekranı (Kabul): cihaz kabulü ve kabul fişi.</summary>
    public partial class YeniKayit : UserControl
    {
        private readonly PictureBox[] fotoKutulari;
        private readonly List<string> fotolar = new(); // seçilen dosyaların tam yolu
        private int kayitliServisId;
        private Label lblModelDuzey;

        public YeniKayit()
        {
            InitializeComponent();
            lblModelDuzey = KatalogOnerici.EtiketOlustur(picModel);
            fotoKutulari = new[] { picFoto1, picFoto2, picFoto3, picFoto4 };
            FotoKutusu.YerTutucu(picModel, "Model görseli yok");
            foreach (var kutu in fotoKutulari) FotoKutusu.YerTutucu(kutu, "+");
            cmbMusteri.TextChanged += (s, e) => CihazlariDoldur();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (btnYeniModel != null) ModelSatiriniYerlestir();
        }

        // Dar pencerede düğme kısalır, model listesi 100 pikselin altına inmez. Sağ kenar üstteki düğmeden alınır:
        // satırın kendi eski konumu, ekran son boyunu almadan hesaplanmış olabilir.
        private void ModelSatiriniYerlestir()
        {
            int sag = btnYeniMusteri.Right, bosluk = LogicalToDeviceUnits(6);
            bool dar = sag - LogicalToDeviceUnits(104) - bosluk - cmbModel.Left < LogicalToDeviceUnits(100);
            btnYeniModel.Text = dar ? "+ Model" : "+ Yeni model";
            btnYeniModel.Width = LogicalToDeviceUnits(dar ? 78 : 104);
            btnYeniModel.Left = sag - btnYeniModel.Width;
            cmbModel.Width = btnYeniModel.Left - bosluk - cmbModel.Left;
        }

        private void YeniKayit_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Yardimci.TabloBicimle(dgvCihazlar);
            MusterileriDoldur();
            TurleriDoldur();
            GelisFirmalariniDoldur();

            Doldur(lstTeknisyen.Items,
                "SELECT k.KullaniciID AS Id, k.AdSoyad || '' AS Ad, " +
                "(SELECT COUNT(*) FROM ServisKayitlari s WHERE s.TeknisyenID = k.KullaniciID AND s.Durum NOT IN (@t, @i)) AS Acik " +
                "FROM Kullanicilar k WHERE k.Rol = 'Teknisyen' AND k.AktifMi = 1 ORDER BY Acik, Ad",
                r => $"{r["Ad"]} · {r["Acik"]} açık iş",
                ("@t", Durumlar.TeslimEdildi), ("@i", Durumlar.IadeEdildi));
        }

        // ---------- listeler ----------

        private static void Doldur(IList liste, string sql, Func<DataRow, string> yazi,
                                   params (string ad, object deger)[] parametreler)
        {
            liste.Clear();
            foreach (DataRow r in Veritabani.Tablo(sql, parametreler).Rows)
                liste.Add(new ListeOgesi(Convert.ToInt64(r["Id"]), yazi(r)));
        }

        private static void Doldur(ComboBox kutu, string sql, params (string ad, object deger)[] parametreler) =>
            Doldur(kutu.Items, sql, r => Convert.ToString(r["Ad"]), parametreler);

        private static void Sec(ComboBox kutu, Func<ListeOgesi, bool> kosul) =>
            kutu.SelectedItem = kutu.Items.Cast<ListeOgesi>().FirstOrDefault(kosul);

        private void MusterileriDoldur() =>
            Doldur(cmbMusteri.Items,
                "SELECT MusteriID AS Id, AdSoyad || '' AS Ad, Telefon || '' AS Tel, COALESCE(KullaniciAdi, '') AS Uye " +
                "FROM Musteriler ORDER BY AdSoyad",
                r => $"{r["Ad"]} · {r["Tel"]}" + (Convert.ToString(r["Uye"]).Length > 0 ? " · Üye" : ""));

        private void TurleriDoldur() =>
            Doldur(cmbTur, "SELECT TurID AS Id, TurAdi || '' AS Ad FROM CihazTurleri ORDER BY TurAdi");

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbMarka.Items.Clear();
            cmbModel.Items.Clear();
            ModelResmiGoster();
            if (cmbTur.SelectedItem is ListeOgesi tur)
                Doldur(cmbMarka, "SELECT MIN(ModelID) AS Id, Marka AS Ad FROM Modeller WHERE TurID = @t GROUP BY Marka ORDER BY Marka",
                       ("@t", tur.Id));
        }

        private void cmbMarka_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbModel.Items.Clear();
            ModelResmiGoster();
            if (cmbTur.SelectedItem is ListeOgesi tur && cmbMarka.SelectedItem is ListeOgesi marka)
                Doldur(cmbModel, "SELECT ModelID AS Id, ModelAdi || '' AS Ad FROM Modeller WHERE TurID = @t AND Marka = @m ORDER BY ModelAdi",
                       ("@t", tur.Id), ("@m", marka.Ad));
        }

        private void cmbModel_SelectedIndexChanged(object sender, EventArgs e) => ModelResmiGoster();

        private void ModelResmiGoster()
        {
            string dosya = cmbModel.SelectedItem is ListeOgesi model
                ? Veritabani.Deger("SELECT FotoDosya FROM Modeller WHERE ModelID = @m", ("@m", model.Id)) as string
                : null;
            FotoKutusu.Goster(picModel, string.IsNullOrEmpty(dosya) ? null : Path.Combine(Veritabani.FotoKlasoru, dosya));
            KatalogOnerici.EtiketGoster(lblModelDuzey, dosya);
        }

        private ListeOgesi SeciliMusteri()
        {
            int i = cmbMusteri.FindStringExact(cmbMusteri.Text);
            return i < 0 ? null : (ListeOgesi)cmbMusteri.Items[i];
        }

        private void btnYeniMusteri_Click(object sender, EventArgs e)
        {
            using var pencere = new YeniMusteri();
            if (pencere.ShowDialog(this) != DialogResult.OK) return;
            MusterileriDoldur();
            Sec(cmbMusteri, m => m.Id == pencere.MusteriId);
        }

        private void btnYeniModel_Click(object sender, EventArgs e)
        {
            using var pencere = new YeniModel((cmbTur.SelectedItem as ListeOgesi)?.Id ?? 0);
            if (pencere.ShowDialog(this) != DialogResult.OK) return;
            ModelSec(pencere.TurId, pencere.Marka, pencere.ModelId);
        }

        private void ModelSec(long turId, string marka, long modelId)
        {
            TurleriDoldur();
            cmbMarka.Items.Clear();
            cmbModel.Items.Clear();
            Sec(cmbTur, t => t.Id == turId);
            Sec(cmbMarka, m => string.Equals(m.Ad, marka, StringComparison.OrdinalIgnoreCase));
            Sec(cmbModel, m => m.Id == modelId);
        }

        // ---------- seri no / garanti ----------

        private void txtSeriNo_Leave(object sender, EventArgs e)
        {
            pnlGaranti.Visible = false;
            string seri = txtSeriNo.Text.Trim();
            if (seri.Length == 0) return;
            if (SeriNoKurali.Hata(seri) is { } kuralHatasi)
            {
                SeritGoster(kuralHatasi, Tema.Zemin, Tema.Hata);
                return;
            }
            string fark = secilenSeri != null && !string.Equals(seri, secilenSeri, StringComparison.OrdinalIgnoreCase)
                ? $"Seri no, seçilen cihazdan farklı ({secilenSeri})." : null;

            // Daha önce gelen cihazsa tür/marka/model (ve boşsa müşteri) otomatik seçilir
            var t = Veritabani.Tablo(
                "SELECT c.MusteriID + 0 AS MusteriID, mo.ModelID + 0 AS ModelID, mo.TurID + 0 AS TurID, mo.Marka || '' AS Marka " +
                "FROM Cihazlar c JOIN Modeller mo ON mo.ModelID = c.ModelID " +
                "WHERE c.SeriNo = @s COLLATE NOCASE ORDER BY c.CihazID DESC LIMIT 1", ("@s", seri));
            if (t.Rows.Count > 0)
            {
                var r = t.Rows[0];
                ModelSec(Convert.ToInt64(r["TurID"]), (string)r["Marka"], Convert.ToInt64(r["ModelID"]));
                if (SeciliMusteri() == null)
                    Sec(cmbMusteri, m => m.Id == Convert.ToInt64(r["MusteriID"]));
            }

            var g = GarantiIslemleri.SonGaranti(seri);
            if (g == null)
            {
                if (fark != null) SeritGoster(fark, Tema.DurumRengi(Durumlar.TeklifBekliyor));
                return;
            }
            string metin = g.Suruyor
                ? $"Garanti adayı · önceki işlem: {g.Islem} · fiş {g.FisNo} · bitiş {Yardimci.Tarih(g.Bitis)}"
                : $"Garanti {Yardimci.Tarih(g.Bitis)}'{BulunmaEki(g.Bitis.Year)} bitti";
            var renk = g.Suruyor || fark != null ? Tema.DurumRengi(Durumlar.TeklifBekliyor) : (Tema.Zemin, Tema.Soluk); // süren garantide sarı şerit
            SeritGoster(fark == null ? metin : $"{fark} {metin}", renk);
        }

        private void SeritGoster(string metin, (Color zemin, Color yazi) renk) => SeritGoster(metin, renk.zemin, renk.yazi);

        private void SeritGoster(string metin, Color zemin, Color yazi)
        {
            pnlGaranti.BackColor = lblGaranti.BackColor = zemin;
            lblGaranti.ForeColor = yazi;
            lblGaranti.Text = metin;
            ipucu ??= new ToolTip();
            ipucu.SetToolTip(lblGaranti, metin); // uzun metin şeride sığmazsa
            pnlGaranti.Visible = true;
        }

        // Yılın okunuşuna göre "'de/'da/'te" eki
        private static string BulunmaEki(int yil) => new[] { "da", "de", "de", "te", "te", "te", "da", "de", "de", "da" }[yil % 10];

        // ---------- müşterinin eski cihazları ----------

        private long cihazMusterisi;
        private string secilenSeri; // listeden seçilen garantili cihazın seri no'su
        private ToolTip ipucu;

        private void CihazlariDoldur()
        {
            long musteri = SeciliMusteri()?.Id ?? 0;
            if (musteri == cihazMusterisi) return;
            cihazMusterisi = musteri;
            secilenSeri = null;
            dgvCihazlar.Rows.Clear();
            var t = Veritabani.Tablo(
                "SELECT c.SeriNo || '' AS SeriNo, mo.ModelID + 0 AS ModelID, mo.TurID + 0 AS TurID, mo.Marka || '' AS Marka, " +
                "mo.ModelAdi || '' AS ModelAdi, COALESCE(MAX(s.GelisTarihi), '') || '' AS Son FROM Cihazlar c " +
                "JOIN Modeller mo ON mo.ModelID = c.ModelID LEFT JOIN ServisKayitlari s ON s.CihazID = c.CihazID " +
                "WHERE c.MusteriID = @m GROUP BY c.CihazID ORDER BY Son DESC", ("@m", musteri));
            foreach (DataRow r in t.Rows)
            {
                var garanti = GarantiIslemleri.SonGaranti((string)r["SeriNo"]);
                string son = (string)r["Son"] == "" ? "-" : Yardimci.Tarih(KabulIslemleri.TarihOku(r["Son"]));
                string durum = garanti == null ? "garanti yok" : garanti.Suruyor ? "garanti devam" : "garanti bitti";
                int i = dgvCihazlar.Rows.Add($"{r["Marka"]} {r["ModelAdi"]}\n{r["SeriNo"]}", $"{son}\n{durum}");
                dgvCihazlar.Rows[i].Tag = r;
            }
            dgvCihazlar.ClearSelection();
        }

        private void dgvCihazlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCihazlar.Rows[e.RowIndex].Tag is not DataRow r) return;
            txtSeriNo.Text = (string)r["SeriNo"];
            secilenSeri = GarantiIslemleri.SonGaranti(txtSeriNo.Text)?.Suruyor == true ? txtSeriNo.Text.Trim() : null;
            txtSeriNo_Leave(txtSeriNo, EventArgs.Empty);
            // Aynı seri no başka modelde de kayıtlı olabilir: tıklanan satırın modeli geçerli
            ModelSec(Convert.ToInt64(r["TurID"]), (string)r["Marka"], Convert.ToInt64(r["ModelID"]));
        }

        // ---------- fotoğraflar, geliş şekli ----------

        private void picFoto_MouseClick(object sender, MouseEventArgs e)
        {
            int sira = Array.IndexOf(fotoKutulari, (PictureBox)sender);
            if (e.Button == MouseButtons.Right)
            {
                if (sira < fotolar.Count) fotolar.RemoveAt(sira);
            }
            else if (e.Button == MouseButtons.Left)
            {
                using var pencere = new OpenFileDialog { Filter = FotoKutusu.DosyaSuzgeci, Multiselect = true };
                if (pencere.ShowDialog(this) != DialogResult.OK) return;
                var secilenler = pencere.FileNames.Take(4 - fotolar.Count).Select(yol => (yol, hata: FotoKabul.Hata(yol))).ToList();
                fotolar.AddRange(secilenler.Where(s => s.hata == null).Select(s => s.yol));
                if (secilenler.Any(s => s.hata != null))
                    MessageBox.Show(this, string.Join("\n", secilenler.Where(s => s.hata != null).Select(s => s.hata)), "Yeni kayıt",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            for (int i = 0; i < fotoKutulari.Length; i++)
                FotoKutusu.Goster(fotoKutulari[i], i < fotolar.Count ? fotolar[i] : null);
        }

        #region Geliş kargo
        // Yalnız aktif firmalar seçilebilir (pasif firma gelişte kullanılmaz)
        private void GelisFirmalariniDoldur()
        {
            cmbGelisFirma.Items.Clear();
            foreach (var f in KargoFirmalari.Listele(yalnizAktif: true))
                cmbGelisFirma.Items.Add(new ListeOgesi(f.FirmaId, f.Ad));
        }

        private void rdoKargo_CheckedChanged(object sender, EventArgs e)
        {
            txtKargo.Enabled = cmbGelisFirma.Enabled = rdoKargo.Checked;
            if (rdoKargo.Checked && cmbGelisFirma.SelectedIndex < 0 && cmbGelisFirma.Items.Count == 1)
                cmbGelisFirma.SelectedIndex = 0;
        }
        #endregion

        // ---------- kaydetme ----------

        /// <summary>Kaydetmeden önceki denetim: bütün eksikler ve seri no kuralı tek iletide; sorun yoksa null.</summary>
        public string GirisHatasi()
        {
            string seri = txtSeriNo.Text.Trim();
            var eksikler = new (bool yok, string ad)[]
            {
                (SeciliMusteri() == null, "müşteri"),
                (cmbModel.SelectedItem == null, "tür / marka / model"),
                (seri.Length == 0, "seri no"),
                (GirdiDenetimi.Bos(txtAriza.Text), "arıza"),
                (lstTeknisyen.SelectedItem == null, "teknisyen"),
                (rdoKargo.Checked && cmbGelisFirma.SelectedIndex < 0, "kargo firması"),
            }.Where(a => a.yok).Select(a => a.ad).ToList();

            var iletiler = new List<string>();
            if (eksikler.Count > 0) iletiler.Add($"Eksik bilgi: {string.Join(", ", eksikler)}.");
            if (seri.Length > 0 && SeriNoKurali.Hata(seri) is { } kuralHatasi) iletiler.Add(kuralHatasi);
            return iletiler.Count > 0 ? string.Join("\n", iletiler) : null;
        }

        /// <summary>Kaydedilmemiş girdi var mı (Vazgeç onay ister).</summary>
        public bool FormDolu =>
            kayitliServisId == 0 &&
            (new Control[] { cmbMusteri, txtSeriNo, txtAriza, txtHasar, txtOnKontrol, txtAksesuar, txtKargo }.Any(c => c.Text.Trim().Length > 0)
             || cmbTur.SelectedItem != null || lstTeknisyen.SelectedItem != null || fotolar.Count > 0 || rdoKargo.Checked
             || new[] { chkSarj, chkKilif, chkKutu, chkKablo }.Any(c => c.Checked) || !chkAciliyor.Checked);

        private bool Kaydet()
        {
            var musteri = SeciliMusteri();
            var model = cmbModel.SelectedItem as ListeOgesi;
            var teknisyen = lstTeknisyen.SelectedItem as ListeOgesi;
            string seri = txtSeriNo.Text.Trim(), ariza = txtAriza.Text.Trim();

            if (GirisHatasi() is { } girisHatasi)
            {
                MessageBox.Show(this, girisHatasi, "Yeni kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string acikFis = KabulIslemleri.AcikKayit(seri);
            if (acikFis != null && MessageBox.Show(this, $"Bu cihazın açık kaydı var: {acikFis}; yine de açılsın mı?", "Yeni kayıt",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return false;

            string sahip = KabulIslemleri.CihazBaskasinda(seri, model.Id, musteri.Id);
            if (sahip != null && MessageBox.Show(this,
                    $"Bu cihaz daha önce {sahip} adına kaydedilmiş. Eski kayıtlar {sahip} adına kalır, yeni kayıt seçili müşteriye açılır. Devam edilsin mi?", "Yeni kayıt",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return false;

            var aksesuarlar = new[] { chkSarj, chkKilif, chkKutu, chkKablo }.Where(c => c.Checked).Select(c => c.Text).ToList();
            if (GirdiDenetimi.BosIseNull(txtAksesuar.Text) is { } digerAksesuar) aksesuarlar.Add(digerAksesuar);

            var bilgi = new KayitBilgisi
            {
                MusteriId = musteri.Id,
                ModelId = model.Id,
                TeknisyenId = teknisyen.Id,
                KabulEdenId = Oturum.Id,
                SeriNo = seri,
                Ariza = ariza,
                Aksesuarlar = aksesuarlar.Count > 0 ? string.Join(", ", aksesuarlar) : "Yok",
                GorunurHasar = GirdiDenetimi.BosIseNull(txtHasar.Text) ?? "Yok",
                OnKontrolNotu = txtOnKontrol.Text.Trim(),
                AciliyorMu = chkAciliyor.Checked,
                GelisSekli = rdoKargo.Checked ? "Kargo" : "Elden",
                KargoTakipNo = txtKargo.Text.Trim(),
                GelisKargoFirmaId = rdoKargo.Checked ? (cmbGelisFirma.SelectedItem as ListeOgesi)?.Id : null,
                FotoYollari = fotolar,
            };

            try
            {
                var (servisId, fisNo) = KabulIslemleri.KayitEkle(bilgi);
                kayitliServisId = servisId;
                lblDurum.Text = $"{fisNo} · kaydedildi";
                btnKaydet.Enabled = false;
                btnVazgec.Text = "Yeni kayıt";
                MessageBox.Show(this, $"Kayıt oluşturuldu.\nFiş no: {fisNo}", "Yeni kayıt");
                return true;
            }
            catch (InvalidOperationException hata) // geliş kargosu ya da metin denetimi
            {
                MessageBox.Show(this, HataBildirimi.Cevir(hata), "Yeni kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (rdoKargo.Checked) (cmbGelisFirma.SelectedIndex < 0 ? (Control)cmbGelisFirma : txtKargo).Focus();
                return false;
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or SqliteException)
            {
                MessageBox.Show(this, "Kayıt yapılamadı: " + HataBildirimi.Cevir(hata), "Yeni kayıt",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e) => Kaydet();

        // Kaydedilmemişse önce kaydeder
        private void btnFis_Click(object sender, EventArgs e)
        {
            if (kayitliServisId > 0 || Kaydet()) FisYazdir.KabulFisi(kayitliServisId);
        }

        private void btnVazgec_Click(object sender, EventArgs e)
        {
            if (FormDolu && MessageBox.Show(this, "Girilen bilgiler silinecek. Vazgeçilsin mi?", "Yeni kayıt",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            Gezinti.Yenile();
        }
    }
}
