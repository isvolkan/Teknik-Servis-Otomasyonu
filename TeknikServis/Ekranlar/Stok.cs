using System.Data;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Ekranlar
{
    /// <summary>Stok ekranı (Depo): parça listesi, filtreler, kritik stok vurgusu ve bekleyen talep rozeti.</summary>
    public partial class Stok : UserControl
    {
        private readonly List<Image> yuklenenResimler = new();
        private bool yukleniyor;
        private Font kalin;

        public Stok()
        {
            InitializeComponent();
            TabloyuKur();
            pnlUst.SizeChanged += (_, _) => SuzgeciYerlestir();
        }

        // Arama kutusu süzgeçlerle düğmelerin arasına sığmıyorsa (dar pencere) alt satıra iner;
        // o genişlikte üst satırda yer kalmadığı için stok siparişi düğmesi de onunla iner
        private void SuzgeciYerlestir()
        {
            int sol = cmbModel.Right + LogicalToDeviceUnits(13);
            int en = btnDuzenle.Left - LogicalToDeviceUnits(12) - sol;
            bool altSatir = en < LogicalToDeviceUnits(160);
            int satir = LogicalToDeviceUnits(36);
            if (altSatir) txtAra.SetBounds(lblTur.Left, cmbModel.Top + satir, cmbModel.Right - lblTur.Left, txtAra.Height);
            else txtAra.SetBounds(sol, cmbModel.Top, en, txtAra.Height);
            btnStokSiparisi.Location = altSatir
                ? new Point(btnEkle.Right - btnStokSiparisi.Width, btnEkle.Top + satir)
                : new Point(btnBekleyenTalep.Left - LogicalToDeviceUnits(10) - btnStokSiparisi.Width, btnBekleyenTalep.Top);
            pnlUst.Height = LogicalToDeviceUnits(96) + (altSatir ? satir : 0);
        }

        private void Stok_Load(object sender, EventArgs e)
        {
            yukleniyor = true;
            Yardimci.TabloBicimle(dgvStok);
            kalin = new Font(dgvStok.Font, FontStyle.Bold);
            Disposed += (_, _) => kalin.Dispose();
            dgvStok.SizeChanged += (_, _) => SutunlariYerlestir();
            SabitRenkleriUygula();
            TurleriYukle();
            ModelleriYukle(null);
            yukleniyor = false;

            BekleyenTalepRozetiniGuncelle();
            ListeyiYukle();
        }

        private void TabloyuKur()
        {
            dgvStok.Columns.Clear();
            dgvStok.AutoGenerateColumns = false;
            Yardimci.SatirlariSar(dgvStok); // dar pencerede parça adı ve model kesilmez, alt satıra iner

            var colFoto = new DataGridViewImageColumn
            {
                CellTemplate = new FotoHucresi(),
                Name = "Foto",
                HeaderText = "Foto",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 64,
                Resizable = DataGridViewTriState.False
            };
            dgvStok.Columns.Add(colFoto);
            dgvStok.Columns.Add(new DataGridViewTextBoxColumn { Name = "ParcaAdi", HeaderText = "Parça adı", FillWeight = 983 });
            dgvStok.Columns.Add(new DataGridViewTextBoxColumn { Name = "TurAdi", HeaderText = "Tür", FillWeight = 110 });
            dgvStok.Columns.Add(new DataGridViewTextBoxColumn { Name = "UyumluModel", HeaderText = "Uyumlu model", FillWeight = 175, MinimumWidth = 120, Tag = "serbest" });
            dgvStok.Columns.Add(SagSutun("Stok", "Stok", 66));
            dgvStok.Columns.Add(SagSutun("Kritik", "Kritik", 66));
            dgvStok.Columns.Add(SagSutun("Alis", "Alış", 92));
            dgvStok.Columns.Add(SagSutun("Satis", "Satış", 92));
            foreach (string ad in new[] { "TurAdi", "Stok", "Kritik", "Alis", "Satis" })
                dgvStok.Columns[ad].DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        }

        // Geniş pencerede sütunlar sabit, kalan yer parça adınındır; dar pencerede genişlikler içerikten hesaplanır
        private void SutunlariYerlestir()
        {
            var adSutunu = dgvStok.Columns["ParcaAdi"];
            var sabitler = dgvStok.Columns.Cast<DataGridViewColumn>().Where(c => c is DataGridViewTextBoxColumn && c != adSutunu).ToList();
            int adEni = dgvStok.ClientSize.Width - dgvStok.Columns["Foto"].Width - SystemInformation.VerticalScrollBarWidth
                - sabitler.Sum(c => LogicalToDeviceUnits((int)c.FillWeight));
            if (adEni < LogicalToDeviceUnits(240))
            {
                adSutunu.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                Yardimci.SutunlariYerlestir(dgvStok);
                return;
            }
            foreach (var c in sabitler) c.Width = LogicalToDeviceUnits((int)c.FillWeight);
            adSutunu.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        /// <summary>Satır yüksekliğini fotoğraf değil metin belirler; fotoğraf hücreye sığdırılır.</summary>
        private sealed class FotoHucresi : DataGridViewImageCell
        {
            protected override Size GetPreferredSize(Graphics g, DataGridViewCellStyle stil, int satir, Size sinir) => new(1, 1);
        }

        private static DataGridViewTextBoxColumn SagSutun(string ad, string baslik, int oran)
        {
            var c = new DataGridViewTextBoxColumn { Name = ad, HeaderText = baslik, FillWeight = oran };
            c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            return c;
        }

        private void SabitRenkleriUygula()
        {
            var (rz, rk, ry) = UyariRozetRenkleri();
            btnBekleyenTalep.BackColor = rz;
            btnBekleyenTalep.ForeColor = ry;
            btnBekleyenTalep.FlatAppearance.BorderSize = 1;
            btnBekleyenTalep.FlatAppearance.BorderColor = rk;

            var (kz, _) = KritikRenkleri();
            pnlKritikKutu.BackColor = kz;
        }

        private void TurleriYukle()
        {
            cmbTur.Items.Clear();
            cmbTur.Items.Add(new ComboOge(null, "Tümü"));
            DataTable dt = Veritabani.Tablo("SELECT TurID, TurAdi FROM CihazTurleri ORDER BY TurAdi");
            foreach (DataRow r in dt.Rows)
                cmbTur.Items.Add(new ComboOge(Convert.ToInt32(r["TurID"]), r["TurAdi"].ToString()));
            cmbTur.SelectedIndex = 0;
        }

        private void ModelleriYukle(int? turId)
        {
            cmbModel.Items.Clear();
            cmbModel.Items.Add(new ComboOge(null, "Tümü"));
            string sql = turId.HasValue
                ? "SELECT ModelID, Marka || ' ' || ModelAdi AS Ad FROM Modeller WHERE TurID = @t ORDER BY Marka, ModelAdi"
                : "SELECT ModelID, Marka || ' ' || ModelAdi AS Ad FROM Modeller ORDER BY Marka, ModelAdi";

            DataTable dt = turId.HasValue
                ? Veritabani.Tablo(sql, ("@t", turId.Value))
                : Veritabani.Tablo(sql);
            foreach (DataRow r in dt.Rows)
                cmbModel.Items.Add(new ComboOge(Convert.ToInt32(r["ModelID"]), r["Ad"].ToString()));
            cmbModel.SelectedIndex = 0;
        }

        private void BekleyenTalepRozetiniGuncelle()
        {
            int sayi = Convert.ToInt32(Veritabani.Deger("SELECT COUNT(*) FROM ParcaTalepleri WHERE Durum = 'Bekliyor'") ?? 0);
            btnBekleyenTalep.Text = $"Bekleyen talep: {sayi}";
        }

        private void ListeyiYukle()
        {
            ResimleriTemizle();
            dgvStok.Rows.Clear();

            int? turId = (cmbTur.SelectedItem as ComboOge)?.Id;
            int? modelId = (cmbModel.SelectedItem as ComboOge)?.Id;
            string ara = txtAra.Text.Trim();

            var kosullar = new List<string>();
            var parametreler = new List<(string, object)>();

            if (turId.HasValue)
            {
                kosullar.Add("p.TurID = @tur");
                parametreler.Add(("@tur", turId.Value));
            }
            if (modelId.HasValue)
            {
                kosullar.Add("p.UyumluModelID = @mod");
                parametreler.Add(("@mod", modelId.Value));
            }

            string where = kosullar.Count > 0 ? "WHERE " + string.Join(" AND ", kosullar) : "";
            string sql =
                "SELECT p.ParcaID, p.ParcaAdi, t.TurAdi, IFNULL(m.Marka || ' ' || m.ModelAdi, '') AS ModelMetni, " +
                "       CASE WHEN p.UyumluModelID IS NULL THEN 'Genel' ELSE m.Marka || ' ' || m.ModelAdi END AS UyumluModel, " +
                "       p.StokMiktari, p.KritikStok, p.AlisFiyati, p.SatisFiyati, p.FotoDosya " +
                "FROM Parcalar p " +
                "JOIN CihazTurleri t ON t.TurID = p.TurID " +
                "LEFT JOIN Modeller m ON m.ModelID = p.UyumluModelID " +
                where +
                " ORDER BY (p.KritikStok > 0 AND p.StokMiktari <= p.KritikStok) DESC, p.ParcaAdi";

            DataTable dt = Veritabani.Tablo(sql, parametreler.ToArray());
            Bitmap yerTutucu = YerTutucuResim(50, 38, Ikon.Kutu);
            yuklenenResimler.Add(yerTutucu);

            var yoldakiler = StokSiparisleri.Yoldakiler();
            int kritikSayisi = 0, gorunen = 0;
            foreach (DataRow r in dt.Rows)
            {
                if (!TrArama.Uyar(r, ara, "ParcaAdi", "ModelMetni")) continue; // Türkçe harf duyarlı arama (SQLite LIKE değil)
                gorunen++;
                int id = Convert.ToInt32(r["ParcaID"]);
                int stok = Convert.ToInt32(r["StokMiktari"]);
                int kritik = Convert.ToInt32(r["KritikStok"]);
                bool kritikMi = kritik > 0 && stok <= kritik; // eşik 0 = takip yok (gösterge paneliyle aynı kural)
                if (kritikMi) kritikSayisi++;

                string fotoDosya = r["FotoDosya"] == DBNull.Value ? null : r["FotoDosya"].ToString();
                Image resim = FotoYukle(fotoDosya);
                if (resim != null) yuklenenResimler.Add(resim);

                int idx = dgvStok.Rows.Add(
                    resim ?? yerTutucu,
                    r["ParcaAdi"] + (yoldakiler.TryGetValue(id, out int yolda) ? $"\n{yolda} adet yolda" : ""),
                    r["TurAdi"].ToString(),
                    r["UyumluModel"].ToString(),
                    stok,
                    kritik,
                    Yardimci.Para(Convert.ToDecimal(r["AlisFiyati"])),
                    Yardimci.Para(Convert.ToDecimal(r["SatisFiyati"]))
                );
                dgvStok.Rows[idx].Tag = new SatirBilgi(id, kritikMi);
                if (kritikMi) dgvStok.Rows[idx].DefaultCellStyle.Font = kalin;
            }
            SutunlariYerlestir();

            lblOzet.Text = kritikSayisi > 0
                ? $"{gorunen} parça · {kritikSayisi} parça kritik seviyede"
                : $"{gorunen} parça · tüm stoklar yeterli";
            SiparisDugmesiniGuncelle();
        }

        private void ResimleriTemizle()
        {
            if (dgvStok != null && !dgvStok.IsDisposed)
                dgvStok.Rows.Clear();
            foreach (var r in yuklenenResimler)
                r.Dispose();
            yuklenenResimler.Clear();
        }

        private void dgvStok_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvStok.Rows[e.RowIndex].Tag is SatirBilgi { Kritik: true })
            {
                var (zemin, yazi) = KritikRenkleri();
                e.CellStyle.BackColor = zemin;
                e.CellStyle.ForeColor = yazi;
            }
        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            yukleniyor = true;
            ModelleriYukle((cmbTur.SelectedItem as ComboOge)?.Id);
            yukleniyor = false;
            ListeyiYukle();
        }

        private void FiltreDegisti(object sender, EventArgs e)
        {
            if (!yukleniyor) ListeyiYukle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            using var frm = new ParcaDuzenle();
            if (frm.ShowDialog(this) == DialogResult.OK)
                ListeyiYukle();
        }

        private void btnDuzenle_Click(object sender, EventArgs e) => SeciliParcayiDuzenle();

        private void dgvStok_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) SeciliParcayiDuzenle();
        }

        private void SeciliParcayiDuzenle()
        {
            if (dgvStok.CurrentRow?.Tag is not SatirBilgi bilgi) return;
            using var frm = new ParcaDuzenle(bilgi.ParcaId);
            if (frm.ShowDialog(this) == DialogResult.OK)
                ListeyiYukle();
        }

        private void dgvStok_SelectionChanged(object sender, EventArgs e) => SiparisDugmesiniGuncelle();

        // SelectionChanged anında CurrentRow eski satırı gösterir
        private void SiparisDugmesiniGuncelle() => btnStokSiparisi.Enabled = dgvStok.SelectedRows.Count > 0;

        private void btnStokSiparisi_Click(object sender, EventArgs e)
        {
            if (dgvStok.SelectedRows.Count == 0 || dgvStok.SelectedRows[0].Tag is not SatirBilgi bilgi) return;
            using var frm = new StokSiparisi(bilgi.ParcaId);
            if (frm.ShowDialog(this) != DialogResult.OK) return;
            ListeyiYukle();
            Yardimci.SatirSec(dgvStok, tag => (tag as SatirBilgi)?.ParcaId == bilgi.ParcaId);
        }

        private void btnBekleyenTalep_Click(object sender, EventArgs e)
        {
            Gezinti.EkranAc(() => new ParcaTalepleri(), "Parça talepleri");
        }

        private sealed record SatirBilgi(int ParcaId, bool Kritik);
    }
}
