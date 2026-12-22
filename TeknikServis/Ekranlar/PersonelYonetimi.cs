using System.Data;
using System.Drawing.Drawing2D;
using System.Globalization;
using TeknikServis.Formlar;
using TeknikServis.Siniflar;

namespace TeknikServis.Ekranlar
{
    /// <summary>Personel (Müdür): liste, ekle/düzenle, aktif/pasif. Personel silinmez.</summary>
    public partial class PersonelYonetimi : UserControl
    {
        /// <summary>Tablo satırının arkasındaki kayıt.</summary>
        private record Kisi(int Id, string Ad, Rol Rol, bool Aktif, Image Foto);


        public PersonelYonetimi()
        {
            InitializeComponent();
        }

        private void PersonelYonetimi_Load(object sender, EventArgs e)
        {
            Yardimci.TabloBicimle(dgvPersonel);
            dgvPersonel.SizeChanged += (_, _) => Yardimci.SutunlariYerlestir(dgvPersonel);
            foreach (DataGridViewColumn sutun in dgvPersonel.Columns)
                sutun.SortMode = DataGridViewColumnSortMode.NotSortable;
            cmbRol.SelectedIndex = 0;
            txtAra.TextChanged += (s, ev) => Listele();
            cmbRol.SelectedIndexChanged += (s, ev) => Listele();
            Listele();
        }

        private Kisi Secili => dgvPersonel.CurrentRow?.Tag as Kisi;

        private void Listele(int seciliId = 0)
        {
            bool istendi = seciliId != 0;
            if (seciliId == 0) seciliId = Secili?.Id ?? 0;
            var tablo = Veritabani.Tablo(
                "SELECT KullaniciID, AdSoyad, KullaniciAdi, Rol, Telefon, FotoDosya, AktifMi FROM Kullanicilar " +
                "ORDER BY AktifMi DESC, AdSoyad");

            FotolariBirak();
            dgvPersonel.Rows.Clear();
            string aranan = txtAra.Text.Trim();
            int aktif = 0;
            foreach (DataRow r in tablo.Rows)
            {
                var rol = Enum.Parse<Rol>((string)r["Rol"]);
                bool aktifMi = Convert.ToInt64(r["AktifMi"]) == 1;
                if (aktifMi) aktif++;
                // Açılır listedeki sıra Rol enum sırasıyla aynı (0: tüm roller)
                if (cmbRol.SelectedIndex > 0 && (int)rol != cmbRol.SelectedIndex - 1) continue;
                string metin = $"{r["AdSoyad"]} {r["KullaniciAdi"]} {r["Telefon"]}";
                if (aranan.Length > 0 && !TrArama.Icerir(metin, aranan)) continue;

                var kisi = new Kisi(Convert.ToInt32(r["KullaniciID"]), (string)r["AdSoyad"], rol, aktifMi,
                                    MudurFoto.Yukle(r["FotoDosya"] as string));
                int i = dgvPersonel.Rows.Add("", kisi.Ad, r["KullaniciAdi"], RolKisaAdi(rol),
                                             r["Telefon"] as string ?? "", aktifMi ? "Evet" : "Pasif");
                dgvPersonel.Rows[i].Tag = kisi;
                if (kisi.Id == seciliId) dgvPersonel.CurrentCell = dgvPersonel.Rows[i].Cells[1];
            }
            Yardimci.SutunlariYerlestir(dgvPersonel);
            // İşlem yapılan kişi süzgeç yüzünden listede yoksa başkası seçilmesin
            if (istendi) Yardimci.SatirSec(dgvPersonel, tag => (tag as Kisi)?.Id == seciliId);
            lblOzet.Text = $"{tablo.Rows.Count} personel · {aktif} aktif · {tablo.Rows.Count - aktif} pasif";
            DugmeleriAyarla();
        }

        private static string RolKisaAdi(Rol rol) => rol == Rol.Mudur ? "Müdür" : rol.ToString();

