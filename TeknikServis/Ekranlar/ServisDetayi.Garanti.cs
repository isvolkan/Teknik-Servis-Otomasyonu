using System.Data;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Servis detayının garanti bölümü: karar metni, müdürün karar değişikliği.</summary>
    public partial class ServisDetayi
    {
        private bool garantiTeklifsiz; // kapsamdaki işte Teklif adımı atlanır
        private bool garantiDisi;
        private const string AtlandiMetni = "Garanti kapsamında (atlandı)";

        private void GarantiGoster(DataRow r)
        {
            string garantiDurumu = r["GarantiDurumu"] as string;
            garantiTeklifsiz = Convert.ToInt64(r["GarantiKapsaminda"]) == 1;
            garantiDisi = garantiDurumu == GarantiDurumu.Disi;
            // Karar bekleyen kayıtta teklif düğmesi önce kararı açar
            btnTeklif.Text = garantiDurumu is GarantiDurumu.Aday or GarantiDurumu.Kapsamda ? "Garanti kararı / teklif" : "Teklif hazırla";

            string metin = GarantiIslemleri.MusteriMetni(garantiDurumu, r["GarantiSebebi"] as string,
                iadeMi || durum is Durumlar.TeslimEdildi or Durumlar.IadeEdildi, GarantiIslemleri.EkIsTutari(ServisId));
            if (metin == null) return;
            lblGaranti.Text = metin + (durum == Durumlar.TeslimEdildi && GarantiBitisMetni(r) is { } bitis ? " · " + bitis : "");
            var ipucu = new ToolTip();
            ipucu.SetToolTip(lblGaranti, lblGaranti.Text);
            Disposed += (s, e) => ipucu.Dispose();

            // Teklifler kartının üstünde tam metin; kanıt fotoğrafları fotoğraf kartının teknisyen sırasında
            lblGarantiKarar.Text = metin;
            if (lblGarantiKarar.Visible) return;

            int kaydir = lblGarantiKarar.Height + 4;
            pnlTeklifler.Height += kaydir;
            dgvTeklifler.SetBounds(dgvTeklifler.Left, dgvTeklifler.Top + kaydir, dgvTeklifler.Width, dgvTeklifler.Height - kaydir);
            lblTeklifYok.Top += kaydir;
            lblGarantiKarar.Visible = true;
        }

        private bool GarantiKarariDegisebilir => garantiDisi && durum == Durumlar.TeklifBekliyor;

        private void btnGarantiKarari_Click(object sender, EventArgs e)
        {
            string gerekce = GarantiItirazi.Sor(this);
            if (gerekce == null) return;
            Calistir("Garanti kararı", () => GarantiIslemleri.KararItirazi(ServisId, gerekce));
        }
    }
}
