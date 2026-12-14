using System.Data;
using System.Globalization;
using System.Text;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// DataTable'ı Türkçe Excel'in doğrudan açtığı CSV'ye çevirir
    /// (UTF-8 BOM, ayırıcı ';', ondalık virgül). Paket gerekmez.
    /// </summary>
    public static class ExcelAktar
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        public static string CsvMetni(DataTable tablo)
        {
            var metin = new StringBuilder();
            metin.Append(string.Join(";", tablo.Columns.Cast<DataColumn>().Select(s => Kacis(s.ColumnName)))).Append("\r\n");
            foreach (DataRow satir in tablo.Rows)
                metin.Append(string.Join(";", satir.ItemArray.Select(Hucre))).Append("\r\n");
            return metin.ToString();
        }

        public static void Yaz(DataTable tablo, string yol) =>
            File.WriteAllText(yol, CsvMetni(tablo), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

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
            try
            {
                Yaz(tablo, pencere.FileName);
                MessageBox.Show(sahip, "Dosya kaydedildi:\n" + pencere.FileName, "Excel'e aktar",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception h) when (h is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(sahip, "Dosya yazılamadı (Excel'de açık olabilir).\n" + h.Message, "Excel'e aktar",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string Hucre(object deger) => deger switch
        {
            null or DBNull => "",
            decimal d => d.ToString("0.##", Turkce),
            double d => d.ToString("0.##", Turkce),
            DateTime t => Yardimci.Tarih(t),
            int or long => Convert.ToString(deger, CultureInfo.InvariantCulture),
            _ => Kacis(FormulOnle(deger.ToString()))
        };

        // Kullanıcının yazdığı metin Excel'de formül gibi çalışmasın
        private static string FormulOnle(string s) =>
            s.Length > 0 && "=+-@".Contains(s[0]) ? "'" + s : s;

        private static string Kacis(string s) =>
            s.IndexOfAny(new[] { ';', '"', '\r', '\n' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    }
}
