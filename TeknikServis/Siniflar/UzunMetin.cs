namespace TeknikServis.Siniflar
{
    /// <summary>Tek satırlık yere yazılan serbest metin (arıza, aksesuar): satır sonları boşluk olur, sığmayan kısım "…" ile kesilir.</summary>
    internal static class UzunMetin
    {
        public static string TekSatir(string metin, Font yazi, int genislik)
        {
            metin = string.Join(" ", metin.Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
            bool Sigar(string s) => TextRenderer.MeasureText(s, yazi).Width <= genislik;
            // Çok uzun metinde ölçü pahalı: satıra sığabilecek en çok harften fazlasına bakılmaz
            if (metin.Length <= genislik && Sigar(metin)) return metin;
            int sigan = 0, ust = Math.Min(metin.Length, genislik);
            while (sigan < ust)
            {
                int orta = (sigan + ust + 1) / 2;
                if (Sigar(metin[..orta] + "…")) sigan = orta;
                else ust = orta - 1;
            }
            return metin[..sigan].TrimEnd() + "…";
        }
    }
}
