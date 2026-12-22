using System.Data;
using System.Globalization;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Gösterge paneli ve Raporlar ekranının sorguları. Para sütunları "para" özelliğiyle
    /// işaretlenir (tabloda "1.800 ₺" yazılır, CSV'ye düz sayı gider).
    /// </summary>
    public static class RaporSorgulari
    {
        private static readonly CultureInfo Turkce = Yardimci.Turkce;

        private const string Kapali = "('" + Durumlar.TeslimEdildi + "','" + Durumlar.IadeEdildi + "')";

        // ---------------- Gösterge paneli ----------------

        public static int KayitSayisi(DateTime bas, DateTime son) => Convert.ToInt32(Veritabani.Deger(
            "SELECT COUNT(*) FROM ServisKayitlari WHERE GelisTarihi >= @b AND GelisTarihi < @s", Aralik(bas, son)));

        public static decimal Ciro(DateTime bas, DateTime son) => Convert.ToDecimal(Veritabani.Deger(
            "SELECT IFNULL(SUM(Tutar), 0) FROM Odemeler WHERE OdemeTarihi >= @b AND OdemeTarihi < @s", Aralik(bas, son)));

        /// <summary>Dönemde alınan kargo ücretleri (Odemeler.Kalem = 'Kargo'); Ciro'nun içindedir, ayrı satırda gösterilir.</summary>
        public static decimal KargoCirosu(DateTime bas, DateTime son) => Convert.ToDecimal(Veritabani.Deger(
            "SELECT IFNULL(SUM(Tutar), 0) FROM Odemeler WHERE Kalem = @k AND OdemeTarihi >= @b AND OdemeTarihi < @s",
            Aralik(bas, son).Append(("@k", (object)OdemeKalemi.Kargo)).ToArray()));

        /// <summary>Teslim edilen tüm kayıtlarda gelişten teslime ortalama gün; hiç yoksa null.</summary>
        public static double? OrtalamaTamirGunu()
        {
            var sonuc = Veritabani.Deger(
                "SELECT AVG(julianday(TeslimTarihi) - julianday(GelisTarihi)) FROM ServisKayitlari " +
                "WHERE Durum = @d AND TeslimTarihi IS NOT NULL", ("@d", Durumlar.TeslimEdildi));
            return sonuc == null || sonuc == DBNull.Value ? null : Convert.ToDouble(sonuc);
        }

        public static int TeslimeHazirSayisi() => Convert.ToInt32(Veritabani.Deger(
            "SELECT COUNT(*) FROM ServisKayitlari WHERE Durum = @d", ("@d", Durumlar.TeslimeHazir)));

        public static int KritikStokSayisi() => Convert.ToInt32(Veritabani.Deger(
            "SELECT COUNT(*) FROM Parcalar WHERE KritikStok > 0 AND StokMiktari <= KritikStok"));

        /// <summary>Son 6 ayın cirosu (eskiden yeniye); ödeme olmayan ay 0 görünür.</summary>
        public static List<(string etiket, decimal deger)> SonAltiAyCiro(DateTime bugun)
        {
            var buAy = new DateTime(bugun.Year, bugun.Month, 1);
            return Enumerable.Range(0, 6)
                .Select(i => buAy.AddMonths(i - 5))
                .Select(ay => (ay.ToString("MMM", Turkce), Ciro(ay, ay.AddMonths(1))))
                .ToList();
        }

        /// <summary>Teknisyen başına açık iş, bu ay biten ve ortalama gün.</summary>
        public static DataTable TeknisyenOzeti(DateTime ayBasi) => Veritabani.Tablo(
            "SELECT k.AdSoyad AS Teknisyen, " +
            "SUM(CASE WHEN s.ServisID IS NOT NULL AND s.Durum NOT IN " + Kapali + " THEN 1 ELSE 0 END) AS Acik, " +
            "SUM(CASE WHEN s.Durum = @d AND s.TeslimTarihi >= @b AND s.TeslimTarihi < @s THEN 1 ELSE 0 END) AS Biten, " +
            "AVG(CASE WHEN s.Durum = @d THEN julianday(s.TeslimTarihi) - julianday(s.GelisTarihi) END) AS OrtGun " +
            "FROM Kullanicilar k LEFT JOIN ServisKayitlari s ON s.TeknisyenID = k.KullaniciID " +
            "WHERE k.Rol = 'Teknisyen' AND (k.AktifMi = 1 OR s.ServisID IS NOT NULL) " +
            "GROUP BY k.KullaniciID ORDER BY Acik DESC, k.AdSoyad",
            ("@d", Durumlar.TeslimEdildi), ("@b", Metin(ayBasi)), ("@s", Metin(ayBasi.AddMonths(1))));

        /// <summary>En çok kayıt gelen markalar: ilk n marka ve payı.</summary>
        public static List<(string marka, int kayit, int pay)> MarkaOzeti(int adet)
        {
            var tablo = Veritabani.Tablo(
                "SELECT m.Marka, COUNT(*) AS Kayit FROM ServisKayitlari s " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Modeller m ON m.ModelID = c.ModelID " +
                "GROUP BY m.Marka ORDER BY Kayit DESC, m.Marka");
            int toplam = tablo.Rows.Cast<DataRow>().Sum(r => Convert.ToInt32(r["Kayit"]));
            return tablo.Rows.Cast<DataRow>().Take(adet)
                .Select(r => ((string)r["Marka"], Convert.ToInt32(r["Kayit"]), Yuzde(Convert.ToInt32(r["Kayit"]), toplam)))
                .ToList();
        }

        // ---------------- Raporlar (başlangıç ve bitiş günleri dahil) ----------------

        public static DataTable AylikKayitCiro(DateTime bas, DateTime bitis)
        {
            DateTime ilk = bas.Date, son = bitis.Date.AddDays(1);
            var t = new DataTable();
            t.Columns.Add("Ay", typeof(string));
            t.Columns.Add("Kayıt", typeof(int));
            t.Columns.Add("Teslim edilen", typeof(int));
            t.Columns.Add("İade", typeof(int));
            ParaSutunu(t, "Servis (₺)");
            ParaSutunu(t, "Kargo (₺)"); // kargo ücreti ayrı satır
            ParaSutunu(t, "Ciro (₺)");

            // Ay ay ayrı sorgu yerine tablo başına tek gruplu sorgu; uzun aralıkta da hızlı
            var kayitlar = AyaGore("GelisTarihi", "COUNT(*)", "ServisKayitlari", ilk, son);
            var teslimler = AyaGore("TeslimTarihi", "COUNT(*)", "ServisKayitlari WHERE Durum = '" + Durumlar.TeslimEdildi + "'", ilk, son);
            var iadeler = AyaGore("TeslimTarihi", "COUNT(*)", "ServisKayitlari WHERE Durum = '" + Durumlar.IadeEdildi + "'", ilk, son);
            var cirolar = AyaGore("OdemeTarihi", "SUM(Tutar)", "Odemeler", ilk, son);
            var kargolar = AyaGore("OdemeTarihi", "SUM(Tutar)", "Odemeler WHERE Kalem = '" + OdemeKalemi.Kargo + "'", ilk, son);

            int kayit = 0, teslim = 0, iade = 0;
            decimal ciro = 0, kargo = 0;
            for (var ay = new DateTime(ilk.Year, ilk.Month, 1); ay < son; ay = ay.AddMonths(1))
            {
                string anahtar = ay.ToString("yyyy-MM", CultureInfo.InvariantCulture);
                int k = (int)kayitlar.GetValueOrDefault(anahtar);
                int te = (int)teslimler.GetValueOrDefault(anahtar);
                int ia = (int)iadeler.GetValueOrDefault(anahtar);
                decimal c = cirolar.GetValueOrDefault(anahtar), kg = kargolar.GetValueOrDefault(anahtar);
                t.Rows.Add(ay.ToString("MMMM yyyy", Turkce), k, te, ia, c - kg, kg, c);
                kayit += k; teslim += te; iade += ia; ciro += c; kargo += kg;
            }
            t.Rows.Add("TOPLAM", kayit, teslim, iade, ciro - kargo, kargo, ciro);
            return t;
        }

        public static DataTable TeknisyenPerformansi(DateTime bas, DateTime bitis)
        {
            var t = new DataTable();
            t.Columns.Add("Teknisyen", typeof(string));
            t.Columns.Add("Gelen iş", typeof(int));
            t.Columns.Add("Açık iş (şu an)", typeof(int));
            t.Columns.Add("Teslim edilen", typeof(int));
            t.Columns.Add("Ort. süre (gün)", typeof(double));
            ParaSutunu(t, "Ciro (₺)");

            var sonuc = Veritabani.Tablo(
                "SELECT k.AdSoyad, " +
                "SUM(CASE WHEN s.GelisTarihi >= @b AND s.GelisTarihi < @s THEN 1 ELSE 0 END) AS Gelen, " +
                "SUM(CASE WHEN s.ServisID IS NOT NULL AND s.Durum NOT IN " + Kapali + " THEN 1 ELSE 0 END) AS Acik, " +
                "SUM(CASE WHEN s.Durum = @d AND s.TeslimTarihi >= @b AND s.TeslimTarihi < @s THEN 1 ELSE 0 END) AS Biten, " +
                "AVG(CASE WHEN s.Durum = @d AND s.TeslimTarihi >= @b AND s.TeslimTarihi < @s " +
                "         THEN julianday(s.TeslimTarihi) - julianday(s.GelisTarihi) END) AS OrtGun, " +
                // Kargo ücreti teknisyenin işi değildir; teknisyen cirosuna yalnız servis kalemi girer
                "(SELECT IFNULL(SUM(o.Tutar), 0) FROM Odemeler o JOIN ServisKayitlari x ON x.ServisID = o.ServisID " +
                "  WHERE x.TeknisyenID = k.KullaniciID AND o.Kalem = 'Servis' AND o.OdemeTarihi >= @b AND o.OdemeTarihi < @s) AS Ciro " +
                "FROM Kullanicilar k LEFT JOIN ServisKayitlari s ON s.TeknisyenID = k.KullaniciID " +
                "WHERE k.Rol = 'Teknisyen' OR s.ServisID IS NOT NULL " +
                "GROUP BY k.KullaniciID ORDER BY Biten DESC, Gelen DESC, k.AdSoyad",
                ("@d", Durumlar.TeslimEdildi), ("@b", Metin(bas.Date)), ("@s", Metin(bitis.Date.AddDays(1))));

            foreach (DataRow r in sonuc.Rows)
                t.Rows.Add(r["AdSoyad"], Convert.ToInt32(r["Gelen"]), Convert.ToInt32(r["Acik"]), Convert.ToInt32(r["Biten"]),
                           r["OrtGun"] == DBNull.Value ? DBNull.Value : (object)Math.Round(Convert.ToDouble(r["OrtGun"]), 1),
                           Convert.ToDecimal(r["Ciro"]));
            return t;
        }

        public static DataTable MarkaTurDagilimi(DateTime bas, DateTime bitis)
        {
            var t = new DataTable();
            t.Columns.Add("Tür", typeof(string));
            t.Columns.Add("Marka", typeof(string));
            t.Columns.Add("Kayıt", typeof(int));
            t.Columns.Add("Pay", typeof(string));

            var sonuc = Veritabani.Tablo(
                "SELECT tr.TurAdi || '' AS TurAdi, m.Marka, COUNT(*) AS Kayit FROM ServisKayitlari s " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Modeller m ON m.ModelID = c.ModelID " +
                "JOIN CihazTurleri tr ON tr.TurID = m.TurID " +
                "WHERE s.GelisTarihi >= @b AND s.GelisTarihi < @s " +
                "GROUP BY tr.TurID, m.Marka ORDER BY Kayit DESC, tr.TurAdi, m.Marka",
                Aralik(bas.Date, bitis.Date.AddDays(1)));
            int toplam = sonuc.Rows.Cast<DataRow>().Sum(r => Convert.ToInt32(r["Kayit"]));
            foreach (DataRow r in sonuc.Rows)
                t.Rows.Add(r["TurAdi"], r["Marka"], Convert.ToInt32(r["Kayit"]), "%" + Yuzde(Convert.ToInt32(r["Kayit"]), toplam));
            return t;
        }

        /// <summary>"Verildi" durumundaki talepler = kullanılan parçalar. Tutar, parçanın verildiği andaki fiyatladır.</summary>
        public static DataTable ParcaKullanimi(DateTime bas, DateTime bitis)
        {
            var t = new DataTable();
            t.Columns.Add("Parça", typeof(string));
            t.Columns.Add("Tür", typeof(string));
            t.Columns.Add("Kullanılan adet", typeof(int));
            ParaSutunu(t, "Satış tutarı (₺)");
            ParaSutunu(t, "Alış tutarı (₺)");
            t.Columns.Add("Kalan stok", typeof(int));

            var sonuc = Veritabani.Tablo(
                "SELECT p.ParcaAdi, tr.TurAdi || '' AS TurAdi, SUM(pt.Adet) AS Adet, SUM(pt.Adet * pt.BirimSatis) AS Satis, " +
                "SUM(pt.Adet * pt.BirimAlis) AS Alis, p.StokMiktari FROM ParcaTalepleri pt " +
                "JOIN Parcalar p ON p.ParcaID = pt.ParcaID JOIN CihazTurleri tr ON tr.TurID = p.TurID " +
                "WHERE pt.Durum = 'Verildi' AND pt.SonucTarihi >= @b AND pt.SonucTarihi < @s " +
                "GROUP BY p.ParcaID ORDER BY Adet DESC, p.ParcaAdi",
                Aralik(bas.Date, bitis.Date.AddDays(1)));
            foreach (DataRow r in sonuc.Rows)
                t.Rows.Add(r["ParcaAdi"], r["TurAdi"], Convert.ToInt32(r["Adet"]), Convert.ToDecimal(r["Satis"]),
                           Convert.ToDecimal(r["Alis"]), Convert.ToInt32(r["StokMiktari"]));
            return t;
        }

        // ---------------- Yardımcılar ----------------

        // [bas, son) aralığında ay ("2026-12") → değer; kaynak, tablo adı ve varsa WHERE koşuludur
        private static Dictionary<string, decimal> AyaGore(string tarih, string deger, string kaynak, DateTime bas, DateTime son) =>
            Veritabani.Tablo($"SELECT substr({tarih}, 1, 7) AS Ay, {deger} AS Deger FROM {kaynak} " +
                             $"{(kaynak.Contains("WHERE") ? "AND" : "WHERE")} {tarih} >= @b AND {tarih} < @s GROUP BY Ay", Aralik(bas, son))
                .Rows.Cast<DataRow>().ToDictionary(r => (string)r["Ay"], r => Convert.ToDecimal(r["Deger"]));

        private static void ParaSutunu(DataTable t, string ad) =>
            t.Columns.Add(ad, typeof(decimal)).ExtendedProperties["para"] = true;

        private static int Yuzde(int parca, int toplam) =>
            toplam == 0 ? 0 : (int)Math.Round(100.0 * parca / toplam, MidpointRounding.AwayFromZero);

        private static string Metin(DateTime t) => t.ToString(Veritabani.TarihBicimi, CultureInfo.InvariantCulture);

        // [bas, son) aralığı
        private static (string, object)[] Aralik(DateTime bas, DateTime son) =>
            new (string, object)[] { ("@b", Metin(bas)), ("@s", Metin(son)) };
    }
}
