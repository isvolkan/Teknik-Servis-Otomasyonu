using System.Data;
using System.Globalization;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>
    /// İşlerim (Teknisyen): bana atanan kayıtların özet kartları ve listesi; durum filtresi ve arama.
    /// Çift tık ya da "Detayı aç" → Servis Detayı.
    /// </summary>
    public partial class Islerim : UserControl
    {
        private const string AcikIsler = "Açık işler";
        private const string Tumu = "Tümü";

        // Model resmi küçük resimleri (aynı model için bir kez üretilir)
        private readonly Dictionary<string, Image> kucukResimler = new();
        private Image yerTutucu;

        public Islerim()
        {
            InitializeComponent();
            Disposed += (s, e) =>
            {
                foreach (var resim in kucukResimler.Values) resim.Dispose();
                yerTutucu?.Dispose();
            };
        }

        private void Islerim_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            Yardimci.TabloBicimle(dgvIsler);
            dgvIsler.SizeChanged += (_, _) => SutunlariAyarla();
            dgvIsler.RowTemplate.Height = 46;
            dgvIsler.ColumnHeadersHeight = 34;
            dgvIsler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            cmbDurum.Items.Add(AcikIsler);
            cmbDurum.Items.Add(Tumu);
            cmbDurum.Items.AddRange(Durumlar.Hepsi);
            cmbDurum.SelectedIndex = 0; // Listele'yi tetikler

            KartlariDoldur();
        }

        private void KartlariDoldur()
        {
            var t = Veritabani.Tablo(
                "SELECT " +
                "SUM(CASE WHEN Durum NOT IN (@teslim, @iade) THEN 1 ELSE 0 END) AS Atanan, " +
                "SUM(CASE WHEN Durum = @teklif THEN 1 ELSE 0 END) AS Teklif, " +
                "SUM(CASE WHEN Durum = @tamir THEN 1 ELSE 0 END) AS Tamir " +
                "FROM ServisKayitlari WHERE TeknisyenID = @k",
                ("@teslim", Durumlar.TeslimEdildi), ("@iade", Durumlar.IadeEdildi),
                ("@teklif", Durumlar.TeklifBekliyor), ("@tamir", Durumlar.Tamirde), ("@k", Oturum.Id));
            DataRow r = t.Rows[0];
            lblAtananSayi.Text = Sayi(r["Atanan"]);
            lblTeklifSayi.Text = Sayi(r["Teklif"]);
            lblTamirSayi.Text = Sayi(r["Tamir"]);
        }

        private static string Sayi(object deger) => deger == DBNull.Value ? "0" : Convert.ToInt64(deger).ToString();

        private void Listele()
        {
            string sql =
                "SELECT s.ServisID, m.FotoDosya, s.FisNo, m.Marka || ' ' || m.ModelAdi AS Cihaz, s.ArizaTanimi, s.Durum, s.GelisTarihi, " +
                "s.GarantiDurumu, s.IadeMi " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Modeller m ON m.ModelID = c.ModelID " +
                "WHERE s.TeknisyenID = @k";
            var p = new List<(string, object)> { ("@k", Oturum.Id) };

            string secim = cmbDurum.SelectedItem as string ?? AcikIsler;
            if (secim == AcikIsler)
            {
                sql += " AND s.Durum NOT IN (@teslim, @iade)";
                p.Add(("@teslim", Durumlar.TeslimEdildi));
                p.Add(("@iade", Durumlar.IadeEdildi));
            }
            else if (secim != Tumu)
            {
                sql += " AND s.Durum = @d";
                p.Add(("@d", secim));
            }

            string ara = txtAra.Text.Trim(); // arama C# tarafında (TrArama): SQLite LIKE Türkçe harfleri katlayamaz
            sql += " ORDER BY s.GelisTarihi";

            var kaynak = Veritabani.Tablo(sql, p.ToArray());

            // Ekranda görünen tablo: küçük resim + biçimli tarih + bekleme süresi
            var liste = new DataTable();
            liste.Columns.Add("ServisID", typeof(int));
            liste.Columns.Add("Resim", typeof(Image));
            liste.Columns.Add("Fiş no");
            liste.Columns.Add("Cihaz");
            liste.Columns.Add("Arıza");
            liste.Columns.Add("Durum");
            liste.Columns.Add("Geliş");
            liste.Columns.Add("Bekliyor");
            liste.Columns.Add("Not");
            var etiketler = ServisIslemleri.BeklemeEtiketleri();
            var notlar = ServisIslemleri.NotEtiketleri();

            foreach (DataRow r in kaynak.Rows)
            {
                if (!TrArama.Uyar(r, ara, "FisNo", "Cihaz", "ArizaTanimi")) continue;
                bool tarihVar = DateTime.TryParseExact(r["GelisTarihi"].ToString(), Veritabani.TarihBicimi,
                                                       CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime gelis);
                string durum = r["Durum"].ToString();
                int gun = tarihVar ? (DateTime.Today - gelis.Date).Days : 0;
                string sure = !tarihVar || durum is Durumlar.TeslimEdildi or Durumlar.IadeEdildi ? ""
                             : gun <= 0 ? "\nbugün" : $"\n{gun} gün önce";
                int id = Convert.ToInt32(r["ServisID"]);
                bool aday = r["GarantiDurumu"] as string == GarantiDurumu.Aday &&
                            durum is Durumlar.KabulEdildi or Durumlar.OnKontrol;
                liste.Rows.Add(id, KucukResim(r["FotoDosya"] as string), r["FisNo"], r["Cihaz"], r["ArizaTanimi"],
                               aday ? durum + "\nGaranti adayı" : Durumlar.Metin(durum, Convert.ToInt64(r["IadeMi"]) == 1),
                               tarihVar ? Yardimci.Tarih(gelis) + sure : "—", etiketler.GetValueOrDefault(id, ""),
                               notlar.GetValueOrDefault(id, ""));
            }

            dgvIsler.DataSource = liste;
            SutunlariAyarla();
            lblAlt.Text = $"{liste.Rows.Count} iş · çift tık: Servis Detayı · {Yardimci.Tarih(DateTime.Today)}";
        }

        private void SutunlariAyarla()
        {
            var s = dgvIsler.Columns;
            if (s.Count == 0) return;
            s["ServisID"].Visible = false;

            if (s["Resim"] is DataGridViewImageColumn resim)
            {
                resim.ImageLayout = DataGridViewImageCellLayout.Zoom;
                resim.Width = 64;
                resim.DefaultCellStyle.Padding = new Padding(4);
            }
            foreach (var (ad, oran) in new[] { ("Fiş no", 112), ("Cihaz", 80), ("Arıza", 94), ("Durum", 97), ("Geliş", 86),
                                               ("Bekliyor", 74), ("Not", 96) })
                s[ad].FillWeight = oran;
            foreach (string ad in new[] { "Cihaz", "Arıza", "Durum", "Geliş", "Not" })
                s[ad].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Yardimci.SutunlariYerlestir(dgvIsler, "Durum", "Geliş");
        }

        private Image KucukResim(string dosya)
        {
            if (string.IsNullOrEmpty(dosya))
                return yerTutucu ??= ServisResimleri.YerTutucu(56, 40, Ikon.Cihaz);
            if (!kucukResimler.TryGetValue(dosya, out var kucuk))
            {
                using var buyuk = ServisResimleri.Yukle(dosya);
                kucuk = buyuk == null ? (yerTutucu ??= ServisResimleri.YerTutucu(56, 40, Ikon.Cihaz))
                                      : ServisResimleri.Kucult(buyuk, 56, 40);
                kucukResimler[dosya] = kucuk;
            }
            return kucuk;
        }

        private void DetayAc()
        {
            if (dgvIsler.CurrentRow?.DataBoundItem is DataRowView satir)
                Gezinti.ServisDetayiAc((int)satir["ServisID"]);
        }

        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e) => Listele();

        private void txtAra_TextChanged(object sender, EventArgs e) => Listele();

        private void btnDetay_Click(object sender, EventArgs e) => DetayAc();

        private void dgvIsler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) DetayAc();
        }
    }
}
