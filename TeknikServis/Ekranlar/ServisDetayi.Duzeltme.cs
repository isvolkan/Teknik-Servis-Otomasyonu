using System.Data;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Servis detayında fotoğraf kartı, başlık satırı düğmeleri (düzeltme, teknisyen, fiş).</summary>
    public partial class ServisDetayi
    {
        private bool duzenlenebilir;

        private void FotograflariYukle()
        {
            var t = GarantiIslemleri.GorunurFotograflar(ServisId);
            var satirlar = t.Rows.Cast<DataRow>().ToLookup(r => (string)r["Tur"]);
            var kabul = satirlar[FotoTuru.Kabul].Take(ServisIslemleri.EnFazlaFoto).ToList();
            // Önceki adaylığın fotoğrafları sona kalır; yer yetmezse güncel kanıt görünür
            var teknisyen = satirlar[FotoTuru.Teknisyen].OrderBy(r => r["Aciklama"] as string == GarantiIslemleri.OncekiInceleme).Take(ServisIslemleri.EnFazlaFoto).ToList();
            fotoSayisi = kabul.Count;

            for (int i = 0; i < fotoKutulari.Length; i++)
            {
                var grup = i < ServisIslemleri.EnFazlaFoto ? kabul : teknisyen;
                int sira = i % ServisIslemleri.EnFazlaFoto;
                var r = sira < grup.Count ? grup[sira] : null;
                string dosya = r?["FotoDosya"].ToString();
                string aciklama = r == null ? null : Bos(Metin(r["Aciklama"]), dosya);
                fotolar[i] = (dosya, aciklama);
                fotoKutulari[i].Image = r == null
                    ? ServisResimleri.YerTutucu(128, 94, Ikon.Cihaz, "Fotoğraf yok")
                    : ServisResimleri.Yukle(dosya) ?? ServisResimleri.YerTutucu(128, 94, Ikon.Cihaz, "Dosya yok");
                fotoKutulari[i].Cursor = r == null ? Cursors.Default : Cursors.Hand;
                fotoYazilari[i].Text = aciklama ?? "";
            }

            object garanti = Veritabani.Deger("SELECT GarantiDurumu FROM ServisKayitlari WHERE ServisID = @s", ("@s", ServisId));
            duzenlenebilir = Oturum.Rol == Rol.Kabul && ServisIslemleri.DuzenlemeAcik(durum, garanti as string);

            // İkinci sıra yalnız teknisyen fotoğrafı varsa
            bool ikinciSira = teknisyen.Count > 0;
            lblFotoTeknisyen.Visible = ikinciSira;
            for (int i = ServisIslemleri.EnFazlaFoto; i < fotoKutulari.Length; i++)
                fotoKutulari[i].Visible = fotoYazilari[i].Visible = ikinciSira;
            pnlFotolar.Height = LogicalToDeviceUnits(ikinciSira ? 322 : 176);

            btnFotoDuzenle.Visible = duzenlenebilir;
            lblFotoBilgi.Text = $"{fotoSayisi} / {ServisIslemleri.EnFazlaFoto}" +
                                (fotoSayisi > 0 && !duzenlenebilir ? " · büyütmek için tıklayın" : "");
            FotoKutulariniYerlestir();
        }

        /// <summary>Dört kutu dar kartta da sığsın.</summary>
        private void FotoKutulariniYerlestir()
        {
            if (fotoKutulari == null) return;
            int bosluk = LogicalToDeviceUnits(10), kenar = LogicalToDeviceUnits(16);
            int en = Math.Min(LogicalToDeviceUnits(130), (pnlFotolar.ClientSize.Width - 2 * kenar - 3 * bosluk) / 4);
            if (en <= 0) return;
            // Dar kutuda açıklama iki satıra iner; yer, kutunun yüksekliğinden alınır
            bool ikiSatir = fotoYazilari.Any(l => TextRenderer.MeasureText(l.Text, l.Font).Width > en);
            int boy = LogicalToDeviceUnits(ikiSatir ? 34 : 20);
            for (int i = 0; i < fotoKutulari.Length; i++)
            {
                int x = kenar + i % 4 * (en + bosluk);
                fotoYazilari[i].SetBounds(x, fotoYazilari[i].Bottom - boy, en, boy);
                fotoKutulari[i].SetBounds(x, fotoKutulari[i].Top, en, fotoYazilari[i].Top - LogicalToDeviceUnits(4) - fotoKutulari[i].Top);
            }
        }

        private void pnlFotolar_Resize(object sender, EventArgs e) => FotoKutulariniYerlestir();

        private void BaslikDugmeleriniAyarla()
        {
            bool kapali = durum is Durumlar.TeslimEdildi or Durumlar.IadeEdildi;
            foreach (var d in new[] { btnKaydiDuzenle, btnTeknisyenDegistir, btnKabulFisi, btnTeslimFisi })
                d.Visible = false;
            if (!Oturum.PersonelMi) return;

            if (Oturum.Rol == Rol.Kabul) Goster(btnKaydiDuzenle, duzenlenebilir);
            if (Oturum.Rol == Rol.Mudur && !kapali) Goster(btnTeknisyenDegistir, true);
            Goster(btnKabulFisi, true);
            if (kapali) Goster(btnTeslimFisi, true);
        }

        private void btnKaydiDuzenle_Click(object sender, EventArgs e) => PencereAc(new KayitDuzenle(ServisId));

        private void btnTeknisyenDegistir_Click(object sender, EventArgs e) => PencereAc(new TeknisyenDegistir(ServisId));

        private void PencereAc(Form pencere)
        {
            using (pencere)
                if (pencere.ShowDialog(FindForm()) == DialogResult.OK) Gezinti.Yenile();
        }

        private void btnFotoDuzenle_Click(object sender, EventArgs e)
        {
            using var pencere = new FotoDuzenle(ServisId);
            pencere.ShowDialog(FindForm());
            if (pencere.Degisti) Gezinti.Yenile();
        }

        private void btnKabulFisi_Click(object sender, EventArgs e) => FisYazdir.KabulFisi(ServisId);

        private void btnTeslimFisi_Click(object sender, EventArgs e) => FisYazdir.TeslimFisi(ServisId);
    }
}
