using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    // Arıza ve ön kontrol kartı: uzun metin sarılır, çok uzunsa "… devamı" ile açılır
    public partial class ServisDetayi
    {
        private const int KapaliSatir = 5; // açılmadan gösterilen en çok satır
        private readonly HashSet<LinkLabel> acikMetinler = new();
        private string onKontrolYerlesimi; // son uygulanan satır yükseklikleri

        private void tlpOnKontrol_Resize(object sender, EventArgs e) => OnKontrolYerlestir();

        private void lnkDevam_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var baglanti = (LinkLabel)sender;
            if (!acikMetinler.Remove(baglanti)) acikMetinler.Add(baglanti);
            OnKontrolYerlestir();
        }

        private void OnKontrolYerlestir()
        {
            if (string.IsNullOrEmpty(fisNo)) return; // kayıt yüklenmedi
            int tekSatir = LogicalToDeviceUnits(24);
            int en = tlpOnKontrol.Width - (int)tlpOnKontrol.ColumnStyles[0].Width - lblAriza.Margin.Horizontal;
            // Etiketin kendi çizim yöntemiyle ölçülür; TextRenderer ile ölçü satır sonlarında tutmayabilir
            using var olcu = new Label { Font = lblAriza.Font, UseCompatibleTextRendering = lblAriza.UseCompatibleTextRendering };
            int Boy(string metin)
            {
                olcu.Text = metin;
                return olcu.GetPreferredSize(new Size(en, 0)).Height;
            }
            int bir = Boy("A"), kapali = Boy(string.Join("\n", Enumerable.Repeat("A", KapaliSatir)));
            var satirlar = new List<(Label ad, Label deger, LinkLabel devam, int boy, bool uzun)>();
            foreach (var (ad, deger, devam) in new[] { (lblArizaAd, lblAriza, lnkAriza), (lblAksesuarAd, lblAksesuar, lnkAksesuar),
                                                       (lblHasarAd, lblHasar, lnkHasar), (lblAciliyorAd, lblAciliyor, null), (lblOnNotAd, lblOnNot, lnkOnNot) })
            {
                // Ön kontrol notu iç nottur: müşteride satırı yer tutmaz
                if (deger == lblOnNot && !Oturum.PersonelMi)
                {
                    satirlar.Add((ad, deger, devam, 0, false));
                    continue;
                }
                int hepsi = Boy(deger.Text);
                bool uzun = devam != null && hepsi > kapali;
                int metinBoyu = uzun && !acikMetinler.Contains(devam) ? kapali : hepsi;
                satirlar.Add((ad, deger, devam, hepsi <= bir ? tekSatir : metinBoyu + LogicalToDeviceUnits(2), uzun));
            }

            string yerlesim = string.Join(",", satirlar.Select(s => $"{s.boy}{s.uzun}"));
            if (yerlesim == onKontrolYerlesimi) return;
            onKontrolYerlesimi = yerlesim;

            tlpOnKontrol.SuspendLayout();
            foreach (var (ad, deger, devam, boy, uzun) in satirlar)
            {
                bool cokSatirli = boy > tekSatir;
                foreach (var l in new[] { ad, deger })
                {
                    l.Visible = boy > 0;
                    l.TextAlign = cokSatirli ? ContentAlignment.TopLeft : ContentAlignment.MiddleLeft;
                    l.Padding = new Padding(0, cokSatirli ? LogicalToDeviceUnits(2) : 0, 0, 0);
                }
                tlpOnKontrol.RowStyles[tlpOnKontrol.GetRow(deger)].Height = boy;
                if (devam == null) continue;
                devam.Visible = uzun;
                devam.Text = acikMetinler.Contains(devam) ? "Kısalt" : "… devamı";
                tlpOnKontrol.RowStyles[tlpOnKontrol.GetRow(devam)].Height = uzun ? tekSatir : 0;
            }
            tlpOnKontrol.Height = satirlar.Sum(s => s.boy + (s.uzun ? tekSatir : 0));
            tlpOnKontrol.ResumeLayout();
            pnlOnKontrol.Height = tlpOnKontrol.Height + LogicalToDeviceUnits(56);
        }
    }
}
