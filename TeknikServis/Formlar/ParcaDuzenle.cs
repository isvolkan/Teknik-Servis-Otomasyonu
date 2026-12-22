using System.Data;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Formlar
{
    /// <summary>Yeni parça ekleme veya mevcut parçayı düzenleme diyalogu.</summary>
    public partial class ParcaDuzenle : Form
    {
        private readonly int? parcaId;
        private (string ad, int tur, int? model) eski; // yeni parçada boş
        private string fotoDosya;
        private bool yukleniyor;
        private readonly KatalogOnerici onerici = new();
        private readonly System.Windows.Forms.Timer gecikme = new() { Interval = 300 };
        private Label lblDuzey;
        private DataRow acilis;     // düzenlenen kaydın pencere açılırken okunan satırı
        private Alan[] ilkAlanlar;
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
            try { DosyaIslemleri.Sil(Path.Combine(Veritabani.FotoKlasoru, oturumKopya)); } catch { /* önemsiz */ }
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
            ilkAlanlar = Alanlar();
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

            DataRow r = acilis = dt.Rows[0];
            txtAd.Text = r["ParcaAdi"].ToString();
            int turId = Convert.ToInt32(r["TurID"]);
            int? modelId = r["UyumluModelID"] == DBNull.Value ? null : Convert.ToInt32(r["UyumluModelID"]);
            eski = (txtAd.Text, turId, modelId);

            for (int i = 0; i < cmbTur.Items.Count; i++)
            {
                if (((ComboOge)cmbTur.Items[i]).Id == turId)
                {
                    cmbTur.SelectedIndex = i;
                    break;
                }
            }
            ModelleriYukle(turId, modelId);

            nudStok.Value = Convert.ToDecimal(r["StokMiktari"]);
            nudKritik.Value = Convert.ToDecimal(r["KritikStok"]);
            nudAlis.Value = Convert.ToDecimal(r["AlisFiyati"]);
            nudSatis.Value = Convert.ToDecimal(r["SatisFiyati"]);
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
                Filter = "Resim dosyaları|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (sec.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string yeni = FotoKopyala(sec.FileName, "parca");
                string onceki = oturumKopya;
                oturumKopya = yeni;
                fotoDosya = yeni;
                if (onceki != null)
                    try { DosyaIslemleri.Sil(Path.Combine(Veritabani.FotoKlasoru, onceki)); } catch { /* önemsiz */ }
                onerici.Durdur();
                gecikme.Stop();
                OnizlemeyiGuncelle();
            }
            catch (InvalidOperationException ex)
            {
                lblHata.Text = ex.Message;
            }
        }

        private void btnFotoKaldir_Click(object sender, EventArgs e)
        {
            fotoDosya = GorselKatalogu.FotoYokIsareti; // bilerek boş: Gecir() geri doldurmaz, gösterimler "fotoğraf yok" sayar
            onerici.Durdur();
            gecikme.Stop();
            OnizlemeyiGuncelle();
        }

        private Alan[] Alanlar() => new Alan[]
        {
            new("ParcaAdi", "Parça adı", GirdiDenetimi.Temizle(txtAd.Text)), new("TurID", "Cihaz türü", SeciliTurId(), true),
            new("UyumluModelID", "Uyumlu model", SeciliModelId(), true), new("StokMiktari", "Stok", (long)nudStok.AlanDegeri),
            new("KritikStok", "Kritik stok", (long)nudKritik.AlanDegeri), new("AlisFiyati", "Alış fiyatı", nudAlis.AlanDegeri),
            new("SatisFiyati", "Satış fiyatı", nudSatis.AlanDegeri), new("FotoDosya", "Fotoğraf", fotoDosya, true)
        };

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            lblHata.Text = "";
            if (gecikme.Enabled) { gecikme.Stop(); KatalogOner(); } // bekleyen öneri: kayda o anki girdinin görseli yazılsın
            string ad = GirdiDenetimi.Temizle(txtAd.Text);
            int? turId = SeciliTurId();
            if (ad.Length < 2)
            {
                lblHata.Text = "Parça adı en az 2 karakter olmalıdır.";
                txtAd.Focus();
                return;
            }
            if (GirdiDenetimi.UzunlukHatasi("Parça adı", ad, GirdiDenetimi.AdSiniri, eski.ad) is { } uzunluk)
            {
                lblHata.Text = uzunluk;
                txtAd.Focus();
                return;
            }
            if (!turId.HasValue)
            {
                lblHata.Text = "Lütfen bir cihaz türü seçin.";
                return;
            }

            if (SayiKutusu.IlkHata(nudStok, nudKritik, nudAlis, nudSatis) is { } sayiHatasi)
            {
                lblHata.Text = sayiHatasi;
                return;
            }

            int? modelId = SeciliModelId();
            if ((ad, turId.Value, modelId) != eski && GirdiDenetimi.ParcaVar(ad, turId.Value, modelId, parcaId ?? 0))
            {
                lblHata.Text = "Bu parça aynı tür ve uyumlu model için zaten kayıtlı.";
                txtAd.Focus();
                return;
            }
            var alanlar = Alanlar();
            try
            {
                if (parcaId.HasValue)
                    Yazma.Guncelle("Parcalar", "ParcaID", parcaId.Value, Yazma.Degisen(ilkAlanlar, alanlar, acilis));
                else
                    Yazma.Ekle("INSERT INTO Parcalar (ParcaAdi, TurID, UyumluModelID, StokMiktari, KritikStok, AlisFiyati, SatisFiyati, FotoDosya) " +
                               "VALUES (@ParcaAdi, @TurID, @UyumluModelID, @StokMiktari, @KritikStok, @AlisFiyati, @SatisFiyati, @FotoDosya)",
                               alanlar.Select(a => ("@" + a.Sutun, a.Deger)).ToArray());
            }
            catch (InvalidOperationException hata)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(hata), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
