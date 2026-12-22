using System.Data;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>Teknisyenin parça talebi: parça (cihaz modeline uyumlular başta) + adet → ParcaTalepleri "Bekliyor".</summary>
    public partial class ParcaIste : Form
    {
        private readonly int servisId;

        // Açılır listedeki bir parça
        private sealed record ParcaOgesi(int Id, string Ad, int Stok, int Sira)
        {
            public override string ToString() =>
                (Sira == 0 ? "★ " : "") + Ad + "  ·  stok: " + Stok;
        }

        public ParcaIste()
        {
            InitializeComponent();
        }

        public ParcaIste(int servisId) : this()
        {
            this.servisId = servisId;
            Tema.Uygula(this);
            Yukle();
        }

        private void Yukle()
        {
            var kayit = Veritabani.Tablo(
                "SELECT s.FisNo, m.ModelID, m.TurID, m.Marka || ' ' || m.ModelAdi AS Cihaz " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Modeller m ON m.ModelID = c.ModelID " +
                "WHERE s.ServisID = @s", ("@s", servisId));
            if (kayit.Rows.Count == 0) return;
            DataRow r = kayit.Rows[0];
            lblCihaz.Text = $"{r["FisNo"]} · {r["Cihaz"]}";

            // Sıra: 0 = bu modele uyumlu, 1 = aynı türün genel parçası, 2 = aynı tür, 3 = diğer
            var parcalar = Veritabani.Tablo(
                "SELECT ParcaID, ParcaAdi, StokMiktari, " +
                "CASE WHEN UyumluModelID = @m THEN 0 WHEN TurID = @t AND UyumluModelID IS NULL THEN 1 " +
                "WHEN TurID = @t THEN 2 ELSE 3 END AS Sira " +
                "FROM Parcalar ORDER BY Sira, ParcaAdi",
                ("@m", r["ModelID"]), ("@t", r["TurID"]));

            cmbParca.Items.Clear();
            foreach (DataRow p in parcalar.Rows)
                cmbParca.Items.Add(new ParcaOgesi(Convert.ToInt32(p["ParcaID"]), p["ParcaAdi"].ToString(),
                                                  Convert.ToInt32(p["StokMiktari"]), Convert.ToInt32(p["Sira"])));
            if (cmbParca.Items.Count > 0) cmbParca.SelectedIndex = 0;
        }

        private void cmbParca_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbParca.SelectedItem is not ParcaOgesi p) return;
            lblStokBilgi.Text = p.Stok > 0
                ? $"Depoda {p.Stok} adet var."
                : "Depoda yok; depo sorumlusu sipariş verecek.";
            lblStokBilgi.Tag = p.Stok > 0 ? "soluk" : "hata";
            Tema.Uygula(lblStokBilgi);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbParca.SelectedItem is not ParcaOgesi p)
            {
                MessageBox.Show(this, "Bir parça seçin.", "Parça iste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (SayiKutusu.IlkHata(nudAdet) is { } sayiHatasi)
            {
                MessageBox.Show(this, sayiHatasi, "Parça iste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int adet = (int)nudAdet.Value;
            if (adet <= ServisIslemleri.EnCokParcaAdedi)
            {
                int acik = ServisIslemleri.AcikTalepAdedi(servisId, p.Id);
                string uyari = (acik > 0 ? $"Bu kayıtta aynı parça için sonuçlanmamış talep zaten var ({acik} adet).\n" : "") +
                               (adet > p.Stok ? $"Depoda {p.Stok} adet var, {adet} istiyorsunuz; sipariş gerekecek.\n" : "");
                if (uyari != "" &&
                    MessageBox.Show(this, uyari + (acik > 0 ? "Yeni bir talep daha açılsın mı?" : "Talep açılsın mı?"), "Parça iste",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                    acik > 0 ? MessageBoxDefaultButton.Button2 : MessageBoxDefaultButton.Button1) != DialogResult.Yes) return;
            }
            try
            {
                ServisIslemleri.ParcaIste(servisId, p.Id, adet);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(ex), "Parça iste", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
