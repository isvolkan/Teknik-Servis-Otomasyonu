using System.Reflection;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Programın çekirdeğine bağlanan kısım: gömülü kataloğu çıkarma, paylaşılan örnek,
    /// FotoDosya düzey sorgusu ve yer tutucuları katalog görseline geçirme.
    /// FotoDosya değeri Fotograflar/ klasörüne göre göreli addır: "katalog\parca-apple-iphone-13-batarya.jpg".
    /// </summary>
    public sealed partial class GorselKatalogu
    {
        public const string AyarAnahtari = "KatalogGorselleri";
        public const string KatalogAltKlasoru = "katalog";
        private const string GomuluOnEk = "katalog/";

        /// <summary>
        /// Kullanıcı "Fotoğrafı kaldır" dediğinde NULL yerine yazılan işaret: diskte böyle bir dosya olmadığından
        /// tüm gösterim yolları (File.Exists denetimi) "fotoğraf yok" sayar; Gecir() NULL/boş/yer tutucuya baktığı
        /// için bu satırı geri doldurmaz. Şema değişikliği gerekmez, eski DB'lerde etkisizdir.
        /// </summary>
        public const string FotoYokIsareti = ".foto-yok";

        /// <summary>FotoDosya "bilerek boş" işareti mi (ya da boş): önizleme yer tutucuya düşmeli.</summary>
        public static bool FotoYokMu(string fotoDosya) =>
            string.IsNullOrWhiteSpace(fotoDosya) || fotoDosya == FotoYokIsareti;

        private static readonly object Kilit = new();
        private static GorselKatalogu _paylasilan;
        private static Dictionary<string, GorselDuzeyi> _duzeyler;

        /// <summary>Çıkarılmış katalog klasörü (Fotograflar/katalog).</summary>
        public static string CikarmaKlasoru => Path.Combine(Veritabani.FotoKlasoru, KatalogAltKlasoru);

        /// <summary>Tek paylaşılan örnek (tembel); ilk erişimde gömülü katalog çıkarılır. Katalog yoksa boş bir örnek.</summary>
        public static GorselKatalogu Katalog
        {
            get
            {
                lock (Kilit)
                {
                    if (_paylasilan != null) return _paylasilan;
                    Cikar();
                    var k = new GorselKatalogu(CikarmaKlasoru);
                    var d = new Dictionary<string, GorselDuzeyi>(StringComparer.OrdinalIgnoreCase);
                    foreach (var s in k._cihazlar.Concat(k._parcalar)) d[s.Dosya] = s.Duzey;
                    _duzeyler = d;
                    return _paylasilan = k;
                }
            }
        }

        /// <summary>Gömülü katalog dosyalarını Fotograflar/katalog/ altına yazar; var olan ve boyutu aynı olanı yeniden yazmaz.</summary>
        public static void Cikar()
        {
            var asm = typeof(GorselKatalogu).Assembly;
            string klasor = CikarmaKlasoru;
            try { Directory.CreateDirectory(klasor); }
            catch (Exception h) when (h is IOException or UnauthorizedAccessException) { return; }
            foreach (string ad in asm.GetManifestResourceNames())
            {
                if (!ad.StartsWith(GomuluOnEk, StringComparison.Ordinal)) continue;
                try
                {
                    string hedef = Path.Combine(klasor, ad.Substring(GomuluOnEk.Length));
                    using var kaynak = asm.GetManifestResourceStream(ad);
                    if (kaynak == null) continue;
                    if (File.Exists(hedef) && new FileInfo(hedef).Length == kaynak.Length) continue;
                    using var yaz = File.Create(hedef);
                    kaynak.CopyTo(yaz);
                }
                catch (Exception h) when (h is IOException or UnauthorizedAccessException)
                {
                    // Tek dosya kilitli/yazılamaz (antivirüs vb.): onu atla, diğerlerine devam et
                }
            }
        }

        /// <summary>FotoDosya değeri bir katalog görseli ise düzeyini, değilse (kullanıcı fotoğrafı, yer tutucu, boş) null döner.</summary>
        public static GorselDuzeyi? DuzeyBul(string fotoDosya)
        {
            if (string.IsNullOrWhiteSpace(fotoDosya)) return null;
            string d = fotoDosya.Replace('/', '\\');
            if (!d.StartsWith(KatalogAltKlasoru + "\\", StringComparison.OrdinalIgnoreCase)) return null;
            _ = Katalog;
            return _duzeyler.TryGetValue(d.Substring(KatalogAltKlasoru.Length + 1), out var duzey) ? duzey : null;
        }

        /// <summary>FotoDosya'ya yazılacak göreli ad.</summary>
        public static string GoreliAd(GorselSonuc sonuc) => KatalogAltKlasoru + "\\" + sonuc.Dosya;

        /// <summary>Ayar kapatılmadıysa (yoksa varsayılan "1") true.</summary>
        public static bool OtomatikAcikMi()
        {
            try { return (Veritabani.Deger("SELECT Deger FROM Ayarlar WHERE Anahtar = @a", ("@a", AyarAnahtari)) as string) != "0"; }
            catch (Microsoft.Data.Sqlite.SqliteException) { return true; }
        }

        /// <summary>
        /// FotoDosya'sı boş ya da örnek yer tutucu (model_ornek_*.png / parca_ornek_*.png) olan model ve parçalar için
        /// katalogda eşleşme arar ve bulunca katalog göreli adını yazar. Kullanıcı fotoğraflarına dokunmaz; tekrar çalışınca
        /// değişen olmaz. Ayar "0" ise hiçbir şey yapmaz. Dönüş: güncellenen satır sayısı.
        /// </summary>
        public static int Gecir()
        {
            if (!OtomatikAcikMi()) return 0;
            var katalog = Katalog;
            if (katalog.CihazSayisi + katalog.ParcaSayisi == 0) return 0;
            int degisen = 0;

            var modeller = Veritabani.Tablo(
                "SELECT m.ModelID, t.TurAdi, m.Marka, m.ModelAdi FROM Modeller m JOIN CihazTurleri t ON t.TurID = m.TurID " +
                "WHERE m.FotoDosya IS NULL OR m.FotoDosya = '' OR m.FotoDosya GLOB 'model_ornek_*.png'");
            foreach (System.Data.DataRow r in modeller.Rows)
            {
                var sonuc = katalog.ModelGorseli((string)r["TurAdi"], (string)r["Marka"], (string)r["ModelAdi"]);
                if (sonuc == null) continue;
                degisen += Veritabani.Calistir("UPDATE Modeller SET FotoDosya = @f WHERE ModelID = @id",
                    ("@f", GoreliAd(sonuc)), ("@id", r["ModelID"]));
            }

            var parcalar = Veritabani.Tablo(
                "SELECT p.ParcaID, p.ParcaAdi, t.TurAdi, um.Marka, um.ModelAdi FROM Parcalar p " +
                "JOIN CihazTurleri t ON t.TurID = p.TurID LEFT JOIN Modeller um ON um.ModelID = p.UyumluModelID " +
                "WHERE p.FotoDosya IS NULL OR p.FotoDosya = '' OR p.FotoDosya GLOB 'parca_ornek_*.png'");
            foreach (System.Data.DataRow r in parcalar.Rows)
            {
                string marka = r["Marka"] as string, model = r["ModelAdi"] as string;
                var sonuc = katalog.ParcaGorseli((string)r["ParcaAdi"], marka, model, (string)r["TurAdi"]);
                if (sonuc == null) continue;
                degisen += Veritabani.Calistir("UPDATE Parcalar SET FotoDosya = @f WHERE ParcaID = @id",
                    ("@f", GoreliAd(sonuc)), ("@id", r["ParcaID"]));
            }
            return degisen;
        }
    }
}
