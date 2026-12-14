using System.ComponentModel;
using System.Data;
using System.Globalization;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Müşteriler ekranı (Kabul): liste, ekleme/düzenleme ve servis geçmişi.</summary>
    public partial class MusteriListesi : UserControl
    {
        private static readonly CompareInfo Turkce = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;
        private DataTable musteriler;
        private long seciliId; // 0: yeni müşteri
        private bool dolduruluyor;

        public MusteriListesi()
        {
            InitializeComponent();
        }

        private void MusteriListesi_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Yardimci.TabloBicimle(dgvMusteriler);
            Yardimci.TabloBicimle(dgvGecmis);
            dgvMusteriler.CellFormatting += (s, a) =>
            {
                if (a.RowIndex < 0 || a.ColumnIndex != colUye.Index || a.Value as string != "Üye") return;
                var (zemin, yazi) = Tema.DurumRengi(Durumlar.TeslimeHazir);
                a.CellStyle.BackColor = zemin;
                a.CellStyle.ForeColor = yazi;
                a.CellStyle.SelectionBackColor = zemin;
                a.CellStyle.SelectionForeColor = yazi;
            };
            Yukle(0);
        }

        // id'li müşteriyi seçer; 0 ise ilk satır
        private void Yukle(long id)
        {
            musteriler = Veritabani.Tablo(
                "SELECT m.MusteriID + 0 AS MusteriID, m.AdSoyad || '' AS AdSoyad, m.Telefon || '' AS Telefon, " +
                "COALESCE(m.Eposta, '') AS Eposta, COALESCE(m.Adres, '') AS Adres, " +
                "CASE WHEN m.KullaniciAdi IS NULL THEN '' ELSE 'Üye' END AS Uye, " +
                "(SELECT COUNT(*) FROM Cihazlar c WHERE c.MusteriID = m.MusteriID) AS CihazSayisi " +
                "FROM Musteriler m ORDER BY m.AdSoyad");
            Listele(id);
        }

        private void Listele(long id)
        {
            string ara = txtAra.Text.Trim();
            string rakam = ara.Replace(" ", "");
            dolduruluyor = true;
            dgvMusteriler.Rows.Clear();
            DataGridViewRow secilecek = null;
            foreach (DataRow r in musteriler.Rows)
            {
                if (ara.Length > 0 &&
                    Turkce.IndexOf((string)r["AdSoyad"], ara, CompareOptions.IgnoreCase) < 0 &&
                    Turkce.IndexOf((string)r["Eposta"], ara, CompareOptions.IgnoreCase) < 0 &&
                    !(rakam.Length > 0 && ((string)r["Telefon"]).Replace(" ", "").Contains(rakam)))
                    continue;

                var satir = dgvMusteriler.Rows[dgvMusteriler.Rows.Add(
                    r["AdSoyad"], r["Telefon"], r["Eposta"], r["Uye"], r["CihazSayisi"])];
                satir.Tag = r;
                if (Convert.ToInt64(r["MusteriID"]) == id) secilecek = satir;
            }
            if (secilecek == null && dgvMusteriler.Rows.Count > 0) secilecek = dgvMusteriler.Rows[0];
            if (secilecek != null) dgvMusteriler.CurrentCell = secilecek.Cells[0];
            dolduruluyor = false;
            Goster(secilecek?.Tag as DataRow);
        }

        private void Goster(DataRow r)
        {
            seciliId = r == null ? 0 : Convert.ToInt64(r["MusteriID"]);
            lblFormBaslik.Text = r == null ? "Yeni müşteri" : "Müşteri bilgileri";
            txtAd.Text = r?["AdSoyad"] as string ?? "";
            txtTelefon.Text = r?["Telefon"] as string ?? "";
            txtEposta.Text = r?["Eposta"] as string ?? "";
            txtAdres.Text = r?["Adres"] as string ?? "";

            var (zemin, yazi) = Tema.DurumRengi(Durumlar.TeslimeHazir);
            lblUye.BackColor = zemin;
            lblUye.ForeColor = yazi;
            lblUye.Visible = r?["Uye"] as string == "Üye";

            dgvGecmis.Rows.Clear();
            if (r == null) return;
            var gecmis = Veritabani.Tablo(
                "SELECT COALESCE(s.ServisID, 0) AS ServisID, COALESCE(s.FisNo, '-') AS FisNo, mo.Marka || ' ' || mo.ModelAdi AS Cihaz, " +
                "c.SeriNo || '' AS SeriNo, s.GelisTarihi || '' AS GelisTarihi, COALESCE(s.Durum, '') AS Durum, s.Ucret " +
                "FROM Cihazlar c JOIN Modeller mo ON mo.ModelID = c.ModelID LEFT JOIN ServisKayitlari s ON s.CihazID = c.CihazID " +
                "WHERE c.MusteriID = @m ORDER BY s.GelisTarihi DESC", ("@m", seciliId));
            foreach (DataRow g in gecmis.Rows)
            {
                string gelis = g["GelisTarihi"] as string;
                int i = dgvGecmis.Rows.Add(g["FisNo"], g["Cihaz"], g["SeriNo"],
                    string.IsNullOrEmpty(gelis) ? "-" : Yardimci.Tarih(KabulIslemleri.TarihOku(gelis)), g["Durum"],
                    g["Ucret"] == DBNull.Value ? "-" : Yardimci.Para(Convert.ToDecimal(g["Ucret"])));
                if (Convert.ToInt64(g["ServisID"]) > 0) dgvGecmis.Rows[i].Tag = Convert.ToInt32(g["ServisID"]);
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (musteriler != null) Listele(seciliId);
        }

        private void dgvMusteriler_SelectionChanged(object sender, EventArgs e)
        {
            if (!dolduruluyor && dgvMusteriler.SelectedRows.Count > 0)
                Goster(dgvMusteriler.SelectedRows[0].Tag as DataRow);
        }

        private void dgvGecmis_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvGecmis.Rows[e.RowIndex].Tag is int id) Gezinti.ServisDetayiAc(id);
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            dolduruluyor = true;
            dgvMusteriler.ClearSelection();
            dolduruluyor = false;
            Goster(null);
            txtAd.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim(), telefon = txtTelefon.Text.Trim();
            if (ad.Length == 0 || Yardimci.TelefonRakam(telefon).Length != 10)
            {
                MessageBox.Show(this, "Ad soyad ve 10 haneli telefon zorunlu.", "Müşteriler");
                return;
            }

            var p = new (string, object)[]
            {
                ("@a", ad), ("@t", telefon), ("@e", Bos(txtEposta.Text)), ("@ad", Bos(txtAdres.Text)),
                ("@k", Yardimci.VeritabaniTarihi(DateTime.Now)), ("@id", seciliId)
            };
            long id = seciliId;
            if (id == 0)
                id = Veritabani.Ekle("INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres, KayitTarihi) VALUES (@a, @t, @e, @ad, @k)", p);
            else
                Veritabani.Calistir("UPDATE Musteriler SET AdSoyad = @a, Telefon = @t, Eposta = @e, Adres = @ad WHERE MusteriID = @id", p);

            txtAra.Clear();
            Yukle(id);
            MessageBox.Show(this, "Müşteri kaydedildi.", "Müşteriler");
        }

        private static string Bos(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }
}
