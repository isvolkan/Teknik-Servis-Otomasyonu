using System.Drawing.Drawing2D;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Servis Detayı butonlarının veritabanı işleri.
    /// Her işlem tek transaction içinde yapılır; durum değişikliği ServisHareketleri'ne yazılır.
    /// Kayıt bu arada başka biri tarafından değiştirildiyse hata fırlatılır (ekran yenilenmeli).
    /// </summary>
    public static partial class ServisIslemleri
    {
        public const int EnFazlaFoto = 4;

        /// <summary>Teklif diyalogundan gelen bir seçenek.</summary>
        public record TeklifSecenegi(string Secenek, string Aciklama, decimal Tutar);

        // ================= Kabul =================

        /// <summary>Kabul edildi → Ön kontrol. Seçilen fotoğraflar Fotograflar/ klasörüne kopyalanır.</summary>
        public static void OnKontroluTamamla(int servisId, IEnumerable<string> fotoYollari)
        {
            RolKontrol(Rol.Kabul);
            FotoluIslem((b, t, fotoEkle) =>
            {
                string fisNo = FisNo(b, t, servisId);
                DurumKontrol(b, t, servisId, Durumlar.KabulEdildi);
                int mevcut = FotoSayisi(b, t, servisId, FotoTuru.Kabul);
                foreach (string yol in (fotoYollari ?? Enumerable.Empty<string>()).Take(EnFazlaFoto - mevcut))
                    fotoEkle(servisId, fisNo, yol, FotoTuru.Kabul, "Ön kontrol fotoğrafı", ++mevcut);
                DurumDegistir(b, t, servisId, Durumlar.KabulEdildi, Durumlar.OnKontrol,
                              "Ön kontrol tamamlandı, teknisyene atandı");
            });
        }

        /// <summary>Son kontrol → Teslime hazır; müşteriye bildirim. Verilen fotoğraflar kayda eklenir, sınırı aşan istek reddedilir.</summary>
        public static void SonKontrolTamam(int servisId, IReadOnlyList<string> fotolar = null) => FotoluIslem((b, t, fotoEkle) =>
        {
            RolKontrol(Rol.Kabul);
            DurumDegistir(b, t, servisId, Durumlar.SonKontrol, Durumlar.TeslimeHazir, "Son kontrol tamam");
            string fisNo = FisNo(b, t, servisId);
            fotolar ??= Array.Empty<string>();
            int mevcut = FotoSayisi(b, t, servisId, FotoTuru.SonKontrol);
            if (mevcut + fotolar.Count > EnFazlaFoto)
                throw new InvalidOperationException($"En fazla {EnFazlaFoto} son kontrol fotoğrafı eklenebilir.");
            foreach (string yol in fotolar)
                fotoEkle(servisId, fisNo, yol, FotoTuru.SonKontrol, "Son kontrol fotoğrafı", ++mevcut);
            Bildirim(b, t, servisId, $"{fisNo} numaralı cihazınız teslime hazır.");
        });

        private delegate void FotoEkleyici(int servisId, string fisNo, string yol, string tur, string ad, int sira);

        /// <summary>
        /// Fotoğraf da ekleyen durum değişikliği. Kopyalanan dosyalar izlenir; işlem geri alınırsa onlar da silinir.
        /// </summary>
        private static void FotoluIslem(Action<SqliteConnection, SqliteTransaction, FotoEkleyici> is_)
        {
            var kopyalananlar = new List<string>();
            try
            {
                Islem((b, t) => is_(b, t, (servisId, fisNo, yol, tur, ad, sira) =>
                {
                    string dosya = FotoKopyala(yol, fisNo, sira);
                    kopyalananlar.Add(dosya);
                    Komut(b, t, "INSERT INTO ServisFotograflari (ServisID, FotoDosya, Aciklama, Tur) VALUES (@s, @f, @a, @tur)",
                          ("@s", servisId), ("@f", dosya), ("@a", $"{ad} {sira}"), ("@tur", tur));
                }));
            }
            catch
            {
                // İşlem geri alındıysa kopyalanan dosyalar da kalmasın
                foreach (string dosya in kopyalananlar)
                    try { DosyaIslemleri.Sil(Path.Combine(Veritabani.FotoKlasoru, dosya)); } catch { /* önemsiz */ }
                throw;
            }
        }

        private static int FotoSayisi(SqliteConnection b, SqliteTransaction t, int servisId, string tur) => Convert.ToInt32(
            Tek(b, t, "SELECT COUNT(*) FROM ServisFotograflari WHERE ServisID = @s AND Tur = @tur", ("@s", servisId), ("@tur", tur)));

        // ================= Teknisyen =================

        /// <summary>Ön kontrol → Teklif bekliyor; seçenekler kaydedilir, müşteriye bildirim.</summary>
        public static void TeklifKaydet(int servisId, IReadOnlyList<TeklifSecenegi> secenekler)
        {
            if (secenekler == null || secenekler.Count == 0)
                throw new InvalidOperationException("En az bir seçenek girilmeli.");
            if (secenekler.Any(s => s.Tutar < 0))
                throw new InvalidOperationException("Teklif tutarı negatif olamaz.");
            if (secenekler.FirstOrDefault(s => s.Tutar <= 0) is { } bos)
                throw new InvalidOperationException($"{bos.Secenek} seçeneğinin tutarı 0 ₺. Toplamı 0 ₺ olan teklif gönderilemez; tutar girin.");
            secenekler = secenekler.Select(s => s with
            {
                Aciklama = GirdiDenetimi.Zorunlu("Teklif açıklaması", s.Aciklama, GirdiDenetimi.GerekceSiniri,
                                                 $"{s.Secenek} seçeneği için açıklama yazın.")
            }).ToList();

            Islem((b, t) =>
            {
                AtananKontrol(b, t, servisId);
                DurumKontrol(b, t, servisId, Durumlar.OnKontrol);
                GarantiIslemleri.TeklifDenetle(b, t, servisId);
                string simdi = Simdi();
                // Önceden kalmış yanıtlanmamış teklif varsa yenileriyle değiştir
                Komut(b, t, "DELETE FROM Teklifler WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@s", servisId));
                foreach (var s in secenekler)
                    Komut(b, t, "INSERT INTO Teklifler (ServisID, Secenek, Aciklama, Tutar, Durum, Tarih) VALUES (@s, @se, @a, @tu, 'Bekliyor', @ta)",
                          ("@s", servisId), ("@se", s.Secenek), ("@a", s.Aciklama), ("@tu", s.Tutar), ("@ta", simdi));

                DurumDegistir(b, t, servisId, Durumlar.OnKontrol, Durumlar.TeklifBekliyor,
                              $"Tamir seçenekleri hazırlandı ({string.Join(", ", secenekler.Select(x => x.Secenek))})");
                Bildirim(b, t, servisId,
                         $"{FisNo(b, t, servisId)} numaralı kaydınız için tamir seçenekleri hazır. Lütfen birini onaylayın.");
            });
        }

        public const int EnCokParcaAdedi = 20;

        /// <summary>Tamirde iken parça talebi (durum değişmez, talep Bekliyor).</summary>
        public static void ParcaIste(int servisId, int parcaId, int adet) => Islem((b, t) =>
        {
            AtananKontrol(b, t, servisId);
            if (adet <= 0) throw new InvalidOperationException("Parça adedi en az 1 olmalı.");
            if (adet > EnCokParcaAdedi)
                throw new InvalidOperationException($"Tek talepte en çok {EnCokParcaAdedi} adet istenebilir ({adet} yazdınız).");
            DurumKontrol(b, t, servisId, Durumlar.Tamirde);
            Komut(b, t, "INSERT INTO ParcaTalepleri (ServisID, ParcaID, Adet, TalepEdenID, Durum, TalepTarihi) " +
                        "VALUES (@s, @p, @a, @k, 'Bekliyor', @t)",
                  ("@s", servisId), ("@p", parcaId), ("@a", adet), ("@k", Oturum.Id), ("@t", Simdi()));
        });

        /// <summary>Kayıtta bu parça için depodan yanıt ya da sipariş bekleyen toplam adet.</summary>
        public static int AcikTalepAdedi(int servisId, int parcaId) => Convert.ToInt32(Veritabani.Deger(
            "SELECT IFNULL(SUM(Adet), 0) FROM ParcaTalepleri WHERE ServisID = @s AND ParcaID = @p AND Durum IN (@b, @d)",
            ("@s", servisId), ("@p", parcaId), ("@b", TalepDurumu.Bekliyor), ("@d", TalepDurumu.SiparisEdildi)));

        /// <summary>Tamirde → Son kontrol. Bekleyen parça talepleri iptal olur; açık sipariş varsa hata.</summary>
        public static void TamirBitti(int servisId) => Islem((b, t) =>
        {
            AtananKontrol(b, t, servisId);
            if (AcikSiparis(b, t, servisId) > 0)
                throw new InvalidOperationException("Bu kayıt için sipariş edilmiş parça bekleniyor. Parça gelmeden ya da depo siparişi kapatmadan tamir bitirilemez.");
            DurumDegistir(b, t, servisId, Durumlar.Tamirde, Durumlar.SonKontrol, "Tamir bitti");
            Komut(b, t, "UPDATE ParcaTalepleri SET Durum = @i, SonucTarihi = @t WHERE ServisID = @s AND Durum = @b",
                  ("@i", TalepDurumu.Iptal), ("@t", Simdi()), ("@s", servisId), ("@b", TalepDurumu.Bekliyor));
        });

        // ================= Müşteri =================

        /// <summary>
        /// Teklif bekliyor → Tamirde (açık sipariş varsa Parça bekliyor); seçilen teklif Onaylandı, diğerleri Reddedildi.
        /// Ücret onaylı kalemlerin toplamıdır, garantide yalnız ek kalemler ücretlidir.
        /// </summary>
        public static void SecenegiOnayla(int servisId, int teklifId, OnayKanali kanal = OnayKanali.Musteri,
                                          string gorusmeNotu = null) => Islem((b, t) =>
        {
            KanalKontrol(b, t, servisId, kanal, gorusmeNotu);
            long ekNo = BekleyenEkNo(b, t, servisId);
            var satir = Tek(b, t, "SELECT Secenek || '|' || Tutar FROM Teklifler WHERE TeklifID = @id AND ServisID = @s AND Durum = 'Bekliyor'",
                            ("@id", teklifId), ("@s", servisId)) as string
                        ?? throw new InvalidOperationException("Bu seçenek artık onaylanamaz.");
            string[] parca = satir.Split('|');

            Komut(b, t, "UPDATE Teklifler SET Durum = CASE WHEN TeklifID = @id THEN 'Onaylandı' ELSE 'Reddedildi' END " +
                        "WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@id", teklifId), ("@s", servisId));
            Komut(b, t, "UPDATE ServisKayitlari SET Ucret = (SELECT COALESCE(SUM(t.Tutar), 0) FROM Teklifler t WHERE t.ServisID = @s " +
                        "AND t.Durum = 'Onaylandı' AND (t.EkNo > 0 OR GarantiKapsaminda = 0)) WHERE ServisID = @s", ("@s", servisId));
            DurumDegistir(b, t, servisId, Durumlar.TeklifBekliyor, TamirDurumu(b, t, servisId),
                          YanitMetni(ekNo > 0 ? "ek teklifi onayladı" : $"{parca[0]} seçeneğini onayladı", kanal));
            if (kanal == OnayKanali.Telefon)
                Bildirim(b, t, servisId, $"{FisNo(b, t, servisId)} numaralı kaydınızda telefonda verdiğiniz onay kaydedildi: {parca[0]} · " +
                                         $"{Yardimci.Para(Convert.ToDecimal(parca[1], CultureInfo.InvariantCulture))}.");
        });

        /// <summary>
        /// Teklif bekliyor → Teslime hazır; tüm teklifler Reddedildi, IadeMi = 1.
        /// Ücret inceleme ücreti olur (garanti kapsamında 0 ₺); müşteriye bildirim. Ek teklifin reddi iade değildir.
        /// </summary>
        public static void Reddet(int servisId, OnayKanali kanal = OnayKanali.Musteri, string gorusmeNotu = null) => Islem((b, t) =>
        {
            KanalKontrol(b, t, servisId, kanal, gorusmeNotu);
            if (BekleyenEkNo(b, t, servisId) > 0)
            {
                EkTeklifReddi(b, t, servisId, kanal);
                return;
            }

            bool garanti = Convert.ToInt64(Tek(b, t, "SELECT GarantiKapsaminda = 1 OR GarantiDurumu IS NOT NULL FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) ?? 0L) == 1;
            decimal inceleme = 0;
            if (!garanti)
                decimal.TryParse(Tek(b, t, "SELECT Deger FROM Ayarlar WHERE Anahtar = 'IncelemeUcreti'") as string,
                                 NumberStyles.Number, CultureInfo.InvariantCulture, out inceleme);

            Komut(b, t, "UPDATE Teklifler SET Durum = 'Reddedildi' WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@s", servisId));
            Komut(b, t, "UPDATE ServisKayitlari SET IadeMi = 1, Ucret = @u WHERE ServisID = @s", ("@u", inceleme), ("@s", servisId));
            DurumDegistir(b, t, servisId, Durumlar.TeklifBekliyor, Durumlar.TeslimeHazir,
                          YanitMetni("teklifi reddetti", kanal));
            Bildirim(b, t, servisId, (kanal == OnayKanali.Telefon ? "Teklifi telefonda reddettiğiniz kaydedildi. " : "") +
                     $"{FisNo(b, t, servisId)} numaralı cihazınız onarılmadan teslime hazır." +
                     (inceleme > 0 ? $" İnceleme ücreti: {Yardimci.Para(inceleme)}." : ""));
        });

        // ================= Depo =================

        /// <summary>Tamirin sürdüğü durumlar (ek teklif yanıtı beklerken de); parça yalnız bunlarda verilir ve sipariş edilir.</summary>
        public static readonly string[] TamirSuren = { Durumlar.Tamirde, Durumlar.ParcaBekliyor, Durumlar.TeklifBekliyor };

        /// <summary>Tamiri süren kaydın bekleyen talebini stoktan karşılar (durum değişmez). Stok yetmezse hata.</summary>
        public static void ParcayiVer(int talepId) => Islem((b, t) =>
        {
            RolKontrol(Rol.Depo);
            var (parcaId, adet, servisId) = Talep(b, t, talepId, "Bekliyor");
            DurumKontrol(b, t, servisId, TamirSuren);
            long stok = Convert.ToInt64(Tek(b, t, "SELECT StokMiktari FROM Parcalar WHERE ParcaID = @p", ("@p", parcaId)));
            if (stok < adet)
                throw new InvalidOperationException($"Stok yetersiz: {stok} adet var, {adet} adet isteniyor. Parçayı sipariş edin.");

            Komut(b, t, "UPDATE Parcalar SET StokMiktari = StokMiktari - @a WHERE ParcaID = @p", ("@a", adet), ("@p", parcaId));
            VerildiYaz(b, t, talepId, parcaId);
        });

        public const string SiparisHareketi = "Parça stokta yok, tedarikçiden sipariş edildi";

        /// <summary>Talep Sipariş edildi (tedarikçi yazılır); servis Tamirde ise → Parça bekliyor.</summary>
        public static void SiparisEt(int talepId, string tedarikci) => Islem((b, t) =>
        {
            RolKontrol(Rol.Depo);
            tedarikci = GirdiDenetimi.Zorunlu("Tedarikçi adı", tedarikci, GirdiDenetimi.AdSiniri, "Tedarikçi adı boş olamaz.");
            var (_, _, servisId) = Talep(b, t, talepId, "Bekliyor");
            string durum = DurumKontrol(b, t, servisId, TamirSuren);
            Komut(b, t, "UPDATE ParcaTalepleri SET Durum = 'Sipariş edildi', Tedarikci = @td WHERE TalepID = @id",
                  ("@td", tedarikci), ("@id", talepId));

            if (durum == Durumlar.Tamirde)
                DurumDegistir(b, t, servisId, Durumlar.Tamirde, Durumlar.ParcaBekliyor,
                              SiparisHareketi);
        });

        /// <summary>
        /// Sipariş edilen parça geldi: stoğa girer, talep Verildi olur ve stoktan hemen düşer.
        /// Bekleyen başka sipariş kalmadıysa Parça bekliyor → Tamirde. Kaydın tamiri sürmüyorsa (iade, tamir bitti, teslim) parça stokta kalır.
        /// </summary>
        public static void Geldi(int talepId) => Islem((b, t) =>
        {
            RolKontrol(Rol.Depo);
            var (parcaId, adet, servisId) = Talep(b, t, talepId, "Sipariş edildi");
            if (SiparisStogaGider(b, t, servisId))
            {
                SiparisiStogaAl(b, t, talepId, parcaId, adet, servisId);
                return;
            }
            // Stoğa giriş ve teknisyene çıkış (net stok değişmez ama iki hareket de yapılır)
            Komut(b, t, "UPDATE Parcalar SET StokMiktari = StokMiktari + @a WHERE ParcaID = @p", ("@a", adet), ("@p", parcaId));
            Komut(b, t, "UPDATE Parcalar SET StokMiktari = StokMiktari - @a WHERE ParcaID = @p", ("@a", adet), ("@p", parcaId));
            VerildiYaz(b, t, talepId, parcaId);

            string durum = Tek(b, t, "SELECT Durum FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string;
            long kalan = Convert.ToInt64(Tek(b, t, "SELECT COUNT(*) FROM ParcaTalepleri WHERE ServisID = @s AND Durum = 'Sipariş edildi'",
                                             ("@s", servisId)));
            if (durum == Durumlar.ParcaBekliyor && kalan == 0)
                DurumDegistir(b, t, servisId, Durumlar.ParcaBekliyor, Durumlar.Tamirde, "Sipariş edilen parça geldi");
        });

        // Parçanın o anki birim fiyatları talebe yazılır; rapor bu fiyatları kullanır
        private static void VerildiYaz(SqliteConnection b, SqliteTransaction t, int talepId, long parcaId) =>
            Komut(b, t, "UPDATE ParcaTalepleri SET Durum = 'Verildi', SonucTarihi = @t, " +
                        "BirimAlis = (SELECT AlisFiyati FROM Parcalar WHERE ParcaID = @p), " +
                        "BirimSatis = (SELECT SatisFiyati FROM Parcalar WHERE ParcaID = @p) WHERE TalepID = @id",
                  ("@t", Simdi()), ("@p", parcaId), ("@id", talepId));

        // ================= Ortak yardımcılar =================

        private static void Islem(Action<SqliteConnection, SqliteTransaction> is_) => Yazma.Islem(is_);

        private static SqliteCommand Hazirla(SqliteConnection b, SqliteTransaction t, string sql, (string ad, object deger)[] p)
        {
            var k = b.CreateCommand();
            k.Transaction = t;
            k.CommandText = sql;
            foreach (var (ad, deger) in p)
                k.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
            return k;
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

        private static string Simdi() => Yardimci.VeritabaniTarihi(DateTime.Now);

        private static string FisNo(SqliteConnection b, SqliteTransaction t, int servisId) =>
            Tek(b, t, "SELECT FisNo FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string
            ?? throw new InvalidOperationException("Servis kaydı bulunamadı.");

        /// <summary>Teknisyen işlemleri yalnız kayda atanan teknisyene açık.</summary>
        private static void AtananKontrol(SqliteConnection b, SqliteTransaction t, int servisId)
        {
            object atanan = Tek(b, t, "SELECT TeknisyenID FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId));
            if (Oturum.Rol != Rol.Teknisyen || atanan == null || Convert.ToInt64(atanan) != Oturum.Id)
                throw new InvalidOperationException("Bu işlemi yalnız kayda atanan teknisyen yapabilir.");
        }

        private static void DurumKontrol(SqliteConnection b, SqliteTransaction t, int servisId, string beklenen)
        {
            string durum = Tek(b, t, "SELECT Durum FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string;
            if (durum != beklenen)
                throw new InvalidOperationException($"Kaydın durumu \"{durum}\"; bu işlem için \"{beklenen}\" olmalı. Ekranı yenileyin.");
        }

        /// <summary>
        /// Durumu eskiden yeniye çevirir ve hareketi yazar. Personelde KullaniciID oturumdaki kişi,
        /// müşteri işlemlerinde boş kalır (açıklamada "müşteri" yazar).
        /// </summary>
        private static void DurumDegistir(SqliteConnection b, SqliteTransaction t, int servisId, string eski, string yeni, string aciklama)
        {
            int n = Komut(b, t, "UPDATE ServisKayitlari SET Durum = @y WHERE ServisID = @s AND Durum = @e",
                          ("@y", yeni), ("@s", servisId), ("@e", eski));
            if (n == 0)
                throw new InvalidOperationException($"Kaydın durumu artık \"{eski}\" değil; ekranı yenileyin.");

            object kim = Oturum.PersonelMi && Oturum.Id > 0 ? Oturum.Id : null;
            Komut(b, t, "INSERT INTO ServisHareketleri (ServisID, KullaniciID, EskiDurum, YeniDurum, Aciklama, Tarih) " +
                        "VALUES (@s, @k, @e, @y, @a, @t)",
                  ("@s", servisId), ("@k", kim), ("@e", eski), ("@y", yeni), ("@a", aciklama), ("@t", Simdi()));
        }

        private static void Bildirim(SqliteConnection b, SqliteTransaction t, int servisId, string mesaj) =>
            Komut(b, t, "INSERT INTO Bildirimler (ServisID, Mesaj, Okundu, Tarih) VALUES (@s, @m, 0, @t)",
                  ("@s", servisId), ("@m", mesaj), ("@t", Simdi()));

        /// <summary>Talebi verilen durumdaysa döndürür (parça, adet, servis).</summary>
        private static (long parcaId, long adet, int servisId) Talep(SqliteConnection b, SqliteTransaction t, int talepId, string durum)
        {
            using var k = Hazirla(b, t, "SELECT ParcaID, Adet, ServisID FROM ParcaTalepleri WHERE TalepID = @id AND Durum = @d",
                                  new (string, object)[] { ("@id", talepId), ("@d", durum) });
            using var o = k.ExecuteReader();
            if (!o.Read())
                throw new InvalidOperationException($"Talep artık \"{durum}\" değil; ekranı yenileyin.");
            return (o.GetInt64(0), o.GetInt64(1), (int)o.GetInt64(2));
        }

        /// <summary>Fotoğrafı Fotograflar/ klasörüne "FISNO_n_rastgele.uzanti" adıyla kopyalar, dosya adını döndürür.</summary>
        private static string FotoKopyala(string kaynak, string fisNo, int sira)
        {
            string uzanti = Path.GetExtension(kaynak).ToLowerInvariant();
            string dosya = $"{fisNo}_{sira}_{Guid.NewGuid().ToString("N")[..6]}{uzanti}";
            FotoKabul.Kopyala(kaynak, Path.Combine(Veritabani.FotoKlasoru, dosya));
            return dosya;
        }
    }

    /// <summary>Servis Detayı / İşlerim ekranlarının resim yardımcıları (dosya kilitlemeden yükleme, yer tutucu).</summary>
    public static class ServisResimleri
    {
        /// <summary>Fotograflar/ klasöründeki dosyayı belleğe alır (dosya kilitli kalmaz). Yoksa null.</summary>
        public static Image Yukle(string dosya)
        {
            if (string.IsNullOrWhiteSpace(dosya)) return null;
            string yol = Path.Combine(Veritabani.FotoKlasoru, dosya);
            if (!File.Exists(yol)) return null;
            try
            {
                using var akis = new MemoryStream(File.ReadAllBytes(yol));
                using var resim = Image.FromStream(akis);
                return new Bitmap(resim);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Resim yoksa gösterilen yer tutucu: Tema zemininde ikon ve kısa yazı.</summary>
        public static Image YerTutucu(int genislik, int yukseklik, string ikon, string yazi = null)
        {
            var bmp = new Bitmap(genislik, yukseklik);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Tema.Zemin);
            float boyut = Math.Max(10, Math.Min(genislik, yukseklik) * (yazi == null ? 0.38f : 0.3f));
            using var ikonYazi = Tema.IkonFontu(boyut);
            var ikonAlan = new Rectangle(0, 0, genislik, yazi == null ? yukseklik : yukseklik * 2 / 3);
            TextRenderer.DrawText(g, ikon, ikonYazi, ikonAlan, Tema.Soluk,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            if (yazi != null)
            {
                using var kucuk = new Font("Segoe UI", 8.5F);
                // TextRenderer küçük bitmap üzerinde tırtıklı çiziyor; DrawString düzgün kenar verir
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                using var firca = new SolidBrush(Tema.Soluk);
                using var orta = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(yazi, kucuk, firca, new Rectangle(0, yukseklik * 2 / 3 - 6, genislik, yukseklik / 3), orta);
            }
            return bmp;
        }

        /// <summary>Resmi verilen kutuya oranını koruyarak sığdırır (liste küçük resimleri için).</summary>
        public static Image Kucult(Image kaynak, int genislik, int yukseklik)
        {
            var bmp = new Bitmap(genislik, yukseklik);
            using var g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Tema.Yuzey);
            float oran = Math.Min((float)genislik / kaynak.Width, (float)yukseklik / kaynak.Height);
            int w = (int)(kaynak.Width * oran), h = (int)(kaynak.Height * oran);
            g.DrawImage(kaynak, (genislik - w) / 2, (yukseklik - h) / 2, w, h);
            return bmp;
        }
    }
}
