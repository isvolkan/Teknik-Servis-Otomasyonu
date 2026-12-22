using System.Data;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Ekranlar
{
    /// <summary>Siparişler ekranı (Depo): tedarikçiden beklenen parçalar ve geldi işaretleme.</summary>
    public partial class Siparisler : UserControl
    {
        public Siparisler()
        {
            InitializeComponent();
            TabloyuKur();
        }

        private void Siparisler_Load(object sender, EventArgs e)
        {
            Yardimci.TabloBicimle(dgvSiparisler);
            dgvSiparisler.SizeChanged += (_, _) => Yardimci.SutunlariYerlestir(dgvSiparisler, "Sure");
            ListeyiYukle();
        }

        private void TabloyuKur()
        {
            dgvSiparisler.Columns.Clear();
            dgvSiparisler.AutoGenerateColumns = false;
            Yardimci.SatirlariSar(dgvSiparisler); // dar pencerede metin kesilmez, alt satıra iner

            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "FisNo", HeaderText = "Fiş no", FillWeight = 114 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cihaz", HeaderText = "Cihaz", FillWeight = 100 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "ParcaAdi", HeaderText = "Parça", FillWeight = 120 });

            var colAdet = new DataGridViewTextBoxColumn { Name = "Adet", HeaderText = "Adet", FillWeight = 50, MinimumWidth = 43 };
            colAdet.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAdet.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSiparisler.Columns.Add(colAdet);

            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tedarikci", HeaderText = "Tedarikçi", FillWeight = 110 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "SiparisTarihi", HeaderText = "Sipariş tarihi", FillWeight = 100 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Sure", HeaderText = "Süre", FillWeight = 78 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "TalepEden", HeaderText = "Teknisyen", FillWeight = 75 });
            dgvSiparisler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Not", HeaderText = "Not", FillWeight = 84 });
            dgvSiparisler.Columns["FisNo"].DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvSiparisler.Columns["Tedarikci"].Tag = "serbest"; // sığmazsa önce tedarikçi kısılır, cihaz ve parça adı okunur kalır
        }

        // islenen: az önce işlem yapılan talep; yalnız o (hâlâ listedeyse) seçilir. null: ilk satır
        private void ListeyiYukle(int? islenen = null)
        {
            dgvSiparisler.Rows.Clear();
            var notlar = ServisIslemleri.NotEtiketleri();

            DataTable dt = Veritabani.Tablo(
                "SELECT t.TalepID, t.ServisID, s.FisNo, " +
                "       m.Marka || ' ' || m.ModelAdi AS Cihaz, " +
                "       p.ParcaAdi, t.Adet, IFNULL(t.Tedarikci, '—') AS Tedarikci, " +
                "       t.TalepTarihi, IFNULL(k.AdSoyad, '—') AS TalepEden " +
                "FROM ParcaTalepleri t " +
                "JOIN ServisKayitlari s ON s.ServisID = t.ServisID " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Modeller m ON m.ModelID = c.ModelID " +
                "JOIN Parcalar p ON p.ParcaID = t.ParcaID " +
                "LEFT JOIN Kullanicilar k ON k.KullaniciID = s.TeknisyenID " +
                "WHERE t.Durum = 'Sipariş edildi' " +
                "ORDER BY t.TalepTarihi ASC");

            foreach (DataRow r in dt.Rows)
            {
                int talepId = Convert.ToInt32(r["TalepID"]);
                int servisId = Convert.ToInt32(r["ServisID"]);
                string parcaAdi = r["ParcaAdi"].ToString();
                bool stoga = ServisIslemleri.SiparisStogaGider(servisId);
                string not = notlar.GetValueOrDefault(servisId, "");

                int idx = dgvSiparisler.Rows.Add(
                    r["FisNo"].ToString(),
                    r["Cihaz"].ToString(),
                    parcaAdi,
                    Convert.ToInt32(r["Adet"]),
                    r["Tedarikci"].ToString(),
                    TarihMetni(r["TalepTarihi"]),
                    GunFarkiMetni(r["TalepTarihi"]),
                    r["TalepEden"].ToString(),
                    !stoga ? not : "iş kapandı, stoğa girer" + (not == "" ? "" : "\n" + not)
                );
                dgvSiparisler.Rows[idx].Tag = new SiparisSatir(talepId, servisId, parcaAdi, stoga);
            }

            Yardimci.SutunlariYerlestir(dgvSiparisler, "Sure");
            if (islenen != null) Yardimci.SatirSec(dgvSiparisler, tag => (tag as SiparisSatir)?.TalepId == islenen);

            lblOzet.Text = dt.Rows.Count == 0
                ? "Bekleyen parça siparişi yok"
                : $"{dt.Rows.Count} açık sipariş · çift tık: Servis Detayı";

            ButonlariGuncelle();
        }

        private void ButonlariGuncelle()
        {
            // SelectionChanged anında CurrentRow eski satırı gösterir
            var satir = dgvSiparisler.SelectedRows.Count > 0 ? dgvSiparisler.SelectedRows[0].Tag as SiparisSatir : null;
            bool secili = satir != null;
            btnDetay.Enabled = secili;
            btnGeldi.Enabled = secili;
            btnTedarikYok.Enabled = secili;
            lblBilgi.Text = satir is { Stoga: true }
                ? "'Geldi' seçildiğinde parça stokta kalır; bu işin tamiri sürmediği için servis kaydı değişmez."
                : "'Geldi' seçildiğinde parça stoğa girer, talep Verildi olur ve servis kaydı Tamirde durumuna geçer.";
        }

        private void dgvSiparisler_SelectionChanged(object sender, EventArgs e) => ButonlariGuncelle();

        private void btnGeldi_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow?.Tag is not SiparisSatir satir) return;

            bool stoga = ServisIslemleri.SiparisStogaGider(satir.ServisId);
            var onay = MessageBox.Show(
                $"'{satir.ParcaAdi}' geldi olarak işaretlensin mi?\n\n" +
                (stoga ? "Bu kaydın tamiri sürmediği için parça stokta kalacak."
                       : "Parça stoğa eklenip bu talebe verilecek. Kayıtta başka açık sipariş kalmadıysa cihaz tamire döner."),
                "Sipariş geldi onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            string sonuc = null;
            try
            {
                ServisIslemleri.Geldi(satir.TalepId);
                sonuc = $"'{satir.ParcaAdi}' geldi ve " + (stoga ? "stoğa alındı." : "teknisyene verildi.");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(HataBildirimi.Cevir(ex), "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ListeyiYukle(satir.TalepId);
            if (sonuc != null) lblBilgi.Text = sonuc; // liste yenilenince alt bilgi seçili satıra döner
        }

        private void btnTedarikYok_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow?.Tag is not SiparisSatir satir) return;
            if (!DepoMusteriYardimci.TedarikYokOnayi(FindForm(), satir.TalepId)) return;
            if (!GerekceSor.Sor(FindForm(), "Tedarik edilemiyor", $"{satir.ParcaAdi}: sipariş kapanır, teknisyene not gider.",
                                g => ServisIslemleri.TedarikEdilemiyor(satir.TalepId, g))) return;
            ListeyiYukle(satir.TalepId);
            lblBilgi.Text = $"'{satir.ParcaAdi}' siparişi kapatıldı, teknisyene not yazıldı.";
        }

        private void btnDetay_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow?.Tag is SiparisSatir satir)
                Gezinti.ServisDetayiAc(satir.ServisId);
        }

        private void dgvSiparisler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSiparisler.Rows[e.RowIndex].Tag is SiparisSatir satir)
                Gezinti.ServisDetayiAc(satir.ServisId);
        }

        private sealed record SiparisSatir(int TalepId, int ServisId, string ParcaAdi, bool Stoga);
    }
}
