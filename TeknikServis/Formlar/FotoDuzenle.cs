using System.ComponentModel;
using System.Data;
using Microsoft.Data.Sqlite;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Kabul fotoğraflarını ekleme, değiştirme, silme ve açıklama düzeltme. Her işlem hemen yazılır.</summary>
    public partial class FotoDuzenle : Form
    {
        private readonly int servisId;
        private readonly ImageList resimler = new() { ImageSize = new Size(96, 72), ColorDepth = ColorDepth.Depth24Bit };

        /// <summary>Bir şey değiştiyse çağıran ekran yenilenir.</summary>
        public bool Degisti { get; private set; }

        public FotoDuzenle() : this(0) { }

        public FotoDuzenle(int servisId)
        {
            this.servisId = servisId;
            InitializeComponent();
            Disposed += (s, e) => resimler.Dispose();
        }

        private void FotoDuzenle_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || servisId <= 0) return;
            lvFoto.LargeImageList = resimler;
            lvFoto.BackColor = Tema.Yuzey;
            lvFoto.ForeColor = Tema.Yazi;
            Listele();
        }

        private int? SeciliId => lvFoto.SelectedItems.Count == 0 ? null : (int)lvFoto.SelectedItems[0].Tag;

        private void Listele()
        {
            var t = Veritabani.Tablo("SELECT FotoID, FotoDosya, IFNULL(Aciklama, '') AS Aciklama FROM ServisFotograflari " +
                                     "WHERE ServisID = @s AND Tur = @tur ORDER BY FotoID",
                                     ("@s", servisId), ("@tur", FotoTuru.Kabul));
            lvFoto.Items.Clear();
            resimler.Images.Clear();
            foreach (DataRow r in t.Rows)
            {
                using var asil = ServisResimleri.Yukle((string)r["FotoDosya"])
                                 ?? ServisResimleri.YerTutucu(96, 72, Ikon.Cihaz, "Dosya yok");
                using var kucuk = ServisResimleri.Kucult(asil, 96, 72);
                resimler.Images.Add(kucuk);
                lvFoto.Items.Add(new ListViewItem((string)r["Aciklama"], resimler.Images.Count - 1) { Tag = Convert.ToInt32(r["FotoID"]) });
            }
            int kalan = ServisIslemleri.EnFazlaFoto - t.Rows.Count;
            lblBilgi.Text = $"{t.Rows.Count} / {ServisIslemleri.EnFazlaFoto} kabul fotoğrafı";
            btnEkle.Enabled = kalan > 0;
            if (lvFoto.Items.Count > 0) lvFoto.Items[0].Selected = true;
            lvFoto_SelectedIndexChanged(null, EventArgs.Empty);
        }

        private void lvFoto_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool secili = SeciliId != null;
            btnDegistir.Enabled = btnSil.Enabled = btnAciklama.Enabled = txtAciklama.Enabled = secili;
            txtAciklama.Text = secili ? lvFoto.SelectedItems[0].Text : "";
        }

        private OpenFileDialog ResimSec(bool coklu) => new()
        {
            Title = "Fotoğraf seç", Filter = "Resimler|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*", Multiselect = coklu
        };

        private void btnEkle_Click(object sender, EventArgs e)
        {
            using var dlg = ResimSec(true);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                Calistir(() => ServisIslemleri.FotoEkle(servisId, dlg.FileNames));
        }

        private void btnDegistir_Click(object sender, EventArgs e)
        {
            if (SeciliId is not int id) return;
            using var dlg = ResimSec(false);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                Calistir(() => ServisIslemleri.FotoDegistir(id, dlg.FileName));
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (SeciliId is int id &&
                MessageBox.Show(this, "Seçili fotoğraf silinsin mi?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Calistir(() => ServisIslemleri.FotoSil(id));
        }

        private void btnAciklama_Click(object sender, EventArgs e)
        {
            if (SeciliId is int id) Calistir(() => ServisIslemleri.FotoAciklamaDegistir(id, txtAciklama.Text));
        }

        private void Calistir(Action islem)
        {
            try
            {
                islem();
                Degisti = true;
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException or IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(hata), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Listele();
        }
    }
}
