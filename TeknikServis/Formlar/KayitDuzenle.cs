using System.ComponentModel;
using System.Data;
using Microsoft.Data.Sqlite;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Kabul personelinin kayıt düzeltmesi. Müşteri, model ve seri no yalnız
    /// "Kabul edildi" iken açık. Değişiklikler "Düzeltme" notu olur.
    /// </summary>
    public partial class KayitDuzenle : Form
    {
        private readonly int servisId;
        private KayitAlanlari ilk;

        public KayitDuzenle() : this(0) { }

        public KayitDuzenle(int servisId)
        {
            this.servisId = servisId;
            InitializeComponent();
        }

        private void KayitDuzenle_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || servisId <= 0) return;

            ilk = ServisIslemleri.KayitOku(servisId);
            var kayit = Veritabani.Tablo(
                "SELECT s.FisNo, s.Durum, m.TurID, m.Marka FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Modeller m ON m.ModelID = c.ModelID WHERE s.ServisID = @s", ("@s", servisId)).Rows[0];
            lblBilgi.Text = $"{kayit["FisNo"]} · {kayit["Durum"]}";

            Doldur(cmbMusteri, "SELECT MusteriID AS Id, AdSoyad || ' · ' || IFNULL(Telefon, '') AS Ad FROM Musteriler ORDER BY AdSoyad");
            cmbMusteri.SelectedValue = ilk.MusteriId;
            Doldur(cmbTur, "SELECT TurID AS Id, TurAdi AS Ad FROM CihazTurleri ORDER BY TurAdi");
            cmbTur.SelectedValue = Convert.ToInt64(kayit["TurID"]);
            cmbMarka.SelectedIndex = cmbMarka.FindStringExact((string)kayit["Marka"]);
            cmbModel.SelectedValue = ilk.ModelId;
            txtSeri.Text = ilk.SeriNo;

            txtAriza.Text = ilk.Ariza;
            txtAksesuar.Text = ilk.Aksesuarlar;
            txtHasar.Text = ilk.GorunurHasar;
            txtNot.Text = ilk.OnKontrolNotu;
            chkAciliyor.Checked = ilk.AciliyorMu;

            // Kayıttaki firma sonradan pasifleşmiş olabilir; listede kalır
            Doldur(cmbFirma, "SELECT FirmaID AS Id, Ad FROM KargoFirmalari WHERE Aktif = 1 OR FirmaID = @id ORDER BY Ad",
                   ("@id", ilk.GelisFirmaId ?? 0));
            if (ilk.GelisFirmaId is long firma) cmbFirma.SelectedValue = firma;
            else cmbFirma.SelectedIndex = -1;
            txtTakip.Text = ilk.GelisTakipNo;
            (ilk.GelisSekli == "Kargo" ? rdoKargo : rdoElden).Checked = true;
            rdoGelis_CheckedChanged(null, EventArgs.Empty);

            if ((string)kayit["Durum"] != Durumlar.KabulEdildi)
            {
                foreach (Control k in new Control[] { cmbMusteri, cmbTur, cmbMarka, cmbModel })
                    k.Enabled = false;
                txtSeri.ReadOnly = true;
                lblKilit.Text = "Müşteri, model ve seri no yalnız \"Kabul edildi\" durumunda değiştirilebilir.";
            }
        }

        private static void Doldur(ComboBox kutu, string sql, params (string, object)[] p)
        {
            kutu.DisplayMember = "Ad";
            kutu.ValueMember = "Id";
            kutu.DataSource = Veritabani.Tablo(sql, p);
        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTur.SelectedValue is long tur)
                Doldur(cmbMarka, "SELECT MIN(ModelID) AS Id, Marka AS Ad FROM Modeller WHERE TurID = @t GROUP BY Marka ORDER BY Marka",
                       ("@t", tur));
            else cmbMarka.DataSource = null;
            cmbMarka_SelectedIndexChanged(sender, e); // marka kutusu boşalırken olay gelmeyebilir
        }

        private void cmbMarka_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTur.SelectedValue is not long tur || cmbMarka.SelectedItem is not DataRowView marka)
            {
                cmbModel.DataSource = null;
                return;
            }
            Doldur(cmbModel, "SELECT ModelID AS Id, ModelAdi AS Ad FROM Modeller WHERE TurID = @t AND Marka = @m ORDER BY ModelAdi",
                   ("@t", tur), ("@m", (string)marka["Ad"]));
        }

        private void rdoGelis_CheckedChanged(object sender, EventArgs e) =>
            cmbFirma.Enabled = txtTakip.Enabled = rdoKargo.Checked;

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            lblHata.Text = "";
            if (cmbMusteri.SelectedValue is not long musteri || cmbModel.SelectedValue is not long model)
            {
                lblHata.Text = "Müşteri ve model seçin.";
                return;
            }
            bool kargo = rdoKargo.Checked;
            var yeni = new KayitAlanlari(musteri, model, txtSeri.Text, txtAriza.Text, txtAksesuar.Text, txtHasar.Text,
                                         txtNot.Text, chkAciliyor.Checked, kargo ? "Kargo" : "Elden",
                                         kargo && cmbFirma.SelectedValue is long f ? f : null, kargo ? txtTakip.Text : "");
            try
            {
                if ((musteri != ilk.MusteriId || model != ilk.ModelId || !ServisIslemleri.AyniSeri(txtSeri.Text.Trim(), ilk.SeriNo)) &&
                    KabulIslemleri.CihazBaskasinda(txtSeri.Text, model, musteri) is string sahip &&
                    MessageBox.Show(this, $"Bu cihaz {sahip} adına kayıtlı. Öbür kayıtlar {sahip} adına kalır, yalnız bu kayıt seçili müşteriye yazılır. Devam edilsin mi?", Text,
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                DialogResult = ServisIslemleri.KaydiDuzelt(servisId, ilk, yeni) ? DialogResult.OK : DialogResult.Cancel;
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException)
            {
                lblHata.Text = HataBildirimi.Cevir(hata);
            }
        }
    }
}
