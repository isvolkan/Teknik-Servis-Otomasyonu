namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Dosya kopyalama ve silme (fotoğraflar, yedekler). Kopya salt okunur niteliğini taşımaz (CD'den ya da korumalı
    /// klasörden seçilen fotoğraf sonra silinebilsin); var olan salt okunur dosya da silinir ve üzerine yazılır.
    /// </summary>
    public static class DosyaIslemleri
    {
        public static void Kopyala(string kaynak, string hedef, bool uzerineYaz = false)
        {
            if (uzerineYaz) YazilabilirYap(hedef);
            File.Copy(kaynak, hedef, uzerineYaz);
            YazilabilirYap(hedef);
        }

        public static void Sil(string yol)
        {
            YazilabilirYap(yol);
            File.Delete(yol);
        }

        /// <summary>Klasörü içindekilerle siler; klasör yoksa bir şey yapmaz.</summary>
        public static void KlasorSil(string klasor)
        {
            if (!Directory.Exists(klasor)) return;
            foreach (string dosya in Directory.GetFiles(klasor, "*", SearchOption.AllDirectories))
                YazilabilirYap(dosya);
            Directory.Delete(klasor, recursive: true);
        }

        /// <summary>Alt klasörleriyle kopyalar, var olan dosyanın üzerine yazar; atla: kopyalanmayacak alt klasör adı.</summary>
        public static void KlasorKopyala(string kaynak, string hedef, string atla = null)
        {
            Directory.CreateDirectory(hedef);
            foreach (string dosya in Directory.GetFiles(kaynak))
                Kopyala(dosya, Path.Combine(hedef, Path.GetFileName(dosya)), uzerineYaz: true);
            foreach (string klasor in Directory.GetDirectories(kaynak))
                if (!string.Equals(Path.GetFileName(klasor), atla, StringComparison.OrdinalIgnoreCase))
                    KlasorKopyala(klasor, Path.Combine(hedef, Path.GetFileName(klasor)), atla);
        }

        private static void YazilabilirYap(string yol)
        {
            if (!File.Exists(yol)) return;
            var nitelik = File.GetAttributes(yol);
            if ((nitelik & FileAttributes.ReadOnly) != 0)
                File.SetAttributes(yol, nitelik & ~FileAttributes.ReadOnly);
        }
    }
}
