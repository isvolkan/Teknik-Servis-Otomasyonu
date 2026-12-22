using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Hata iletileri: programın kendi iletileri olduğu gibi, SQLite ve Windows'un İngilizce iletileri Türkçe karşılığıyla
    /// gösterilir. Beklenmeyen hatanın ayrıntısı program klasöründeki hata-gunlugu.txt dosyasına yazılır.
    /// </summary>
    public static class HataBildirimi
    {
        public static readonly string GunlukYolu = Path.Combine(AppContext.BaseDirectory, "hata-gunlugu.txt");
        private const long GunlukSiniri = 1024 * 1024;
        private static bool gosteriliyor;

        /// <summary>Kullanıcıya gösterilecek Türkçe metin.</summary>
        public static string Cevir(Exception hata) => hata switch
        {
            GocHatasi or YedekHatasi => hata.Message,
            InvalidOperationException when ProgramdanMi(hata) => hata.Message,
            SqliteException s => SqliteMetni(s),
            UnauthorizedAccessException => "Dosyaya erişilemedi: dosya ya da klasör salt okunur, korumalı veya başka bir program tarafından kullanılıyor.",
            FileNotFoundException or DirectoryNotFoundException => "Dosya bulunamadı.",
            IOException io => (io.HResult & 0xFFFF) switch
            {
                32 or 33 => "Dosya başka bir program tarafından kullanılıyor; o programı kapatıp yeniden deneyin.",
                39 or 112 => "Diskte yer kalmadı.",
                _ => "Dosya okunamadı ya da yazılamadı."
            },
            _ => "Beklenmeyen bir hata oldu."
        };

        private static string SqliteMetni(SqliteException hata) => hata.SqliteErrorCode switch
        {
            5 or 6 => "Veritabanı şu anda meşgul: programın başka bir kopyası işlem yapıyor. Biraz sonra yeniden deneyin.",
            8 => "Veritabanı dosyası salt okunur; değişiklik kaydedilemedi.",
            11 or 26 => "Veritabanı dosyası (teknikservis.db) bozuk.\n\nKurtarmak için programı kapatın, bozuk dosyayı başka bir yere taşıyın ve Yedekler " +
                        "klasöründeki en yeni .db dosyasını \"teknikservis.db\" adıyla program klasörüne kopyalayın; aynı adlı " +
                        ".Fotograflar klasörünün içindekileri de Fotograflar klasörüne kopyalayın.",
            13 => "Diskte yer kalmadı; değişiklik kaydedilemedi.",
            14 => "Veritabanı dosyası açılamadı.",
            19 => "Kayıt yazılamadı: girilen bilgi var olan kayıtlarla uyuşmuyor.",
            _ => "Veritabanı işlemi tamamlanamadı."
        };

        // .NET ve SQLite kitaplığı da InvalidOperationException fırlatır; onların iletisi İngilizcedir
        private static bool ProgramdanMi(Exception hata)
        {
            string ad = hata.TargetSite?.DeclaringType?.Assembly.GetName().Name ?? "";
            return !ad.StartsWith("System", StringComparison.Ordinal) && !ad.StartsWith("Microsoft", StringComparison.Ordinal);
        }

        /// <summary>Ayrıntıyı günlüğe ekler. Günlük yazılamazsa sessizce geçer.</summary>
        public static void Gunlukle(Exception hata)
        {
            try
            {
                if (File.Exists(GunlukYolu) && new FileInfo(GunlukYolu).Length > GunlukSiniri) File.Delete(GunlukYolu);
                File.AppendAllText(GunlukYolu, $"{DateTime.Now.ToString(Veritabani.TarihBicimi)}{Environment.NewLine}{hata}{Environment.NewLine}{Environment.NewLine}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        /// <summary>Yakalanmamış hata: günlüğe yazar ve Türkçe ileti gösterir. Pencere açıkken gelen hatalar yalnız günlüğe yazılır.</summary>
        public static void Beklenmeyen(Exception hata)
        {
            Gunlukle(hata);
            if (gosteriliyor) return;
            gosteriliyor = true;
            try
            {
                MessageBox.Show(BeklenmeyenMetni(hata), "TeknikServis Pro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { gosteriliyor = false; }
        }

        internal static string BeklenmeyenMetni(Exception hata)
        {
            string metin = Cevir(hata);
            string genel = "Beklenmeyen bir hata oldu.";
            return (metin == genel ? genel : genel + "\n" + metin) + "\n\nSon işlem kaydedilmemiş olabilir. Ayrıntı: " + GunlukYolu;
        }
    }
}
