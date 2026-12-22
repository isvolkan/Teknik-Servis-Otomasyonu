using System.Data;
using System.Globalization;
using System.Text;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// DataTable'ı bu bilgisayardaki Excel'in doğrudan açtığı CSV'ye çevirir (UTF-8 BOM). Excel sütunları Windows'un
    /// liste ayırıcısına göre böler: Türkçe Windows'ta ';' ve ondalık virgül, İngilizce'de ',' ve ondalık nokta. Paket gerekmez.
    /// </summary>
    public static class ExcelAktar
    {
        /// <param name="kultur">Ayırıcı ve ondalık işareti; verilmezse Türkçe.</param>
        public static string CsvMetni(DataTable tablo, CultureInfo kultur = null)
        {
            kultur ??= Yardimci.Turkce;
            string ayirici = kultur.TextInfo.ListSeparator;
            var metin = new StringBuilder();
            metin.Append(string.Join(ayirici, tablo.Columns.Cast<DataColumn>().Select(s => Kacis(s.ColumnName, ayirici)))).Append("\r\n");
            foreach (DataRow satir in tablo.Rows)
                metin.Append(string.Join(ayirici, satir.ItemArray.Select(d => Kacis(Hucre(d, kultur), ayirici)))).Append("\r\n");
            return metin.ToString();
        }

        public static void Yaz(DataTable tablo, string yol) =>
            File.WriteAllText(yol, CsvMetni(tablo, Kultur.Windows), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        /// <summary>Kayıt yeri sorup dosyayı yazar; sonucu kullanıcıya bildirir.</summary>
        public static void Kaydet(IWin32Window sahip, DataTable tablo, string onerilenAd)
        {
            using var pencere = new SaveFileDialog
            {
                Filter = "Excel CSV (*.csv)|*.csv",
                FileName = onerilenAd + ".csv",
                Title = "Excel'e aktar"
            };
            if (pencere.ShowDialog(sahip) != DialogResult.OK) return;
            string hata = YazmaHatasi(tablo, pencere.FileName);
            MessageBox.Show(sahip, hata ?? "Dosya kaydedildi:\n" + pencere.FileName, "Excel'e aktar",
                            MessageBoxButtons.OK, hata == null ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        /// <summary>Dosyayı yazar; yazıldıysa null, yazılamadıysa kullanıcıya gösterilecek ileti.</summary>
        internal static string YazmaHatasi(DataTable tablo, string yol)
        {
            try
            {
                Yaz(tablo, yol);
                return null;
            }
            catch (Exception h) when (h is IOException or UnauthorizedAccessException)
            {
                return "Dosya yazılamadı (Excel'de açık olabilir). Dosyayı kapatıp yeniden deneyin.";
            }
        }

        private static string Hucre(object deger, CultureInfo kultur) => deger switch
        {
            null or DBNull => "",
            decimal d => d.ToString("0.##", kultur),
            double d => d.ToString("0.##", kultur),
            DateTime t => Yardimci.Tarih(t),
            int or long => Convert.ToString(deger, CultureInfo.InvariantCulture),
            _ => FormulOnle(deger.ToString())
        };

        // Kullanıcının yazdığı metin Excel'de formül gibi çalışmasın
        private static string FormulOnle(string s) =>
            s.Length > 0 && "=+-@\t\r\n".Contains(s[0]) ? "'" + s : s;

        private static string Kacis(string s, string ayirici) =>
            s.Contains(ayirici) || s.IndexOfAny(new[] { '"', '\r', '\n' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    }
}
