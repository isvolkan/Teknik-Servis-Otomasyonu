using System.Drawing.Printing;

namespace TeknikServis.Siniflar
{
    /// <summary>Kabul ve teslim fişlerini hazırlayıp baskı önizlemede gösterir.</summary>
    public static class FisYazdir
    {
        public static void KabulFisi(int servisId) => Ac("Kabul fişi", () => KabulSatirlari(servisId));

        public static void TeslimFisi(int servisId) => Ac("Teslim fişi", () => TeslimSatirlari(servisId));

        /// <summary>Kabul fişinin (başlık, değer) satırları.</summary>
        public static List<(string, string)> KabulSatirlari(int servisId)
        {
            var r = Kayit(servisId);
            var satirlar = Ortak(r);
            satirlar.Add(("Geliş tarihi", Yardimci.Tarih(KabulIslemleri.TarihOku(r["GelisTarihi"]))));
            satirlar.Add(("Arıza", Metin(r["ArizaTanimi"])));
            satirlar.Add(("Aksesuarlar", Metin(r["Aksesuarlar"])));
            satirlar.Add(("Görünür hasar", Metin(r["GorunurHasar"])));
            satirlar.Add(("Garanti", Convert.ToInt64(r["GarantiKapsaminda"]) == 1
                ? "Garanti kapsamında, ücret alınmaz."
                : $"Teslimden sonra {KabulIslemleri.Ayar("GarantiGun", 90)} gün onarım garantisi verilir. " +
                  $"Teklif reddedilirse {Yardimci.Para(KabulIslemleri.Ayar("IncelemeUcreti", 250))} inceleme ücreti alınır."));
            satirlar.Add(("", "Cihazınızın durumunu fiş no ve telefonunuzla sorgulayabilirsiniz."));
            return satirlar;
        }

        /// <summary>Teslim fişinin (başlık, değer) satırları.</summary>
        public static List<(string, string)> TeslimSatirlari(int servisId)
        {
            var r = Kayit(servisId);
            var hesap = KabulIslemleri.Hesapla(servisId);
            var satirlar = Ortak(r);
            if (r["TeslimTarihi"] != DBNull.Value)
                satirlar.Add(("Teslim tarihi", Yardimci.Tarih(KabulIslemleri.TarihOku(r["TeslimTarihi"]))));
            satirlar.Add(("Yapılan iş", hesap.Aciklama));

            var parcalar = Veritabani.Tablo(
                "SELECT p.ParcaAdi || ' × ' || t.Adet AS Parca FROM ParcaTalepleri t JOIN Parcalar p ON p.ParcaID = t.ParcaID " +
                "WHERE t.ServisID = @s AND t.Durum = 'Verildi'", ("@s", servisId));
            satirlar.Add(("Parçalar", parcalar.Rows.Count == 0
                ? "-" : string.Join(", ", parcalar.Rows.Cast<System.Data.DataRow>().Select(p => Metin(p[0])))));

            decimal tutar = r["Ucret"] == DBNull.Value ? hesap.Tutar : Convert.ToDecimal(r["Ucret"]);
            satirlar.Add(("Tutar", Yardimci.Para(tutar)));
            satirlar.Add(("Ödeme türü", Veritabani.Deger(
                "SELECT OdemeTuru FROM Odemeler WHERE ServisID = @s ORDER BY OdemeID DESC LIMIT 1", ("@s", servisId)) as string ?? "-"));
            satirlar.Add(("Garanti bitişi", r["GarantiBitis"] == DBNull.Value
                ? "Garanti verilmez" : Yardimci.Tarih(KabulIslemleri.TarihOku(r["GarantiBitis"]))));
            return satirlar;
        }

        /// <summary>Fişi hazırlayıp gösterir; kayıt yoksa uyarır.</summary>
        private static void Ac(string baslik, Func<List<(string, string)>> satirlar)
        {
            try
            {
                Goster(baslik, satirlar());
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static System.Data.DataRow Kayit(int servisId)
        {
            var t = Veritabani.Tablo(
            "SELECT s.FisNo || '' AS Fis, s.GelisTarihi, s.TeslimTarihi, s.ArizaTanimi, s.Aksesuarlar, s.GorunurHasar, " +
            "s.GarantiKapsaminda, s.GarantiBitis, s.Ucret, m.AdSoyad, m.Telefon, mo.Marka || ' ' || mo.ModelAdi AS Cihaz, c.SeriNo " +
            "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
            "JOIN Modeller mo ON mo.ModelID = c.ModelID WHERE s.ServisID = @s", ("@s", servisId));
            return t.Rows.Count > 0 ? t.Rows[0] : throw new InvalidOperationException("Servis kaydı bulunamadı.");
        }

        private static List<(string, string)> Ortak(System.Data.DataRow r) => new()
        {
            ("Fiş no", Metin(r["Fis"])),
            ("Müşteri", Metin(r["AdSoyad"])),
            ("Telefon", Metin(r["Telefon"])),
            ("Cihaz", Metin(r["Cihaz"])),
            ("Seri no", Metin(r["SeriNo"]))
        };

        private static string Metin(object deger)
        {
            string s = deger as string;
            return string.IsNullOrWhiteSpace(s) ? "-" : s;
        }

        private static void Goster(string baslik, List<(string etiket, string deger)> satirlar)
        {
            using var belge = new PrintDocument { DocumentName = baslik };
            belge.PrintPage += (s, e) =>
            {
                var g = e.Graphics;
                using var buyuk = new Font("Segoe UI", 18F, FontStyle.Bold);
                using var kalin = new Font("Segoe UI", 11F, FontStyle.Bold);
                using var duz = new Font("Segoe UI", 11F);
                float x = e.MarginBounds.Left, y = e.MarginBounds.Top, genislik = e.MarginBounds.Width;

                g.DrawString("TeknikServis Pro", buyuk, Brushes.Black, x, y);
                y += buyuk.GetHeight(g) + 4;
                g.DrawString(baslik + " · " + Yardimci.Tarih(DateTime.Today), duz, Brushes.Black, x, y);
                y += duz.GetHeight(g) + 8;
                g.DrawLine(Pens.Black, x, y, x + genislik, y);
                y += 12;

                foreach (var (etiket, deger) in satirlar)
                {
                    float sol = etiket == "" ? 0 : 140;
                    var boyut = g.MeasureString(deger, duz, (int)(genislik - sol));
                    if (etiket != "") g.DrawString(etiket, kalin, Brushes.Black, x, y);
                    g.DrawString(deger, duz, Brushes.Black, new RectangleF(x + sol, y, genislik - sol, boyut.Height + 2));
                    y += boyut.Height + 8;
                }

                y += 50;
                g.DrawString("Teslim eden: ______________", duz, Brushes.Black, x, y);
                g.DrawString("Teslim alan: ______________", duz, Brushes.Black, x + genislik / 2, y);
            };

            try
            {
                using var onizleme = new PrintPreviewDialog
                {
                    Document = belge,
                    Width = 800,
                    Height = 700,
                    StartPosition = FormStartPosition.CenterParent,
                    Text = baslik
                };
                onizleme.ShowDialog();
            }
            catch (InvalidPrinterException)
            {
                MessageBox.Show("Yazıcı bulunamadı. Windows'ta bir yazıcı (ör. PDF'e yazdır) tanımlı olmalı.", baslik);
            }
        }
    }
}
