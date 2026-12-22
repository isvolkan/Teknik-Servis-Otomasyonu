using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>Programa giren kişinin rolü. Yok: oturum açık değil. Sıra değişmez, personel formu ilk dördünü sırayla kullanır.</summary>
    public enum Rol { Kabul, Teknisyen, Depo, Mudur, Musteri, Yok }

    /// <summary>
    /// O an programı kullanan kişi. Personel girişinde Kullanicilar, üye girişinde Musteriler tablosundan dolar.
    /// Hızlı sorguda kimse giriş yapmaz; yalnız tek bir ServisID görülebilir.
    /// </summary>
    public static class Oturum
    {
        public static int Id { get; private set; }
        public static string Ad { get; private set; } = "";
        public static Rol Rol { get; private set; } = Rol.Yok;
        public static bool KoyuTema { get; set; }

        /// <summary>Hızlı sorgu modundaysa görülebilecek tek servis kaydı; değilse null.</summary>
        public static int? HizliSorguServisID { get; private set; }

        public static bool HizliSorguMu => HizliSorguServisID.HasValue;
        public static bool PersonelMi => Rol is not (Rol.Musteri or Rol.Yok);

        public static void PersonelGirisi(int kullaniciId, string ad, Rol rol, bool koyuTema)
        {
            Id = kullaniciId; Ad = ad; Rol = rol; KoyuTema = koyuTema;
            HizliSorguServisID = null;
        }

        public static void MusteriGirisi(int musteriId, string ad, bool koyuTema)
        {
            Id = musteriId; Ad = ad; Rol = Rol.Musteri; KoyuTema = koyuTema;
            HizliSorguServisID = null;
        }

        public static void HizliSorgu(int servisId, string musteriAdi)
        {
            Id = 0; Ad = musteriAdi; Rol = Rol.Musteri; KoyuTema = false;
            HizliSorguServisID = servisId;
        }

        public static void Kapat()
        {
            Id = 0; Ad = ""; Rol = Rol.Yok; KoyuTema = false; HizliSorguServisID = null;
        }

        /// <summary>
        /// Personel oturumunu veritabanından doğrular: hesap hâlâ aktif ve rolü aynı olmalı.
        /// Müşteri ve hızlı sorgu oturumunun hesabı kapatılamaz, onlar denetlenmez. Oturum yoksa hata verir.
        /// </summary>
        internal static void Dogrula(SqliteConnection b, SqliteTransaction t = null)
        {
            if (Rol == Rol.Musteri && (Id > 0 || HizliSorguMu)) return;
            if (!PersonelMi) throw new InvalidOperationException("Oturum açık değil; yeniden giriş yapın.");
            using var k = Veritabani.KomutHazirla(b, "SELECT 1 FROM Kullanicilar WHERE KullaniciID = @id AND Rol = @r AND AktifMi = 1",
                                                  new (string, object)[] { ("@id", Id), ("@r", Rol.ToString()) }, t);
            if (k.ExecuteScalar() == null)
                throw new InvalidOperationException("Hesabınız kapatıldı ya da yetkiniz değişti; yeniden giriş yapın.");
        }

        /// <summary>Rolün ekranda görünen adı.</summary>
        public static string RolAdi(Rol rol) => rol switch
        {
            Rol.Kabul => "Kabul ve ön kontrol",
            Rol.Teknisyen => "Tamir teknisyeni",
            Rol.Depo => "Depo sorumlusu",
            Rol.Mudur => "Müdür",
            Rol.Musteri => "Müşteri",
            _ => ""
        };
    }
}
