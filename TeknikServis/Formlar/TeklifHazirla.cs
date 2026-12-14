using System.Data;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Teknisyenin tamir seçenekleri (A/B/C). Her seçenekte açıklama, işçilik (Hizmetler) ve parça (Parcalar)
    /// seçilince tutar önerilir; elle değiştirilebilir. Garanti kapsamındaki kayıtta tutar 0 ₺ sabittir.
    /// Kaydedince kayıt Ön kontrol → Teklif bekliyor olur.
    /// </summary>
    public partial class TeklifHazirla : Form
    {
        private readonly int servisId;
        private bool garanti;

        // Satır kontrolleri (A, B, C)
        private CheckBox[] secimler;
        private TextBox[] aciklamalar;
        private ComboBox[] hizmetler;
        private ComboBox[] parcalar;
        private NumericUpDown[] tutarlar;
        private bool[] otomatikAciklama;

        // Açılır listelerdeki öğe (Id 0 = seçilmedi)
        private sealed record Oge(int Id, string Ad, decimal Fiyat)
        {
            public override string ToString() => Id == 0 ? Ad : $"{Ad}  ·  {Yardimci.Para(Fiyat)}";
        }

        public TeklifHazirla()
        {
            InitializeComponent();
        }

        public TeklifHazirla(int servisId) : this()
        {
            this.servisId = servisId;
            secimler = new[] { chkA, chkB, chkC };
            aciklamalar = new[] { txtAciklamaA, txtAciklamaB, txtAciklamaC };
            hizmetler = new[] { cmbHizmetA, cmbHizmetB, cmbHizmetC };
            parcalar = new[] { cmbParcaA, cmbParcaB, cmbParcaC };
            tutarlar = new[] { nudTutarA, nudTutarB, nudTutarC };
            otomatikAciklama = new[] { true, true, true };

            Tema.Uygula(this);
            Yukle();

            for (int i = 0; i < 3; i++)
            {
                int sira = i;
                secimler[i].CheckedChanged += (s, e) => SatirEtkin(sira);
                hizmetler[i].SelectedIndexChanged += (s, e) => TutarOner(sira);
                parcalar[i].SelectedIndexChanged += (s, e) => TutarOner(sira);
                aciklamalar[i].TextChanged += (s, e) => { if (aciklamalar[sira].Focused) otomatikAciklama[sira] = false; };
                SatirEtkin(i);
            }
        }

        private void Yukle()
        {
            var kayit = Veritabani.Tablo(
                "SELECT s.FisNo, s.ArizaTanimi, s.OnKontrolNotu, s.GarantiKapsaminda, m.ModelID, m.TurID, " +
                "m.Marka || ' ' || m.ModelAdi AS Cihaz " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Modeller m ON m.ModelID = c.ModelID " +
                "WHERE s.ServisID = @s", ("@s", servisId));
            if (kayit.Rows.Count == 0) return;
            DataRow r = kayit.Rows[0];

            garanti = Convert.ToInt64(r["GarantiKapsaminda"]) == 1;
            lblCihaz.Text = $"{r["FisNo"]} · {r["Cihaz"]} · Arıza: {r["ArizaTanimi"]}";
            lblGaranti.Text = garanti
                ? "Bu kayıt garanti kapsamında: tüm seçeneklerin tutarı 0 ₺ olarak kaydedilir."
                : "Tutar, seçilen işçilik ve parçanın fiyatından önerilir; elle değiştirebilirsiniz.";
            lblGaranti.Tag = garanti ? "hata" : "soluk";

            var hizmetTablo = Veritabani.Tablo("SELECT HizmetID, HizmetAdi, Ucret FROM Hizmetler WHERE TurID = @t ORDER BY HizmetAdi",
                                               ("@t", r["TurID"]));
            var parcaTablo = Veritabani.Tablo(
                "SELECT ParcaID, ParcaAdi, SatisFiyati FROM Parcalar WHERE TurID = @t " +
                "ORDER BY CASE WHEN UyumluModelID = @m THEN 0 WHEN UyumluModelID IS NULL THEN 1 ELSE 2 END, ParcaAdi",
                ("@t", r["TurID"]), ("@m", r["ModelID"]));

            foreach (var cmb in hizmetler)
            {
                cmb.Items.Add(new Oge(0, "(işçilik yok)", 0));
                foreach (DataRow h in hizmetTablo.Rows)
                    cmb.Items.Add(new Oge(Convert.ToInt32(h["HizmetID"]), h["HizmetAdi"].ToString(), Convert.ToDecimal(h["Ucret"])));
                cmb.SelectedIndex = 0;
            }
            foreach (var cmb in parcalar)
            {
                cmb.Items.Add(new Oge(0, "(parça yok)", 0));
                foreach (DataRow p in parcaTablo.Rows)
                    cmb.Items.Add(new Oge(Convert.ToInt32(p["ParcaID"]), p["ParcaAdi"].ToString(), Convert.ToDecimal(p["SatisFiyati"])));
                cmb.SelectedIndex = 0;
            }
            Tema.Uygula(lblGaranti);
        }

        private void SatirEtkin(int i)
        {
            bool acik = secimler[i].Checked;
            aciklamalar[i].Enabled = acik;
            hizmetler[i].Enabled = acik;
            parcalar[i].Enabled = acik;
            tutarlar[i].Enabled = acik && !garanti;
            if (garanti) tutarlar[i].Value = 0;
        }

        /// <summary>İşçilik + parça fiyatından tutar ve (elle yazılmadıysa) açıklama önerir.</summary>
        private void TutarOner(int i)
        {
            var hizmet = hizmetler[i].SelectedItem as Oge;
            var parca = parcalar[i].SelectedItem as Oge;
            if (hizmet == null || parca == null) return;

            decimal toplam = hizmet.Fiyat + parca.Fiyat;
            tutarlar[i].Value = garanti ? 0 : Math.Min(toplam, tutarlar[i].Maximum);

            if (otomatikAciklama[i] || aciklamalar[i].Text.Length == 0)
            {
                var parcalarMetin = new List<string>();
                if (parca.Id != 0) parcalarMetin.Add(parca.Ad + " değişimi");
                if (hizmet.Id != 0) parcalarMetin.Add(hizmet.Ad);
                aciklamalar[i].Text = string.Join(" + ", parcalarMetin);
                otomatikAciklama[i] = true;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            var secenekler = new List<ServisIslemleri.TeklifSecenegi>();
            string[] harfler = { "A", "B", "C" };
            for (int i = 0; i < 3; i++)
            {
                if (!secimler[i].Checked) continue;
                string aciklama = aciklamalar[i].Text.Trim();
                if (aciklama.Length == 0)
                {
                    MessageBox.Show(this, $"{harfler[i]} seçeneği için açıklama yazın.", "Teklif hazırla",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    aciklamalar[i].Focus();
                    return;
                }
                secenekler.Add(new(harfler[i], aciklama, garanti ? 0 : tutarlar[i].Value));
            }
            if (secenekler.Count == 0)
            {
                MessageBox.Show(this, "En az bir seçenek işaretleyin.", "Teklif hazırla", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ServisIslemleri.TeklifKaydet(servisId, secenekler);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Teklif hazırla", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
