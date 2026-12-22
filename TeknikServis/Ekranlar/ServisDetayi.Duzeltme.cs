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
            var sonKontrol = satirlar[FotoTuru.SonKontrol].Take(ServisIslemleri.EnFazlaFoto).ToList();
            var gruplar = new[] { kabul, teknisyen, sonKontrol }; // kutu dörtlülerinin sırası
            fotoSayisi = kabul.Count;

            for (int i = 0; i < fotoKutulari.Length; i++)
            {
                var grup = gruplar[i / ServisIslemleri.EnFazlaFoto];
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

            // Teknisyen ve son kontrol sıraları yalnız fotoğrafları varsa
            lblFotoTeknisyen.Visible = teknisyen.Count > 0;
            lblFotoSonKontrol.Visible = lblSonKontrolSayi.Visible = sonKontrol.Count > 0;
            lblSonKontrolSayi.Text = $"{sonKontrol.Count} / {ServisIslemleri.EnFazlaFoto}";
            for (int i = ServisIslemleri.EnFazlaFoto; i < fotoKutulari.Length; i++)
                fotoKutulari[i].Visible = fotoYazilari[i].Visible = gruplar[i / ServisIslemleri.EnFazlaFoto].Count > 0;
            // Ölçüler kontrollerden alınır: büyük ekran ölçeğinde yazıyla birlikte büyüyen konumlar piksel oranından fazla uzar.
            // Teknisyen sırası yoksa son kontrol onun yerine çıkar
            int siraBoyu = lblFoto5.Bottom - lblFoto1.Bottom;
            int kayma = lblFotoTeknisyen.Top + (teknisyen.Count > 0 ? siraBoyu : 0) - lblFotoSonKontrol.Top;
            foreach (Control c in fotoKutulari.Skip(2 * ServisIslemleri.EnFazlaFoto).Concat<Control>(fotoYazilari.Skip(2 * ServisIslemleri.EnFazlaFoto))
                                              .Append(lblFotoSonKontrol).Append(lblSonKontrolSayi))
                c.Top += kayma;
            int sonYazi = (sonKontrol.Count > 0 ? lblFoto9 : teknisyen.Count > 0 ? lblFoto5 : lblFoto1).Bottom;
            pnlFotolar.Height = Math.Max(LogicalToDeviceUnits(176), sonYazi + LogicalToDeviceUnits(8));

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
