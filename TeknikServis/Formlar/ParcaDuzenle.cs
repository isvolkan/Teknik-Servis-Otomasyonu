using System.Data;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Formlar
{
    /// <summary>Yeni parça ekleme veya mevcut parçayı düzenleme diyalogu.</summary>
    public partial class ParcaDuzenle : Form
    {
        private readonly int? parcaId;
        private string fotoDosya;
        private bool yukleniyor;
        private readonly KatalogOnerici onerici = new();
        private readonly System.Windows.Forms.Timer gecikme = new() { Interval = 300 };
        private Label lblDuzey;
        private string oturumKopya; // bu oturumda kopyalanan kullanıcı dosyası (iptalde silinir; katalog dosyası asla)

        public ParcaDuzenle() : this(null) { }

        public ParcaDuzenle(int? parcaId)
        {
            this.parcaId = parcaId;
            InitializeComponent();
            lblDuzey = KatalogOnerici.EtiketOlustur(picFoto);
            gecikme.Tick += (_, _) => { gecikme.Stop(); KatalogOner(); };
            FormClosed += (_, _) => { gecikme.Dispose(); ArtikKopyayiSil(); };
            txtAd.TextChanged += (_, _) => Planla();
            cmbModel.SelectedIndexChanged += (_, _) => Planla();
        }

        /// <summary>Kayda yazılmayan (iptal, değiştirilen ya da kaldırılan) oturum kopyasını siler; yalnız bu oturumda kopyalananı.</summary>
        private void ArtikKopyayiSil()
        {
            if (oturumKopya == null) return;
            bool kullanimda = DialogResult == DialogResult.OK && fotoDosya == oturumKopya;
            if (kullanimda) return;
            try { File.Delete(Path.Combine(Veritabani.FotoKlasoru, oturumKopya)); } catch { /* önemsiz */ }
            oturumKopya = null;
        }

        private void Planla()
        {
            if (yukleniyor || onerici.Durdu) return;
            gecikme.Stop();
            gecikme.Start();
        }

        /// <summary>Parça adı/tür/uyumlu modele göre katalog görseli arar; kullanıcı fotoğrafı seçildi/kaldırıldıysa dokunmaz.</summary>
        private void KatalogOner()
        {
            if (yukleniyor || !onerici.Etkin) return;
            string marka = null, modelAdi = null;
            if (SeciliModelId() is int mid)
            {
                var t = Veritabani.Tablo("SELECT Marka, ModelAdi FROM Modeller WHERE ModelID = @id", ("@id", mid));
                if (t.Rows.Count > 0) { marka = t.Rows[0]["Marka"] as string; modelAdi = t.Rows[0]["ModelAdi"] as string; }
            }
            var oneri = onerici.ParcaOner(txtAd.Text, marka, modelAdi, cmbTur.Text);
            fotoDosya = oneri?.GoreliAd ?? onerici.Taban;
            OnizlemeyiGuncelle();
        }

        private void ParcaDuzenle_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            yukleniyor = true;

            TurleriYukle();
            if (parcaId.HasValue)
            {
                Text = "Parça düzenle";
                lblBaslik.Text = "Parça düzenle";
                KaydiYukle(parcaId.Value);
            }
            else
            {
                Text = "Yeni parça";
                lblBaslik.Text = "Yeni parça ekle";
                ModelleriYukle(SeciliTurId());
                OnizlemeyiGuncelle();
            }

            onerici.Baslat(fotoDosya); // kayıtlı kullanıcı fotoğrafı varsa öneri başlamaz
            yukleniyor = false;
        }

        private void TurleriYukle()
        {
            cmbTur.Items.Clear();
            DataTable dt = Veritabani.Tablo("SELECT TurID, TurAdi FROM CihazTurleri ORDER BY TurAdi");
            foreach (DataRow r in dt.Rows)
                cmbTur.Items.Add(new ComboOge(Convert.ToInt32(r["TurID"]), r["TurAdi"].ToString()));
            if (cmbTur.Items.Count > 0) cmbTur.SelectedIndex = 0;
        }

        private void ModelleriYukle(int? turId, int? secilecekModelId = null)
        {
            cmbModel.Items.Clear();
            cmbModel.Items.Add(new ComboOge(null, "(Genel — tüm modeller)"));

            string sql = turId.HasValue
                ? "SELECT ModelID, Marka || ' ' || ModelAdi AS Ad FROM Modeller WHERE TurID = @t ORDER BY Marka, ModelAdi"
                : "SELECT ModelID, Marka || ' ' || ModelAdi AS Ad FROM Modeller ORDER BY Marka, ModelAdi";

            DataTable dt = turId.HasValue
                ? Veritabani.Tablo(sql, ("@t", turId.Value))
                : Veritabani.Tablo(sql);

            int seciliIndex = 0;
            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["ModelID"]);
                int idx = cmbModel.Items.Add(new ComboOge(id, r["Ad"].ToString()));
                if (secilecekModelId.HasValue && secilecekModelId.Value == id)
                    seciliIndex = idx;
            }
            cmbModel.SelectedIndex = seciliIndex;
        }

        private void KaydiYukle(int id)
        {
            DataTable dt = Veritabani.Tablo(
                "SELECT ParcaAdi, TurID, UyumluModelID, StokMiktari, KritikStok, AlisFiyati, SatisFiyati, FotoDosya " +
                "FROM Parcalar WHERE ParcaID = @id", ("@id", id));
            if (dt.Rows.Count == 0) return;

            DataRow r = dt.Rows[0];
            txtAd.Text = r["ParcaAdi"].ToString();
            int turId = Convert.ToInt32(r["TurID"]);
            int? modelId = r["UyumluModelID"] == DBNull.Value ? null : Convert.ToInt32(r["UyumluModelID"]);

            for (int i = 0; i < cmbTur.Items.Count; i++)
            {
                if (((ComboOge)cmbTur.Items[i]).Id == turId)
                {
                    cmbTur.SelectedIndex = i;
                    break;
                }
            }
            ModelleriYukle(turId, modelId);

            nudStok.Value = Math.Clamp(Convert.ToDecimal(r["StokMiktari"]), nudStok.Minimum, nudStok.Maximum);
            nudKritik.Value = Math.Clamp(Convert.ToDecimal(r["KritikStok"]), nudKritik.Minimum, nudKritik.Maximum);
            nudAlis.Value = Math.Clamp(Convert.ToDecimal(r["AlisFiyati"]), nudAlis.Minimum, nudAlis.Maximum);
            nudSatis.Value = Math.Clamp(Convert.ToDecimal(r["SatisFiyati"]), nudSatis.Minimum, nudSatis.Maximum);
            fotoDosya = r["FotoDosya"] == DBNull.Value ? null : r["FotoDosya"].ToString();
            OnizlemeyiGuncelle();
        }

        private int? SeciliTurId() => (cmbTur.SelectedItem as ComboOge)?.Id;
        private int? SeciliModelId() => (cmbModel.SelectedItem as ComboOge)?.Id;

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            ModelleriYukle(SeciliTurId());
        }

        private void OnizlemeyiGuncelle()
        {
            picFoto.Image?.Dispose();
            picFoto.Image = FotoYukle(fotoDosya) ?? YerTutucuResim(picFoto.Width, picFoto.Height, Ikon.Kutu, "Fotoğraf yok");
            btnFotoKaldir.Enabled = !GorselKatalogu.FotoYokMu(fotoDosya);
            KatalogOnerici.EtiketGoster(lblDuzey, fotoDosya);
        }

        private void btnFotoSec_Click(object sender, EventArgs e)
        {
            using var sec = new OpenFileDialog
            {
                Title = "Parça fotoğrafı seç",
                Filter = "Resim dosyaları|*.png;*.jpg;*.jpeg;*.bmp;*.webp"
            };
            if (sec.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string yeni = FotoKopyala(sec.FileName, "parca");
                string onceki = oturumKopya;
                oturumKopya = yeni;
                fotoDosya = yeni;
                if (onceki != null)
                    try { File.Delete(Path.Combine(Veritabani.FotoKlasoru, onceki)); } catch { /* önemsiz */ }
                onerici.Durdur();
                gecikme.Stop();
                OnizlemeyiGuncelle();
            }
            catch (Exception ex)
            {
                lblHata.Text = "Fotoğraf kopyalanamadı: " + ex.Message;
            }
        }

        private void btnFotoKaldir_Click(object sender, EventArgs e)
        {
            fotoDosya = GorselKatalogu.FotoYokIsareti; // bilerek boş: Gecir() geri doldurmaz, gösterimler "fotoğraf yok" sayar
            onerici.Durdur();
            gecikme.Stop();
            OnizlemeyiGuncelle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            lblHata.Text = "";
            if (gecikme.Enabled) { gecikme.Stop(); KatalogOner(); } // bekleyen öneri: kayda o anki girdinin görseli yazılsın
            string ad = txtAd.Text.Trim();
            int? turId = SeciliTurId();
            if (ad.Length < 2)
            {
                lblHata.Text = "Parça adı en az 2 karakter olmalıdır.";
                txtAd.Focus();
                return;
            }
            if (!turId.HasValue)
            {
                lblHata.Text = "Lütfen bir cihaz türü seçin.";
                return;
            }

            int? modelId = SeciliModelId();
            int stok = (int)nudStok.Value;
            int kritik = (int)nudKritik.Value;
            decimal alis = nudAlis.Value;
            decimal satis = nudSatis.Value;

            if (parcaId.HasValue)
            {
                Veritabani.Calistir(
                    "UPDATE Parcalar SET ParcaAdi=@a, TurID=@t, UyumluModelID=@m, StokMiktari=@s, " +
                    "KritikStok=@k, AlisFiyati=@al, SatisFiyati=@sa, FotoDosya=@f WHERE ParcaID=@id",
                    ("@a", ad), ("@t", turId.Value), ("@m", modelId), ("@s", stok),
                    ("@k", kritik), ("@al", alis), ("@sa", satis), ("@f", fotoDosya), ("@id", parcaId.Value));
            }
            else
            {
                Veritabani.Ekle(
                    "INSERT INTO Parcalar (ParcaAdi, TurID, UyumluModelID, StokMiktari, KritikStok, AlisFiyati, SatisFiyati, FotoDosya) " +
                    "VALUES (@a, @t, @m, @s, @k, @al, @sa, @f)",
                    ("@a", ad), ("@t", turId.Value), ("@m", modelId), ("@s", stok),
                    ("@k", kritik), ("@al", alis), ("@sa", satis), ("@f", fotoDosya));
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