        private void FotolariBirak()
        {
            if (dgvPersonel == null) return;
            foreach (DataGridViewRow satir in dgvPersonel.Rows)
                (satir.Tag as Kisi)?.Foto?.Dispose();
        }

        private void DugmeleriAyarla()
        {
            var kisi = Secili;
            btnDuzenle.Enabled = kisi != null;
            btnAktif.Text = kisi is { Aktif: false } ? "Aktif yap" : "Pasif yap";
            // Müdür kendi hesabını pasif yapamaz
            btnAktif.Enabled = kisi != null && !(kisi.Aktif && kisi.Id == Oturum.Id);
        }

        private void dgvPersonel_SelectionChanged(object sender, EventArgs e) => DugmeleriAyarla();

        // Fotoğraf/baş harf dairesi ve renkli rol etiketi
        private void dgvPersonel_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPersonel.Rows[e.RowIndex].Tag is not Kisi kisi) return;
            bool foto = e.ColumnIndex == colFoto.Index, rol = e.ColumnIndex == colRol.Index;
            if (!foto && !rol) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground |
                                  DataGridViewPaintParts.Border);
            if (foto)
            {
                var alan = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - 40) / 2,
                                         e.CellBounds.Y + (e.CellBounds.Height - 40) / 2, 40, 40);
                MudurFoto.DaireCiz(e.Graphics, kisi.Foto, kisi.Ad, Tema.RolRengi(kisi.Rol), alan);
            }
            else
            {
                var alan = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Y + (e.CellBounds.Height - 24) / 2,
                                         Math.Min(96, e.CellBounds.Width - 12), 24);
                var durum = e.Graphics.Save();
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var yol = new GraphicsPath();
                yol.AddArc(alan.X, alan.Y, alan.Height, alan.Height, 90, 180);
                yol.AddArc(alan.Right - alan.Height, alan.Y, alan.Height, alan.Height, 270, 180);
                yol.CloseFigure();
                using var firca = new SolidBrush(Tema.RolRengi(kisi.Rol));
                e.Graphics.FillPath(firca, yol);
                e.Graphics.Restore(durum);
                TextRenderer.DrawText(e.Graphics, RolKisaAdi(kisi.Rol), e.CellStyle.Font, alan, Color.White,
                                      TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            e.Handled = true;
        }

        private void btnYeni_Click(object sender, EventArgs e) => DuzenleAc(null);

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (Secili != null) DuzenleAc(Secili.Id);
        }

        private void dgvPersonel_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && Secili != null) DuzenleAc(Secili.Id);
        }

        private void DuzenleAc(int? id)
        {
            using var pencere = new PersonelDuzenle(id);
            if (pencere.ShowDialog(this) == DialogResult.OK)
                Listele(pencere.KullaniciId);
        }

        private void btnAktif_Click(object sender, EventArgs e)
        {
            var kisi = Secili;
            if (kisi == null || (kisi.Aktif && kisi.Id == Oturum.Id)) return;
            string soru = kisi.Aktif
                ? $"{kisi.Ad} pasif yapılsın mı? Programa giriş yapamaz."
                : $"{kisi.Ad} yeniden aktif yapılsın mı?";
            if (MessageBox.Show(this, soru, "Personel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            IsAktarimi aktarim = null;
            if (kisi.Aktif && !IsAktar.Sor(this, kisi.Id, kisi.Ad, out aktarim)) return;
            try
            {
                if (kisi.Aktif) ServisIslemleri.PersonelPasifYap(kisi.Id, aktarim);
                else Yazma.Calistir("UPDATE Kullanicilar SET AktifMi = 1 WHERE KullaniciID = @id", ("@id", kisi.Id));
            }
            catch (InvalidOperationException hata)
            {
                MessageBox.Show(this, HataBildirimi.Cevir(hata), "Personel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Listele(kisi.Id);
        }
    }
}
