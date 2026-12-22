using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>ServisFotograflari.Tur değerleri.</summary>
    public static class FotoTuru
    {
        public const string Kabul = "Kabul";
        public const string Teknisyen = "Teknisyen";
        public const string SonKontrol = "SonKontrol";
    }

    /// <summary>"Kaydı düzenle" formunun alanları. Seri no, model ve müşteri yalnız "Kabul edildi" iken değişir.</summary>
    public record KayitAlanlari(long MusteriId, long ModelId, string SeriNo, string Ariza, string Aksesuarlar,
                                string GorunurHasar, string OnKontrolNotu, bool AciliyorMu, string GelisSekli,
                                long? GelisFirmaId, string GelisTakipNo);

    public record TeknisyenYuku(int Id, string Ad, int AcikIs);

    /// <summary>Açık işlerin devri: HedefId null ise aktif teknisyenlere iş yüküne göre dağıtılır.</summary>
    public record IsAktarimi(int? HedefId);

    /// <summary>Kayıt ve fotoğraf düzeltme, teknisyen değişimi, iş aktarımı, bekleme etiketi.</summary>
    public static partial class ServisIslemleri
    {
        internal const string AcikKayit = "Durum NOT IN ('" + Durumlar.TeslimEdildi + "', '" + Durumlar.IadeEdildi + "')";

        // ================= Düzeltme kilidi =================

        /// <summary>
        /// "Kabul edildi"de her zaman (karardan sonra geri gönderilen kayıt da), "Ön kontrol"de garanti kararı verilene kadar.
        /// </summary>
        public static bool DuzenlemeAcik(string durum, string garantiDurumu) =>
            durum == Durumlar.KabulEdildi ||
            durum == Durumlar.OnKontrol && garantiDurumu is not (GarantiDurumu.Kapsamda or GarantiDurumu.Disi);

        /// <summary>Rol ve kilidi denetler, kaydın durumunu döndürür.</summary>
        private static string DuzenlemeKontrol(SqliteConnection b, SqliteTransaction t, int servisId)
        {
            RolKontrol(Rol.Kabul, "Kayıt ve fotoğrafları yalnız kabul personeli düzeltebilir.");
            using var k = Hazirla(b, t, "SELECT Durum, GarantiDurumu FROM ServisKayitlari WHERE ServisID = @s",
                                  new (string, object)[] { ("@s", servisId) });
            using var o = k.ExecuteReader();
            if (!o.Read()) throw new InvalidOperationException("Servis kaydı bulunamadı.");
            string durum = o.GetString(0);
            if (!DuzenlemeAcik(durum, o.IsDBNull(1) ? null : o.GetString(1)))
                throw new InvalidOperationException("Bu kayıt artık düzeltmeye kapalı (teklif ya da garanti aşamasına geçti).");
            return durum;
        }

        private static void RolKontrol(Rol rol, string mesaj)
        {
            if (Oturum.Rol != rol || Oturum.Id <= 0) throw new InvalidOperationException(mesaj);
        }

        private static void DuzeltmeNotu(SqliteConnection b, SqliteTransaction t, int servisId, string metin) =>
            ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Duzeltme, metin, null, t);

        // ================= Fotoğraf =================

        /// <summary>Kabul fotoğrafı ekler; tür başına en çok <see cref="EnFazlaFoto"/>.</summary>
        public static void FotoEkle(int servisId, IReadOnlyList<string> yollar)
        {
            if (yollar == null || yollar.Count == 0) return;
            var kopyalar = new List<string>();
            try
            {
                Islem((b, t) =>
                {
                    DuzenlemeKontrol(b, t, servisId);
                    string fisNo = FisNo(b, t, servisId);
                    int mevcut = Convert.ToInt32(Tek(b, t, "SELECT COUNT(*) FROM ServisFotograflari WHERE ServisID = @s AND Tur = @tur",
                                                     ("@s", servisId), ("@tur", FotoTuru.Kabul)));
                    if (mevcut + yollar.Count > EnFazlaFoto)
                        throw new InvalidOperationException($"En fazla {EnFazlaFoto} kabul fotoğrafı olabilir; {EnFazlaFoto - mevcut} yer var.");
                    foreach (string yol in yollar)
                    {
                        string dosya = FotoKopyala(yol, fisNo, ++mevcut);
                        kopyalar.Add(dosya);
                        string aciklama = "Ön kontrol fotoğrafı " + mevcut;
                        Komut(b, t, "INSERT INTO ServisFotograflari (ServisID, FotoDosya, Aciklama, Tur) VALUES (@s, @f, @a, @tur)",
                              ("@s", servisId), ("@f", dosya), ("@a", aciklama), ("@tur", FotoTuru.Kabul));
                        DuzeltmeNotu(b, t, servisId, $"Fotoğraf eklendi: {aciklama} ({dosya})");
                    }
                });
            }
            catch
            {
                foreach (string dosya in kopyalar) DosyayiSil(dosya);
                throw;
            }
        }

        /// <summary>Fotoğrafın dosyasını değiştirir; eski dosya kayıt yazıldıktan sonra silinir.</summary>
        public static void FotoDegistir(int fotoId, string yeniYol)
        {
            string kopya = null, eski = null;
            try
            {
                Islem((b, t) =>
                {
                    var (servisId, dosya, aciklama) = KabulFotosu(b, t, fotoId);
                    DuzenlemeKontrol(b, t, servisId);
                    eski = dosya;
                    kopya = FotoKopyala(yeniYol, FisNo(b, t, servisId), 1);
                    Komut(b, t, "UPDATE ServisFotograflari SET FotoDosya = @f WHERE FotoID = @id", ("@f", kopya), ("@id", fotoId));
                    DuzeltmeNotu(b, t, servisId, $"Fotoğraf değiştirildi ({aciklama}): {dosya} → {kopya}");
                });
            }
            catch
            {
                if (kopya != null) DosyayiSil(kopya);
                throw;
            }
            KullanilmiyorsaSil(eski);
        }

        public static void FotoSil(int fotoId)
        {
            string eski = null;
            Islem((b, t) =>
            {
                var (servisId, dosya, aciklama) = KabulFotosu(b, t, fotoId);
                DuzenlemeKontrol(b, t, servisId);
                eski = dosya;
                Komut(b, t, "DELETE FROM ServisFotograflari WHERE FotoID = @id", ("@id", fotoId));
                DuzeltmeNotu(b, t, servisId, $"Fotoğraf silindi: {aciklama} ({dosya})");
            });
            KullanilmiyorsaSil(eski);
        }

        public static void FotoAciklamaDegistir(int fotoId, string yeni) => Islem((b, t) =>
        {
            var (servisId, _, eski) = KabulFotosu(b, t, fotoId);
            DuzenlemeKontrol(b, t, servisId);
            yeni = GirdiDenetimi.Sinirla("Fotoğraf açıklaması", yeni, GirdiDenetimi.NotSiniri, eski);
            if (yeni == eski) return;
            Komut(b, t, "UPDATE ServisFotograflari SET Aciklama = @a WHERE FotoID = @id", ("@a", yeni), ("@id", fotoId));
            DuzeltmeNotu(b, t, servisId, $"Fotoğraf açıklaması: {Gorunen(eski)} → {Gorunen(yeni)}");
        });

        /// <summary>Teknisyenin kanıt fotoğrafları buradan değiştirilemez.</summary>
        private static (int servisId, string dosya, string aciklama) KabulFotosu(SqliteConnection b, SqliteTransaction t, int fotoId)
        {
            using var k = Hazirla(b, t, "SELECT ServisID, FotoDosya, IFNULL(Aciklama, '') FROM ServisFotograflari " +
                                        "WHERE FotoID = @id AND Tur = @tur",
                                  new (string, object)[] { ("@id", fotoId), ("@tur", FotoTuru.Kabul) });
            using var o = k.ExecuteReader();
            if (!o.Read()) throw new InvalidOperationException("Fotoğraf bulunamadı; ekranı yenileyin.");
            return ((int)o.GetInt64(0), o.GetString(1), o.GetString(2));
        }

        /// <summary>Başka kayıt, personel ya da model aynı dosyayı kullanıyorsa dosya kalır.</summary>
        private static void KullanilmiyorsaSil(string dosya)
        {
            try
            {
                long kullanan = Convert.ToInt64(Veritabani.Deger(
                    "SELECT (SELECT COUNT(*) FROM ServisFotograflari WHERE FotoDosya = @f COLLATE NOCASE) + " +
                    "(SELECT COUNT(*) FROM Kullanicilar WHERE FotoDosya = @f COLLATE NOCASE) + " +
                    "(SELECT COUNT(*) FROM Modeller WHERE FotoDosya = @f COLLATE NOCASE)", ("@f", dosya)));
                if (kullanan == 0) DosyayiSil(dosya);
            }
            catch (SqliteException) { /* kayıt yazıldı; artık dosya kalması zararsız */ }
        }

        private static void DosyayiSil(string dosya)
        {
            try { DosyaIslemleri.Sil(Path.Combine(Veritabani.FotoKlasoru, dosya)); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* dosya kilitli: kayıt yine tutarlı */ }
        }

        // ================= Kaydı düzenle =================

        public static KayitAlanlari KayitOku(int servisId)
        {
            using var b = Veritabani.Baglanti();
            return KayitOku(b, null, servisId);
        }

        private static KayitAlanlari KayitOku(SqliteConnection b, SqliteTransaction t, int servisId)
        {
            using var k = Hazirla(b, t,
                "SELECT c.MusteriID, c.ModelID, c.SeriNo, s.ArizaTanimi, s.Aksesuarlar, s.GorunurHasar, s.OnKontrolNotu, " +
                "s.AciliyorMu, s.GelisSekli, s.GelisKargoFirmaID, s.KargoTakipNo " +
                "FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID WHERE s.ServisID = @s",
                new (string, object)[] { ("@s", servisId) });
            using var o = k.ExecuteReader();
            if (!o.Read()) throw new InvalidOperationException("Servis kaydı bulunamadı.");
            string Yazi(int i) => o.IsDBNull(i) ? "" : o.GetString(i);
            return new KayitAlanlari(o.GetInt64(0), o.GetInt64(1), Yazi(2), Yazi(3), Yazi(4), Yazi(5), Yazi(6),
                                     !o.IsDBNull(7) && o.GetInt64(7) == 1, Yazi(8), o.IsDBNull(9) ? null : o.GetInt64(9), Yazi(10));
        }

        /// <summary>
        /// Değişen alanları yazar ve eski → yeni listesini "Düzeltme" notu yapar. Değişiklik yoksa false döner.
        /// <paramref name="ilk"/> formun açıldığı andaki değerlerdir; kayıt o arada değiştiyse hata verir.
        /// </summary>
        public static bool KaydiDuzelt(int servisId, KayitAlanlari ilk, KayitAlanlari yeni)
        {
            yeni = Kirp(yeni);
            if (yeni.SeriNo.Length == 0) throw new InvalidOperationException("Seri no boş olamaz.");
            if (yeni.Ariza.Length == 0) throw new InvalidOperationException("Arıza açıklaması boş olamaz.");
            ilk = Kirp(ilk);
            GirdiDenetimi.Sinirla("Arıza açıklaması", yeni.Ariza, GirdiDenetimi.NotSiniri, ilk.Ariza);
            GirdiDenetimi.Sinirla("Aksesuar bilgisi", yeni.Aksesuarlar, GirdiDenetimi.NotSiniri, ilk.Aksesuarlar);
            GirdiDenetimi.Sinirla("Görünür hasar", yeni.GorunurHasar, GirdiDenetimi.NotSiniri, ilk.GorunurHasar);
            GirdiDenetimi.Sinirla("Ön kontrol notu", yeni.OnKontrolNotu, GirdiDenetimi.NotSiniri, ilk.OnKontrolNotu);
            // Kurala uymayan eski seri no, değiştirilmiyorsa öteki alanların düzeltilmesini engellemez
            if (yeni.SeriNo != ilk.SeriNo && SeriNoKurali.Hata(yeni.SeriNo) is string seriHatasi)
                throw new InvalidOperationException(seriHatasi);

            // Firma tablosu ayrı bağlantıdan okunur; değişmeyen geliş bilgisi yeniden sınanmaz
            if ((yeni.GelisSekli, yeni.GelisFirmaId, yeni.GelisTakipNo) != (ilk.GelisSekli, ilk.GelisFirmaId, ilk.GelisTakipNo))
            {
                var gelis = new KayitBilgisi
                {
                    GelisSekli = yeni.GelisSekli, GelisKargoFirmaId = yeni.GelisFirmaId, KargoTakipNo = yeni.GelisTakipNo
                };
                KargoIslemleri.GelisDogrula(gelis, ilk.GelisFirmaId);
                yeni = yeni with { GelisSekli = gelis.GelisSekli, GelisFirmaId = gelis.GelisKargoFirmaId, GelisTakipNo = gelis.KargoTakipNo ?? "" };
            }

            bool degisti = false;
            Islem((b, t) =>
            {
                string durum = DuzenlemeKontrol(b, t, servisId);
                var simdiki = Kirp(KayitOku(b, t, servisId));
                if (simdiki != ilk)
                    throw new InvalidOperationException("Siz düzenlerken kayıt başkası tarafından değiştirildi. Pencereyi kapatıp yeniden açın.");

                bool cihazDegisti = (yeni.MusteriId, yeni.ModelId, yeni.SeriNo) != (ilk.MusteriId, ilk.ModelId, ilk.SeriNo);
                if (cihazDegisti && durum != Durumlar.KabulEdildi)
                    throw new InvalidOperationException("Müşteri, model ve seri no yalnız \"Kabul edildi\" durumunda değiştirilebilir.");

                var farklar = Farklar(b, t, ilk, yeni);
                if (farklar.Count == 0) return;
                degisti = true;

                Komut(b, t, "UPDATE ServisKayitlari SET ArizaTanimi = @a, Aksesuarlar = @ak, GorunurHasar = @h, OnKontrolNotu = @o, " +
                            "AciliyorMu = @ac, GelisSekli = @g, GelisKargoFirmaID = @gf, KargoTakipNo = @kn WHERE ServisID = @s",
                      ("@a", yeni.Ariza), ("@ak", yeni.Aksesuarlar), ("@h", yeni.GorunurHasar), ("@o", yeni.OnKontrolNotu),
                      ("@ac", yeni.AciliyorMu ? 1 : 0), ("@g", yeni.GelisSekli), ("@gf", yeni.GelisFirmaId),
                      ("@kn", yeni.GelisTakipNo.Length == 0 ? null : yeni.GelisTakipNo), ("@s", servisId));

                // Seri no'da yalnız büyük/küçük harf farkı aynı cihazdır: yazım düzelir, cihaz satırı ve garanti kararı kalır
                bool baskaCihaz = yeni.ModelId != ilk.ModelId || !AyniSeri(yeni.SeriNo, ilk.SeriNo);
                if (baskaCihaz || yeni.MusteriId != ilk.MusteriId) CihaziDegistir(b, t, servisId, yeni);
                if (!baskaCihaz && yeni.SeriNo != ilk.SeriNo)
                    Komut(b, t, "UPDATE Cihazlar SET SeriNo = @se WHERE CihazID = (SELECT CihazID FROM ServisKayitlari WHERE ServisID = @s)",
                          ("@se", yeni.SeriNo), ("@s", servisId));
                if (baskaCihaz)
                {
                    string garanti = GarantiyiYenile(b, t, servisId);
                    if (garanti != null) farklar.Add(garanti);
                }
                DuzeltmeNotu(b, t, servisId, "Kayıt düzeltildi\n" + string.Join("\n", farklar));
            });
            return degisti;
        }

        /// <summary>Seri no'lar büyük/küçük harfe bakılmadan aynı mı.</summary>
        public static bool AyniSeri(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

        private static KayitAlanlari Kirp(KayitAlanlari k) => k with
        {
            SeriNo = k.SeriNo?.Trim() ?? "", Ariza = GirdiDenetimi.Temizle(k.Ariza), Aksesuarlar = GirdiDenetimi.Temizle(k.Aksesuarlar),
            GorunurHasar = GirdiDenetimi.Temizle(k.GorunurHasar), OnKontrolNotu = GirdiDenetimi.Temizle(k.OnKontrolNotu),
            GelisSekli = k.GelisSekli?.Trim() ?? "", GelisTakipNo = k.GelisTakipNo?.Trim() ?? ""
        };

        private static string Gorunen(string metin) => string.IsNullOrEmpty(metin) ? "(boş)" : metin;

        private static List<string> Farklar(SqliteConnection b, SqliteTransaction t, KayitAlanlari eski, KayitAlanlari yeni)
        {
            var farklar = new List<string>();
            void Fark(string ad, string e, string y)
            {
                if (e != y) farklar.Add($"{ad}: {Gorunen(e)} → {Gorunen(y)}");
            }
            string Ad(string sql, long? id) => id == null ? "" : Tek(b, t, sql, ("@id", id)) as string ?? "";

            const string musteri = "SELECT AdSoyad FROM Musteriler WHERE MusteriID = @id";
            const string model = "SELECT Marka || ' ' || ModelAdi FROM Modeller WHERE ModelID = @id";
            const string firma = "SELECT Ad FROM KargoFirmalari WHERE FirmaID = @id";
            if (eski.MusteriId != yeni.MusteriId) Fark("Müşteri", Ad(musteri, eski.MusteriId), Ad(musteri, yeni.MusteriId));
            if (eski.ModelId != yeni.ModelId) Fark("Model", Ad(model, eski.ModelId), Ad(model, yeni.ModelId));
            Fark("Seri no", eski.SeriNo, yeni.SeriNo);
            Fark("Arıza", eski.Ariza, yeni.Ariza);
            Fark("Aksesuarlar", eski.Aksesuarlar, yeni.Aksesuarlar);
            Fark("Görünür hasar", eski.GorunurHasar, yeni.GorunurHasar);
            Fark("Ön kontrol notu", eski.OnKontrolNotu, yeni.OnKontrolNotu);
            Fark("Cihaz açılıyor", eski.AciliyorMu ? "Evet" : "Hayır", yeni.AciliyorMu ? "Evet" : "Hayır");
            string Gelis(KayitAlanlari k) => KargoIslemleri.GelisMetni(k.GelisSekli, Ad(firma, k.GelisFirmaId),
                                                                     k.GelisTakipNo.Length == 0 ? null : k.GelisTakipNo);
            Fark("Geliş", Gelis(eski), Gelis(yeni));
            return farklar;
        }

        /// <summary>
        /// Seri no + modelin bu müşteride kullanılacak cihaz satırı: önce kendi satırı, yoksa başka kaydı olmayan satır
        /// (müşteriye geçer). Başkasının geçmişi olan satır taşınmaz; null dönerse yeni satır açılır.
        /// </summary>
        internal static long? CihazSec(SqliteConnection b, SqliteTransaction t, long musteriId, long modelId, string seriNo,
                                       long haricServis = 0, long haricCihaz = 0)
        {
            object cihaz = Tek(b, t, "SELECT c.CihazID FROM Cihazlar c WHERE c.SeriNo = @se COLLATE NOCASE AND c.ModelID = @mo AND c.CihazID <> @hc " +
                                     "AND (c.MusteriID = @mu OR NOT EXISTS (SELECT 1 FROM ServisKayitlari s WHERE s.CihazID = c.CihazID AND s.ServisID <> @hs)) " +
                                     "ORDER BY c.MusteriID = @mu DESC, c.CihazID DESC LIMIT 1",
                               ("@se", seriNo), ("@mo", modelId), ("@hc", haricCihaz), ("@mu", musteriId), ("@hs", haricServis));
            if (cihaz == null) return null;
            Komut(b, t, "UPDATE Cihazlar SET MusteriID = @mu WHERE CihazID = @c", ("@mu", musteriId), ("@c", cihaz));
            return (long)cihaz;
        }

        /// <summary>
        /// Kaydı doğru cihaza bağlar. Başka kayıtların cihaz bilgisi (sahip, model, seri) değiştirilmez;
        /// kayıtsız kalan eski cihaz silinir.
        /// </summary>
        private static void CihaziDegistir(SqliteConnection b, SqliteTransaction t, int servisId, KayitAlanlari yeni)
        {
            long eski = Convert.ToInt64(Tek(b, t, "SELECT CihazID FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)));
            long baskaKayit = Convert.ToInt64(Tek(b, t,
                "SELECT COUNT(*) FROM ServisKayitlari WHERE CihazID = @c AND ServisID <> @s", ("@c", eski), ("@s", servisId)));

            long? hedef = CihazSec(b, t, yeni.MusteriId, yeni.ModelId, yeni.SeriNo, servisId, eski);
            if (hedef == null && baskaKayit == 0)
            {
                Komut(b, t, "UPDATE Cihazlar SET MusteriID = @mu, ModelID = @mo, SeriNo = @se WHERE CihazID = @c",
                      ("@mu", yeni.MusteriId), ("@mo", yeni.ModelId), ("@se", yeni.SeriNo), ("@c", eski));
                return;
            }

            hedef ??= Convert.ToInt64(Tek(b, t,
                "INSERT INTO Cihazlar (MusteriID, ModelID, SeriNo, Renk) " +
                "SELECT @mu, @mo, @se, CASE WHEN ModelID = @mo THEN Renk END FROM Cihazlar WHERE CihazID = @c; SELECT last_insert_rowid()",
                ("@mu", yeni.MusteriId), ("@mo", yeni.ModelId), ("@se", yeni.SeriNo), ("@c", eski)));

            Komut(b, t, "UPDATE ServisKayitlari SET CihazID = @c WHERE ServisID = @s", ("@c", hedef), ("@s", servisId));
            Komut(b, t, "DELETE FROM Cihazlar WHERE CihazID = @c AND NOT EXISTS (SELECT 1 FROM ServisKayitlari WHERE CihazID = @c)",
                  ("@c", eski));
        }

        /// <summary>Seri no / model düzeltilince garanti adaylığı yeniden hesaplanır. Değiştiyse not satırı döner.</summary>
        private static string GarantiyiYenile(SqliteConnection b, SqliteTransaction t, int servisId)
        {
            string Oku() => Tek(b, t, "SELECT GarantiDurumu FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string;
            static string Ad(string durum) => durum switch
            {
                null => "yok",
                GarantiDurumu.Disi => "Garanti dışı",
                _ => durum
            };
            string eski = Oku();
            GarantiIslemleri.YenidenDegerlendir(b, t, servisId);
            string yeni = Oku();
            return yeni == eski ? null : $"Garanti: {Ad(eski)} → {Ad(yeni)}";
        }

        // ================= Teknisyen değişimi ve iş aktarımı =================

        /// <summary>Aktif teknisyenler ve açık iş sayıları.</summary>
        public static List<TeknisyenYuku> AktifTeknisyenler()
        {
            var t = Veritabani.Tablo(
                "SELECT u.KullaniciID, u.AdSoyad, (SELECT COUNT(*) FROM ServisKayitlari s WHERE s.TeknisyenID = u.KullaniciID AND s." +
                AcikKayit + ") AS Acik FROM Kullanicilar u WHERE u.Rol = @r AND u.AktifMi = 1 ORDER BY u.AdSoyad",
                ("@r", Rol.Teknisyen.ToString()));
            return t.Rows.Cast<DataRow>().Select(r => new TeknisyenYuku(
                Convert.ToInt32(r["KullaniciID"]), (string)r["AdSoyad"], Convert.ToInt32(r["Acik"]))).ToList();
        }

        public static int AcikIsSayisi(int kullaniciId) => Convert.ToInt32(Veritabani.Deger(
            "SELECT COUNT(*) FROM ServisKayitlari WHERE TeknisyenID = @k AND " + AcikKayit, ("@k", kullaniciId)));

        /// <summary>Kişi aktif bir teknisyense adı, değilse hata.</summary>
        internal static string AktifTeknisyenAdi(SqliteConnection b, SqliteTransaction t, long kullaniciId) =>
            Tek(b, t, "SELECT AdSoyad FROM Kullanicilar WHERE KullaniciID = @k AND Rol = @r AND AktifMi = 1",
                ("@k", kullaniciId), ("@r", Rol.Teknisyen.ToString())) as string
            ?? throw new InvalidOperationException("Seçilen kişi aktif bir teknisyen değil.");

        public static void TeknisyenDegistir(int servisId, int yeniId, string gerekce) => Islem((b, t) =>
        {
            RolKontrol(Rol.Mudur, "Teknisyeni yalnız müdür değiştirebilir.");
            if (Tek(b, t, "SELECT ServisID FROM ServisKayitlari WHERE ServisID = @s AND " + AcikKayit, ("@s", servisId)) == null)
                throw new InvalidOperationException("Kapanmış kaydın teknisyeni değiştirilemez.");
            string yeniAd = AktifTeknisyenAdi(b, t, yeniId);
            object eskiId = Tek(b, t, "SELECT TeknisyenID FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId));
            if (eskiId != null && Convert.ToInt64(eskiId) == yeniId)
                throw new InvalidOperationException("Kayıt zaten bu teknisyende.");
            Devret(b, t, servisId, eskiId, yeniId, yeniAd, gerekce);
        });

        private static void Devret(SqliteConnection b, SqliteTransaction t, int servisId, object eskiId, int yeniId,
                                   string yeniAd, string gerekce)
        {
            string eskiAd = Tek(b, t, "SELECT AdSoyad FROM Kullanicilar WHERE KullaniciID = @k", ("@k", eskiId)) as string ?? "(yok)";
            Komut(b, t, "UPDATE ServisKayitlari SET TeknisyenID = @k WHERE ServisID = @s", ("@k", yeniId), ("@s", servisId));
            string metin = $"Teknisyen değişti: {eskiAd} → {yeniAd}";
            gerekce = GirdiDenetimi.Sinirla("Gerekçe", gerekce, GirdiDenetimi.GerekceSiniri);
            if (gerekce.Length > 0) metin += "\nGerekçe: " + gerekce;
            ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Sistem, metin, Rol.Teknisyen, t);
        }

        /// <summary>Açık işi olan teknisyen, işleri aktarılmadan pasif yapılamaz.</summary>
        public static void PersonelPasifYap(int kullaniciId, IsAktarimi aktarim = null) => Islem((b, t) =>
        {
            RolKontrol(Rol.Mudur, "Personeli yalnız müdür pasif yapabilir.");
            if (kullaniciId == Oturum.Id) throw new InvalidOperationException("Kendi hesabınızı pasif yapamazsınız.");
            SonMudurKontrol(b, t, kullaniciId);
            IsleriAktar(b, t, kullaniciId, aktarim);
            Komut(b, t, "UPDATE Kullanicilar SET AktifMi = 0 WHERE KullaniciID = @k", ("@k", kullaniciId));
        });

        /// <summary>Personel bilgisini günceller; açık işli teknisyenin rolü işler aktarılmadan değiştirilemez.</summary>
        public static void PersonelGuncelle(int kullaniciId, string adSoyad, string kullaniciAdi, Rol rol, string telefon,
                                            string fotoDosya, IsAktarimi aktarim = null) =>
            PersonelGuncelle(kullaniciId, new Alan[]
            {
                new("AdSoyad", "Ad soyad", adSoyad), new("KullaniciAdi", "Kullanıcı adı", kullaniciAdi),
                new("Rol", "Rol", rol.ToString()), new("Telefon", "Telefon", telefon), new("FotoDosya", "Fotoğraf", fotoDosya, true)
            }, aktarim);

        /// <summary>Yalnız verilen alanları yazar; pencere açıkken değişmiş alan reddedilir (Yazma.Guncelle).</summary>
        public static void PersonelGuncelle(int kullaniciId, Alan[] degisen, IsAktarimi aktarim = null) => Islem((b, t) =>
        {
            RolKontrol(Rol.Mudur, "Personeli yalnız müdür düzenleyebilir.");
            degisen = degisen.Select(a => PersonelAlani(b, t, kullaniciId, a)).ToArray();
            string eskiRol = Tek(b, t, "SELECT Rol FROM Kullanicilar WHERE KullaniciID = @k", ("@k", kullaniciId)) as string;
            string yeniRol = degisen.FirstOrDefault(a => a.Sutun == "Rol")?.Deger as string ?? eskiRol;
            if (yeniRol != Rol.Mudur.ToString()) SonMudurKontrol(b, t, kullaniciId);
            if (eskiRol == Rol.Teknisyen.ToString() && yeniRol != eskiRol)
                IsleriAktar(b, t, kullaniciId, aktarim);
            Yazma.Guncelle(b, t, "Kullanicilar", "KullaniciID", kullaniciId, degisen);
        });

        // Ad, kullanıcı adı ve telefon temizlenmiş yazılır; hatalıysa hiçbir alan yazılmaz. Değişmeyen eski değer yeniden sınanmaz
        private static Alan PersonelAlani(SqliteConnection b, SqliteTransaction t, int kullaniciId, Alan alan)
        {
            if (alan.Sutun is not ("AdSoyad" or "KullaniciAdi" or "Telefon")) return alan;
            string metin = alan.Deger as string;
            string eski = Tek(b, t, $"SELECT {alan.Sutun} FROM Kullanicilar WHERE KullaniciID = @k", ("@k", kullaniciId)) as string;
            bool ayni = GirdiDenetimi.Temizle(metin) == GirdiDenetimi.Temizle(eski);
            if (ayni && eski == null) return alan with { Deger = null };
            string hata = alan.Sutun switch
            {
                "AdSoyad" => GirdiDenetimi.AdHatasi(metin, eski),
                "KullaniciAdi" => GirdiDenetimi.Bos(metin) ? "Ad soyad ve kullanıcı adı boş olamaz."
                    : ayni ? null
                    : GirdiDenetimi.UzunlukHatasi("Kullanıcı adı", metin, GirdiDenetimi.AdSiniri)
                      ?? (GirdiDenetimi.KullaniciAdiAlindi("Kullanicilar", metin, kullaniciId) ? "Bu kullanıcı adı başka bir personelde kayıtlı." : null),
                _ => ayni ? null : GirdiDenetimi.TelefonHatasi(metin)
            };
            if (hata != null) throw new InvalidOperationException(hata);
            return alan with { Deger = GirdiDenetimi.Temizle(metin) };
        }

        /// <summary>Son aktif müdür pasif yapılamaz, rolü değiştirilemez; yoksa programı yönetecek kimse kalmaz.</summary>
        private static void SonMudurKontrol(SqliteConnection b, SqliteTransaction t, int kullaniciId)
        {
            if (Tek(b, t, "SELECT 1 FROM Kullanicilar WHERE KullaniciID = @k AND Rol = @r AND AktifMi = 1 AND NOT EXISTS " +
                          "(SELECT 1 FROM Kullanicilar WHERE KullaniciID <> @k AND Rol = @r AND AktifMi = 1)",
                    ("@k", kullaniciId), ("@r", Rol.Mudur.ToString())) != null)
                throw new InvalidOperationException("Bu kişi son aktif müdür; pasif yapılamaz ve rolü değiştirilemez. Önce başka bir müdür ekleyin.");
        }

        private static void IsleriAktar(SqliteConnection b, SqliteTransaction t, int kullaniciId, IsAktarimi aktarim)
        {
            var isler = new List<int>();
            using (var k = Hazirla(b, t, "SELECT ServisID FROM ServisKayitlari WHERE TeknisyenID = @k AND " + AcikKayit +
                                         " ORDER BY GelisTarihi, ServisID", new (string, object)[] { ("@k", kullaniciId) }))
            using (var o = k.ExecuteReader())
                while (o.Read()) isler.Add((int)o.GetInt64(0));
            if (isler.Count == 0) return;
            if (aktarim == null)
                throw new InvalidOperationException($"Bu teknisyenin {isler.Count} açık işi var; önce işleri başka teknisyene aktarın.");

            var hedefler = AktifTeknisyenler().Where(x => x.Id != kullaniciId).ToList();
            if (hedefler.Count == 0)
                throw new InvalidOperationException("İşleri devralacak başka aktif teknisyen yok. Önce yeni bir teknisyen ekleyin ya da birini aktif yapın.");
            if (aktarim.HedefId is int tek)
            {
                hedefler = hedefler.Where(x => x.Id == tek).ToList();
                if (hedefler.Count == 0) throw new InvalidOperationException("Seçilen kişi aktif bir teknisyen değil.");
            }

            var yuk = hedefler.ToDictionary(x => x.Id, x => x.AcikIs);
            foreach (int servisId in isler)
            {
                var hedef = hedefler.OrderBy(x => yuk[x.Id]).ThenBy(x => x.Id).First();
                yuk[hedef.Id]++;
                Devret(b, t, servisId, (long)kullaniciId, hedef.Id, hedef.Ad, "İş aktarımı");
            }
        }

        // ================= Bekleme etiketi =================

        /// <summary>
        /// Müşteriden yanıt, teslim alma ya da kargo ödemesi bekleyen kayıtlar: ServisID → "3 gündür" (sütun başlığı "Bekliyor").
        /// Süre o duruma son girişten sayılır (aynı durumda kalan kargo hareketleri giriş sayılmaz); 0 günde etiket yok.
        /// </summary>
        public static Dictionary<int, string> BeklemeEtiketleri()
        {
            var t = Veritabani.Tablo(
                "SELECT s.ServisID, MAX(h.Tarih) AS Giris FROM ServisKayitlari s " +
                "JOIN ServisHareketleri h ON h.ServisID = s.ServisID AND h.YeniDurum = s.Durum AND h.EskiDurum IS NOT h.YeniDurum " +
                "WHERE s.Durum = @teklif OR (s.Durum = @hazir AND (IFNULL(s.DonusSekli, '') <> @kargo OR s.DonusOdemeTarihi IS NULL)) " +
                "GROUP BY s.ServisID",
                ("@teklif", Durumlar.TeklifBekliyor), ("@hazir", Durumlar.TeslimeHazir), ("@kargo", DonusSekli.Kargo));
            var sonuc = new Dictionary<int, string>();
            foreach (DataRow r in t.Rows)
            {
                var giris = DateTime.Parse((string)r["Giris"], CultureInfo.InvariantCulture);
                int gun = (DateTime.Today - giris.Date).Days;
                if (gun > 0) sonuc[Convert.ToInt32(r["ServisID"])] = $"{gun} gündür";
            }
            return sonuc;
        }
    }
}
