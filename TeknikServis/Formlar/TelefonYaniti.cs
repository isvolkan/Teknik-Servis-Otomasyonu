using System.ComponentModel;
using System.Data;
using Microsoft.Data.Sqlite;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Müşterinin telefonda verdiği teklif yanıtını personel girer.
    /// Görüşme notu zorunludur ve yalnız personel notlarına yazılır.
    /// </summary>
    public partial class TelefonYaniti : Form
    {
        private readonly int servisId;
        private readonly bool onay;

        private sealed record Secenek(int TeklifId, string Ad, string Aciklama, decimal Tutar, bool Ek)
        {
            public override string ToString() => $"{Ad} · {Yardimci.Para(Tutar)}";
        }

        public TelefonYaniti() : this(0, true) { }

        public TelefonYaniti(int servisId, bool onay)
        {
            this.servisId = servisId;
            this.onay = onay;
            InitializeComponent();
        }

        private void TelefonYaniti_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || servisId <= 0) return;

            Text = onay ? "Müşteri adına onayla" : "Müşteri adına reddet";
            btnKaydet.Text = onay ? "Onayla" : "Reddet";
            lblSecenek.Text = onay ? "Müşterinin seçtiği" : "Reddedilecek teklif";

            DataRow k = Veritabani.Tablo(
                "SELECT s.FisNo, m.AdSoyad, m.Telefon FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Musteriler m ON m.MusteriID = c.MusteriID WHERE s.ServisID = @s", ("@s", servisId)).Rows[0];
            lblMusteri.Text = $"{k["AdSoyad"]} · {k["Telefon"]}\n{k["FisNo"]}";

            var teklifler = Veritabani.Tablo(
                "SELECT TeklifID, Secenek, Aciklama, Tutar, EkNo FROM Teklifler WHERE ServisID = @s AND Durum = 'Bekliyor' ORDER BY EkNo, Secenek",
                ("@s", servisId));
            foreach (DataRow r in teklifler.Rows)
                cmbSecenek.Items.Add(new Secenek(Convert.ToInt32(r["TeklifID"]), (string)r["Secenek"], (string)r["Aciklama"],
                                                 Convert.ToDecimal(r["Tutar"]), Convert.ToInt64(r["EkNo"]) > 0));
            btnKaydet.Enabled = cmbSecenek.Items.Count > 0;
            if (cmbSecenek.Items.Count == 1 || !onay && cmbSecenek.Items.Count > 0) cmbSecenek.SelectedIndex = 0;
            cmbSecenek.Enabled = cmbSecenek.Items.Count > 1;
            if (!onay)
            {
                // Ret bütün seçenekleri kapsar: seçim yok, liste yazılır
                cmbSecenek.Visible = false;
                lblSecenek.Text = "Reddedilecek teklif: " + string.Join(", ", cmbSecenek.Items.Cast<Secenek>());
                lblAciklama.Location = cmbSecenek.Location;
            }
            ActiveControl = cmbSecenek.SelectedItem == null ? cmbSecenek : txtNot;
        }

        private void cmbSecenek_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSecenek.SelectedItem is not Secenek s) return;
            lblAciklama.Text = (onay || s.Ek ? s.Aciklama + "\n" : "") + (onay
                ? s.Ek ? "Tutar önceki işe eklenir, cihaz tamire döner." : "Diğer seçenekler reddedilir, cihaz tamire alınır."
                : s.Ek ? "Yalnız önceki iş yapılır, cihaz tamire döner."
                       : "Tüm seçenekler reddedilir, cihaz onarılmadan iade edilir. " + GarantiIslemleri.RetUcretiMetni(servisId));
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (onay && cmbSecenek.SelectedItem is not Secenek)
            {
                lblHata.Text = "Müşterinin seçtiği seçeneği seçin.";
                return;
            }
            try
            {
                if (onay)
                    ServisIslemleri.SecenegiOnayla(servisId, ((Secenek)cmbSecenek.SelectedItem).TeklifId, OnayKanali.Telefon, txtNot.Text);
                else
                    ServisIslemleri.Reddet(servisId, OnayKanali.Telefon, txtNot.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception hata) when (hata is InvalidOperationException or SqliteException)
            {
                lblHata.Text = HataBildirimi.Cevir(hata);
            }
        }
    }
}
