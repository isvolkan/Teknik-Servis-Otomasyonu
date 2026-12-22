using System.Data;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Model ekle/düzenle diyaloğu (tür, marka, model adı, fotoğraf).</summary>
    public partial class ModelDuzenle : Form
    {
        private readonly int? duzenlenenId;
        private (int tur, string marka, string model) eski; // yeni kayıtta boş
        private readonly int varsayilanTurId;
        private string eskiFoto;     // kayıtlı dosya adı
        private string yeniFotoYolu; // seçilen, henüz kopyalanmamış dosya
        private Image onizleme;
        private readonly KatalogOnerici onerici = new();
        private readonly System.Windows.Forms.Timer gecikme = new() { Interval = 300 };
        private Label lblDuzey;
        private string secili;       // kaydedilecek FotoDosya (kullanıcı dosyası seçilmediyse)
        private bool yukleniyor = true;
        private DataRow acilis;      // düzenlenen kaydın pencere açılırken okunan satırı
        private Alan[] ilkAlanlar;

        /// <summary>Kaydedilen modelin ve türünün kimliği.</summary>
        public int ModelId { get; private set; }
        public int TurId { get; private set; }

        public ModelDuzenle() : this(null, 0) { }

        public ModelDuzenle(int? modelId, int turId)
        {
            duzenlenenId = modelId;
            varsayilanTurId = turId;
            InitializeComponent();
            lblDuzey = KatalogOnerici.EtiketOlustur(pnlFoto);
            gecikme.Tick += (_, _) => { gecikme.Stop(); KatalogOner(); };
            FormClosed += (_, _) => gecikme.Dispose();
            cmbTur.SelectedIndexChanged += (_, _) => Planla();
            cmbMarka.TextChanged += (_, _) => Planla();
            txtModel.TextChanged += (_, _) => Planla();
        }

        private void Planla()
        {
            if (yukleniyor || yeniFotoYolu != null || onerici.Durdu) return;
            gecikme.Stop();
            gecikme.Start();
        }

        /// <summary>Katalog eşleşmesini önizlemeye yansıtır; kullanıcı fotoğrafı varsa ya da ayar kapalıysa hiçbir şey yapmaz.</summary>
        private void KatalogOner()
        {
            if (yukleniyor || yeniFotoYolu != null || !onerici.Etkin) return;
            var oneri = onerici.ModelOner(cmbTur.Text, cmbMarka.Text, txtModel.Text);
            secili = oneri?.GoreliAd ?? onerici.Taban;
            onizleme?.Dispose();
            onizleme = MudurFoto.Yukle(secili);
            pnlFoto.Invalidate();
            KatalogOnerici.EtiketGoster(lblDuzey, secili);
        }

        private void ModelDuzenle_Load(object sender, EventArgs e)
        {
            Text = duzenlenenId == null ? "Yeni model" : "Model düzenle";

            cmbTur.DisplayMember = "TurAdi";
            cmbTur.ValueMember = "TurID";
            cmbTur.DataSource = Veritabani.Tablo("SELECT TurID, TurAdi FROM CihazTurleri ORDER BY TurID");
            // SQLite tam sayıları long döner
            if (varsayilanTurId > 0) cmbTur.SelectedValue = (long)varsayilanTurId;

            foreach (DataRow r in Veritabani.Tablo("SELECT DISTINCT Marka FROM Modeller ORDER BY Marka").Rows)
                cmbMarka.Items.Add((string)r["Marka"]);

            if (duzenlenenId != null)
            {
                var t = Veritabani.Tablo("SELECT TurID, Marka, ModelAdi, FotoDosya FROM Modeller WHERE ModelID = @id",
                                         ("@id", duzenlenenId.Value));
                if (t.Rows.Count == 0)
                {
                    MessageBox.Show("Model kaydı bulunamadı.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    return;
                }
                var r = acilis = t.Rows[0];
                cmbTur.SelectedValue = r["TurID"];
                cmbMarka.Text = (string)r["Marka"];
                txtModel.Text = (string)r["ModelAdi"];
                eski = (Convert.ToInt32(r["TurID"]), (string)r["Marka"], (string)r["ModelAdi"]);
                eskiFoto = r["FotoDosya"] as string;
                onizleme = MudurFoto.Yukle(eskiFoto);
                secili = eskiFoto;
                KatalogOnerici.EtiketGoster(lblDuzey, eskiFoto);
                // Cihaz ya da parça bağlı modelin türü değiştirilemez
                long bagli = Convert.ToInt64(Veritabani.Deger(
                    "SELECT (SELECT COUNT(*) FROM Cihazlar WHERE ModelID = @id) + " +
                    "(SELECT COUNT(*) FROM Parcalar WHERE UyumluModelID = @id)", ("@id", duzenlenenId.Value)));
                cmbTur.Enabled = bagli == 0;
            }

            onerici.Baslat(eskiFoto); // mevcut kayıtta kullanıcı fotoğrafı varsa öneri hiç başlamaz
            ilkAlanlar = Alanlar(secili);
            Tema.Uygula(this);
            yukleniyor = false;
        }

        private Alan[] Alanlar(string foto) => new Alan[]
        {
            new("TurID", "Cihaz türü", cmbTur.SelectedValue, true), new("Marka", "Marka", GirdiDenetimi.Temizle(cmbMarka.Text)),
            new("ModelAdi", "Model adı", GirdiDenetimi.Temizle(txtModel.Text)), new("FotoDosya", "Fotoğraf", foto, true)
        };

        private void pnlFoto_Paint(object sender, PaintEventArgs e) =>
            MudurFoto.Ciz(e.Graphics, onizleme, pnlFoto.ClientRectangle);

        private void btnFoto_Click(object sender, EventArgs e)
        {
            string yol = MudurFoto.Sec(this);
            if (yol == null) return;
            yeniFotoYolu = yol;
            onerici.Durdur();
            gecikme.Stop();
            KatalogOnerici.EtiketGoster(lblDuzey, null);
            onizleme?.Dispose();
            onizleme = MudurFoto.Oku(yol);
            pnlFoto.Invalidate();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string marka = GirdiDenetimi.Temizle(cmbMarka.Text);
            string model = GirdiDenetimi.Temizle(txtModel.Text);
            if (cmbTur.SelectedValue == null || marka.Length == 0 || model.Length == 0)
            {
                Uyar("Tür, marka ve model adı boş olamaz.");
                return;
            }
            int turId = Convert.ToInt32(cmbTur.SelectedValue);

            if ((GirdiDenetimi.UzunlukHatasi("Marka", marka, GirdiDenetimi.AdSiniri, eski.marka)
                 ?? GirdiDenetimi.UzunlukHatasi("Model adı", model, GirdiDenetimi.AdSiniri, eski.model)) is { } uzunluk)
            {
                Uyar(uzunluk);
                return;
            }

            // Eskiden açılmış ikiz model, adı değişmediyse kaydedilebilir
            if ((turId, marka, model) != eski && GirdiDenetimi.ModelVar(turId, marka, model, duzenlenenId ?? 0))
            {
                Uyar("Bu model katalogda zaten var.");
                return;
            }

            if (gecikme.Enabled) { gecikme.Stop(); KatalogOner(); } // bekleyen öneri: kayda o anki girdinin görseli yazılsın
            string foto = secili;
            string kopya = null; // yalnız bu kayıt için kopyalanan kullanıcı dosyası (hata olursa silinir)
            if (yeniFotoYolu != null)
            {
                try { foto = kopya = MudurFoto.Kopyala(yeniFotoYolu, "model"); }
                catch (InvalidOperationException h)
                {
                    Uyar(h.Message);
                    return;
                }
            }

            try
            {
                if (duzenlenenId == null)
                {
                    ModelId = (int)Yazma.Ekle(
                        "INSERT INTO Modeller (TurID, Marka, ModelAdi, FotoDosya) VALUES (@t, @m, @a, @f)",
                        ("@t", turId), ("@m", marka), ("@a", model), ("@f", foto));
                }
                else
                {
                    ModelId = duzenlenenId.Value;
                    Yazma.Guncelle("Modeller", "ModelID", ModelId, Yazma.Degisen(ilkAlanlar, Alanlar(foto), acilis));
                }
            }
            catch (Exception h)
            {
                if (kopya != null)
                    try { DosyaIslemleri.Sil(Path.Combine(Veritabani.FotoKlasoru, kopya)); } catch { /* önemsiz */ }
                if (h is not InvalidOperationException) throw;
                Uyar(HataBildirimi.Cevir(h));
                return;
            }

            TurId = turId;
            DialogResult = DialogResult.OK;
        }

        private void Uyar(string mesaj) =>
            MessageBox.Show(this, mesaj, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
