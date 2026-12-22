using System.Globalization;

namespace TeknikServis.Siniflar
{
    /// <summary>Program her Windows ayarında Türkçe yazar ve okur. Veritabanına ve dosyaya giden metin yine InvariantCulture'dır.</summary>
    internal static class Kultur
    {
        /// <summary>Windows'un kendi ayarı (Kur'dan önceki kültür): Excel, CSV'yi bu ayırıcı ve ondalıkla açar.</summary>
        public static CultureInfo Windows { get; private set; }

        /// <summary>İlk pencereden önce bir kez çağrılır; sonradan açılan iş parçacıkları da bu kültürle başlar.</summary>
        public static void Kur()
        {
            Windows ??= CultureInfo.CurrentCulture;
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = Yardimci.Turkce;
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = Yardimci.Turkce;
        }
    }
}
