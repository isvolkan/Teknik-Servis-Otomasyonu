using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace TeknikServis.Siniflar
{
    /// <summary>Küçük ortak yardımcılar.</summary>
    public static class Yardimci
    {
        public static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

        // Durum boyaması bağlanmış tablolar (aynı tabloya olay iki kez eklenmesin)
        private static readonly ConditionalWeakTable<DataGridView, object> bicimlenenTablolar = new();

        /// <summary>Tutarı "1.800 ₺" biçiminde yazar; kuruş varsa "1.800,50 ₺".</summary>
        public static string Para(decimal tutar) =>
            tutar.ToString(tutar == decimal.Truncate(tutar) ? "N0" : "N2", Turkce) + " ₺";

        /// <summary>Tarihi "05.12.2026" biçiminde yazar.</summary>
        public static string Tarih(DateTime tarih) => tarih.ToString("dd.MM.yyyy", Turkce);

        /// <summary>
        /// Liste tablosu görünümü: tam satır seçimi, salt okunur, Tema renkleri;
        /// adı (ya da DataPropertyName'i) "Durum" olan sütun durum rengiyle boyanır.
        /// </summary>
        public static void TabloBicimle(DataGridView tablo)
        {
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.MultiSelect = false;
            tablo.ReadOnly = true;
            tablo.AllowUserToAddRows = false;
            tablo.AllowUserToDeleteRows = false;
            Tema.TabloUygula(tablo);

            if (bicimlenenTablolar.TryGetValue(tablo, out _)) return;
            bicimlenenTablolar.Add(tablo, null);
            Tema.DurumSutunuBoya(tablo, "Durum");
        }

        /// <summary>
        /// Tag'i arananı sağlayan satırı seçer; yoksa hiçbirini seçmez. İşlemden sonra yenilenen listede sıradaki kayıt
        /// kendiliğinden seçilip ikinci basışta işlenmesin diye kullanılır.
        /// </summary>
        public static void SatirSec(DataGridView tablo, Func<object, bool> aranan)
        {
            var satir = tablo.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => aranan(r.Tag));
            if (satir != null)
            {
                tablo.CurrentCell = satir.Cells.Cast<DataGridViewCell>().First(h => h.Visible);
                return;
            }
            // Basılan düğme kapanınca odak tabloya geçerse tablo ilk satırı seçer; odak önce verilir, seçim sonra boşaltılır
            tablo.Focus();
            tablo.CurrentCell = null;
            tablo.ClearSelection();
        }

        /// <summary>Sığmayan hücre metni kesilmez, alt satıra iner; satır gerektiği kadar uzar.</summary>
        public static void SatirlariSar(DataGridView tablo)
        {
            tablo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            tablo.RowTemplate.MinimumHeight = tablo.RowTemplate.Height;
            tablo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        /// <summary>
        /// Metin sütunlarının genişliğini tablonun eninden, FillWeight oranlarından ve içerikten hesaplar; önceki genişliklere
        /// bakmaz. Sarmayan sütun içeriğinden, saran sütun en uzun kelimesinden (bolunmeyenler'dekiler en uzun satırından; onlar yalnız "· " ayracından sonra bölünür) dar olmaz.
        /// Hepsi sığmazsa önce Tag'i "serbest" olan (ad, cihaz, parça gibi serbest metinli) saran sütunlar başlıklarına kadar kısılır.
        /// Tablo her doldurulduğunda ve boyutu değiştiğinde çağrılır; sütunların AutoSizeMode'u None olmalıdır (Fill, oranları kaydırır).
        /// </summary>
        public static void SutunlariYerlestir(DataGridView tablo, params string[] bolunmeyenler)
        {
            var sutunlar = tablo.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
            var metinler = sutunlar.FindAll(c => c is DataGridViewTextBoxColumn);
            var enAz = metinler.ToDictionary(c => c, c => Math.Max(c.MinimumWidth, EnAzGenislik(c, bolunmeyenler.Contains(c.Name))));
            var baslik = metinler.ToDictionary(c => c, BaslikGenisligi);
            int alan = tablo.ClientSize.Width - sutunlar.Except(metinler).Sum(c => c.Width);

            Yerlestir(alan);
            if (tablo.ColumnHeadersHeight + tablo.Rows.GetRowsHeight(DataGridViewElementStates.Visible) > tablo.ClientSize.Height)
                Yerlestir(alan - SystemInformation.VerticalScrollBarWidth);

            void Yerlestir(int kalan)
            {
                // Hepsi sığmıyorsa en geniş kelimeli saran sütun kısılır; kısa metin serbest metinden sonra gelir
                var sinir = new Dictionary<DataGridViewColumn, int>(enAz);
                var saranlar = metinler.FindAll(c => Sarar(c) && !bolunmeyenler.Contains(c.Name));
                var serbestler = saranlar.FindAll(c => c.Tag as string == "serbest");
                for (int fazla = sinir.Values.Sum() - kalan; fazla > 0 && saranlar.Count > 0; fazla--)
                {
                    serbestler.RemoveAll(c => sinir[c] <= baslik[c]);
                    sinir[(serbestler.Count > 0 ? serbestler : saranlar).MaxBy(c => sinir[c])]--;
                }

                // Satır yükseklikleri her sütunda değil, sonda bir kez hesaplanır
                tablo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                var acik = metinler.ToList();
                float oran = acik.Sum(c => c.FillWeight);
                void Ver(DataGridViewColumn c, int en)
                {
                    c.Width = en;
                    kalan -= en;
                    oran -= c.FillWeight;
                    acik.Remove(c);
                }
                while (acik.Find(c => kalan * c.FillWeight < sinir[c] * oran) is { } dar) Ver(dar, sinir[dar]);
                while (acik.Count > 0) Ver(acik[0], acik.Count == 1 ? kalan : (int)(kalan * acik[0].FillWeight / oran));
                tablo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }

        private static bool Sarar(DataGridViewColumn sutun) => sutun.InheritedStyle.WrapMode == DataGridViewTriState.True;

        private static int EnAzGenislik(DataGridViewColumn sutun, bool satirBolunmez)
        {
            if (!Sarar(sutun)) return sutun.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true);
            var ayrac = satirBolunmez ? new[] { "\n" } : new[] { "\n", " " };
            var stil = sutun.InheritedStyle;
            // Yazısı farklı (kalın) satırlar kendi yazısıyla ölçülür
            return sutun.DataGridView.Rows.Cast<DataGridViewRow>()
                .GroupBy(r => r.HasDefaultCellStyle && r.DefaultCellStyle.Font != null ? r.DefaultCellStyle.Font : stil.Font)
                .Select(g => EnUzun(g.Select(r => r.Cells[sutun.Index].Value as string ?? ""), stil, ayrac, g.Key))
                .Append(EnUzun(new[] { sutun.HeaderText }, sutun.HeaderCell.InheritedStyle, ayrac)).Max();
        }

        private static int BaslikGenisligi(DataGridViewColumn sutun) =>
            EnUzun(new[] { sutun.HeaderText }, sutun.HeaderCell.InheritedStyle, new[] { "\n", " " });

        private static int EnUzun(IEnumerable<string> metinler, DataGridViewCellStyle stil, string[] ayrac, Font yazi = null) =>
            metinler.SelectMany(m => m.Replace("· ", "·\n").Split(ayrac, StringSplitOptions.None)).Distinct()
                    .Max(parca => TextRenderer.MeasureText(parca, yazi ?? stil.Font).Width + stil.Padding.Horizontal);

        /// <summary>
        /// Telefonu karşılaştırmak için yalnız rakamları alır; baştaki 0 ve Türkiye kodu (90, 0090) atılır
        /// ("0532 111 22 33", "+90 532 1112233" ve "5321112233" aynı sayılır). Başka ülke kodu numaranın parçasıdır.
        /// </summary>
        public static string TelefonRakam(string telefon) =>
            Regex.Replace(string.Concat((telefon ?? "").Where(char.IsAsciiDigit)), @"^0*(90)?0*(?=\d{10}$)", "");

        /// <summary>Ad soyaddan baş harfleri üretir ("Ayşe Yılmaz" → "AY").</summary>
        public static string BasHarfler(string adSoyad)
        {
            var parcalar = (adSoyad ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parcalar.Length == 0) return "?";
            string ilk = parcalar[0][..1];
            string son = parcalar.Length > 1 ? parcalar[^1][..1] : "";
            return (ilk + son).ToUpper(Turkce);
        }

        /// <summary>Kontrolü daire biçimine getirir (profil alanı için).</summary>
        public static void Yuvarla(Control kontrol)
        {
            var yol = new GraphicsPath();
            yol.AddEllipse(0, 0, kontrol.Width, kontrol.Height);
            kontrol.Region = new Region(yol);
        }

        /// <summary>Panelin ve içindeki her şeyin tıklamasını tek olaya bağlar (kart gibi tıklanan paneller için).</summary>
        public static void TiklamaBagla(Control kontrol, EventHandler olay)
        {
            kontrol.Click += olay;
            kontrol.Cursor = Cursors.Hand;
            foreach (Control alt in kontrol.Controls)
                TiklamaBagla(alt, olay);
        }

        public static string VeritabaniTarihi(DateTime tarih) => tarih.ToString(Veritabani.TarihBicimi, CultureInfo.InvariantCulture);
    }
}
