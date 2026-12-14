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
        }

        private void YeniKayit_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            MusterileriDoldur();
            TurleriDoldur();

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

            if (KabulIslemleri.SurenGaranti(seri) is not { } g) return;
            var (zemin, yazi) = Tema.DurumRengi(Durumlar.TeklifBekliyor); // sarı şerit
            pnlGaranti.BackColor = lblGaranti.BackColor = zemin;
            lblGaranti.ForeColor = yazi;
            lblGaranti.Text = $"Garantide: bu seri no {Yardimci.Tarih(g.teslim)} tarihinde teslim edildi, " +
                              $"garanti {Yardimci.Tarih(g.bitis)} tarihine kadar.";
            pnlGaranti.Visible = true;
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
                fotolar.AddRange(pencere.FileNames.Take(4 - fotolar.Count));
            }
            for (int i = 0; i < fotoKutulari.Length; i++)
                FotoKutusu.Goster(fotoKutulari[i], i < fotolar.Count ? fotolar[i] : null);
        }

        private void rdoKargo_CheckedChanged(object sender, EventArgs e) => txtKargo.Enabled = rdoKargo.Checked;

        // ---------- kaydetme ----------

        private bool Kaydet()
        {
            var musteri = SeciliMusteri();
            var model = cmbModel.SelectedItem as ListeOgesi;
            var teknisyen = lstTeknisyen.SelectedItem as ListeOgesi;
            string seri = txtSeriNo.Text.Trim(), ariza = txtAriza.Text.Trim();

            string eksik = musteri == null ? "müşteri" : model == null ? "tür / marka / model"
                : seri.Length == 0 ? "seri no" : ariza.Length == 0 ? "arıza" : teknisyen == null ? "teknisyen" : null;
            if (eksik != null)
            {
                MessageBox.Show(this, $"Eksik bilgi: {eksik}.", "Yeni kayıt");
                return false;
            }

            string sahip = KabulIslemleri.CihazBaskasinda(seri, model.Id, musteri.Id);
            if (sahip != null && MessageBox.Show(this,
                    $"Bu cihaz {sahip} adına kayıtlı. Seçili müşteriye aktarılsın mı?", "Yeni kayıt",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return false;

            var aksesuarlar = new[] { chkSarj, chkKilif, chkKutu, chkKablo }.Where(c => c.Checked).Select(c => c.Text).ToList();
            if (txtAksesuar.Text.Trim().Length > 0) aksesuarlar.Add(txtAksesuar.Text.Trim());

            var bilgi = new KayitBilgisi
            {
                MusteriId = musteri.Id,
                ModelId = model.Id,
                TeknisyenId = teknisyen.Id,
                KabulEdenId = Oturum.Id,
                SeriNo = seri,
                Ariza = ariza,
                Aksesuarlar = aksesuarlar.Count > 0 ? string.Join(", ", aksesuarlar) : "Yok",
                GorunurHasar = txtHasar.Text.Trim().Length > 0 ? txtHasar.Text.Trim() : "Yok",
                OnKontrolNotu = txtOnKontrol.Text.Trim(),
                AciliyorMu = chkAciliyor.Checked,
                GelisSekli = rdoKargo.Checked ? "Kargo" : "Elden",
                KargoTakipNo = txtKargo.Text.Trim(),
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
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or SqliteException)
            {
                MessageBox.Show(this, "Kayıt yapılamadı: " + hata.Message, "Yeni kayıt",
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

        private void btnVazgec_Click(object sender, EventArgs e) => Gezinti.Yenile();
    }
}
