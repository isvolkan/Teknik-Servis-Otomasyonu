using System.Data;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;
using static TeknikServis.Siniflar.DepoMusteriYardimci;

namespace TeknikServis.Ekranlar
{
    /// <summary>Müşteri Cihazlarım ekranı: aktif cihaz kartları, 8 adımlık ilerleme çubuğu, geçmiş tamirler ve Fişimi ekle.</summary>
    public partial class Cihazlarim : UserControl
    {
        private readonly List<Image> yuklenenResimler = new();

        public Cihazlarim()
        {
            InitializeComponent();
            GecmisTablosunuKur();
        }

        private void Cihazlarim_Load(object sender, EventArgs e)
        {
            Yardimci.TabloBicimle(dgvGecmis);
            VerileriYukle();
        }

        private void GecmisTablosunuKur()
        {
            dgvGecmis.Columns.Clear();
            dgvGecmis.AutoGenerateColumns = false;

            dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn { Name = "FisNo", HeaderText = "Fiş no", Width = 128 });
            dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cihaz", HeaderText = "Cihaz", Width = 190 });
            dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ariza", HeaderText = "Arıza", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Teslim", HeaderText = "Teslim tarihi", Width = 108 });
            dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Durum", HeaderText = "Durum", Width = 126 });

            var colUcret = new DataGridViewTextBoxColumn { Name = "Ucret", HeaderText = "Ücret", Width = 96 };
            colUcret.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colUcret.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvGecmis.Columns.Add(colUcret);
        }

        private void VerileriYukle()
        {
            ResimleriTemizle();
            flpCihazlar.Controls.Clear();
            dgvGecmis.Rows.Clear();

            DataTable dt = Veritabani.Tablo(
                "SELECT s.ServisID, s.FisNo, s.Durum, s.ArizaTanimi, s.TeslimTarihi, s.Ucret, " +
                "       m.Marka || ' ' || m.ModelAdi AS Cihaz, m.FotoDosya " +
                "FROM ServisKayitlari s " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Modeller m ON m.ModelID = c.ModelID " +
                "WHERE c.MusteriID = @mid " +
                "ORDER BY s.GelisTarihi DESC",
                ("@mid", Oturum.Id));

            int aktifSayi = 0;
            int gecmisSayi = 0;

            foreach (DataRow r in dt.Rows)
            {
                int servisId = Convert.ToInt32(r["ServisID"]);
                string fisNo = r["FisNo"].ToString();
                string durum = r["Durum"].ToString();
                string cihaz = r["Cihaz"].ToString();
                string ariza = r["ArizaTanimi"].ToString();
                string foto = r["FotoDosya"] == DBNull.Value ? null : r["FotoDosya"].ToString();

                bool gecmisMi = durum == Durumlar.TeslimEdildi || durum == Durumlar.IadeEdildi;
                if (gecmisMi)
                {
                    gecmisSayi++;
                    decimal ucret = r["Ucret"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Ucret"]);
                    int idx = dgvGecmis.Rows.Add(
                        fisNo,
                        cihaz,
                        ariza,
                        TarihMetni(r["TeslimTarihi"]),
                        durum,
                        Yardimci.Para(ucret)
                    );
                    dgvGecmis.Rows[idx].Tag = servisId;
                }
                else
                {
                    aktifSayi++;
                    var kart = CihazKartiOlustur(servisId, fisNo, cihaz, durum, foto);
                    flpCihazlar.Controls.Add(kart);
                    Tema.Uygula(kart);
                }
            }

            if (aktifSayi == 0)
            {
                var lblBos = new Label
                {
                    AutoSize = true,
                    Tag = "soluk",
                    Margin = new Padding(4, 16, 4, 4),
                    Text = "Şu an aktif servis kaydınız yok. Eski bir fişinizi eklemek için '+ Fişimi ekle' butonunu kullanabilirsiniz."
                };
                flpCihazlar.Controls.Add(lblBos);
                Tema.Uygula(lblBos);
            }

            int okunmamis = Convert.ToInt32(Veritabani.Deger(
                "SELECT COUNT(*) FROM Bildirimler b " +
                "JOIN ServisKayitlari s ON s.ServisID = b.ServisID " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "WHERE c.MusteriID = @mid AND b.Okundu = 0", ("@mid", Oturum.Id)) ?? 0);

            lblOzet.Text = $"{aktifSayi} aktif cihaz · {gecmisSayi} geçmiş tamir" +
                           (okunmamis > 0 ? $" · {okunmamis} okunmamış bildirim" : "");
        }

        private Panel CihazKartiOlustur(int servisId, string fisNo, string cihazAdi, string durum, string fotoDosya)
        {
            bool teklifBekliyor = durum == Durumlar.TeklifBekliyor;
            int adim = AdimNumarasi(durum);

            var kart = new Panel
            {
                Size = new Size(298, 294),
                Margin = new Padding(0, 0, 14, 14),
                Tag = "yuzey",
                BorderStyle = BorderStyle.FixedSingle
            };

            // Üst vurgu şeridi (teklif bekliyorsa biraz daha kalın)
            var serit = new Panel
            {
                Dock = DockStyle.Top,
                Height = teklifBekliyor ? 5 : 3,
                Tag = "serit"
            };

            Image resim = FotoYukle(fotoDosya) ?? YerTutucuResim(272, 104, Ikon.Cihaz, cihazAdi);
            yuklenenResimler.Add(resim);

            var pic = new PictureBox
            {
                Location = new Point(12, 14),
                Size = new Size(272, 104),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = resim,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblModel = new Label
            {
                Location = new Point(12, 126),
                Size = new Size(272, 22),
                Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold),
                Text = cihazAdi,
                AutoEllipsis = true
            };

            var lblFis = new Label
            {
                Location = new Point(12, 149),
                AutoSize = true,
                Tag = "soluk",
                Font = new Font("Segoe UI", 9F),
                Text = fisNo
            };

            var (dz, dy) = Tema.DurumRengi(durum);
            var lblDurum = new Label
            {
                Location = new Point(12, 173),
                AutoSize = true,
                Padding = new Padding(8, 2, 8, 2),
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                BackColor = dz,
                ForeColor = dy,
                Tag = "sabit",
                Text = durum
            };

            // 8 adımlık ilerleme çubuğu
            var pnlIlerleme = new Panel
            {
                Location = new Point(12, 204),
                Size = new Size(272, 10),
                Tag = "sabit",
                BackColor = Color.Transparent
            };
            pnlIlerleme.Paint += (s, ev) =>
            {
                const int toplam = 8;
                const int bosluk = 4;
                int parcaGen = (pnlIlerleme.Width - bosluk * (toplam - 1)) / toplam;
                using var fDolu = new SolidBrush(Tema.Vurgu);
                using var fBos = new SolidBrush(Tema.Cizgi);
                for (int i = 0; i < toplam; i++)
                {
                    int x = i * (parcaGen + bosluk);
                    ev.Graphics.FillRectangle(i < adim ? fDolu : fBos, x, 1, parcaGen, 8);
                }
            };

            var lblAdim = new Label
            {
                Location = new Point(12, 218),
                AutoSize = true,
                Tag = "soluk",
                Font = new Font("Segoe UI", 8.5F),
                Text = $"Adım {adim} / 8"
            };

            var btn = new Button
            {
                Location = new Point(12, 244),
                Size = new Size(272, 34),
                Cursor = Cursors.Hand,
                Tag = teklifBekliyor ? "vurgu" : "",
                Text = teklifBekliyor ? "Teklifi incele" : "Detayları gör",
                Font = teklifBekliyor ? new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold) : Tema.YaziTipi
            };
            btn.Click += (s, ev) => Gezinti.ServisDetayiAc(servisId);

            kart.Controls.AddRange(new Control[] { btn, lblAdim, pnlIlerleme, lblDurum, lblFis, lblModel, pic, serit });
            return kart;
        }

        private static int AdimNumarasi(string durum) => durum switch
        {
            Durumlar.KabulEdildi => 1,
            Durumlar.OnKontrol => 2,
            Durumlar.TeklifBekliyor => 3,
            Durumlar.ParcaBekliyor => 4,
            Durumlar.Tamirde => 5,
            Durumlar.SonKontrol => 6,
            Durumlar.TeslimeHazir => 7,
            Durumlar.TeslimEdildi or Durumlar.IadeEdildi => 8,
            _ => 1
        };

        private void ResimleriTemizle()
        {
            foreach (var r in yuklenenResimler)
                r.Dispose();
            yuklenenResimler.Clear();
        }

        private void btnFisimiEkle_Click(object sender, EventArgs e)
        {
            using var frm = new FisimiEkle();
            if (frm.ShowDialog(this) == DialogResult.OK)
                VerileriYukle();
        }

        private void dgvGecmis_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvGecmis.Rows[e.RowIndex].Tag is int servisId)
                Gezinti.ServisDetayiAc(servisId);
        }
    }
}
