using System.ComponentModel;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Pasif yapılan (ya da rolü değişen) teknisyenin açık işlerini kime devredeceğini sorar.</summary>
    public partial class IsAktar : Form
    {
        private readonly int kullaniciId;
        private readonly string ad;
        private List<TeknisyenYuku> hedefler = new();

        /// <summary>Tamam ile kapandıysa seçilen aktarım.</summary>
        public IsAktarimi Sonuc { get; private set; }

        public IsAktar() : this(0, "") { }

        public IsAktar(int kullaniciId, string ad)
        {
            this.kullaniciId = kullaniciId;
            this.ad = ad;
            InitializeComponent();
        }

        /// <summary>
        /// Açık işi yoksa ya da devralacak kimse yoksa sormadan döner (ikincisinde iş kuralı açıklayıcı hata verir).
        /// Vazgeçilirse false.
        /// </summary>
        public static bool Sor(IWin32Window sahip, int kullaniciId, string ad, out IsAktarimi aktarim)
        {
            aktarim = null;
            if (ServisIslemleri.AcikIsSayisi(kullaniciId) == 0) return true;
            if (!ServisIslemleri.AktifTeknisyenler().Any(x => x.Id != kullaniciId))
            {
                aktarim = new IsAktarimi(null);
                return true;
            }
            using var pencere = new IsAktar(kullaniciId, ad);
            if (pencere.ShowDialog(sahip) != DialogResult.OK) return false;
            aktarim = pencere.Sonuc;
            return true;
        }

        private void IsAktar_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || kullaniciId <= 0) return;
            lblBilgi.Text = $"{ad} üzerinde {ServisIslemleri.AcikIsSayisi(kullaniciId)} açık iş var. " +
                            "İşler aktarılmadan devam edilemez.";
            hedefler = ServisIslemleri.AktifTeknisyenler().Where(x => x.Id != kullaniciId).ToList();
            foreach (var t in hedefler) cmbTeknisyen.Items.Add($"{t.Ad} · {t.AcikIs} açık iş");
            if (cmbTeknisyen.Items.Count > 0) cmbTeknisyen.SelectedIndex = 0;
        }

        private void rdo_CheckedChanged(object sender, EventArgs e) => cmbTeknisyen.Enabled = rdoTek.Checked;

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Sonuc = new IsAktarimi(rdoTek.Checked && cmbTeknisyen.SelectedIndex >= 0 ? hedefler[cmbTeknisyen.SelectedIndex].Id : null);
            DialogResult = DialogResult.OK;
        }
    }
}
