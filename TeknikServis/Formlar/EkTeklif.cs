using System.ComponentModel;
using System.Data;
using Microsoft.Data.Sqlite;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Tamir sırasında çıkan ek iş için teklif. Tek kalemdir; onaylı önceki iş değişmez.
    /// Garantili kayıtta da ek işin tutarı ücretlidir.
    /// </summary>
    public partial class EkTeklif : Form
    {
        private readonly int servisId;
        private decimal onceki;
        private string otomatikAciklama = "";

        // Açılır listelerdeki öğe (Fiyat işçilik ya da satış fiyatı)
        private sealed record Oge(bool Bos, string Ad, decimal Fiyat)
        {
            public override string ToString() => Bos ? Ad : $"{Ad}  ·  {Yardimci.Para(Fiyat)}";
        }

        public EkTeklif() : this(0) { }

        public EkTeklif(int servisId)
        {
            this.servisId = servisId;
            InitializeComponent();
        }

        private void EkTeklif_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || servisId <= 0) return;

            DataRow r = Veritabani.Tablo(
                "SELECT s.FisNo, m.ModelID, m.TurID, m.Marka || ' ' || m.ModelAdi AS Cihaz FROM ServisKayitlari s " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Modeller m ON m.ModelID = c.ModelID WHERE s.ServisID = @s",
                ("@s", servisId)).Rows[0];
            onceki = KabulIslemleri.Hesapla(servisId).Tutar;
            lblBilgi.Text = $"{r["FisNo"]} · {r["Cihaz"]}\nOnaylı iş {Yardimci.Para(onceki)} olarak kalır. Müşteri reddederse yalnız o iş yapılır.";

            Doldur(cmbHizmet, "(işçilik yok)", Veritabani.Tablo(
                "SELECT HizmetAdi, Ucret FROM Hizmetler WHERE TurID = @t ORDER BY HizmetAdi", ("@t", r["TurID"])));
            Doldur(cmbParca, "(parça yok)", Veritabani.Tablo(
                "SELECT ParcaAdi, SatisFiyati FROM Parcalar WHERE TurID = @t " +
                "ORDER BY CASE WHEN UyumluModelID = @m THEN 0 WHEN UyumluModelID IS NULL THEN 1 ELSE 2 END, ParcaAdi",
                ("@t", r["TurID"]), ("@m", r["ModelID"])));
            ToplamYaz();
        }

        private static void Doldur(ComboBox kutu, string bos, DataTable t)
        {
            kutu.Items.Add(new Oge(true, bos, 0));
            foreach (DataRow r in t.Rows)
                kutu.Items.Add(new Oge(false, r[0].ToString(), Convert.ToDecimal(r[1])));
            kutu.SelectedIndex = 0;
        }

        /// <summary>Tutarı ve (elle yazılmadıysa) açıklamayı seçimden önerir.</summary>
        private void cmbOge_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbHizmet.SelectedItem is not Oge hizmet || cmbParca.SelectedItem is not Oge parca) return;
            nudTutar.Value = hizmet.Fiyat + parca.Fiyat;
            if (txtAciklama.Text != otomatikAciklama) return;
            otomatikAciklama = string.Join(" + ", new[] { parca.Bos ? null : parca.Ad + " değişimi", hizmet.Bos ? null : hizmet.Ad }
                                                      .Where(x => x != null));
            txtAciklama.Text = otomatikAciklama;
        }

        private void nudTutar_ValueChanged(object sender, EventArgs e) => ToplamYaz();

        private void ToplamYaz() => lblToplam.Text = $"Onaylanırsa toplam {Yardimci.Para(onceki + nudTutar.Value)}";

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (SayiKutusu.IlkHata(nudTutar) is { } sayiHatasi)
            {
                lblHata.Text = sayiHatasi;
                return;
            }
            try
            {
                ServisIslemleri.EkTeklifKaydet(servisId, txtAciklama.Text, nudTutar.Value);
                DialogResult = DialogResult.OK;
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException)
            {
                lblHata.Text = HataBildirimi.Cevir(hata);
            }
        }
    }
}
