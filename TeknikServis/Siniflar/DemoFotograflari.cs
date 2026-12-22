using System.Text.RegularExpressions;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Örnek verinin ön kontrol fotoğrafları için isteğe bağlı klasör: exe'nin yanında DemoFotograflari\{kayıt adı}\1 Açıklama.jpg.
    /// Klasör yoksa program çizilen yer tutucularla çalışır. Ekranlar buradan değil, Fotograflar\ içindeki kopyadan okur.
    /// </summary>
    public static class DemoFotograflari
    {
        public static readonly string Klasor = Path.Combine(AppContext.BaseDirectory, "DemoFotograflari");

        private static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png" };

        /// <summary>Kaydın resimleri dosya adı sırasıyla; açıklama, addaki sıra numarasından sonrasıdır.</summary>
        public static List<(string Yol, string Aciklama)> Listele(string kayitAdi)
        {
            try
            {
                return Directory.GetFiles(Path.Combine(Klasor, kayitAdi))
                    .Where(y => Uzantilar.Contains(Path.GetExtension(y).ToLowerInvariant()))
                    .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
                    .Select(y => (y, Regex.Replace(Path.GetFileNameWithoutExtension(y).Normalize(), @"^\d+([\s._-]+|$)", "")))
                    .ToList();
            }
            catch (Exception h) when (h is IOException or UnauthorizedAccessException)
            {
                return new();
            }
        }
    }
}
