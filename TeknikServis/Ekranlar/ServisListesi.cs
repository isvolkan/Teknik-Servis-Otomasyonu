using System.ComponentModel;
using System.Data;
using System.Globalization;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Servis listesi (Kabul). Müdürün "Tüm kayıtlar" ekranı da bunu kullanır.</summary>
    public partial class ServisListesi : UserControl
    {
        private DataTable kayitlar;
        private Dictionary<int, string> beklemeler;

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
            dgvKayitlar.SizeChanged += (_, _) => TabloyuYerlestir();
            dgvKayitlar.CellFormatting += dgvKayitlar_CellFormatting;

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
                "COALESCE(k.AdSoyad, '-') AS Teknisyen, s.Durum || '' AS Durum, s.IadeMi + 0 AS IadeMi, s.Ucret " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "JOIN Modeller mo ON mo.ModelID = c.ModelID LEFT JOIN Kullanicilar k ON k.KullaniciID = s.TeknisyenID " +
                "ORDER BY s.GelisTarihi DESC");

            beklemeler = ServisIslemleri.BeklemeEtiketleri();
            KartlariDoldur();
            cmbDurum.Items.Add("Tümü");
            cmbDurum.Items.AddRange(Durumlar.Hepsi);
            cmbDurum.SelectedIndex = 0; // tabloyu da doldurur
        }

        // Dar pencerede sekiz sütun sığmıyor: geliş tarihi fiş numarasının altına iner, müşteri ve cihaz adı okunur kalır
        private void TabloyuYerlestir()
        {
            bool dar = dgvKayitlar.Width < LogicalToDeviceUnits(780);
            colGelis.Visible = !dar;
            colFis.DefaultCellStyle.WrapMode = dar ? DataGridViewTriState.True : DataGridViewTriState.NotSet;
            Yardimci.SutunlariYerlestir(dgvKayitlar, "colDurum");
        }

        private void dgvKayitlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (colGelis.Visible || e.RowIndex < 0 || e.ColumnIndex != colFis.Index) return;
            e.Value = $"{e.Value}\n{dgvKayitlar.Rows[e.RowIndex].Cells[colGelis.Index].Value}";
            e.FormattingApplied = true;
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

            var notlar = ServisIslemleri.NotEtiketleri();
            dgvKayitlar.Rows.Clear();
            foreach (DataRow r in kayitlar.Rows)
            {
                var gelis = KabulIslemleri.TarihOku(r["GelisTarihi"]);
                if (durum != null && (string)r["Durum"] != durum) continue;
                if (TarihFiltresi && chkTarih.Checked && (gelis.Date < dtpBas.Value.Date || gelis.Date > dtpBit.Value.Date)) continue;
                if (ara.Length > 0 &&
                    !TrArama.Uyar(r, ara, "FisNo", "AdSoyad", "SeriNo", "Telefon") &&
                    !(rakamMi && ((string)r["Telefon"]).Replace(" ", "").Contains(rakam)))
                    continue;

                int id = Convert.ToInt32(r["ServisID"]);
                int i = dgvKayitlar.Rows.Add(r["FisNo"], r["AdSoyad"] + "\n" + r["Cihaz"], Yardimci.Tarih(gelis), r["Teknisyen"],
                    Durumlar.Metin((string)r["Durum"], Convert.ToInt64(r["IadeMi"]) == 1),
                    r["Ucret"] == DBNull.Value ? "-" : Yardimci.Para(Convert.ToDecimal(r["Ucret"])),
                    beklemeler.GetValueOrDefault(id, ""), notlar.GetValueOrDefault(id, ""));
                dgvKayitlar.Rows[i].Tag = id;
            }
            TabloyuYerlestir();
            string aralikHatasi = TarihFiltresi && chkTarih.Checked ? TarihAraligi.SiraHatasi(dtpBas.Value, dtpBit.Value) : null;
            lblSonuc.ForeColor = aralikHatasi == null ? Tema.Soluk : Tema.Hata;
            lblSonuc.Text = aralikHatasi ?? $"{dgvKayitlar.Rows.Count} kayıt · ayrıntı için satıra çift tıklayın";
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
