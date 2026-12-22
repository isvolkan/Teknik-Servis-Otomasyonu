using System.Data;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Model kataloğu (Müdür): solda cihaz türleri, sağda seçili türün modelleri.</summary>
    public partial class ModelKatalogu : UserControl
    {
        private record Tur(int Id, string Ad, int ModelSayisi, string TasimaSinifi);
        private record ModelSatiri(int Id, Image Foto);

        private const string TumMarkalar = "Tüm markalar";
        private bool dolduruluyor; // listeler doldurulurken seçim olayları yok sayılır

        public ModelKatalogu()
        {
            InitializeComponent();
        }

        private void ModelKatalogu_Load(object sender, EventArgs e)
        {
            Yardimci.TabloBicimle(dgvModeller);
            // Kargo ücreti türün taşıma sınıfına göre seçilir
            cmbTasima.Format += (s, e) => e.Value = TasimaSinifi.Etiket((string)e.ListItem);
            cmbTasima.Items.AddRange(TasimaSinifi.Hepsi);
            TurleriListele();
        }

        private Tur SeciliTur => lstTurler.SelectedItem as Tur;

        private void TurleriListele(int seciliId = 0, int seciliModelId = 0)
        {
            if (seciliId == 0) seciliId = SeciliTur?.Id ?? 0;
            var tablo = Veritabani.Tablo(
                "SELECT t.TurID, t.TurAdi, t.TasimaSinifi, COUNT(m.ModelID) AS Sayi FROM CihazTurleri t " +
                "LEFT JOIN Modeller m ON m.TurID = t.TurID GROUP BY t.TurID ORDER BY t.TurID");

            dolduruluyor = true;
            lstTurler.Items.Clear();
            foreach (DataRow r in tablo.Rows)
            {
                var tur = new Tur(Convert.ToInt32(r["TurID"]), (string)r["TurAdi"], Convert.ToInt32(r["Sayi"]), (string)r["TasimaSinifi"]);
                lstTurler.Items.Add(tur);
                if (tur.Id == seciliId) lstTurler.SelectedItem = tur;
            }
            if (lstTurler.SelectedIndex < 0 && lstTurler.Items.Count > 0) lstTurler.SelectedIndex = 0;
            dolduruluyor = false;

            TurAlanlariniDoldur();
            MarkalariDoldur(seciliModelId);
        }

        private void MarkalariDoldur(int seciliModelId = 0)
        {
            string secili = cmbMarka.SelectedItem as string;
            dolduruluyor = true;
            cmbMarka.Items.Clear();
            cmbMarka.Items.Add(TumMarkalar);
            if (SeciliTur != null)
                foreach (DataRow r in Veritabani.Tablo("SELECT DISTINCT Marka FROM Modeller WHERE TurID = @t ORDER BY Marka",
                                                       ("@t", SeciliTur.Id)).Rows)
                    cmbMarka.Items.Add((string)r["Marka"]);
            cmbMarka.SelectedIndex = Math.Max(0, cmbMarka.Items.IndexOf(secili ?? TumMarkalar));
            dolduruluyor = false;
            ModelleriListele(seciliModelId);
        }

        private void ModelleriListele(int seciliId = 0)
        {
            FotolariBirak();
            dgvModeller.Rows.Clear();
            var tur = SeciliTur;
            btnYeni.Enabled = tur != null;
            if (tur != null)
            {
                string marka = cmbMarka.SelectedIndex > 0 ? (string)cmbMarka.SelectedItem : null;
                var tablo = Veritabani.Tablo(
                    "SELECT m.ModelID, m.Marka, m.ModelAdi, m.FotoDosya, " +
                    "(SELECT COUNT(*) FROM Cihazlar c WHERE c.ModelID = m.ModelID) AS Cihaz " +
                    "FROM Modeller m WHERE m.TurID = @t AND (@m IS NULL OR m.Marka = @m) ORDER BY m.Marka, m.ModelAdi",
                    ("@t", tur.Id), ("@m", (object)marka ?? DBNull.Value));
                foreach (DataRow r in tablo.Rows)
                {
                    var model = new ModelSatiri(Convert.ToInt32(r["ModelID"]), MudurFoto.Yukle(r["FotoDosya"] as string));
                    int i = dgvModeller.Rows.Add("", r["Marka"], r["ModelAdi"], r["Cihaz"]);
                    dgvModeller.Rows[i].Tag = model;
                    if (model.Id == seciliId) dgvModeller.CurrentCell = dgvModeller.Rows[i].Cells[1];
                }
                lblOzet.Text = $"{tur.Ad}: {dgvModeller.Rows.Count} model";
            }
            else lblOzet.Text = "Önce bir cihaz türü ekleyin";
            btnDuzenle.Enabled = dgvModeller.Rows.Count > 0;
        }

        private void FotolariBirak()
        {
            if (dgvModeller == null) return;
            foreach (DataGridViewRow satir in dgvModeller.Rows)
                (satir.Tag as ModelSatiri)?.Foto?.Dispose();
        }

        // Tür listesi: ad solda, model sayısı sağda
        private void lstTurler_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var tur = (Tur)lstTurler.Items[e.Index];
            bool secili = (e.State & DrawItemState.Selected) != 0;
            using var zemin = new SolidBrush(secili ? Tema.Vurgu : Tema.Yuzey);
            e.Graphics.FillRectangle(zemin, e.Bounds);
            var alan = Rectangle.Inflate(e.Bounds, -10, 0);
            TextRenderer.DrawText(e.Graphics, tur.Ad, lstTurler.Font, alan, secili ? Color.White : Tema.Yazi,
                                  TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(e.Graphics, tur.ModelSayisi.ToString(), lstTurler.Font, alan,
                                  secili ? Color.White : Tema.Soluk, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }

        private void lstTurler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dolduruluyor) return;
            TurAlanlariniDoldur();
            MarkalariDoldur();
        }

        private void TurAlanlariniDoldur()
        {
            txtTur.Text = SeciliTur?.Ad ?? "";
            cmbTasima.SelectedItem = SeciliTur?.TasimaSinifi ?? TasimaSinifi.Buyuk;
        }

        private string SeciliTasima => cmbTasima.SelectedItem as string ?? TasimaSinifi.Buyuk;

        private void cmbMarka_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dolduruluyor) ModelleriListele();
        }

        private void dgvModeller_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colFoto.Index) return;
            if (dgvModeller.Rows[e.RowIndex].Tag is not ModelSatiri model) return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground |
                                  DataGridViewPaintParts.Border);
            MudurFoto.Ciz(e.Graphics, model.Foto, Rectangle.Inflate(e.CellBounds, -10, -5));
            e.Handled = true;
        }

        // Tür adı boş ya da başka türde kullanılıyorsa uyarır
        private bool TurAdiUygun(string ad, int haricId)
        {
            string hata = null;
            if (ad.Length == 0) hata = "Tür adını yazın.";
            else if (lstTurler.Items.Cast<Tur>().Any(t => t.Id != haricId &&
                     TrArama.Ayni(t.Ad, ad)))
                hata = "Bu adda bir tür zaten var.";
            if (hata == null) return true;
            MessageBox.Show(this, hata, "Cihaz türü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void btnTurEkle_Click(object sender, EventArgs e)
        {
            string ad = GirdiDenetimi.Temizle(txtTur.Text);
            if (!TurAdiUygun(ad, 0)) return;
            TurIslem(() => (int)Yazma.Ekle("INSERT INTO CihazTurleri (TurAdi, TasimaSinifi) VALUES (@a, @s)", ("@a", ad), ("@s", SeciliTasima)));
        }

        // Tür işlemleri ortak: hata iletisi gösterilir, başarılıysa işlemin döndürdüğü tür seçilir
        private void TurIslem(Func<int> islem)
        {
            int id;
            try
            {
                id = islem();
            }
            catch (InvalidOperationException hata)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(hata), "Cihaz türü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TurleriListele(id);
        }

        private static Alan[] Alanlar(string ad, string tasima) => new Alan[]
        {
            new("TurAdi", "Tür adı", ad), new("TasimaSinifi", "Taşıma sınıfı", tasima)
        };

        private void btnTurAdlandir_Click(object sender, EventArgs e)
        {
            var tur = SeciliTur;
            string ad = GirdiDenetimi.Temizle(txtTur.Text);
            if (tur == null || !TurAdiUygun(ad, tur.Id)) return;
            TurIslem(() =>
            {
                Yazma.Guncelle("CihazTurleri", "TurID", tur.Id, Yazma.Degisen(Alanlar(tur.Ad, tur.TasimaSinifi), Alanlar(ad, SeciliTasima)));
                return tur.Id;
            });
        }

        private void btnYeni_Click(object sender, EventArgs e) => DuzenleAc(null);

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (dgvModeller.CurrentRow?.Tag is ModelSatiri model) DuzenleAc(model.Id);
        }

        private void dgvModeller_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvModeller.Rows[e.RowIndex].Tag is ModelSatiri model) DuzenleAc(model.Id);
        }

        private void DuzenleAc(int? modelId)
        {
            if (SeciliTur == null) return;
            using var pencere = new ModelDuzenle(modelId, SeciliTur.Id);
            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            // Kaydedilen model görünsün: türüne geç, marka filtresini kaldır
            dolduruluyor = true;
            cmbMarka.SelectedIndex = -1;
            dolduruluyor = false;
            TurleriListele(pencere.TurId, pencere.ModelId);
        }
    }
}
