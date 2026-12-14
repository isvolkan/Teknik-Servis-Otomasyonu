using System.ComponentModel;
using System.Data;
using System.Globalization;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Servis listesi (Kabul). Müdürün "Tüm kayıtlar" ekranı da bunu kullanır.</summary>
    public partial class ServisListesi : UserControl
    {
        private static readonly CompareInfo Turkce = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;
        private DataTable kayitlar;

        /// <summary>Geliş tarihi aralığı süzgeci gösterilsin mi (müdür ekranı).</summary>
        [DefaultValue(false)]
        public bool TarihFiltresi { get; set; }

        public ServisListesi()
        {
            InitializeComponent();
        }

        private void ServisListesi_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Yardimci.TabloBicimle(dgvKayitlar);

            if (TarihFiltresi)
            {
                int kayma = LogicalToDeviceUnits(34);
                dgvKayitlar.SetBounds(0, dgvKayitlar.Top + kayma, 0, dgvKayitlar.Height - kayma,
                                      BoundsSpecified.Y | BoundsSpecified.Height);
                dtpBas.Value = DateTime.Today.AddMonths(-1);
                pnlTarih.Visible = true;
            }

            kayitlar = Veritabani.Tablo(
                "SELECT s.ServisID + 0 AS ServisID, s.FisNo || '' AS FisNo, m.AdSoyad || '' AS AdSoyad, m.Telefon || '' AS Telefon, " +
                "mo.Marka || ' ' || mo.ModelAdi AS Cihaz, c.SeriNo || '' AS SeriNo, s.GelisTarihi || '' AS GelisTarihi, " +
                "COALESCE(k.AdSoyad, '-') AS Teknisyen, s.Durum || '' AS Durum, s.Ucret " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "JOIN Modeller mo ON mo.ModelID = c.ModelID LEFT JOIN Kullanicilar k ON k.KullaniciID = s.TeknisyenID " +
                "ORDER BY s.GelisTarihi DESC");

            KartlariDoldur();
            cmbDurum.Items.Add("Tümü");
            cmbDurum.Items.AddRange(Durumlar.Hepsi);
            cmbDurum.SelectedIndex = 0; // tabloyu da doldurur
        }

        private void KartlariDoldur()
        {
            var satirlar = kayitlar.Rows.Cast<DataRow>().ToList();
            lblSayiToplam.Text = satirlar.Count.ToString();
            lblSayiAcik.Text = satirlar.Count(r => (string)r["Durum"] != Durumlar.TeslimEdildi &&
                                                   (string)r["Durum"] != Durumlar.IadeEdildi).ToString();
            lblSayiHazir.Text = satirlar.Count(r => (string)r["Durum"] == Durumlar.TeslimeHazir).ToString();
            lblSayiBuAy.Text = satirlar.Count(r =>
            {
                var gelis = KabulIslemleri.TarihOku(r["GelisTarihi"]);
                return gelis.Year == DateTime.Today.Year && gelis.Month == DateTime.Today.Month;
            }).ToString();
        }

        private void Listele()
        {
            if (kayitlar == null) return;
            string ara = txtAra.Text.Trim();
            string rakam = ara.Replace(" ", "");
            bool rakamMi = rakam.Length >= 3 && rakam.All(char.IsDigit);
            string durum = cmbDurum.SelectedIndex > 0 ? (string)cmbDurum.SelectedItem : null;

            dgvKayitlar.Rows.Clear();
            foreach (DataRow r in kayitlar.Rows)
            {
                var gelis = KabulIslemleri.TarihOku(r["GelisTarihi"]);
                if (durum != null && (string)r["Durum"] != durum) continue;
                if (TarihFiltresi && chkTarih.Checked && (gelis.Date < dtpBas.Value.Date || gelis.Date > dtpBit.Value.Date)) continue;
                if (ara.Length > 0 &&
                    !new[] { "FisNo", "AdSoyad", "SeriNo", "Telefon" }.Any(s =>
                        Turkce.IndexOf((string)r[s], ara, CompareOptions.IgnoreCase) >= 0) &&
                    !(rakamMi && ((string)r["Telefon"]).Replace(" ", "").Contains(rakam)))
                    continue;

                int i = dgvKayitlar.Rows.Add(r["FisNo"], r["AdSoyad"], r["Cihaz"], Yardimci.Tarih(gelis), r["Teknisyen"], r["Durum"],
                    r["Ucret"] == DBNull.Value ? "-" : Yardimci.Para(Convert.ToDecimal(r["Ucret"])));
                dgvKayitlar.Rows[i].Tag = Convert.ToInt32(r["ServisID"]);
            }
            lblSonuc.Text = $"{dgvKayitlar.Rows.Count} kayıt · ayrıntı için satıra çift tıklayın";
        }

        private void Filtre_Degisti(object sender, EventArgs e) => Listele();

        private void Tarih_Degisti(object sender, EventArgs e)
        {
            // Kullanıcı tarih seçince aralık süzgeci kendiliğinden açılır
            if (((Control)sender).Focused && !chkTarih.Checked) chkTarih.Checked = true;
            else Listele();
        }

        private void DetayAc(DataGridViewRow satir)
        {
            if (satir?.Tag is int id) Gezinti.ServisDetayiAc(id);
        }

        private void btnDetay_Click(object sender, EventArgs e) => DetayAc(dgvKayitlar.CurrentRow);

        private void dgvKayitlar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) DetayAc(dgvKayitlar.Rows[e.RowIndex]);
        }
    }
}
