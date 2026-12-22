using System.Data;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Tüm arama kutularının ortak eşleştiricisi. SQLite LIKE yalnız ASCII katladığı için (İ/ı, Ş, Ğ, Ü, Ö, Ç bozulur)
    /// süzme C# tarafında yapılır. Tek kural: iki metin de aynı biçimde katlanır, sonra sıradan (ordinal) aranır.
    /// Katlama: I, İ, ı, i dört harfi tek sınıf sayılır (Türkçe klavyede ve ASCII yazanlarda sık karışır),
    /// diğer harfler küçültülür (Ş→ş, Ğ→ğ, Ü→ü, Ö→ö, Ç→ç). Böylece "IPHONE IŞIK" → "iPhone Işık sensörü",
    /// "ışık" ↔ "IŞIK", "istanbul" ↔ "İstanbul" ve "ış" ↔ "İŞLEM" hep aynı sonucu verir; s ile ş, o ile ö ayrı kalır.
    /// </summary>
    public static class TrArama
    {
        private static string Katla(string s)
        {
            return string.Create(s.Length, s, static (hedef, kaynak) =>
            {
                for (int i = 0; i < kaynak.Length; i++)
                {
                    char c = kaynak[i];
                    hedef[i] = c is 'I' or 'İ' or 'ı' or 'i' ? 'i' : char.ToLowerInvariant(c);
                }
            });
        }

        /// <summary>İki metin aynı katlamayla eşit mi (İ/i/I/ı ve büyük/küçük harf farkı sayılmaz).</summary>
        public static bool Ayni(string a, string b) => Katla(a ?? "") == Katla(b ?? "");

        /// <summary><paramref name="metin"/>, <paramref name="aranan"/> kelimesini içeriyor mu? Boş aranan her şeyi eşler.</summary>
        public static bool Icerir(string metin, string aranan)
        {
            if (string.IsNullOrEmpty(aranan)) return true;
            if (string.IsNullOrEmpty(metin)) return false;
            return Katla(metin).Contains(Katla(aranan), StringComparison.Ordinal);
        }

        /// <summary>Verilen metinlerden en az biri aranan kelimeyi içeriyor mu?</summary>
        public static bool Uyar(string aranan, params string[] metinler)
        {
            if (string.IsNullOrEmpty(aranan)) return true;
            string k = Katla(aranan);
            foreach (string m in metinler) if (!string.IsNullOrEmpty(m) && Katla(m).Contains(k, StringComparison.Ordinal)) return true;
            return false;
        }

        /// <summary>Satırın adı verilen sütunlarından biri aranan kelimeyi içeriyor mu? (DBNull boş sayılır)</summary>
        public static bool Uyar(DataRow satir, string aranan, params string[] sutunlar)
        {
            if (string.IsNullOrEmpty(aranan)) return true;
            string k = Katla(aranan);
            foreach (string s in sutunlar)
            {
                string m = satir[s] == DBNull.Value ? null : Convert.ToString(satir[s]);
                if (!string.IsNullOrEmpty(m) && Katla(m).Contains(k, StringComparison.Ordinal)) return true;
            }
            return false;
        }
    }
}
