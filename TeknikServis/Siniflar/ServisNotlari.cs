using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>Personel notu. AliciRol null ise not herkese yazılmıştır. Müşteriye hiç gösterilmez.</summary>
    public record ServisNotu(long NotId, long ServisId, long YazanId, string YazanAd, Rol? AliciRol,
                             string Tur, string Metin, DateTime Tarih, bool Okundu, Rol YazanRol);

    /// <summary>ServisNotlari tablosu: personel arası iç yazışma, gerekçe ve düzeltme kayıtları.</summary>
    public static class ServisNotlari
    {
        /// <summary>
        /// Not ekler ve NotID döndürür. Başka bir işlemle aynı transaction'da yazmak için <paramref name="islem"/> verilir.
        /// </summary>
        public static long Ekle(long servisId, long yazanId, string tur, string metin, Rol? aliciRol = null,
                                SqliteTransaction islem = null)
        {
            if (!NotTuru.Hepsi.Contains(tur))
                throw new InvalidOperationException($"Geçersiz not türü: {tur}");
            if (aliciRol == Rol.Musteri)
                throw new InvalidOperationException("Personel notu müşteriye yazılamaz.");
            metin = GirdiDenetimi.Temizle(metin);
            if (metin.Length == 0)
                throw new InvalidOperationException("Not metni boş olamaz.");
            if (!Oturum.PersonelMi || yazanId != Oturum.Id)
                throw new InvalidOperationException("Not yalnız kendi adınıza yazılabilir.");

            using var kendi = islem == null ? Veritabani.Baglanti() : null;
            using var kendiIslem = kendi == null ? null : Yazma.Baslat(kendi);
            islem ??= kendiIslem;
            using var komut = islem.Connection.CreateCommand();
            komut.Transaction = islem;
            komut.CommandText = "INSERT INTO ServisNotlari (ServisID, YazanID, AliciRol, Tur, Metin, Tarih, Okundu) " +
                                "VALUES (@s, @y, @a, @t, @m, @z, 0); SELECT last_insert_rowid();";
            komut.Parameters.AddWithValue("@s", servisId);
            komut.Parameters.AddWithValue("@y", yazanId);
            komut.Parameters.AddWithValue("@a", (object)aliciRol?.ToString() ?? DBNull.Value);
            komut.Parameters.AddWithValue("@t", tur);
            komut.Parameters.AddWithValue("@m", metin);
            komut.Parameters.AddWithValue("@z", Yardimci.VeritabaniTarihi(DateTime.Now));
            long id = (long)komut.ExecuteScalar();
            kendiIslem?.Commit();
            return id;
        }

        /// <summary>Kaydın notları, eskiden yeniye.</summary>
        public static List<ServisNotu> Listele(long servisId)
        {
            var tablo = Veritabani.Tablo(
                "SELECT n.NotID, n.ServisID, n.YazanID, u.AdSoyad, u.Rol, n.AliciRol, n.Tur, n.Metin, n.Tarih, n.Okundu " +
                "FROM ServisNotlari n JOIN Kullanicilar u ON u.KullaniciID = n.YazanID " +
                "WHERE n.ServisID = @s ORDER BY n.Tarih, n.NotID", ("@s", servisId));
            return tablo.Rows.Cast<DataRow>().Select(r => new ServisNotu(
                Convert.ToInt64(r["NotID"]), Convert.ToInt64(r["ServisID"]), Convert.ToInt64(r["YazanID"]),
                (string)r["AdSoyad"],
                r["AliciRol"] is string rol ? Enum.Parse<Rol>(rol) : null,
                (string)r["Tur"], (string)r["Metin"],
                DateTime.ParseExact((string)r["Tarih"], Veritabani.TarihBicimi, CultureInfo.InvariantCulture),
                Convert.ToInt64(r["Okundu"]) == 1, Enum.Parse<Rol>((string)r["Rol"]))).ToList();
        }

        /// <summary>Bu role yazılmış okunmamış notları okundu yapar, etkilenen not sayısını döndürür.</summary>
        public static int OkunduYap(long servisId, Rol rol)
        {
            if (!Oturum.PersonelMi || rol != Oturum.Rol)
                throw new InvalidOperationException("Yalnız kendi rolünüze yazılan notlar okundu yapılabilir.");
            return Yazma.Calistir("UPDATE ServisNotlari SET Okundu = 1 WHERE ServisID = @s AND AliciRol = @r AND Okundu = 0",
                                  ("@s", servisId), ("@r", rol.ToString()));
        }
    }
}
