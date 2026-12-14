using System.Security.Cryptography;
using System.Text;

namespace TeknikServis.Siniflar
{
    /// <summary>Şifreler düz metin saklanmaz; SHA-256 özeti (küçük harf hex) tutulur.</summary>
    public static class Guvenlik
    {
        public static string Ozet(string sifre)
        {
            byte[] baytlar = SHA256.HashData(Encoding.UTF8.GetBytes(sifre ?? ""));
            return Convert.ToHexString(baytlar).ToLowerInvariant();
        }

        /// <summary>Girilen şifre kayıtlı özetle eşleşiyor mu?</summary>
        public static bool Dogrula(string sifre, string kayitliOzet)
        {
            return !string.IsNullOrEmpty(kayitliOzet) &&
                   string.Equals(Ozet(sifre), kayitliOzet, StringComparison.OrdinalIgnoreCase);
        }
    }
}
