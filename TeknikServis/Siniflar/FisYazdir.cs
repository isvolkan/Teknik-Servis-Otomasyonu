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
            KabulKargoSatiri(satirlar, servisId);
            satirlar.Add(("Arıza", Metin(r["ArizaTanimi"])));
            satirlar.Add(("Aksesuarlar", Metin(r["Aksesuarlar"])));
            satirlar.Add(("Görünür hasar", Metin(r["GorunurHasar"])));
            satirlar.Add(("Garanti", KabulGarantiMetni(r)));
            satirlar.Add(("", "Cihazınızın durumunu fiş no ve telefonunuzla sorgulayabilirsiniz."));
            return satirlar;
        }

        private static string KabulGarantiMetni(System.Data.DataRow r)
        {
            if (Convert.ToInt64(r["GarantiKapsaminda"]) == 1)
                return GarantiIslemleri.EkIsTutari(Convert.ToInt64(r["ServisID"])) > 0
                    ? "Garanti kapsamında, ücret alınmaz. Yalnız onayladığınız ek iş ücretlidir." : "Garanti kapsamında, ücret alınmaz.";
            return (r["GarantiDurumu"] as string) switch
            {
                GarantiDurumu.Aday when Convert.ToInt64(r["IadeMi"]) == 1 => "Garanti başvurusu alındı, cihaz onarılmadan iade edildi. Ücret alınmaz.",
                GarantiDurumu.Aday => "Garanti incelemesi yapılacak. Kapsamda bulunursa ücret alınmaz; " +
                                      "garanti dışı bulunup teklif reddedilirse inceleme ücreti alınmaz.",
                GarantiDurumu.Disi => GarantiIslemleri.MusteriMetni(GarantiDurumu.Disi, r["GarantiSebebi"] as string) +
                                      ". Teklif reddedilirse inceleme ücreti alınmaz.",
                _ => $"Teslimden sonra {KabulIslemleri.Ayar("GarantiGun", 90)} gün onarım garantisi verilir. " +
                     $"Teklif reddedilirse {Yardimci.Para(KabulIslemleri.Ayar("IncelemeUcreti", 250))} inceleme ücreti alınır."
            };
        }

        /// <summary>Teslim fişinin (başlık, değer) satırları.</summary>
        public static List<(string, string)> TeslimSatirlari(int servisId)
        {
            var r = Kayit(servisId);
            var hesap = KabulIslemleri.Hesapla(servisId);
            var satirlar = Ortak(r);
            if (r["TeslimTarihi"] != DBNull.Value)
                satirlar.Add(("Teslim tarihi", Yardimci.Tarih(KabulIslemleri.TarihOku(r["TeslimTarihi"]))));
            if (hesap.Garantide) satirlar.Add(("Arıza", Metin(r["ArizaTanimi"])));
            satirlar.Add(("Yapılan iş", hesap.Aciklama));
            if (hesap.IadeMi)
            {
                string neden = ServisIslemleri.IadeNedeni(servisId);
                satirlar.Add(("İade nedeni", char.ToUpper(neden[0], Yardimci.Turkce) + neden[1..]));
            }

            var parcalar = Veritabani.Tablo(
                "SELECT p.ParcaAdi || ' × ' || t.Adet AS Parca FROM ParcaTalepleri t JOIN Parcalar p ON p.ParcaID = t.ParcaID " +
                "WHERE t.ServisID = @s AND t.Durum = 'Verildi'", ("@s", servisId));
            satirlar.Add(("Parçalar", parcalar.Rows.Count == 0
                ? "-" : string.Join(", ", parcalar.Rows.Cast<System.Data.DataRow>().Select(p => Metin(p[0])))));

            decimal tutar = r["Ucret"] == DBNull.Value ? hesap.Tutar : Convert.ToDecimal(r["Ucret"]);
            satirlar.Add(("Tutar", Yardimci.Para(tutar)));
            TeslimKargoSatirlari(satirlar, servisId, tutar);
            satirlar.Add(("Ödeme türü", Veritabani.Deger(
                "SELECT OdemeTuru FROM Odemeler WHERE ServisID = @s ORDER BY OdemeID DESC LIMIT 1", ("@s", servisId)) as string ?? "-"));
            satirlar.Add(("Garanti bitişi", r["GarantiBitis"] == DBNull.Value
                ? OncekiGarantiMetni(r) ?? "Garanti verilmez" : Yardimci.Tarih(KabulIslemleri.TarihOku(r["GarantiBitis"]))));
            return satirlar;
        }

        // Garanti başvurusu onarılmadan iade edilirse önceki onarımın garantisi olduğu gibi sürer (farklı arızada da)
        private static string OncekiGarantiMetni(System.Data.DataRow r)
        {
            if (r["OncekiServisID"] == DBNull.Value) return null;
            if (r["GarantiDurumu"] as string == GarantiDurumu.Disi && r["GarantiSebebi"] as string != GarantiIslemleri.FarkliAriza) return null;
            var onceki = GarantiIslemleri.Kayit(Convert.ToInt64(r["OncekiServisID"]));
            // Fiş sonradan yeniden basılınca da aynı kalsın diye bugüne değil teslim gününe bakılır
            DateTime teslim = r["TeslimTarihi"] == DBNull.Value ? DateTime.Today : KabulIslemleri.TarihOku(r["TeslimTarihi"]);
            return onceki?.Bitis.Date > teslim.Date ? $"{Yardimci.Tarih(onceki.Bitis)} (önceki onarımın garantisi)" : null;
        }

        #region Kargo satırları
        // Kabul fişi: "Kargoyla geldi · Yurtiçi · takip no …" ya da "Elden geldi"
        private static void KabulKargoSatiri(List<(string, string)> satirlar, int servisId) =>
            satirlar.Add(("Geliş şekli", KargoIslemleri.GelisMetni(KargoIslemleri.Oku(servisId))));

        // Teslim fişi: kargolu dönüşte firma / takip no, adres, kargo ücreti ve genel toplam
        private static void TeslimKargoSatirlari(List<(string, string)> satirlar, int servisId, decimal tutar)
        {
            var k = KargoIslemleri.Oku(servisId);
            if (k.DonusSekli != DonusSekli.Kargo)
            {
                satirlar.Add(("Teslim şekli", "Elden"));
                return;
            }
            satirlar.Add(("Teslim şekli", KargoIslemleri.DonusSatiri(k) ?? "Kargo · " + k.DonusFirma));
            satirlar.Add(("Gönderim adresi", Metin(k.DonusAdres)));
            // Geri dönüp yeniden gönderildiyse alınan tüm kargo ödemeleri
            decimal kargo = KargoIslemleri.OdenenKargo(servisId);
            satirlar.Add(("Kargo ücreti", kargo == 0 ? "Ücretsiz" : Yardimci.Para(kargo)));
            satirlar.Add(("Genel toplam", Yardimci.Para(tutar + kargo)));
        }
        #endregion

        /// <summary>Fişi hazırlayıp gösterir; kayıt yoksa uyarır.</summary>
        private static void Ac(string baslik, Func<List<(string, string)>> satirlar)
        {
            try
            {
                Goster(baslik, satirlar());
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(HataBildirimi.Cevir(ex), baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static System.Data.DataRow Kayit(int servisId)
        {
            var t = Veritabani.Tablo(
            "SELECT s.ServisID, s.IadeMi, s.OncekiServisID, s.FisNo || '' AS Fis, s.GelisTarihi, s.TeslimTarihi, s.ArizaTanimi, s.Aksesuarlar, s.GorunurHasar, " +
            "s.GarantiKapsaminda, s.GarantiDurumu, s.GarantiSebebi, s.GarantiBitis, s.Ucret, m.MusteriID, m.AdSoyad, m.Telefon, mo.Marka || ' ' || mo.ModelAdi AS Cihaz, c.SeriNo " +
            "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
            "JOIN Modeller mo ON mo.ModelID = c.ModelID WHERE s.ServisID = @s", ("@s", servisId));
            // Müşteri yalnız kendi kaydının, hızlı sorgu yalnız sorgulanan kaydın fişini görür; oturum yoksa hiçbiri açılmaz
            if (t.Rows.Count == 0 || !Oturum.PersonelMi &&
                (Oturum.HizliSorguMu ? Oturum.HizliSorguServisID != servisId : Convert.ToInt64(t.Rows[0]["MusteriID"]) != Oturum.Id))
                throw new InvalidOperationException("Servis kaydı bulunamadı.");
            return t.Rows[0];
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
            using var belge = new FisBelgesi(baslik, satirlar);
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
