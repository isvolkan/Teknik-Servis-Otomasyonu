using System.ComponentModel;
using Microsoft.Data.Sqlite;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Kargoya verilmiş cihaz servise geri döndü: kayıt Teslime hazır'a döner.
    /// Müşteri adres hatasında yeni kargo ücreti istenir, garantili iş ve kargo kaynaklı dönüş ücretsizdir.
    /// Gerekçe ve eski → yeni adres ServisNotlari'na yazılır, müşteri yalnız tarafsız metni görür.
    /// </summary>
    public partial class KargoGeriDondu : Form
    {
        private readonly int servisId;
        private KargoBilgisi kargo;

        public KargoGeriDondu() : this(0) { }

        public KargoGeriDondu(int servisId)
        {
            this.servisId = servisId;
            InitializeComponent();
        }

        private void KargoGeriDondu_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || servisId <= 0) return;
            kargo = KargoIslemleri.Oku(servisId);
            lblBilgi.Text = $"{kargo.FisNo} · {kargo.DonusFirma} · takip no {kargo.DonusTakipNo}";
            txtAdres.Text = kargo.DonusAdres ?? kargo.MusteriAdres ?? "";
            // Garantili işte müşteri hatasında da ücret alınmaz; seçenek metni bunu söyler
            if (kargo.Garantide) rdoMusteriHatasi.Text = "Müşteri adres hatası (garantili işte ücretsiz)";
            UcretBilgisi();
        }

        private void rdoNeden_CheckedChanged(object sender, EventArgs e) => UcretBilgisi();

        private void UcretBilgisi()
        {
            if (kargo == null) return;
            lblUcret.Text = kargo.Garantide ? "Garantili iş: yeniden gönderim ücretsiz."
                : rdoMusteriHatasi.Checked && kargo.DonusFirmaId is long f
                    ? $"Yeni kargo ücreti: {Yardimci.Para(KargoIslemleri.Ucret(servisId, f))} (müşteriden istenir)"
                    : "Yeniden gönderim ücretsiz.";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                KargoIslemleri.GeriDondu(servisId, rdoMusteriHatasi.Checked, txtAdres.Text, txtGerekce.Text, Oturum.Id);
                DialogResult = DialogResult.OK;
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException)
            {
                lblHata.Text = HataBildirimi.Cevir(hata);
            }
        }
    }
}
