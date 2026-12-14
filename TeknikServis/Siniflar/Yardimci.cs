using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace TeknikServis.Siniflar
{
    /// <summary>Küçük ortak yardımcılar.</summary>
    public static class Yardimci
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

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
        /// Telefonu karşılaştırmak için yalnız rakamları alır, son 10 haneyi döndürür
        /// ("0532 111 22 33", "+90 532 1112233" ve "5321112233" aynı sayılır).
        /// </summary>
        public static string TelefonRakam(string telefon)
        {
            string rakamlar = new string((telefon ?? "").Where(char.IsDigit).ToArray());
            return rakamlar.Length > 10 ? rakamlar[^10..] : rakamlar;
        }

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

        public static string VeritabaniTarihi(DateTime tarih) => tarih.ToString(Veritabani.TarihBicimi);
    }
}
