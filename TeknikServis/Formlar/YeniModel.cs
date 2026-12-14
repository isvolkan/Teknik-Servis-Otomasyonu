using System.Data;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Listede olmayan cihaz modelini ekleme penceresi.</summary>
    public partial class YeniModel : Form
    {
        private readonly long ilkTurId;
        private string fotoYolu;
        private readonly KatalogOnerici onerici = new();
        private readonly System.Windows.Forms.Timer gecikme = new() { Interval = 300 };
        private Label lblDuzey;
        private string katalogAd; // katalogdan önerilen göreli ad (kullanıcı dosyası seçmediyse)

        public long ModelId { get; private set; }
        public long TurId { get; private set; }
        public string Marka { get; private set; }

        public YeniModel() : this(0) { }

        public YeniModel(long turId)
        {
            InitializeComponent();
            ilkTurId = turId;
            FotoKutusu.YerTutucu(picFoto, "Fotoğraf yok");
            lblDuzey = KatalogOnerici.EtiketOlustur(picFoto);
            gecikme.Tick += (_, _) => { gecikme.Stop(); KatalogOner(); };
            FormClosed += (_, _) => gecikme.Dispose();
            cmbMarka.TextChanged += (_, _) => Planla();
            txtModelAdi.TextChanged += (_, _) => Planla();
        }

        private void Planla()
        {
            if (fotoYolu != null || onerici.Durdu) return;
            gecikme.Stop();
            gecikme.Start();
        }

        /// <summary>Tür/marka/model adına göre katalog görselini önizlemede gösterir; kullanıcı dosyası seçtiyse dokunmaz.</summary>
        private void KatalogOner()
        {
            if (fotoYolu != null || !onerici.Etkin) return;
            var oneri = onerici.ModelOner((cmbTur.SelectedItem as ListeOgesi)?.Ad, cmbMarka.Text, txtModelAdi.Text);
            katalogAd = oneri?.GoreliAd;
            FotoKutusu.Goster(picFoto, oneri?.TamYol);
            KatalogOnerici.EtiketGoster(lblDuzey, katalogAd);
        }

        private void YeniModel_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            foreach (DataRow r in Veritabani.Tablo("SELECT TurID, TurAdi || '' AS Ad FROM CihazTurleri ORDER BY TurAdi").Rows)
            {
                var oge = new ListeOgesi(Convert.ToInt64(r["TurID"]), (string)r["Ad"]);
                cmbTur.Items.Add(oge);
                if (oge.Id == ilkTurId) cmbTur.SelectedItem = oge;
            }
        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbMarka.Items.Clear();
            Planla();
            if (cmbTur.SelectedItem is not ListeOgesi tur) return;
            foreach (DataRow r in Veritabani.Tablo(
                         "SELECT DISTINCT Marka || '' AS Marka FROM Modeller WHERE TurID = @t ORDER BY 1", ("@t", tur.Id)).Rows)
                cmbMarka.Items.Add((string)r["Marka"]);
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            using var pencere = new OpenFileDialog { Filter = FotoKutusu.DosyaSuzgeci };
            if (pencere.ShowDialog(this) != DialogResult.OK) return;
            using (var deneme = MudurFoto.Oku(pencere.FileName))
            {
                if (deneme == null)
                {
                    lblHata.Text = "Dosya resim olarak açılamadı."; // mevcut seçim ve önizleme bozulmaz
                    return;
                }
            }
            fotoYolu = FotoKutusu.Goster(picFoto, pencere.FileName) ? pencere.FileName : null;
            if (fotoYolu != null)
            {
                onerici.Durdur(); // kullanıcının fotoğrafı: katalog önerisi bu form için durur
                gecikme.Stop();
                katalogAd = null;
                KatalogOnerici.EtiketGoster(lblDuzey, null);
            }
            else KatalogOner();
            lblHata.Text = fotoYolu == null ? "Dosya resim olarak açılamadı." : "";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string marka = cmbMarka.Text.Trim(), model = txtModelAdi.Text.Trim();
            if (cmbTur.SelectedItem is not ListeOgesi tur || marka.Length == 0 || model.Length == 0)
            {
                lblHata.Text = "Tür, marka ve model adı zorunlu.";
                return;
            }

            if (Veritabani.Deger(
                    "SELECT ModelID FROM Modeller WHERE TurID = @t AND Marka = @m COLLATE NOCASE AND ModelAdi = @a COLLATE NOCASE",
                    ("@t", tur.Id), ("@m", marka), ("@a", model)) != null)
            {
                lblHata.Text = "Bu model zaten kayıtlı.";
                return;
            }

            if (gecikme.Enabled) { gecikme.Stop(); KatalogOner(); } // bekleyen öneri: kayda o anki girdinin görseli yazılsın
            string dosya = katalogAd; // katalog görseli: kopyalama yok
            string kopya = null;      // yalnız kullanıcı dosyası için kopyalanan (hata olursa silinir)
            try
            {
                if (fotoYolu != null)
                {
                    dosya = kopya = $"model_{Guid.NewGuid().ToString("N")[..8]}{Path.GetExtension(fotoYolu).ToLowerInvariant()}";
                    Directory.CreateDirectory(Veritabani.FotoKlasoru);
                    File.Copy(fotoYolu, Path.Combine(Veritabani.FotoKlasoru, dosya));
                }

                ModelId = Veritabani.Ekle("INSERT INTO Modeller (TurID, Marka, ModelAdi, FotoDosya) VALUES (@t, @m, @a, @f)",
                    ("@t", tur.Id), ("@m", marka), ("@a", model), ("@f", dosya));
            }
            catch (Exception ex)
            {
                // Kayıt eklenemediyse kopyalanan dosya da kalmasın
                if (kopya != null)
                    try { File.Delete(Path.Combine(Veritabani.FotoKlasoru, kopya)); } catch { /* önemsiz */ }
                lblHata.Text = "Model kaydedilemedi: " + ex.Message;
                DialogResult = DialogResult.None;
                return;
            }
            TurId = tur.Id;
            Marka = marka;
            DialogResult = DialogResult.OK;
        }
    }
}
