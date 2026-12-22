using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>Aynı seri no'nun teslim edilmiş ve garanti bitişi yazılmış bir önceki işlemi.</summary>
    public record GarantiKaydi(long ServisId, string FisNo, DateTime Teslim, DateTime Bitis, string Islem, string Parcalar)
    {
        public bool Suruyor => Bitis.Date > DateTime.Today;
    }

    /// <summary>Garanti adaylığı, teknisyen kararı, Müdür itirazı ve garanti bitişi.</summary>
    public static class GarantiIslemleri
    {
        public const int EnFazlaTeknisyenFoto = 4;
        public const string Diger = "Diğer";
        public const string FarkliAriza = "Farklı arıza";

        /// <summary>Seri no ya da model değişip adaylık yeniden başlayınca eski kanıt fotoğraflarının açıklaması.</summary>
        public const string OncekiInceleme = "Önceki garanti incelemesi";
        private const string GecerliKanit = "ServisID = @s AND Tur = 'Teknisyen' AND IFNULL(Aciklama, '') <> @onceki";

        public static readonly string[] KullaniciHatasiSebepleri = { "Fiziksel darbe", "Sıvı teması", "Yetkisiz müdahale", Diger };

        // ================= Önceki işlem =================

        /// <summary>Bu seri no'nun bitişi en ileri olan önceki işlemi (süren ya da dolmuş); yoksa null.</summary>
        public static GarantiKaydi SonGaranti(string seriNo)
        {
            var t = Veritabani.Tablo(
                "SELECT s.ServisID FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "WHERE c.SeriNo = @s COLLATE NOCASE AND s.TeslimTarihi IS NOT NULL AND s.GarantiBitis IS NOT NULL " +
                "ORDER BY s.GarantiBitis DESC, s.TeslimTarihi DESC LIMIT 1", ("@s", (seriNo ?? "").Trim()));
            return t.Rows.Count == 0 ? null : Kayit(Convert.ToInt64(t.Rows[0][0]));
        }

        /// <summary>Verilen servis kaydının garanti özeti (karar ekranı); kayıt yoksa null.</summary>
        public static GarantiKaydi Kayit(long servisId)
        {
            var t = Veritabani.Tablo("SELECT FisNo, TeslimTarihi, GarantiBitis FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId));
            if (t.Rows.Count == 0) return null;
            var parcalar = Veritabani.Tablo(
                "SELECT p.ParcaAdi || ' × ' || t.Adet FROM ParcaTalepleri t JOIN Parcalar p ON p.ParcaID = t.ParcaID " +
                "WHERE t.ServisID = @s AND t.Durum = 'Verildi'", ("@s", servisId));
            var r = t.Rows[0];
            return new(servisId, Convert.ToString(r["FisNo"]), KabulIslemleri.TarihOku(r["TeslimTarihi"]),
                       KabulIslemleri.TarihOku(r["GarantiBitis"]), IslemAdi(servisId),
                       string.Join(", ", parcalar.Rows.Cast<DataRow>().Select(p => Convert.ToString(p[0]))));
        }

        // Onaylanan ilk teklif; garanti onarımında (yalnız ek iş olabilir) ilk teklif olmadığından zincirde geriye gidilir.
        private static string IslemAdi(long servisId)
        {
            var gorulen = new HashSet<long>();
            string ariza = null;
            long? sira = servisId;
            while (sira is long id && gorulen.Add(id))
            {
                if (Veritabani.Deger("SELECT Aciklama FROM Teklifler WHERE ServisID = @s AND Durum = 'Onaylandı' AND EkNo = 0 LIMIT 1",
                                     ("@s", id)) is string teklif)
                    return teklif;
                ariza ??= Veritabani.Deger("SELECT ArizaTanimi FROM ServisKayitlari WHERE ServisID = @s", ("@s", id)) as string;
                sira = Veritabani.Deger("SELECT OncekiServisID FROM ServisKayitlari WHERE ServisID = @s", ("@s", id)) as long?;
            }
            return ariza ?? "-";
        }

        /// <summary>
        /// Kaydın garanti adaylığını seri no'ya göre baştan yazar (kabulde ve seri no düzeltmesinde).
        /// Geliş günü süren bir garanti varsa Aday + OncekiServisID, yoksa boş.
        /// </summary>
        public static void YenidenDegerlendir(SqliteConnection b, SqliteTransaction t, long servisId)
        {
            object onceki = Tek(b, t,
                "SELECT o.ServisID FROM ServisKayitlari s " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Cihazlar oc ON oc.SeriNo = c.SeriNo COLLATE NOCASE " +
                "JOIN ServisKayitlari o ON o.CihazID = oc.CihazID AND o.ServisID <> s.ServisID " +
                "WHERE s.ServisID = @s AND o.TeslimTarihi <= s.GelisTarihi AND o.GarantiBitis > date(s.GelisTarihi) " +
                "ORDER BY o.GarantiBitis DESC, o.TeslimTarihi DESC LIMIT 1", ("@s", servisId));
            Komut(b, t, "UPDATE ServisKayitlari SET GarantiDurumu = @d, OncekiServisID = @o, GarantiSebebi = NULL, " +
                        "GarantiKapsaminda = 0 WHERE ServisID = @s",
                  ("@d", onceki == null ? null : GarantiDurumu.Aday), ("@o", onceki), ("@s", servisId));
            // Önceki adaylığın fotoğrafı kayıtta kalır ama yeni kararın kanıtı sayılmaz
            Komut(b, t, "UPDATE ServisFotograflari SET Aciklama = @a WHERE ServisID = @s AND Tur = 'Teknisyen'",
                  ("@a", OncekiInceleme), ("@s", servisId));
        }

        // ================= Metinler =================

        /// <summary>
        /// Müşterinin göreceği garanti durumu; garantiyle ilgisi yoksa null. İç gerekçe içermez.
        /// sonuclandi: iade edilen ya da kapanan kayıt (inceleme artık sürmüyor); ekIs: onaylı ek işlerin tutarı.
        /// </summary>
        public static string MusteriMetni(string garantiDurumu, string sebep, bool sonuclandi = false, decimal ekIs = 0) => garantiDurumu switch
        {
            GarantiDurumu.Aday => sonuclandi ? null : "Garanti incelemesi sürüyor",
            GarantiDurumu.Kapsamda => ekIs > 0 ? $"Garanti kapsamında, ek iş {Yardimci.Para(ekIs)}" : "Garanti kapsamında, ücretsiz",
            GarantiDurumu.Disi => "Garanti dışı: " + sebep,
            _ => null
        };

        /// <summary>Garanti adayı olmuş (ya da kapsamdaki) kayıtta teklif reddedilirse inceleme ücreti alınmaz.</summary>
        public static bool IncelemeUcretiYok(long servisId) => Convert.ToInt64(Veritabani.Deger(
            "SELECT GarantiKapsaminda = 1 OR GarantiDurumu IS NOT NULL FROM ServisKayitlari WHERE ServisID = @s",
            ("@s", servisId)) ?? 0L) == 1;

        /// <summary>Teklif reddedilmeden önce gösterilen ücret bilgisi (müşteri ekranı ve telefonla ret aynı metni kullanır).</summary>
        public static string RetUcretiMetni(long servisId) => IncelemeUcretiYok(servisId)
            ? "Garanti başvurusu olduğu için inceleme ücreti alınmaz."
            : $"Teslimde arıza tespiti için {Yardimci.Para(KabulIslemleri.Ayar("IncelemeUcreti", 250))} inceleme ücreti alınır.";

        /// <summary>Onaylanmış ek işlerin toplamı; garanti kapsamındaki işte ücretli olan tek kısım. İadede yapılmış iş yoktur, 0.</summary>
        public static decimal EkIsTutari(long servisId) => Convert.ToDecimal(Veritabani.Deger(EkIsToplami, ("@s", servisId)));

        private const string EkIsToplami =
            "SELECT COALESCE(SUM(Tutar), 0) FROM Teklifler WHERE ServisID = @s AND Durum = 'Onaylandı' AND EkNo > 0 " +
            "AND NOT EXISTS (SELECT 1 FROM ServisKayitlari WHERE ServisID = @s AND IadeMi = 1)";

        // ================= Garanti bitişi =================

        /// <summary>
        /// Teslimde yazılacak garanti bitişi (yyyy-MM-dd). İadede yok; kapsamdaki işte önceki işlemin bitişi korunur;
        /// ücretli tamirde teslim + garanti günü.
        /// </summary>
        public static string GarantiBitisi(long servisId, DateTime teslim, bool iade)
        {
            if (iade) return null;
            var t = Veritabani.Tablo(
                "SELECT s.GarantiDurumu, s.GarantiKapsaminda, s.OncekiServisID, c.SeriNo FROM ServisKayitlari s " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID WHERE s.ServisID = @s", ("@s", servisId));
            var r = t.Rows[0];
            bool kapsamda = r["GarantiDurumu"] as string == GarantiDurumu.Kapsamda || Convert.ToInt64(r["GarantiKapsaminda"]) == 1;
            if (!kapsamda)
                return teslim.AddDays(KabulIslemleri.Ayar("GarantiGun", 90)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            // Eski (göç öncesi) garanti kayıtlarında OncekiServisID boş olabilir
            object onceki = r["OncekiServisID"] != DBNull.Value ? r["OncekiServisID"] : Veritabani.Deger(
                "SELECT s.ServisID FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "WHERE c.SeriNo = @n COLLATE NOCASE AND s.ServisID <> @s AND s.GarantiBitis IS NOT NULL " +
                "ORDER BY s.GarantiBitis DESC LIMIT 1", ("@n", r["SeriNo"]), ("@s", servisId));
            return Veritabani.Deger("SELECT GarantiBitis FROM ServisKayitlari WHERE ServisID = @s", ("@s", onceki ?? 0)) as string;
        }

        // ================= Teknisyen =================

        /// <summary>Kararda kanıt olacak teknisyen fotoğrafları; kabul fotoğraflarından ayrı sayılır.</summary>
        public static void TeknisyenFotografiEkle(long servisId, IEnumerable<string> yollar)
        {
            var kopyalanan = new List<string>();
            try
            {
                Islem((b, t) =>
                {
                    AtananOnKontrol(b, t, servisId);
                    if (Durumu(b, t, servisId) != GarantiDurumu.Aday)
                        throw new InvalidOperationException("Garanti kararı bekleyen bir kayıt değil.");
                    string fisNo = (string)Tek(b, t, "SELECT FisNo FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId));
                    long sayi = TeknisyenFotoSayisi(b, t, servisId);
                    foreach (string yol in yollar)
                    {
                        if (++sayi > EnFazlaTeknisyenFoto)
                            throw new InvalidOperationException($"En fazla {EnFazlaTeknisyenFoto} teknisyen fotoğrafı eklenebilir.");
                        string dosya = $"{fisNo}_T{sayi}_{Guid.NewGuid().ToString("N")[..6]}{Path.GetExtension(yol).ToLowerInvariant()}";
                        string hedef = Path.Combine(Veritabani.FotoKlasoru, dosya);
                        FotoKabul.Kopyala(yol, hedef);
                        kopyalanan.Add(hedef);
                        Komut(b, t, "INSERT INTO ServisFotograflari (ServisID, FotoDosya, Aciklama, Tur) VALUES (@s, @f, 'Garanti incelemesi', 'Teknisyen')",
                              ("@s", servisId), ("@f", dosya));
                    }
                });
            }
            catch
            {
                foreach (string dosya in kopyalanan) DosyaIslemleri.Sil(dosya);
                throw;
            }
        }

        /// <summary>Kapsamında: teklif ve müşteri onayı atlanır, Ön kontrol → Tamirde, ücret 0 ₺.</summary>
        public static void KapsamindaKarari(long servisId, string gerekce = null) => Islem((b, t) =>
        {
            AtananOnKontrol(b, t, servisId);
            // Göçle gelen eski garanti kayıtları zaten "Kapsamda"; onlar da buradan tamire geçer
            if (Durumu(b, t, servisId) is not (GarantiDurumu.Aday or GarantiDurumu.Kapsamda))
                throw new InvalidOperationException("Garanti adayı olmayan kayıt kapsama alınamaz.");
            KapsamaAl(b, t, servisId, Durumlar.OnKontrol, "Garanti kapsamında, ücretsiz onarıma alındı", gerekce);
        });

        /// <summary>
        /// Garanti dışı: kullanıcı hatasında sebep listesi + en az bir teknisyen fotoğrafı, farklı arızada kısa açıklama.
        /// Kayıt Ön kontrol'de kalır, normal teklif hazırlanır. Açıklama yalnız iç notta durur.
        /// </summary>
        public static void DisiKarari(long servisId, string sebep, string aciklama = null) => Islem((b, t) =>
        {
            AtananOnKontrol(b, t, servisId);
            if (Durumu(b, t, servisId) != GarantiDurumu.Aday)
                throw new InvalidOperationException("Garanti kararı bekleyen bir kayıt değil.");
            bool farkli = sebep == FarkliAriza;
            if (!farkli && !KullaniciHatasiSebepleri.Contains(sebep))
                throw new InvalidOperationException("Garanti dışı sebebi seçin.");
            aciklama = GirdiDenetimi.Sinirla("Açıklama", aciklama, GirdiDenetimi.GerekceSiniri);
            if ((farkli || sebep == Diger) && string.IsNullOrEmpty(aciklama))
                throw new InvalidOperationException("Kısa bir açıklama yazın.");
            if (!farkli && TeknisyenFotoSayisi(b, t, servisId) == 0)
                throw new InvalidOperationException("Kullanıcı hatasında en az bir teknisyen fotoğrafı gerekir.");

            Komut(b, t, "UPDATE ServisKayitlari SET GarantiDurumu = 'Disi', GarantiSebebi = @n, GarantiKapsaminda = 0 WHERE ServisID = @s",
                  ("@n", sebep), ("@s", servisId));
            Hareket(b, t, servisId, Durumlar.OnKontrol, Durumlar.OnKontrol, MusteriMetni(GarantiDurumu.Disi, sebep));
            if (!string.IsNullOrEmpty(aciklama))
                ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Garanti, $"Garanti dışı ({sebep}): {aciklama}", islem: t);
        });

        /// <summary>Teklif ekranı ve iş kuralı: karar verilmeden ya da garanti kapsamındayken teklif kaydedilemez.</summary>
        public static void TeklifDenetle(SqliteConnection b, SqliteTransaction t, long servisId)
        {
            string durum = Durumu(b, t, servisId);
            if (durum == GarantiDurumu.Aday)
                throw new InvalidOperationException("Önce garanti kararını verin.");
            if (durum == GarantiDurumu.Kapsamda)
                throw new InvalidOperationException("Garanti kapsamındaki işe teklif hazırlanmaz.");
        }

        // ================= Müdür =================

        /// <summary>Garanti itirazı: Disi + Teklif bekliyor → teklifler iptal, Kapsamda, Tamirde (sipariş sürüyorsa Parça bekliyor), 0 ₺, bildirim.</summary>
        public static void KararItirazi(long servisId, string gerekce) => Islem((b, t) =>
        {
            if (Oturum.Rol != Rol.Mudur)
                throw new InvalidOperationException("Garanti kararını yalnız müdür değiştirebilir.");
            gerekce = ServisIslemleri.GerekceKontrol(gerekce);
            if (Durumu(b, t, servisId) != GarantiDurumu.Disi)
                throw new InvalidOperationException("Yalnız garanti dışı sayılan kaydın kararı değiştirilebilir.");
            KapsamaAl(b, t, servisId, Durumlar.TeklifBekliyor, "Garanti kararı değişti: kapsamında, ücretsiz onarıma alındı", gerekce);
        });

        // ================= Yardımcılar =================

        private static void KapsamaAl(SqliteConnection b, SqliteTransaction t, long servisId, string eski, string aciklama, string gerekce)
        {
            // Siparişi süren parça varsa iş "Parça bekliyor"dan sürer; Geldi onu Tamirde'ye alır
            string yeni = (long)Tek(b, t, "SELECT COUNT(*) FROM ParcaTalepleri WHERE ServisID = @s AND Durum = 'Sipariş edildi'",
                                    ("@s", servisId)) > 0 ? Durumlar.ParcaBekliyor : Durumlar.Tamirde;
            Komut(b, t, "UPDATE Teklifler SET Durum = 'Reddedildi', GarantiIptali = 1 WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@s", servisId));
            long n = Komut(b, t, "UPDATE ServisKayitlari SET Durum = @y, GarantiDurumu = 'Kapsamda', GarantiSebebi = NULL, " +
                                 $"GarantiKapsaminda = 1, Ucret = ({EkIsToplami}) WHERE ServisID = @s AND Durum = @e",
                           ("@y", yeni), ("@s", servisId), ("@e", eski));
            if (n != 1)
                throw new InvalidOperationException($"Kaydın durumu \"{eski}\" değil; ekranı yenileyin.");
            Hareket(b, t, servisId, eski, yeni, aciklama);
            gerekce = GirdiDenetimi.Sinirla("Gerekçe", gerekce, GirdiDenetimi.GerekceSiniri);
            if (gerekce.Length > 0)
                ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Garanti, gerekce, islem: t);
            string fisNo = (string)Tek(b, t, "SELECT FisNo FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId));
            decimal ekIs = Convert.ToDecimal(Tek(b, t, EkIsToplami, ("@s", servisId)));
            string mesaj = ekIs == 0
                ? $"{fisNo} numaralı cihazınız garanti kapsamında ücretsiz onarılacak."
                : $"{fisNo} numaralı cihazınızın ilk işi garanti kapsamında ücretsiz yapılacak. Onayladığınız ek iş ücretlidir: {Yardimci.Para(ekIs)}.";
            Komut(b, t, "INSERT INTO Bildirimler (ServisID, Mesaj, Okundu, Tarih) VALUES (@s, @m, 0, @t)",
                  ("@s", servisId), ("@m", mesaj), ("@t", Simdi()));
        }

        private static void AtananOnKontrol(SqliteConnection b, SqliteTransaction t, long servisId)
        {
            object atanan = Tek(b, t, "SELECT TeknisyenID FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId));
            if (Oturum.Rol != Rol.Teknisyen || atanan == null || Convert.ToInt64(atanan) != Oturum.Id)
                throw new InvalidOperationException("Bu işlemi yalnız kayda atanan teknisyen yapabilir.");
            if (Tek(b, t, "SELECT Durum FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string != Durumlar.OnKontrol)
                throw new InvalidOperationException($"Garanti kararı yalnız \"{Durumlar.OnKontrol}\" durumunda verilir.");
        }

        private static string Durumu(SqliteConnection b, SqliteTransaction t, long servisId) =>
            Tek(b, t, "SELECT GarantiDurumu FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string;

        /// <summary>Şimdiki adaylıkta çekilen kanıt fotoğrafları, ekleniş sırasıyla.</summary>
        public static List<string> KanitFotograflari(long servisId) => Veritabani.Tablo(
            "SELECT FotoDosya FROM ServisFotograflari WHERE " + GecerliKanit + " ORDER BY FotoID",
            ("@s", servisId), ("@onceki", OncekiInceleme)).Rows.Cast<DataRow>().Select(r => (string)r["FotoDosya"]).ToList();

        /// <summary>
        /// Oturumun görebileceği fotoğraflar (FotoDosya, Aciklama, Tur). Personel hepsini görür; müşteri ve hızlı sorgu
        /// ön kontrol ve son kontrol fotoğraflarını görür, teknisyen fotoğrafını yalnız "Garanti dışı" kararının kanıtı olarak görür.
        /// </summary>
        public static DataTable GorunurFotograflar(long servisId) => Veritabani.Tablo(
            "SELECT FotoDosya, Aciklama, Tur FROM ServisFotograflari WHERE ServisID = @s AND (@personel = 1 OR Tur IN ('Kabul','SonKontrol') OR (" + GecerliKanit +
            " AND (SELECT GarantiDurumu FROM ServisKayitlari WHERE ServisID = @s) = @disi)) ORDER BY FotoID",
            ("@s", servisId), ("@personel", Oturum.PersonelMi ? 1 : 0), ("@onceki", OncekiInceleme), ("@disi", GarantiDurumu.Disi));

        private static long TeknisyenFotoSayisi(SqliteConnection b, SqliteTransaction t, long servisId) =>
            (long)Tek(b, t, "SELECT COUNT(*) FROM ServisFotograflari WHERE " + GecerliKanit, ("@s", servisId), ("@onceki", OncekiInceleme));

        private static void Hareket(SqliteConnection b, SqliteTransaction t, long servisId, string eski, string yeni, string aciklama) =>
            Komut(b, t, "INSERT INTO ServisHareketleri (ServisID, KullaniciID, EskiDurum, YeniDurum, Aciklama, Tarih) " +
                        "VALUES (@s, @k, @e, @y, @a, @t)",
                  ("@s", servisId), ("@k", Oturum.Id), ("@e", eski), ("@y", yeni), ("@a", aciklama), ("@t", Simdi()));

        private static string Simdi() => Yardimci.VeritabaniTarihi(DateTime.Now);

        private static void Islem(Action<SqliteConnection, SqliteTransaction> is_)
        {
            using var b = Veritabani.Baglanti();
            using var t = Yazma.Baslat(b);
            is_(b, t);
            t.Commit();
        }

        private static int Komut(SqliteConnection b, SqliteTransaction t, string sql, params (string ad, object deger)[] p)
        {
            using var k = Hazirla(b, t, sql, p);
            return k.ExecuteNonQuery();
        }

        private static object Tek(SqliteConnection b, SqliteTransaction t, string sql, params (string ad, object deger)[] p)
        {
            using var k = Hazirla(b, t, sql, p);
            object sonuc = k.ExecuteScalar();
            return sonuc == DBNull.Value ? null : sonuc;
        }

        private static SqliteCommand Hazirla(SqliteConnection b, SqliteTransaction t, string sql, (string ad, object deger)[] p)
        {
            var k = b.CreateCommand();
            k.Transaction = t;
            k.CommandText = sql;
            foreach (var (ad, deger) in p)
                k.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
            return k;
        }
    }
}
