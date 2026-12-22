using System.Data;
using TeknikServis.Siniflar;

namespace TeknikServis.Formlar
{
    /// <summary>
    /// Teknisyenin tamir seçenekleri (A/B/C). Her seçenekte açıklama, işçilik (Hizmetler) ve parça (Parcalar)
    /// seçilince tutar önerilir; elle değiştirilebilir. Kaydedince kayıt Ön kontrol → Teklif bekliyor olur.
    /// Garanti adayında önce karar verilir; "Kapsamında" kararı teklifsiz olarak Tamirde'ye geçirir.
    /// </summary>
    public partial class TeklifHazirla : Form
    {
        private readonly int servisId;
        private bool kararGerekli;
        private PictureBox[] kanitlar;

        // Satır kontrolleri (A, B, C)
        private CheckBox[] secimler;
        private TextBox[] aciklamalar;
        private ComboBox[] hizmetler;
        private ComboBox[] parcalar;
        private SayiKutusu[] tutarlar;
        private bool[] otomatikAciklama;

        // Açılır listelerdeki öğe (Id 0 = seçilmedi)
        private sealed record Oge(int Id, string Ad, decimal Fiyat)
        {
            public override string ToString() => Id == 0 ? Ad : $"{Ad}  ·  {Yardimci.Para(Fiyat)}";
        }

        public TeklifHazirla()
        {
            InitializeComponent();
        }

        public TeklifHazirla(int servisId) : this()
        {
            this.servisId = servisId;
            secimler = new[] { chkA, chkB, chkC };
            aciklamalar = new[] { txtAciklamaA, txtAciklamaB, txtAciklamaC };
            hizmetler = new[] { cmbHizmetA, cmbHizmetB, cmbHizmetC };
            parcalar = new[] { cmbParcaA, cmbParcaB, cmbParcaC };
            tutarlar = new[] { nudTutarA, nudTutarB, nudTutarC };
            otomatikAciklama = new[] { true, true, true };

            kanitlar = new[] { picKanit1, picKanit2, picKanit3, picKanit4 };

            Tema.Uygula(this);
            Yukle();

            for (int i = 0; i < 3; i++)
            {
                int sira = i;
                secimler[i].CheckedChanged += (s, e) => SatirEtkin(sira);
                hizmetler[i].SelectedIndexChanged += (s, e) => TutarOner(sira);
                parcalar[i].SelectedIndexChanged += (s, e) => TutarOner(sira);
                aciklamalar[i].TextChanged += (s, e) => { if (aciklamalar[sira].Focused) otomatikAciklama[sira] = false; };
                SatirEtkin(i);
            }
        }

        private void Yukle()
        {
            var kayit = Veritabani.Tablo(
                "SELECT s.FisNo, s.ArizaTanimi, s.OnKontrolNotu, s.GarantiDurumu, s.GarantiSebebi, s.OncekiServisID, m.ModelID, m.TurID, " +
                "m.Marka || ' ' || m.ModelAdi AS Cihaz " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Modeller m ON m.ModelID = c.ModelID " +
                "WHERE s.ServisID = @s", ("@s", servisId));
            if (kayit.Rows.Count == 0) return;
            DataRow r = kayit.Rows[0];

            string cihaz = $"{r["FisNo"]} · {r["Cihaz"]} · Arıza: {r["ArizaTanimi"]}";
            lblCihaz.Text = UzunMetin.TekSatir(cihaz, lblCihaz.Font, ClientSize.Width - 2 * lblCihaz.Left);
            if (lblCihaz.Text.EndsWith('…'))
            {
                var ipucu = new ToolTip();
                ipucu.SetToolTip(lblCihaz, cihaz);
                Disposed += (_, _) => ipucu.Dispose();
            }
            KararBolumu(r);

            var hizmetTablo = Veritabani.Tablo("SELECT HizmetID, HizmetAdi, Ucret FROM Hizmetler WHERE TurID = @t ORDER BY HizmetAdi",
                                               ("@t", r["TurID"]));
            var parcaTablo = Veritabani.Tablo(
                "SELECT ParcaID, ParcaAdi, SatisFiyati FROM Parcalar WHERE TurID = @t " +
                "ORDER BY CASE WHEN UyumluModelID = @m THEN 0 WHEN UyumluModelID IS NULL THEN 1 ELSE 2 END, ParcaAdi",
                ("@t", r["TurID"]), ("@m", r["ModelID"]));

            foreach (var cmb in hizmetler)
            {
                cmb.Items.Add(new Oge(0, "(işçilik yok)", 0));
                foreach (DataRow h in hizmetTablo.Rows)
                    cmb.Items.Add(new Oge(Convert.ToInt32(h["HizmetID"]), h["HizmetAdi"].ToString(), Convert.ToDecimal(h["Ucret"])));
                cmb.SelectedIndex = 0;
            }
            foreach (var cmb in parcalar)
            {
                cmb.Items.Add(new Oge(0, "(parça yok)", 0));
                foreach (DataRow p in parcaTablo.Rows)
                    cmb.Items.Add(new Oge(Convert.ToInt32(p["ParcaID"]), p["ParcaAdi"].ToString(), Convert.ToDecimal(p["SatisFiyati"])));
                cmb.SelectedIndex = 0;
            }
        }

