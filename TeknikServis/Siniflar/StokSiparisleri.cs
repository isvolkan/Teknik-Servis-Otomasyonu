using System.Data;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Deponun teknisyen talebi olmadan stok için verdiği siparişler. Stok yalnız sipariş gelince artar;
    /// servis kaydı, talep, not ve bildirim hiç değişmez.
    /// </summary>
    public static class StokSiparisleri
    {
        public const int EnCokAdet = 100;

        public static void Ver(int parcaId, int adet, string tedarikci) => Yazma.Islem((b, t) =>
        {
            ServisIslemleri.RolKontrol(Rol.Depo);
            if (adet is < 1 or > EnCokAdet) throw new InvalidOperationException($"Sipariş adedi 1 ile {EnCokAdet} arasında olmalıdır.");
            tedarikci = GirdiDenetimi.Zorunlu("Tedarikçi adı", tedarikci, GirdiDenetimi.AdSiniri, "Tedarikçi adı boş olamaz.");
            using var k = Veritabani.KomutHazirla(b,
                "INSERT INTO StokSiparisleri (ParcaID, Adet, Tedarikci, SiparisVerenID, Durum, SiparisTarihi) " +
                "SELECT ParcaID, @a, @td, @k, @d, @z FROM Parcalar WHERE ParcaID = @p",
                new (string, object)[] { ("@p", parcaId), ("@a", adet), ("@td", tedarikci), ("@k", Oturum.Id),
                                         ("@d", StokSiparisDurumu.SiparisEdildi), ("@z", Yardimci.VeritabaniTarihi(DateTime.Now)) }, t);
            if (k.ExecuteNonQuery() == 0) throw new InvalidOperationException("Parça bulunamadı; ekranı yenileyin.");
        });

        /// <summary>Sipariş geldi: parça sipariş adedi kadar stoğa girer.</summary>
        public static void Geldi(int siparisId) => Yazma.Islem((b, t) =>
        {
            Kapat(b, t, siparisId, StokSiparisDurumu.Geldi);
            using var k = Veritabani.KomutHazirla(b,
                "UPDATE Parcalar SET StokMiktari = StokMiktari + (SELECT Adet FROM StokSiparisleri WHERE SiparisID = @id) " +
                "WHERE ParcaID = (SELECT ParcaID FROM StokSiparisleri WHERE SiparisID = @id)",
                new (string, object)[] { ("@id", siparisId) }, t);
            k.ExecuteNonQuery();
        });

        public static void IptalEt(int siparisId) => Yazma.Islem((b, t) => Kapat(b, t, siparisId, StokSiparisDurumu.Iptal));

        // Yalnız açık sipariş kapanır; ikinci Geldi ya da Geldi'den sonra İptal burada reddedilir
        private static void Kapat(SqliteConnection b, SqliteTransaction t, int siparisId, string durum)
        {
            ServisIslemleri.RolKontrol(Rol.Depo);
            using var oku = Veritabani.KomutHazirla(b, "SELECT Durum FROM StokSiparisleri WHERE SiparisID = @id",
                new (string, object)[] { ("@id", siparisId) }, t);
            string simdiki = oku.ExecuteScalar() as string ?? throw new InvalidOperationException("Stok siparişi bulunamadı; ekranı yenileyin.");
            if (simdiki != StokSiparisDurumu.SiparisEdildi)
                throw new InvalidOperationException($"Bu stok siparişi zaten kapanmış (durumu: {simdiki}); ekranı yenileyin.");
            using var yaz = Veritabani.KomutHazirla(b, "UPDATE StokSiparisleri SET Durum = @d, SonucTarihi = @z WHERE SiparisID = @id",
                new (string, object)[] { ("@d", durum), ("@z", Yardimci.VeritabaniTarihi(DateTime.Now)), ("@id", siparisId) }, t);
            yaz.ExecuteNonQuery();
        }

        /// <summary>Açık stok siparişi olan parçalar ve yoldaki toplam adetleri.</summary>
        public static Dictionary<int, int> Yoldakiler() =>
            Veritabani.Tablo("SELECT ParcaID, SUM(Adet) AS Adet FROM StokSiparisleri WHERE Durum = @d GROUP BY ParcaID",
                             ("@d", StokSiparisDurumu.SiparisEdildi))
                .Rows.Cast<DataRow>().ToDictionary(r => Convert.ToInt32(r["ParcaID"]), r => Convert.ToInt32(r["Adet"]));

        public static int YoldaAdet(int parcaId) => Yoldakiler().GetValueOrDefault(parcaId);

        /// <summary>Stoğu, yoldakilerle birlikte kritik eşiğin bir üstüne çıkaran adet; en az 1, en çok EnCokAdet.</summary>
        public static int OnerilenAdet(int stok, int kritik, int yolda) => Math.Clamp(kritik + 1 - stok - yolda, 1, EnCokAdet);

        public static DataTable Aciklar() => Veritabani.Tablo(
            "SELECT y.SiparisID, p.ParcaAdi, IFNULL(m.Marka || ' ' || m.ModelAdi, 'Genel') AS Cihaz, y.Adet, y.Tedarikci, y.SiparisTarihi " +
            "FROM StokSiparisleri y " +
            "JOIN Parcalar p ON p.ParcaID = y.ParcaID " +
            "LEFT JOIN Modeller m ON m.ModelID = p.UyumluModelID " +
            "WHERE y.Durum = @d ORDER BY y.SiparisTarihi, y.SiparisID", ("@d", StokSiparisDurumu.SiparisEdildi));
    }
}
