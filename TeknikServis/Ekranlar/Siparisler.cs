using System.Data;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Ekranlar
{
    /// <summary>Siparişler ekranı (Depo): tedarikçiden beklenen parçalar (teknisyen talepleri ve stok siparişleri) ve geldi işaretleme.</summary>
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

        // islenen: az önce işlem yapılan satırın Tag'ini tanır; yalnız o (hâlâ listedeyse) seçilir. null: ilk satır
        private void ListeyiYukle(Func<object, bool> islenen = null)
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

            var satirlar = new List<(string Tarih, object[] Hucreler, object Tag)>();
            foreach (DataRow r in dt.Rows)
            {
                int talepId = Convert.ToInt32(r["TalepID"]);
                int servisId = Convert.ToInt32(r["ServisID"]);
                string parcaAdi = r["ParcaAdi"].ToString();
                bool stoga = ServisIslemleri.SiparisStogaGider(servisId);
                string not = notlar.GetValueOrDefault(servisId, "");

                satirlar.Add((r["TalepTarihi"].ToString(), new object[] {
                    r["FisNo"].ToString(),
                    r["Cihaz"].ToString(),
                    parcaAdi,
                    Convert.ToInt32(r["Adet"]),
                    r["Tedarikci"].ToString(),
                    TarihMetni(r["TalepTarihi"]),
                    GunFarkiMetni(r["TalepTarihi"]),
                    r["TalepEden"].ToString(),
                    !stoga ? not : "iş kapandı, stoğa girer" + (not == "" ? "" : "\n" + not)
                }, new SiparisSatir(talepId, servisId, parcaAdi, stoga)));
            }
            foreach (DataRow r in StokSiparisleri.Aciklar().Rows)
                satirlar.Add((r["SiparisTarihi"].ToString(), new object[] {
                    "Stok için",
                    r["Cihaz"].ToString(),
                    r["ParcaAdi"].ToString(),
                    Convert.ToInt32(r["Adet"]),
                    r["Tedarikci"].ToString(),
                    TarihMetni(r["SiparisTarihi"]),
                    GunFarkiMetni(r["SiparisTarihi"]),
                    "—",
                    ""
                }, new StokSatir(Convert.ToInt32(r["SiparisID"]), r["ParcaAdi"].ToString())));

            // OrderBy eşit tarihte sırayı korur
            foreach (var (_, hucreler, tag) in satirlar.OrderBy(s => s.Tarih, StringComparer.Ordinal))
                dgvSiparisler.Rows[dgvSiparisler.Rows.Add(hucreler)].Tag = tag;

            Yardimci.SutunlariYerlestir(dgvSiparisler, "Sure");
            if (islenen != null) Yardimci.SatirSec(dgvSiparisler, islenen);

            lblOzet.Text = satirlar.Count == 0
                ? "Bekleyen parça siparişi yok"
                : $"{satirlar.Count} açık sipariş · çift tık: Servis Detayı";

            ButonlariGuncelle();
        }

        // Vurgulu satır: SelectionChanged anında ve sıralamadan sonra CurrentRow başka satırı gösterebilir
        private object SeciliTag => dgvSiparisler.SelectedRows.Count > 0 ? dgvSiparisler.SelectedRows[0].Tag : null;

        private void ButonlariGuncelle()
        {
            var satir = SeciliTag;
            bool secili = satir != null;
            btnDetay.Enabled = satir is SiparisSatir; // stok siparişinin servis kaydı yoktur
            btnGeldi.Enabled = secili;
            btnTedarikYok.Enabled = secili;
            lblBilgi.Text = satir is StokSatir
                ? "'Geldi' seçildiğinde parça stoğa girer. Bu sipariş stok için verildi; bağlı bir servis kaydı yok."
                : satir is SiparisSatir { Stoga: true }
                ? "'Geldi' seçildiğinde parça stokta kalır; bu işin tamiri sürmediği için servis kaydı değişmez."
                : "'Geldi' seçildiğinde parça stoğa girer, talep Verildi olur ve servis kaydı Tamirde durumuna geçer.";
        }

        private void dgvSiparisler_SelectionChanged(object sender, EventArgs e) => ButonlariGuncelle();

        private void btnGeldi_Click(object sender, EventArgs e)
        {
            if (SeciliTag is StokSatir stok)
            {
                StokSiparisiniKapat(stok, $"'{stok.ParcaAdi}' geldi olarak işaretlensin mi?\n\nParça stoğa eklenecek.", "Sipariş geldi onayı",
                                    StokSiparisleri.Geldi, $"'{stok.ParcaAdi}' geldi ve stoğa alındı.");
                return;
            }
            if (SeciliTag is not SiparisSatir satir) return;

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
            ListeyiYukle(tag => (tag as SiparisSatir)?.TalepId == satir.TalepId);
            if (sonuc != null) lblBilgi.Text = sonuc; // liste yenilenince alt bilgi seçili satıra döner
        }

        private void btnTedarikYok_Click(object sender, EventArgs e)
        {
            if (SeciliTag is StokSatir stok)
            {
                StokSiparisiniKapat(stok, $"'{stok.ParcaAdi}'\n\nBu stok siparişi iptal edilsin mi?", "Stok siparişi iptali",
                                    StokSiparisleri.IptalEt, $"'{stok.ParcaAdi}' stok siparişi iptal edildi.");
                return;
            }
            if (SeciliTag is not SiparisSatir satir) return;
            if (!DepoMusteriYardimci.TedarikYokOnayi(FindForm(), satir.TalepId)) return;
            if (!GerekceSor.Sor(FindForm(), "Tedarik edilemiyor", $"{satir.ParcaAdi}: sipariş kapanır, teknisyene not gider.",
                                g => ServisIslemleri.TedarikEdilemiyor(satir.TalepId, g))) return;
            ListeyiYukle(tag => (tag as SiparisSatir)?.TalepId == satir.TalepId);
            lblBilgi.Text = $"'{satir.ParcaAdi}' siparişi kapatıldı, teknisyene not yazıldı.";
        }

        private void StokSiparisiniKapat(StokSatir satir, string soru, string baslik, Action<int> islem, string sonuc)
        {
            if (MessageBox.Show(soru, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                islem(satir.SiparisId);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(HataBildirimi.Cevir(ex), "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                sonuc = null;
            }
            ListeyiYukle(tag => (tag as StokSatir)?.SiparisId == satir.SiparisId);
            if (sonuc != null) lblBilgi.Text = sonuc;
        }

        private void btnDetay_Click(object sender, EventArgs e)
        {
            if (SeciliTag is SiparisSatir satir)
                Gezinti.ServisDetayiAc(satir.ServisId);
        }

        private void dgvSiparisler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSiparisler.Rows[e.RowIndex].Tag is SiparisSatir satir)
                Gezinti.ServisDetayiAc(satir.ServisId);
        }

        private sealed record SiparisSatir(int TalepId, int ServisId, string ParcaAdi, bool Stoga);
        private sealed record StokSatir(int SiparisId, string ParcaAdi);
    }
}