        // Aday kayıtta (ve göçle gelen, henüz tamire geçmemiş garanti kaydında) karar bölümü açılır
        private void KararBolumu(DataRow r)
        {
            string durum = r["GarantiDurumu"] as string;
            kararGerekli = durum is GarantiDurumu.Aday or GarantiDurumu.Kapsamda;
            if (durum == GarantiDurumu.Disi)
                lblGaranti.Text = $"{GarantiIslemleri.MusteriMetni(durum, r["GarantiSebebi"] as string)}. Normal teklif hazırlayın.";
            if (!kararGerekli)
            {
                KararBolumunuKapat();
                return;
            }

            var onceki = r["OncekiServisID"] == DBNull.Value ? null : GarantiIslemleri.Kayit(Convert.ToInt64(r["OncekiServisID"]));
            lblOnceki.Text = onceki == null
                ? "Garanti kapsamında kayıtlı iş."
                : $"Önceki işlem: {onceki.Islem} · fiş {onceki.FisNo} · teslim {Yardimci.Tarih(onceki.Teslim)} · " +
                  $"garanti bitişi {Yardimci.Tarih(onceki.Bitis)}\nTakılan parçalar: {(onceki.Parcalar.Length == 0 ? "-" : onceki.Parcalar)}";
            cmbSebep.Items.AddRange(GarantiIslemleri.KullaniciHatasiSebepleri);
            if (durum == GarantiDurumu.Kapsamda)
            {
                rdoHata.Enabled = rdoFarkli.Enabled = false;
                rdoKapsamda.Checked = true;
            }
            KanitlariYukle();
            KararDegisti();
        }

        private void KararBolumunuKapat()
        {
            int pay = pnlKarar.Height + 4;
            pnlKarar.Visible = false;
            foreach (Control c in Controls)
                if (c != pnlKarar && c.Top >= pnlKarar.Bottom) c.Top -= pay;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - pay);
        }

        private void rdoKarar_CheckedChanged(object sender, EventArgs e) => KararDegisti();

        private void KararDegisti()
        {
            bool kapsamda = rdoKapsamda.Checked;
            cmbSebep.Enabled = rdoHata.Checked;
            txtKararNot.Enabled = kapsamda || rdoHata.Checked || rdoFarkli.Checked;
            btnKanitEkle.Enabled = rdoHata.Checked;
            for (int i = 0; i < 3; i++)
            {
                secimler[i].Enabled = !kapsamda;
                SatirEtkin(i);
            }
            btnKaydet.Text = kapsamda ? "Kapsama al" : "Teklifi gönder";
            lblGaranti.Text = kapsamda
                ? "Teklif ve müşteri onayı atlanır: kayıt 0 ₺ ile doğrudan Tamirde'ye geçer."
                : "Tutar, seçilen işçilik ve parçanın fiyatından önerilir; elle değiştirebilirsiniz.";
        }

        private void KanitlariYukle()
        {
            var dosyalar = GarantiIslemleri.KanitFotograflari(servisId);
            for (int i = 0; i < kanitlar.Length; i++)
            {
                kanitlar[i].Image?.Dispose();
                kanitlar[i].Image = i < dosyalar.Count ? ServisResimleri.Yukle(dosyalar[i]) : null;
            }
        }

