using System.ComponentModel;
using Microsoft.Data.Sqlite;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Zorunlu gerekçeyi sorar ve verilen işlemi çalıştırır (geri gönderme, vazgeçti, onarılamadı, tedarik edilemiyor).
    /// Kural hatasında açık kalır, yazılan metin kaybolmaz.
    /// </summary>
    public partial class GerekceSor : Form
    {
        private readonly Action<string> islem;

        public GerekceSor()
        {
            InitializeComponent();
        }

        public GerekceSor(string baslik, string bilgi, Action<string> islem) : this()
        {
            this.islem = islem;
            Text = baslik;
            btnKaydet.Text = baslik;
            lblBilgi.Text = bilgi;
        }

        /// <summary>İşlem yapıldıysa true, vazgeçildiyse false.</summary>
        public static bool Sor(IWin32Window sahip, string baslik, string bilgi, Action<string> islem)
        {
            using var dlg = new GerekceSor(baslik, bilgi, islem);
            return dlg.ShowDialog(sahip) == DialogResult.OK;
        }

        private void GerekceSor_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            ActiveControl = txtGerekce;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                islem?.Invoke(txtGerekce.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException)
            {
                lblHata.Text = HataBildirimi.Cevir(hata);
            }
        }
    }
}
