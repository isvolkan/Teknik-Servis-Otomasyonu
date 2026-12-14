using System.Globalization;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Ayarlar (Müdür): garanti süresi, inceleme ücreti ve fiyat listesi.</summary>
    public partial class AyarlarEkrani : UserControl
    {
        private int seciliHizmet; // 0: seçim yok

        public AyarlarEkrani()
        {
            InitializeComponent();
        }

        private void AyarlarEkrani_Load(object sender, EventArgs e)
        {
            // Sekme başlıkları gizlenir (koyu temada boyanamıyor); yerine üstteki iki düğme kullanılır
            tabFiyat.Appearance = TabAppearance.FlatButtons;
            tabFiyat.SizeMode = TabSizeMode.Fixed;
            tabFiyat.ItemSize = new Size(0, 1);

            nudGaranti.Value = AyarOku("GarantiGun", 90, nudGaranti.Maximum);
            nudInceleme.Value = AyarOku("IncelemeUcreti", 250, nudInceleme.Maximum);
            chkKatalog.Checked = GorselKatalogu.OtomatikAcikMi();

            cmbTur.DisplayMember = "TurAdi";
            cmbTur.ValueMember = "TurID";
            cmbTur.DataSource = Veritabani.Tablo("SELECT TurID, TurAdi FROM CihazTurleri ORDER BY TurID");

            Yardimci.TabloBicimle(dgvHizmet);
            Yardimci.TabloBicimle(dgvParca);
            HizmetleriListele();
            ParcalariListele();
            // Tema ekran eklendikten sonra uygulanır; seçim vurgusu ondan sonra temizlenir
            BeginInvoke(Temizle);
        }

        private static decimal AyarOku(string anahtar, decimal varsayilan, decimal enBuyuk)
        {
            var deger = Veritabani.Deger("SELECT Deger FROM Ayarlar WHERE Anahtar = @a", ("@a", anahtar)) as string;
            return decimal.TryParse(deger, NumberStyles.Number, CultureInfo.InvariantCulture, out var sayi)
                ? Math.Clamp(sayi, 0, enBuyuk)
                : varsayilan;
        }

        private static void AyarYaz(string anahtar, decimal deger) => Veritabani.Calistir(
            "INSERT INTO Ayarlar (Anahtar, Deger) VALUES (@a, @d) ON CONFLICT(Anahtar) DO UPDATE SET Deger = @d",
            ("@a", anahtar), ("@d", deger.ToString("0", CultureInfo.InvariantCulture)));

        private void btnAyarKaydet_Click(object sender, EventArgs e)
        {
            AyarYaz("GarantiGun", nudGaranti.Value);
            AyarYaz("IncelemeUcreti", nudInceleme.Value);
            bool katalogAcik = chkKatalog.Checked;
            Veritabani.Calistir(
                "INSERT INTO Ayarlar (Anahtar, Deger) VALUES (@a, @d) ON CONFLICT(Anahtar) DO UPDATE SET Deger = @d",
                ("@a", GorselKatalogu.AyarAnahtari), ("@d", katalogAcik ? "1" : "0"));
            if (katalogAcik) GorselKatalogu.Gecir();
            lblDurum.Text = $"✓ Kaydedildi: {nudGaranti.Value:0} gün, {Yardimci.Para(nudInceleme.Value)}";
        }

        // ---------------- Sekmeler ----------------

        private void btnSekmeHizmet_Click(object sender, EventArgs e) => SekmeSec(0);

        private void btnSekmeParca_Click(object sender, EventArgs e) => SekmeSec(1);

        private void SekmeSec(int sira)
        {
            tabFiyat.SelectedIndex = sira;
            btnSekmeHizmet.Tag = sira == 0 ? "vurgu" : null;
            btnSekmeParca.Tag = sira == 1 ? "vurgu" : null;
            Tema.Uygula(this);
            if (sira == 0) Temizle();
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
            nudUcret.Value = Math.Clamp(Convert.ToDecimal(satir.Cells["Ucret"].Value), 0, nudUcret.Maximum);
            btnGuncelle.Enabled = btnSil.Enabled = true;
        }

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
            if (cmbTur.SelectedValue != null && txtHizmet.Text.Trim().Length > 0 && nudUcret.Value > 0) return true;
            MessageBox.Show(this, "Tür seçin, hizmet adını yazın ve 0'dan büyük bir ücret girin.", "Fiyat listesi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!GirisUygun()) return;
            Veritabani.Calistir("INSERT INTO Hizmetler (TurID, HizmetAdi, Ucret) VALUES (@t, @a, @u)",
                ("@t", cmbTur.SelectedValue), ("@a", txtHizmet.Text.Trim()), ("@u", nudUcret.Value));
            HizmetleriListele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliHizmet == 0 || !GirisUygun()) return;
            Veritabani.Calistir("UPDATE Hizmetler SET TurID = @t, HizmetAdi = @a, Ucret = @u WHERE HizmetID = @id",
                ("@t", cmbTur.SelectedValue), ("@a", txtHizmet.Text.Trim()), ("@u", nudUcret.Value), ("@id", seciliHizmet));
            HizmetleriListele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliHizmet == 0) return;
            if (MessageBox.Show(this, $"\"{txtHizmet.Text}\" fiyat listesinden silinsin mi?", "Fiyat listesi",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Veritabani.Calistir("DELETE FROM Hizmetler WHERE HizmetID = @id", ("@id", seciliHizmet));
            HizmetleriListele();
        }
    }
}
