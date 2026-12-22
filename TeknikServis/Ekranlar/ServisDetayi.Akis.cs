using TeknikServis.Formlar;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>
    /// Akış düğmeleri (geri gönderme, telefonla yanıt, vazgeçti, ek teklif, onarılamadı, tedarik edilemiyor)
    /// ve personel notları paneli.
    /// </summary>
    public partial class ServisDetayi
    {
        private Button[] AkisButonlari => new[]
        {
            btnTamireGeri, btnVazgecti, btnTelefonOnay, btnTelefonRet, btnOnKontroleGeri, btnEkTeklif, btnOnarilamadi, btnTedarikYok
        };

        // Bu düğmeler yalnız işe yaradıkları durumda görünür (çubuk gereksiz uzamasın)
        private void AkisButonlariniAyarla(string talep)
        {
            foreach (var b in AkisButonlari) b.Visible = false;
            bool teklifte = durum == Durumlar.TeklifBekliyor;
            bool tamirde = durum is Durumlar.Tamirde or Durumlar.ParcaBekliyor;

            switch (Oturum.Rol)
            {
                case Rol.Kabul:
                    btnTamireGeri.Visible = durum == Durumlar.SonKontrol;
                    btnVazgecti.Visible = durum is Durumlar.KabulEdildi or Durumlar.OnKontrol;
                    btnTelefonOnay.Visible = btnTelefonRet.Visible = teklifte;
                    break;
                case Rol.Mudur:
                    btnTelefonOnay.Visible = btnTelefonRet.Visible = teklifte;
                    break;
                case Rol.Teknisyen when atananBenim:
                    btnOnKontroleGeri.Visible = durum == Durumlar.OnKontrol;
                    btnEkTeklif.Visible = btnOnarilamadi.Visible = tamirde;
                    break;
                case Rol.Depo:
                    btnTedarikYok.Visible = talep is TalepDurumu.Bekliyor or TalepDurumu.SiparisEdildi;
                    break;
            }
        }

        // ---- Düğme çubuğu: sığmayan düğme alt satıra iner, çubuk o kadar uzar ----

        /// <summary>Geri gönderilen kayıtta personele gerekçe bandı; kayıt ilerleyince kalkar.</summary>
        private void GeriBandiGoster()
        {
            lblGeriBant.Visible = false;
            if (!Oturum.PersonelMi || !ServisIslemleri.GeriGonderildi(ServisId)) return;
            if (Veritabani.Deger("SELECT Metin FROM ServisNotlari WHERE ServisID = @s AND Tur = @t ORDER BY NotID DESC LIMIT 1",
                                 ("@s", ServisId), ("@t", NotTuru.GeriGonderme)) is not string gerekce) return;

            // Kaydı düzeltecek olan Kabul'dür (ön kontrolden dönen kayıt)
            bool duzelt = Oturum.Rol == Rol.Kabul && durum == Durumlar.KabulEdildi;
            lblGeriBant.Text = "Geri gönderildi: " + gerekce +
                               (duzelt ? "\nBilgileri düzeltmek için \"Kaydı düzenle\" düğmesini kullanın." : "");
            lblGeriBant.BackColor = Tema.UyariZemin;
            lblGeriBant.ForeColor = Tema.UyariYazi;
            lblGeriBant.Visible = true;
            GeriBandiBoyu();
        }

        private void GeriBandiBoyu()
        {
            int en = ClientSize.Width - lblGeriBant.Padding.Horizontal;
            if (en < 100) return;
            int boy = TextRenderer.MeasureText(lblGeriBant.Text, lblGeriBant.Font, new Size(en, 0),
                                               TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + lblGeriBant.Padding.Vertical;
            if (lblGeriBant.Height != boy) lblGeriBant.Height = boy;
        }

        // Yükseklik paneller yerleşmeden önce bilinmeli: çubuğun kendi Resize'ında değiştirilirse çubuk yukarı kaymaz,
        // alt satırı pencerenin dışında kalır
        protected override void OnLayout(LayoutEventArgs e)
        {
            if (lblGeriBant != null) GeriBandiBoyu();
            if (lblRolBilgi != null) ButonCubuguBoyu();
            base.OnLayout(e);
        }

        private void ButonCubuguBoyu()
        {
            int en = ClientSize.Width;
            if (en < 200) return;
            lblRolBilgi.MaximumSize = new Size(en - flpButonlar.Padding.Horizontal - lblRolBilgi.Margin.Horizontal, 0);
            int boy = Math.Max(64, flpButonlar.GetPreferredSize(new Size(en, 0)).Height + 6);
            if (pnlButonlar.Height != boy) pnlButonlar.Height = boy;
        }

        // ---- Kabul ----

        private void GerekceIle(string baslik, string bilgi, Action<string> islem)
        {
            if (GerekceSor.Sor(FindForm(), baslik, bilgi, islem)) Gezinti.Yenile();
        }

        private void btnTamireGeri_Click(object sender, EventArgs e) =>
            GerekceIle("Tamire geri gönder", "Kayıt teknisyene döner. Sorunu yazın, teknisyen notlarda görür. Ücret ve garanti kararı değişmez.",
                       g => ServisIslemleri.TamireGeriGonder(ServisId, g));

        private void btnVazgecti_Click(object sender, EventArgs e)
        {
            bool kargo = KargoIslemleri.Oku(ServisId).GelisSekli == "Kargo";
            string yeni = null;
            bool yapildi = GerekceSor.Sor(FindForm(), "Müşteri vazgeçti", kargo
                ? "Cihaz kargoyla geldi: onarılmadan teslime hazır olur ve kargoyla geri gönderilir. Servis ücreti alınmaz, dönüş için kargo ücreti alınabilir."
                : "Cihaz onarılmadan şimdi iade edilir, kayıt kapanır ve iade fişi açılır. Servis ücreti alınmaz.",
                g => yeni = ServisIslemleri.MusteriVazgecti(ServisId, g));
            if (!yapildi) return;
            int id = ServisId;
            Gezinti.Yenile();
            if (yeni == Durumlar.IadeEdildi) FisYazdir.TeslimFisi(id);
        }

        private void btnTelefonOnay_Click(object sender, EventArgs e) => TelefonYanitiAc(true);

        private void btnTelefonRet_Click(object sender, EventArgs e) => TelefonYanitiAc(false);

        private void TelefonYanitiAc(bool onay)
        {
            using var dlg = new TelefonYaniti(ServisId, onay);
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Gezinti.Yenile();
        }

        // ---- Teknisyen ----

        private void btnOnKontroleGeri_Click(object sender, EventArgs e) =>
            GerekceIle("Ön kontrole geri gönder", "Kayıt Kabul'e döner. Eksik ya da yanlış olanı yazın, Kabul notlarda görür.",
                       g => ServisIslemleri.OnKontroleGeriGonder(ServisId, g));

        private void btnEkTeklif_Click(object sender, EventArgs e)
        {
            using var dlg = new EkTeklif(ServisId);
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Gezinti.Yenile();
        }

        private void btnOnarilamadi_Click(object sender, EventArgs e) =>
            GerekceIle("Onarılamadı", "Cihaz ücretsiz iadeye hazır olur. Takılan parçayı sökün, stoğa geri yazılır. Bekleyen talepler kapanır.",
                       g => ServisIslemleri.Onarilamadi(ServisId, g));

        // ---- Depo ----

        private void btnTedarikYok_Click(object sender, EventArgs e)
        {
            if (SeciliTalepId() is not int id || !DepoMusteriYardimci.TedarikYokOnayi(FindForm(), id)) return;
            GerekceIle("Tedarik edilemiyor", $"{SeciliDeger(dgvTalepler, "Parça")}: talep kapanır, teknisyene not gider.",
                       g => ServisIslemleri.TedarikEdilemiyor(id, g));
        }

        // ---- Müşteri yanıtı ----

        /// <summary>Yanıt bekleyen teklif, tamir sırasında çıkan ek iş mi?</summary>
        private bool EkTeklifBekliyor() => Convert.ToInt64(Veritabani.Deger(
            "SELECT COUNT(*) FROM Teklifler WHERE ServisID = @s AND Durum = 'Bekliyor' AND EkNo > 0", ("@s", ServisId))) > 0;

        // ================= Personel notları =================

        private sealed record AliciSecimi(Rol? Rol)
        {
            public override string ToString() => Rol is Rol r ? Oturum.RolAdi(r) : "Herkes";
        }

        /// <summary>Notları gösterir ve bu role yazılanları okundu yapar. Müşteride panel hiç açılmaz, sorgu da çalışmaz.</summary>
        private void NotlariYukle()
        {
            pnlNotlar.Visible = Oturum.PersonelMi;
            if (!Oturum.PersonelMi) return;

            if (cmbNotAlici.Items.Count == 0)
            {
                foreach (Rol? rol in new Rol?[] { null, Rol.Kabul, Rol.Teknisyen, Rol.Depo, Rol.Mudur })
                    cmbNotAlici.Items.Add(new AliciSecimi(rol));
                cmbNotAlici.SelectedIndex = 0;
            }

            var notlar = ServisNotlari.Listele(ServisId);
            lblNotYok.Visible = notlar.Count == 0;
            flpNotlar.Visible = notlar.Count > 0;
            pnlNotlar.Height = notlar.Count > 0 ? 330 : 190;
            flpNotlar.SuspendLayout();
            foreach (Control eski in flpNotlar.Controls.Cast<Control>().ToList()) eski.Dispose();
            flpNotlar.Controls.Clear();
            // En yeni not üstte: kutu kaydırılmadan görünür
            foreach (var n in Enumerable.Reverse(notlar)) NotSatiri(n);
            flpNotlar.ResumeLayout();
            SatirlariBoyutla(flpNotlar);

            // Başka teknisyenin kaydına bakan teknisyen, notu asıl alıcısı adına okumuş sayılmaz
            if (Oturum.Rol != Rol.Teknisyen || atananBenim)
                try { ServisNotlari.OkunduYap(ServisId, Oturum.Rol); }
                catch (InvalidOperationException) { /* hesabı kapatılmış; kayıt yine görünür, not okunmamış kalır */ }
        }

        private void NotSatiri(ServisNotu n)
        {
            bool yeni = !n.Okundu && n.AliciRol == Oturum.Rol;
            var satir = new Panel { Width = 300, Margin = new Padding(0, 0, 0, 8), Tag = "yuzey" };
            satir.Controls.Add(new Label
            {
                Location = new Point(4, 0), Size = new Size(290, 20), Tag = "soluk", Font = new Font("Segoe UI", 9F),
                Text = $"{n.YazanAd} · {Oturum.RolAdi(n.YazanRol)} → {(n.AliciRol is Rol a ? Oturum.RolAdi(a) : "Herkes")} · {n.Tarih:dd.MM.yyyy HH:mm}"
            });
            string tur = n.Tur is NotTuru.Not or NotTuru.Sistem ? "" : n.Tur + ": ";
            satir.Controls.Add(new Label
            {
                Location = new Point(4, 20), Size = new Size(290, 20), Text = (yeni ? "Yeni · " : "") + tur + n.Metin,
                Font = yeni ? new Font("Segoe UI Semibold", 10F, FontStyle.Bold) : new Font("Segoe UI", 10F)
            });
            flpNotlar.Controls.Add(satir);
            Tema.Uygula(satir);
        }

        private void flpNotlar_Resize(object sender, EventArgs e) => SatirlariBoyutla(flpNotlar);

        /// <summary>
        /// Satırları panel enine yayar; etiketler alt alta dizilir ve uzun metin sarılıp tam görünür
        /// (zaman çizelgesi ve notlar ortak kullanır).
        /// </summary>
        private static void SatirlariBoyutla(FlowLayoutPanel liste)
        {
            // Dikey çubuk çıkınca en daralır; payı baştan bırakılır ki metin iki kez sarılmasın
            int en = liste.Width - SystemInformation.VerticalScrollBarWidth - 4;
            if (en < 100) return;
            // Panel daralınca eski enli satırlar yatay çubuk açtırır, satırlar daralsa da yeri boş şerit olarak kalır: kaydırma yeniden kurulur
            var konum = liste.AutoScrollPosition;
            liste.AutoScroll = false;
            liste.SuspendLayout();
            foreach (Control satir in liste.Controls)
            {
                satir.Width = en;
                int y = -1;
                foreach (Label l in satir.Controls.OfType<Label>().Where(l => l.Tag as string != "sabit"))
                {
                    if (y < 0) y = l.Top;
                    int metinEni = en - l.Left - 4;
                    l.AutoSize = false;
                    l.SetBounds(l.Left, y, metinEni,
                                l.GetPreferredSize(new Size(metinEni, 0)).Height + 2);
                    y = l.Bottom;
                }
                satir.Height = y + 6;
            }
            liste.ResumeLayout();
            liste.AutoScroll = true;
            liste.AutoScrollPosition = new Point(0, -konum.Y);
        }

        private void btnNotEkle_Click(object sender, EventArgs e)
        {
            string metin = txtNot.Text;
            Rol? alici = (cmbNotAlici.SelectedItem as AliciSecimi)?.Rol;
            try
            {
                ServisIslemleri.NotEkle(ServisId, metin, alici);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(FindForm(), HataBildirimi.Cevir(ex), "Not ekle", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            txtNot.Clear();
            NotlariYukle();
        }
    }
}
