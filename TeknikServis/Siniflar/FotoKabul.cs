using System.Runtime.InteropServices;

namespace TeknikServis.Siniflar
{
    /// <summary>Programa giren bütün fotoğrafların ortak kapısı: açılabilen resim ve en çok 20 MB.</summary>
    public static class FotoKabul
    {
        public const int EnCokMb = 20;

        /// <summary>Resim açma ve dosya okuma hataları (GDI+ bozuk dosyada OutOfMemory de verir).</summary>
        public static bool AcilamadiMi(Exception h) => h is ArgumentException or IOException or UnauthorizedAccessException
            or OutOfMemoryException or ExternalException;

        /// <summary>Kaynağı denetleyip hedefe yazar; uygun değilse Türkçe iletiyle <see cref="InvalidOperationException"/>, hedefte dosya kalmaz.</summary>
        public static void Kopyala(string kaynak, string hedef)
        {
            byte[] icerik = Oku(kaynak);
            Directory.CreateDirectory(Path.GetDirectoryName(hedef));
            try
            {
                File.WriteAllBytes(hedef, icerik);
            }
            catch (Exception h) when (h is IOException or UnauthorizedAccessException)
            {
                try { File.Delete(hedef); } catch (Exception s) when (s is IOException or UnauthorizedAccessException) { /* yazılamayan dosya */ }
                throw new InvalidOperationException("Fotoğraf kaydedilemedi. Diskte yer olduğunu kontrol edip yeniden deneyin.");
            }
        }

        /// <summary>Seçilen dosya kabul edilmezse nedeni, edilirse null.</summary>
        public static string Hata(string yol)
        {
            try
            {
                Oku(yol);
                return null;
            }
            catch (InvalidOperationException h)
            {
                return h.Message;
            }
        }

        private static byte[] Oku(string yol)
        {
            string ad = Path.GetFileName(yol);
            if (ad.Length > 30) ad = ad[..29] + "…"; // ileti dar pencereye sığsın
            byte[] icerik;
            try
            {
                var dosya = new FileInfo(yol);
                if (!dosya.Exists) throw new InvalidOperationException($"Fotoğraf bulunamadı: {ad}");
                if (dosya.Length > EnCokMb * 1024L * 1024)
                    throw new InvalidOperationException($"Fotoğraf en çok {EnCokMb} MB olabilir: {ad}");
                icerik = File.ReadAllBytes(yol);
            }
            catch (Exception h) when (h is IOException or UnauthorizedAccessException)
            {
                throw new InvalidOperationException($"Fotoğraf okunamadı, başka programda açık olabilir: {ad}");
            }

            try
            {
                using var akis = new MemoryStream(icerik);
                using var resim = Image.FromStream(akis);
                using var tam = new Bitmap(resim); // yalnız başlığı değil bütün resmi çözer
            }
            catch (Exception h) when (AcilamadiMi(h))
            {
                throw new InvalidOperationException($"Dosya resim olarak açılamadı: {ad}");
            }
            return icerik;
        }
    }
}