        private void btnKanitEkle_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Teknisyen fotoğrafı seçin",
                Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = true
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                GarantiIslemleri.TeknisyenFotografiEkle(servisId, dlg.FileNames);
                KanitlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(ex), "Teklif hazırla", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SatirEtkin(int i)
        {
            bool acik = secimler[i].Checked && secimler[i].Enabled;
            aciklamalar[i].Enabled = acik;
            hizmetler[i].Enabled = acik;
            parcalar[i].Enabled = acik;
            tutarlar[i].Enabled = acik;
        }

        /// <summary>İşçilik + parça fiyatından tutar ve (elle yazılmadıysa) açıklama önerir.</summary>
        private void TutarOner(int i)
        {
            var hizmet = hizmetler[i].SelectedItem as Oge;
            var parca = parcalar[i].SelectedItem as Oge;
            if (hizmet == null || parca == null) return;

            tutarlar[i].Value = hizmet.Fiyat + parca.Fiyat;

            if (otomatikAciklama[i] || aciklamalar[i].Text.Length == 0)
            {
                var parcalarMetin = new List<string>();
                if (parca.Id != 0) parcalarMetin.Add(parca.Ad + " değişimi");
                if (hizmet.Id != 0) parcalarMetin.Add(hizmet.Ad);
                aciklamalar[i].Text = string.Join(" + ", parcalarMetin);
                otomatikAciklama[i] = true;
            }
        }

        /// <summary>İşaretli teklif seçeneği gönderilebilir mi; gönderilemezse ileti.</summary>
        public static string SecenekHatasi(string harf, string aciklama, decimal tutar) =>
            GirdiDenetimi.Bos(aciklama) ? $"{harf} seçeneği için açıklama yazın."
            : tutar <= 0 ? $"{harf} seçeneğinin tutarı 0 ₺. Toplamı 0 ₺ olan teklif gönderilemez; tutar girin."
            : GirdiDenetimi.UzunlukHatasi($"{harf} seçeneğinin açıklaması", aciklama, GirdiDenetimi.GerekceSiniri);

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (kararGerekli)
            {
                if (!rdoKapsamda.Checked && !rdoHata.Checked && !rdoFarkli.Checked)
                {
                    MessageBox.Show(this, "Önce garanti kararını seçin.", "Teklif hazırla", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (rdoKapsamda.Checked)
                {
                    try
                    {
                        GarantiIslemleri.KapsamindaKarari(servisId, txtKararNot.Text);
                        DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, HataBildirimi.Cevir(ex), "Teklif hazırla", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }
            }

            var secenekler = new List<ServisIslemleri.TeklifSecenegi>();
            string[] harfler = { "A", "B", "C" };
            for (int i = 0; i < 3; i++)
            {
                if (!secimler[i].Checked) continue;
                string aciklama = aciklamalar[i].Text.Trim();
                if (SayiKutusu.IlkHata(tutarlar[i]) is { } sayiHatasi)
                {
                    MessageBox.Show(this, sayiHatasi, "Teklif hazırla", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (SecenekHatasi(harfler[i], aciklama, tutarlar[i].Value) is { } secenekHatasi)
                {
                    MessageBox.Show(this, secenekHatasi, "Teklif hazırla", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    (aciklama.Length == 0 ? (Control)aciklamalar[i] : tutarlar[i]).Focus();
                    return;
                }
                secenekler.Add(new(harfler[i], aciklama, tutarlar[i].Value));
            }
            if (secenekler.Count == 0)
            {
                MessageBox.Show(this, "En az bir seçenek işaretleyin.", "Teklif hazırla", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (kararGerekli)
                {
                    GarantiIslemleri.DisiKarari(servisId,
                        rdoFarkli.Checked ? GarantiIslemleri.FarkliAriza : cmbSebep.SelectedItem as string, txtKararNot.Text);
                    kararGerekli = false; // teklif kaydedilemezse karar ikinci kez yazılmaz
                }
                ServisIslemleri.TeklifKaydet(servisId, secenekler);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(ex), "Teklif hazırla", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
