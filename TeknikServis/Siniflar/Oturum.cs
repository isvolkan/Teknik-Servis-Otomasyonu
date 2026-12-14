namespace TeknikServis.Siniflar
{
    /// <summary>Programa giren kişinin rolü.</summary>
    public enum Rol { Kabul, Teknisyen, Depo, Mudur, Musteri }

    /// <summary>
    /// O an programı kullanan kişi. Personel girişinde Kullanicilar, üye girişinde Musteriler tablosundan dolar.
    /// Hızlı sorguda kimse giriş yapmaz; yalnız tek bir ServisID görülebilir.
    /// </summary>
    public static class Oturum
    {
        public static int Id { get; private set; }
        public static string Ad { get; private set; } = "";
        public static Rol Rol { get; private set; }
        public static bool KoyuTema { get; set; }

        /// <summary>Hızlı sorgu modundaysa görülebilecek tek servis kaydı; değilse null.</summary>
        public static int? HizliSorguServisID { get; private set; }

        public static bool HizliSorguMu => HizliSorguServisID.HasValue;
        public static bool PersonelMi => Rol != Rol.Musteri;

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
            Id = 0; Ad = ""; KoyuTema = false; HizliSorguServisID = null;
        }

        /// <summary>Rolün ekranda görünen adı.</summary>
        public static string RolAdi(Rol rol) => rol switch
        {
            Rol.Kabul => "Kabul ve ön kontrol",
            Rol.Teknisyen => "Tamir teknisyeni",
            Rol.Depo => "Depo sorumlusu",
            Rol.Mudur => "Müdür",
            _ => "Müşteri"
        };
    }
}
