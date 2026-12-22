using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>Üye ol ekranında yazılanlar. Fiş no, e-posta ve adres boş olabilir.</summary>
    public record UyelikBilgisi(string AdSoyad, string Telefon, string KullaniciAdi, string Sifre, string SifreTekrar,
                                string FisNo = "", string Eposta = "", string Adres = "");

    /// <summary>
    /// Aynı müşterinin iki kez kayıtlı kalmaması için tek kural: fiş no + telefon + ad soyad üçü de tutarsa aynı kişidir.
    /// Biri tutmazsa ya da kayıt başka bir üyeninse hiçbir şey yazılmaz; hangisinin yanlış olduğu söylenmez.
    /// </summary>
    public static class UyelikIslemleri
    {
        public const string KayitYok = "Kayıt bulunamadı";

        /// <summary>
        /// Üyelik açar; hata varsa iletisini, yoksa null döndürür. Fiş no yazılmışsa yeni müşteri açılmaz, hesap fişin
        /// müşterisine eklenir. Oturum gerekmez.
        /// </summary>
        public static string UyeOl(UyelikBilgisi u)
        {
            string hata = GirdiDenetimi.UyeHatasi(u.AdSoyad, u.Telefon, u.KullaniciAdi, u.Sifre, u.SifreTekrar)
                ?? GirdiDenetimi.EpostaHatasi(u.Eposta)
                ?? GirdiDenetimi.UzunlukHatasi("Adres", u.Adres, GirdiDenetimi.AdresSiniri);
            if (hata != null) return hata;

            var hesap = new (string, object)[]
            {
                ("@ad", GirdiDenetimi.Temizle(u.AdSoyad)), ("@tel", GirdiDenetimi.Temizle(u.Telefon)),
                ("@ka", GirdiDenetimi.Temizle(u.KullaniciAdi)), ("@s", Guvenlik.Ozet(u.Sifre)),
                ("@e", GirdiDenetimi.BosIseNull(u.Eposta)), ("@a", GirdiDenetimi.BosIseNull(u.Adres)),
                ("@t", Yardimci.VeritabaniTarihi(DateTime.Now))
            };
            using var b = Veritabani.Baglanti();
            using var t = b.BeginTransaction();
            // Yazma sırası alındı: denetimden sonra başka pencere aynı adı almış olabilir
            if (GirdiDenetimi.KullaniciAdiAlindi("Musteriler", u.KullaniciAdi)) return "Bu kullanıcı adı alınmış.";
            if (GirdiDenetimi.Bos(u.FisNo))
            {
                Komut(b, t, "INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres, KullaniciAdi, SifreHash, TemaKoyu, KayitTarihi) " +
                            "VALUES (@ad, @tel, @e, @a, @ka, @s, 0, @t)", hesap);
            }
            else
            {
                if (FisinMusterisi(b, t, u.FisNo, u.Telefon, u.AdSoyad) is not { UyeMi: false } kayit) return KayitYok;
                Komut(b, t, "UPDATE Musteriler SET KullaniciAdi = @ka, SifreHash = @s WHERE MusteriID = @m",
                      hesap.Append(("@m", kayit.Id)).ToArray());
                BoslariTamamla(b, t, kayit.Id, u.Eposta, u.Adres);
            }
            t.Commit();
            return null;
        }

        /// <summary>
        /// Oturumdaki üyenin eski kaydını hesabıyla birleştirir: bütün cihazlar geçer, boş e-posta ve adres tamamlanır,
        /// eski müşteri silinir. Fiş zaten bu hesaptaysa bir şey değişmez ve true döner.
        /// </summary>
        public static bool FisimiEkle(string fisNo, string telefon)
        {
            if (Oturum.Rol != Rol.Musteri || Oturum.HizliSorguMu) return false;
            bool eklendi = false;
            Yazma.Islem((b, t) =>
            {
                long uye = Oturum.Id;
                string ad = Satirlar(b, t, "SELECT AdSoyad FROM Musteriler WHERE MusteriID = @m", ("@m", uye))
                    .Select(r => (string)r["AdSoyad"]).FirstOrDefault();
                if (FisinMusterisi(b, t, fisNo, telefon, ad) is not { } eski) return;
                eklendi = eski.Id == uye || !eski.UyeMi;
                if (!eklendi || eski.Id == uye) return;

                Komut(b, t, "UPDATE Cihazlar SET MusteriID = @m WHERE MusteriID = @e", ("@m", uye), ("@e", eski.Id));
                BoslariTamamla(b, t, uye, eski.Eposta, eski.Adres);
                Komut(b, t, "DELETE FROM Musteriler WHERE MusteriID = @e", ("@e", eski.Id));
            });
            return eklendi;
        }

        private sealed record FisMusterisi(long Id, bool UyeMi, string Eposta, string Adres);

        private static FisMusterisi FisinMusterisi(SqliteConnection b, SqliteTransaction t, string fisNo, string telefon, string adSoyad)
        {
            string tel = Numara(telefon), ad = AdAnahtari(adSoyad);
            if (GirdiDenetimi.Bos(fisNo) || GirdiDenetimi.TelefonHatasi(telefon) != null || ad.Length == 0) return null;
            return Satirlar(b, t, "SELECT m.MusteriID, m.AdSoyad, m.Telefon, m.KullaniciAdi, m.Eposta, m.Adres FROM ServisKayitlari s " +
                                  "JOIN Cihazlar c ON c.CihazID = s.CihazID JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                                  "WHERE UPPER(TRIM(s.FisNo)) = @f", ("@f", GirdiDenetimi.Temizle(fisNo).ToUpperInvariant()))
                .Where(r => Numara(r["Telefon"] as string) == tel && TrArama.Ayni(AdAnahtari(r["AdSoyad"] as string), ad))
                .Select(r => new FisMusterisi((long)r["MusteriID"], r["KullaniciAdi"] is string, r["Eposta"] as string, r["Adres"] as string))
                .FirstOrDefault();
        }

        // Baştaki 0 ve Türkiye kodu (90, 0090) atılır; başka ülke kodu numaranın parçasıdır
        private static string Numara(string telefon) =>
            Regex.Replace(string.Concat((telefon ?? "").Where(char.IsAsciiDigit)), @"^0*(90)?0*(?=\d{10}$)", "");

        // Fazla boşluk ve aynı harfin iki ayrı Unicode yazımı ad farkı sayılmaz; harf farkını TrArama.Ayni eşitler
        private static string AdAnahtari(string ad) =>
            string.Join(' ', GirdiDenetimi.Temizle(ad).Normalize().Replace("\u0307", "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries));

        private static void BoslariTamamla(SqliteConnection b, SqliteTransaction t, long musteriId, string eposta, string adres) =>
            Komut(b, t, "UPDATE Musteriler SET Eposta = CASE WHEN IFNULL(TRIM(Eposta), '') = '' THEN @e ELSE Eposta END, " +
                        "Adres = CASE WHEN IFNULL(TRIM(Adres), '') = '' THEN @a ELSE Adres END WHERE MusteriID = @m",
                  ("@e", GirdiDenetimi.BosIseNull(eposta)), ("@a", GirdiDenetimi.BosIseNull(adres)), ("@m", musteriId));

        private static void Komut(SqliteConnection b, SqliteTransaction t, string sql, params (string ad, object deger)[] p)
        {
            using var k = Veritabani.KomutHazirla(b, sql, p, t);
            k.ExecuteNonQuery();
        }

        private static List<DataRow> Satirlar(SqliteConnection b, SqliteTransaction t, string sql, params (string ad, object deger)[] p)
        {
            using var k = Veritabani.KomutHazirla(b, sql, p, t);
            using var o = k.ExecuteReader();
            var kume = new DataSet { EnforceConstraints = false };
            var tablo = kume.Tables.Add();
            tablo.Load(o);
            return tablo.Rows.Cast<DataRow>().ToList();
        }
    }
}
