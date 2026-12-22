using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Yedekler klasöründeki bir yedek: veritabanı dosyası ve (varsa) yanındaki fotoğraf klasörü.
    /// SiraNo: aynı dakikada alınan yedeklerin ad eki (-2, -3, ...); ilk yedek 1.
    /// </summary>
    public record Yedek(string Ad, string DbYolu, string FotoKlasoru, DateTime Tarih, int SiraNo)
    {
        public bool FotoVar => Directory.Exists(FotoKlasoru);

        /// <summary>Listede görünen ad; aynı dakikadaki yedekler sıra numarasıyla ayrılır.</summary>
        public string Etiket => Tarih.ToString("dd.MM.yyyy HH:mm", CultureInfo.GetCultureInfo("tr-TR"))
            + (SiraNo > 1 ? $" (#{SiraNo})" : "") + (FotoVar ? " (fotoğraflı)" : "");
    }

    /// <summary>
    /// Yedek al, demo verisine sıfırla, yedeği geri yükle.
    /// Yedek: Yedekler\teknikservis-YYYYMMDD-HHmm.db + Yedekler\teknikservis-YYYYMMDD-HHmm.Fotograflar\.
    /// Katalog görselleri (Fotograflar\katalog) exe'den her açılışta çıkarıldığı için yedeklenmez.
    /// Silme ve üzerine yazmadan önce bağlantı havuzu boşaltılır; açık bağlantı dosyayı kilitler.
    /// </summary>
    /// <summary>Yedek işlemi veritabanını değiştirdikten sonra hata verdi. YenidenBaslatilmali: önceki durum geri konamadı.</summary>
    public class YedekHatasi : Exception
    {
        public bool YenidenBaslatilmali { get; }
        public YedekHatasi(string mesaj, Exception ic, bool yenidenBaslatilmali) : base(mesaj, ic) => YenidenBaslatilmali = yenidenBaslatilmali;
    }

    public static class Yedekleme
    {
        public static readonly string YedekKlasoru = Path.Combine(AppContext.BaseDirectory, "Yedekler");

        private const string Onek = "teknikservis-";
        private const string FotoUzantisi = ".Fotograflar";
        private static readonly Regex AdDeseni = new(@"^teknikservis-(\d{8}-\d{4})(-\d+)?$");

        // Sıfırlama ve geri yükleme sürerken durur: 1. satır güvenlik yedeğinin adı, 2. satır işlemin adı.
        // Program bu sırada kapanırsa sonraki açılış dosyayı görür ve güvenlik yedeğini geri koyar.
        private static readonly string IsaretYolu = Path.Combine(AppContext.BaseDirectory, "yarim-islem.txt");

        /// <summary>Veritabanının ve kullanıcı fotoğraflarının anlık kopyasını alır.</summary>
        public static Yedek YedekAl()
        {
            MudurKontrol();
            using var kilit = Veritabani.Kilitle(10);
            return YedekAlKilitli();
        }

        // Dosya yoksa bağlantı açılmaz (boş veritabanı oluşmasın); eksik dosyayı işlemin kendisi bildirir
        private static void MudurKontrol()
        {
            ServisIslemleri.RolKontrol(Rol.Mudur);
            if (!File.Exists(Veritabani.DosyaYolu)) return;
            using var b = Veritabani.Baglanti();
            Oturum.Dogrula(b);
        }

        // .db son adını en son alır: yarıda kesilen yedek listeye girmez, kalıntısı sonraki yedekte silinir
        private static Yedek YedekAlKilitli()
        {
            // Bağlantı açmak olmayan dosyayı boş veritabanı olarak oluşturur; boş "yedek" alınmasın
            if (!File.Exists(Veritabani.DosyaYolu))
                throw new InvalidOperationException("Veritabanı dosyası bulunamadı, yedek alınamadı: " + Veritabani.DosyaYolu);

            Directory.CreateDirectory(YedekKlasoru);
            foreach (string kalinti in Directory.GetFiles(YedekKlasoru, Onek + "*.db.tmp"))
                YarimYedegiSil(Path.GetFileName(kalinti)[..^".db.tmp".Length]);

            string dakika = Onek + DateTime.Now.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture);
            string ad = dakika;
            for (int n = 2; File.Exists(DbYolu(ad)) || Directory.Exists(FotoYolu(ad)); n++)
                ad = dakika + "-" + n;

            string gecici = GeciciDbYolu(ad);
            try
            {
                // SQLite yedekleme API'si: açık bağlantılar olsa da tutarlı kopya
                using (var kaynak = Veritabani.Baglanti())
                using (var hedef = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = gecici, Pooling = false }.ToString()))
                {
                    hedef.Open();
                    kaynak.BackupDatabase(hedef);
                }
                if (Directory.Exists(Veritabani.FotoKlasoru))
                    DosyaIslemleri.KlasorKopyala(Veritabani.FotoKlasoru, FotoYolu(ad), atla: GorselKatalogu.KatalogAltKlasoru);
                File.Move(gecici, DbYolu(ad));
            }
            catch
            {
                YarimYedegiSil(ad);
                throw;
            }
            return Oku(ad);
        }

        private static void YarimYedegiSil(string ad)
        {
            // .db duruyorsa fotoğraf klasörü tamamlanmış bir yedeğindir
            if (!File.Exists(DbYolu(ad))) DosyaIslemleri.KlasorSil(FotoYolu(ad));
            DosyaIslemleri.Sil(GeciciDbYolu(ad));
        }

        /// <summary>Yedekler, yeniden eskiye.</summary>
        public static List<Yedek> Listele()
        {
            if (!Directory.Exists(YedekKlasoru)) return new List<Yedek>();
            return Directory.GetFiles(YedekKlasoru, Onek + "*.db")
                .Select(y => Path.GetFileNameWithoutExtension(y))
                .Where(ad => AdDeseni.IsMatch(ad))
                .Select(Oku)
                .OrderByDescending(y => y.Tarih).ThenByDescending(y => y.SiraNo)
                .ToList();
        }

        /// <summary>
        /// Örnek veriyi ayrı klasörde kurar, yedek alır, sonra veritabanını ve fotoğrafları yenisiyle değiştirir. Alınan yedeği döndürür.
        /// Veritabanı değiştikten sonra hata olursa alınan yedek geri konur (YedekHatasi).
        /// Ardından uygulama yeniden başlatılmalıdır (açık ekranlar eski kayıtları tutar).
        /// </summary>
        public static Yedek DemoyaSifirla()
        {
            MudurKontrol();
            using var kilit = Veritabani.Kilitle(10);
            YarimKalaniGeriAl();
            BaskaKopyaDenetle();
            try
            {
                Veritabani.GeciciKur();
                return Degistir("Demo verisine sıfırlama", Veritabani.KurulumDosyasi, Veritabani.KurulumFotoKlasoru, Veritabani.HazirlaKilitli);
            }
            finally
            {
                DosyaIslemleri.KlasorSil(Veritabani.KurulumKlasoru);
            }
        }

        /// <summary>
        /// Seçilen yedeği geri yükler; mevcut durumun yedeğini önce alır ve döndürür.
        /// Veritabanı değiştirildikten sonra hata olursa o yedek geri konur (YedekHatasi).
        /// Eski sürüm yedek, sonraki açılışta Goc ile güncellenir. Ardından uygulama yeniden başlatılmalıdır.
        /// </summary>
        public static Yedek GeriYukle(Yedek yedek)
        {
            MudurKontrol();
            if (!File.Exists(yedek.DbYolu)) throw new InvalidOperationException("Yedek dosyası bulunamadı: " + yedek.Ad);
            Dogrula(yedek.DbYolu);

            using var kilit = Veritabani.Kilitle(10);
            YarimKalaniGeriAl();
            BaskaKopyaDenetle();
            return Degistir("Yedeği geri yükleme", yedek.DbYolu, yedek.FotoKlasoru, null);
        }

        // Güvenlik yedeği al, işaretle, veriyi değiştir, işareti kaldır. Hata olursa güvenlik yedeği geri konur;
        // süreç kapanırsa bunu sonraki açılış yapar (YarimKalaniGeriAl).
        private static Yedek Degistir(string islemAdi, string yeniDb, string yeniFotolar, Action sonra)
        {
            var guvenlik = YedekAlKilitli();
            IsaretYaz(guvenlik.Ad, islemAdi);
            bool degisti = false;
            try
            {
                Yerlestir(yeniDb, yeniFotolar, ref degisti);
                sonra?.Invoke();
                DosyaIslemleri.Sil(IsaretYolu);
            }
            catch (Exception ex) when (degisti)
            {
                throw GeriAl(guvenlik, ex);
            }
            catch
            {
                DosyaIslemleri.Sil(IsaretYolu); // canlı veriye dokunulmadı
                throw;
            }
            return guvenlik;
        }

        /// <summary>
        /// Önceki çalışmada yarıda kalmış sıfırlama ya da geri yükleme varsa güvenlik yedeğini geri koyar ve kullanıcıya
        /// söylenecek metni döndürür; yoksa null. Kilit çağıranda.
        /// </summary>
        internal static string YarimKalaniGeriAl()
        {
            if (!File.Exists(IsaretYolu)) return null;
            string[] satirlar = File.ReadAllLines(IsaretYolu);
            string islemAdi = satirlar.Length > 1 ? satirlar[1] : "Sıfırlama ya da geri yükleme";
            if (satirlar.Length == 0 || !AdDeseni.IsMatch(satirlar[0]) || !File.Exists(DbYolu(satirlar[0])))
            {
                DosyaIslemleri.Sil(IsaretYolu);
                return $"{islemAdi} yarıda kalmıştı ve işlemden önce alınan yedek bulunamadığı için geri alınamadı. " +
                       "Kayıtları ve fotoğrafları denetleyin; gerekirse Ayarlar → Yedeği geri yükle ile eski bir yedeğe dönün.";
            }
            try
            {
                bool _ = false;
                Yerlestir(DbYolu(satirlar[0]), FotoYolu(satirlar[0]), ref _);
                DosyaIslemleri.Sil(IsaretYolu);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new InvalidOperationException($"{islemAdi} yarıda kalmıştı; önceki veri geri konamadı: {HataBildirimi.Cevir(ex)}\n" +
                    $"Programın öbür kopyalarını kapatıp yeniden açın, işlem yeniden denenecek. Önceki veri Yedekler klasöründe: {satirlar[0]}", ex);
            }
            return $"{islemAdi} yarıda kalmıştı. İşlemden önceki kayıtlar ve fotoğraflar geri yüklendi ({satirlar[0]}).";
        }

        private static void IsaretYaz(string yedekAdi, string islemAdi)
        {
            string gecici = IsaretYolu + ".tmp";
            using (var dosya = new FileStream(gecici, FileMode.Create))
            {
                dosya.Write(System.Text.Encoding.UTF8.GetBytes(yedekAdi + "\n" + islemAdi));
                dosya.Flush(flushToDisk: true);
            }
            File.Move(gecici, IsaretYolu, overwrite: true);
        }

        // Veritabanını açık tutan başka bir program varken dosya değiştirilemez; daha hiçbir şey yapılmadan söylenir
        private static void BaskaKopyaDenetle()
        {
            HavuzuBosalt();
            if (!File.Exists(Veritabani.DosyaYolu)) return;
            try
            {
                using var dosya = new FileStream(Veritabani.DosyaYolu, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException("Programın başka bir kopyası açık. Onu kapatıp yeniden deneyin; veride değişiklik yapılmadı.", ex);
            }
        }

        // Verilen veritabanını ve fotoğrafları yerine koyar. degisti: canlı veritabanı dosyası değiştirildi.
        private static void Yerlestir(string yeniDb, string yeniFotolar, ref bool degisti)
        {
            HavuzuBosalt();
            // Yarıda kesilirse eski dosya yerinde kalsın: önce geçici kopya, sonra tek adımda yer değiştirme
            string gecici = Veritabani.DosyaYolu + ".geri";
            try
            {
                DosyaIslemleri.Kopyala(yeniDb, gecici, uzerineYaz: true);
                File.Move(gecici, Veritabani.DosyaYolu, overwrite: true);
                degisti = true;
            }
            finally
            {
                DosyaIslemleri.Sil(gecici);
            }
            GunlukDosyalariniSil(); // eski veritabanının günlüğü yeni dosyaya uygulanmasın

            KullaniciFotolariniSil();
            if (Directory.Exists(yeniFotolar))
                DosyaIslemleri.KlasorKopyala(yeniFotolar, Veritabani.FotoKlasoru, atla: GorselKatalogu.KatalogAltKlasoru);
        }

        // İşlem canlı veriyi değiştirdikten sonra hata verdi: güvenlik yedeğini geri koy.
        private static YedekHatasi GeriAl(Yedek guvenlik, Exception hata)
        {
            HataBildirimi.Gunlukle(hata);
            string neden = HataBildirimi.Cevir(hata);
            try
            {
                bool _ = false;
                Yerlestir(guvenlik.DbYolu, guvenlik.FotoKlasoru, ref _);
                DosyaIslemleri.Sil(IsaretYolu);
                return new YedekHatasi(neden + "\n\nÖnceki durum geri yüklendi; veride değişiklik olmadı.", hata, yenidenBaslatilmali: false);
            }
            catch (Exception geriHata)
            {
                HataBildirimi.Gunlukle(geriHata);
                return new YedekHatasi(neden + "\n\nÖnceki durum da geri yüklenemedi: " + HataBildirimi.Cevir(geriHata) +
                    $"\nProgram yeniden başlatılacak ve önceki veriyi geri yüklemeyi yeniden deneyecek. Önceki veri Yedekler klasöründe: {guvenlik.Ad}.",
                    hata, yenidenBaslatilmali: true);
            }
        }

        /// <summary>Programı yeniden açar ve bu örneği kapatır.</summary>
        public static void YenidenBaslat()
        {
            Process.Start(YenidenBaslatmaBilgisi(Environment.ProcessPath, Environment.GetCommandLineArgs()));
            Application.Exit();
        }

        // komutSatiri[0] .NET'te her açılışta giriş dll'idir; "dotnet TeknikServis.dll" ile açıldıysa süreç dotnet.exe'dir
        // ve dll argüman olarak verilmelidir, exe ile açıldıysa verilmez.
        internal static ProcessStartInfo YenidenBaslatmaBilgisi(string surecYolu, string[] komutSatiri)
        {
            var bilgi = new ProcessStartInfo(surecYolu) { UseShellExecute = false };
            bool dotnetIle = string.Equals(Path.GetFileNameWithoutExtension(surecYolu), "dotnet", StringComparison.OrdinalIgnoreCase);
            foreach (string arguman in komutSatiri.Skip(dotnetIle ? 0 : 1))
                bilgi.ArgumentList.Add(arguman);
            return bilgi;
        }

        private static void HavuzuBosalt() => SqliteConnection.ClearAllPools();

        // Yedek kendi sürümünün bütün tablo ve sütunlarını taşımalı, yabancı anahtarları tutmalı ve giriş yapabilecek bir müdürü olmalı.
        // Değilse mevcut veriye dokunmadan durulur.
        private static void Dogrula(string yol)
        {
            try
            {
                using var b = new SqliteConnection(new SqliteConnectionStringBuilder
                    { DataSource = yol, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString());
                b.Open();
                if (IlkSutun(b, "PRAGMA quick_check").First() != "ok") throw new InvalidOperationException("dosyanın bütünlüğü bozulmuş.");
                Goc.SurumDenetle(b); // yeni sürüm veritabanı açılışta reddedilir; geri yüklenirse program açılmaz

                using (var beklenen = new SqliteConnection("Data Source=:memory:"))
                {
                    beklenen.Open();
                    Veritabani.SemaKur(beklenen, Goc.Surum(b));
                    const string sema = "SELECT t.name || '.' || s.name FROM sqlite_master t JOIN pragma_table_info(t.name) s " +
                                        "WHERE t.type = 'table' AND t.name NOT LIKE 'sqlite~_%' ESCAPE '~'";
                    string eksik = IlkSutun(beklenen, sema).Except(IlkSutun(b, sema), StringComparer.OrdinalIgnoreCase).FirstOrDefault();
                    if (eksik != null) throw new InvalidOperationException($"beklenen veri eksik ({eksik}).");
                }
                if (IlkSutun(b, "SELECT AdSoyad FROM Kullanicilar WHERE Rol = 'Mudur' AND AktifMi = 1").Count == 0)
                    throw new InvalidOperationException("içinde giriş yapabilecek müdür hesabı yok.");
                if (IlkSutun(b, "PRAGMA foreign_key_check").Count > 0)
                    throw new InvalidOperationException("kayıtlar arasındaki bağlantılar kopuk.");
            }
            catch (Exception ex) when (ex is SqliteException or InvalidOperationException or GocHatasi)
            {
                string neden = ex is SqliteException { SqliteErrorCode: 11 or 26 } ? "dosya bozuk ya da veritabanı değil." : HataBildirimi.Cevir(ex);
                throw new InvalidOperationException("Yedek dosyası kullanılamaz, geri yükleme yapılmadı: " + neden + " Mevcut veriye dokunulmadı.", ex);
            }
        }

        private static List<string> IlkSutun(SqliteConnection baglanti, string sql)
        {
            using var komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            using var okuyucu = komut.ExecuteReader();
            var liste = new List<string>();
            while (okuyucu.Read()) liste.Add(okuyucu.IsDBNull(0) ? "" : okuyucu.GetString(0));
            return liste;
        }

        internal static void GunlukDosyalariniSil()
        {
            foreach (string ek in new[] { "-journal", "-wal", "-shm" })
                DosyaIslemleri.Sil(Veritabani.DosyaYolu + ek);
        }

        // Fotograflar klasöründe katalog alt klasörü dışındaki her şey
        private static void KullaniciFotolariniSil()
        {
            if (!Directory.Exists(Veritabani.FotoKlasoru)) return;
            foreach (string dosya in Directory.GetFiles(Veritabani.FotoKlasoru))
                DosyaIslemleri.Sil(dosya);
            foreach (string klasor in Directory.GetDirectories(Veritabani.FotoKlasoru))
                if (!string.Equals(Path.GetFileName(klasor), GorselKatalogu.KatalogAltKlasoru, StringComparison.OrdinalIgnoreCase))
                    DosyaIslemleri.KlasorSil(klasor);
        }

        private static string DbYolu(string ad) => Path.Combine(YedekKlasoru, ad + ".db");
        private static string GeciciDbYolu(string ad) => DbYolu(ad) + ".tmp";
        private static string FotoYolu(string ad) => Path.Combine(YedekKlasoru, ad + FotoUzantisi);

        private static Yedek Oku(string ad)
        {
            var eslesme = AdDeseni.Match(ad);
            DateTime tarih = eslesme.Success
                ? DateTime.ParseExact(eslesme.Groups[1].Value, "yyyyMMdd-HHmm", CultureInfo.InvariantCulture)
                : File.GetLastWriteTime(DbYolu(ad));
            int sira = eslesme.Success && eslesme.Groups[2].Success ? int.Parse(eslesme.Groups[2].Value[1..], CultureInfo.InvariantCulture) : 1;
            return new Yedek(ad, DbYolu(ad), FotoYolu(ad), tarih, sira);
        }
    }
}
