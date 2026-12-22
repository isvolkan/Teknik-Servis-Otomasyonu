using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>Düzenleme formundaki bir alan: sütun, iletide geçen ad, değer. Gizli alanın değeri iletide yazılmaz (kimlik, şifre özeti).</summary>
    public record Alan(string Sutun, string Ad, object Deger, bool Gizli = false)
    {
        /// <summary>Pencere açıldığındaki veritabanı değeri (boşsa DBNull); null ise eski değer denetlenmez.</summary>
        public object Eski { get; init; }
    }

    /// <summary>
    /// Oturumdaki kişinin yaptığı bütün yazmaların yolu: oturum, yazmayla aynı transaction'da veritabanından doğrulanır.
    /// Oturumsuz yazmalar (göç, örnek veri, üyelik) doğrudan Veritabani'nı kullanır.
    /// </summary>
    public static class Yazma
    {
        internal static SqliteTransaction Baslat(SqliteConnection b)
        {
            var t = b.BeginTransaction();
            try
            {
                Oturum.Dogrula(b, t);
                return t;
            }
            catch
            {
                t.Dispose();
                throw;
            }
        }

        internal static void Islem(Action<SqliteConnection, SqliteTransaction> is_)
        {
            using var b = Veritabani.Baglanti();
            using var t = Baslat(b);
            is_(b, t);
            t.Commit();
        }

        /// <summary>Veritabani.Calistir'ın oturumu doğrulayan karşılığı.</summary>
        public static int Calistir(string sql, params (string ad, object deger)[] parametreler)
        {
            int sayi = 0;
            Islem((b, t) =>
            {
                using var k = Veritabani.KomutHazirla(b, sql, parametreler, t);
                sayi = k.ExecuteNonQuery();
            });
            return sayi;
        }

        /// <summary>Veritabani.Ekle'nin oturumu doğrulayan karşılığı.</summary>
        public static long Ekle(string sql, params (string ad, object deger)[] parametreler)
        {
            long id = 0;
            Islem((b, t) =>
            {
                using var k = Veritabani.KomutHazirla(b, sql + "; SELECT last_insert_rowid();", parametreler, t);
                id = (long)k.ExecuteScalar();
            });
            return id;
        }

        /// <summary>
        /// Formun açılışındaki (ilk) değerlere göre kullanıcının değiştirdiği alanlar. Form değeri kırpılmış ya da
        /// sınırlanmış olabileceği için eski değer varsa okunan satırdan (acilis) alınır.
        /// </summary>
        public static Alan[] Degisen(Alan[] ilk, Alan[] yeni, DataRow acilis = null) =>
            (from y in yeni
             let i = ilk.First(x => x.Sutun == y.Sutun)
             where !Equals(y.Deger, i.Deger)
             select y with { Eski = acilis?[y.Sutun] ?? i.Deger ?? DBNull.Value }).ToArray();

        /// <summary>
        /// Verilen alanları yazar. Alan, pencere açıldığından beri veritabanında değişmişse hiçbir şey yazılmaz,
        /// iletide şu anki değer söylenir.
        /// </summary>
        public static void Guncelle(string tablo, string anahtar, object id, Alan[] degisen) =>
            Islem((b, t) => Guncelle(b, t, tablo, anahtar, id, degisen));

        internal static void Guncelle(SqliteConnection b, SqliteTransaction t, string tablo, string anahtar, object id, Alan[] degisen)
        {
            foreach (var alan in degisen.Where(a => a.Eski != null))
            {
                // NULL ile boş metin aynı sayılır
                using var k = Veritabani.KomutHazirla(b,
                    $"SELECT {alan.Sutun}, {alan.Sutun} IS @eski OR (COALESCE({alan.Sutun}, '') = '' AND COALESCE(@eski, '') = '') " +
                    $"FROM {tablo} WHERE {anahtar} = @id", new (string, object)[] { ("@eski", alan.Eski), ("@id", id) }, t);
                using var o = k.ExecuteReader();
                if (!o.Read()) throw Bulunamadi();
                if (o.GetInt64(1) == 1) continue;
                string deger = alan.Gizli ? "" : o.IsDBNull(0) || Metin(o.GetValue(0)) == "" ? " (şimdi boş)" : $" (şu anki değer: {Metin(o.GetValue(0))})";
                throw new InvalidOperationException($"{alan.Ad} siz düzenlerken değişti{deger}. Kaydedilmedi; pencereyi ya da ekranı kapatıp yeniden açın.");
            }

            if (degisen.Length == 0) return;
            var p = degisen.Select((a, i) => ("@p" + i, a.Deger)).Append(("@id", id)).ToArray();
            using var guncelle = Veritabani.KomutHazirla(b, $"UPDATE {tablo} SET " +
                string.Join(", ", degisen.Select((a, i) => $"{a.Sutun} = @p{i}")) + $" WHERE {anahtar} = @id", p, t);
            if (guncelle.ExecuteNonQuery() == 0) throw Bulunamadi();
        }

        private static InvalidOperationException Bulunamadi() => new("Kayıt bulunamadı; siz düzenlerken silinmiş olabilir.");

        private static string Metin(object deger) => Convert.ToString(deger, new CultureInfo("tr-TR"));
    }
}
