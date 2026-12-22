using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TeknikServis.Siniflar
{
    /// <summary>Teklif yanıtının geldiği yol. Telefonda işlemi personel yapar, görüşme notu zorunludur.</summary>
    public enum OnayKanali { Musteri, Telefon }

    /// <summary>
    /// Akış ekleri: geri gönderme, telefonla onay, vazgeçme, ek teklif, onarılamadı.
    /// Hareket ve bildirim metinlerini müşteri de görür; gerekçeler yalnız personel notuna yazılır.
    /// </summary>
    public static partial class ServisIslemleri
    {
        #region Geri gönderme ve notlar
        /// <summary>Atanmış teknisyen: Ön kontrol → Kabul edildi. Gerekçe Kabul'e not olur.</summary>
        public static void OnKontroleGeriGonder(int servisId, string gerekce) => Islem((b, t) =>
        {
            AtananKontrol(b, t, servisId);
            gerekce = GerekceKontrol(gerekce);
            DurumDegistir(b, t, servisId, Durumlar.OnKontrol, Durumlar.KabulEdildi, "Ek kontrol yapılıyor");
            ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.GeriGonderme, gerekce, Rol.Kabul, t);
        });

        /// <summary>Kabul: Son kontrol → Tamirde (açık sipariş varsa Parça bekliyor). Gerekçe teknisyene not olur; garanti kararı ve ücret değişmez.</summary>
        public static void TamireGeriGonder(int servisId, string gerekce) => Islem((b, t) =>
        {
            RolKontrol(Rol.Kabul);
            gerekce = GerekceKontrol(gerekce);
            DurumDegistir(b, t, servisId, Durumlar.SonKontrol, TamirDurumu(b, t, servisId), "Ek kontrol yapılıyor");
            ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.GeriGonderme, gerekce, Rol.Teknisyen, t);
        });

        /// <summary>Personelin serbest notu; alıcı null ise herkese yazılır.</summary>
        public static void NotEkle(int servisId, string metin, Rol? alici) => Islem((b, t) =>
        {
            RolKontrol(Rol.Kabul, Rol.Teknisyen, Rol.Depo, Rol.Mudur);
            FisNo(b, t, servisId);
            metin = GirdiDenetimi.Sinirla("Not", metin, GirdiDenetimi.NotSiniri);
            ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Not, metin, alici, t);
        });

        /// <summary>
        /// Kaydın (s) son durum değişikliği geri göndermeyse gönderildiği rol, değilse NULL.
        /// Durumu değiştirmeyen hareketler (garanti kararı gibi) atlanır.
        /// </summary>
        private const string GeriGonderilenRol =
            "(SELECT CASE WHEN h.EskiDurum = '" + Durumlar.OnKontrol + "' AND h.YeniDurum = '" + Durumlar.KabulEdildi + "' THEN 'Kabul' " +
            "WHEN h.EskiDurum = '" + Durumlar.SonKontrol + "' AND h.YeniDurum IN ('" + Durumlar.Tamirde + "', '" + Durumlar.ParcaBekliyor + "') THEN 'Teknisyen' END " +
            "FROM ServisHareketleri h WHERE h.ServisID = s.ServisID AND IFNULL(h.EskiDurum, '') <> h.YeniDurum ORDER BY h.HareketID DESC LIMIT 1)";

        /// <summary>Kayıt geri gönderildi ve o zamandan beri ilerlemedi mi.</summary>
        public static bool GeriGonderildi(int servisId) =>
            Veritabani.Deger("SELECT " + GeriGonderilenRol + " FROM ServisKayitlari s WHERE s.ServisID = @s", ("@s", servisId)) is string;

        /// <summary>
        /// Oturumdaki personel için liste etiketleri (ServisID → "Geri gönderildi · 2 yeni not").
        /// Müdür iki yöndeki geri göndermeyi de görür; teknisyen yalnız kendi kayıtlarınınkini (devredilen iş etiketiyle gider).
        /// </summary>
        public static Dictionary<long, string> NotEtiketleri()
        {
            var etiketler = new Dictionary<long, string>();
            if (!Oturum.PersonelMi) return etiketler;

            var tablo = Veritabani.Tablo(
                "SELECT s.ServisID, " +
                "(SELECT COUNT(*) FROM ServisNotlari n WHERE n.ServisID = s.ServisID AND n.AliciRol = @r AND n.Okundu = 0) AS Yeni, " +
                "COALESCE(" + GeriGonderilenRol + ", '') AS Geri " +
                "FROM ServisKayitlari s WHERE @r <> 'Teknisyen' OR s.TeknisyenID = @id",
                ("@r", Oturum.Rol.ToString()), ("@id", Oturum.Id));
            foreach (DataRow r in tablo.Rows)
            {
                bool geri = r["Geri"] is string alici && alici != "" && (Oturum.Rol == Rol.Mudur || alici == Oturum.Rol.ToString());
                long yeni = Convert.ToInt64(r["Yeni"]);
                string etiket = string.Join(" · ", new[] { geri ? "Geri gönderildi" : null, yeni > 0 ? $"{yeni} yeni not" : null }
                                                       .Where(x => x != null));
                if (etiket != "") etiketler[Convert.ToInt64(r["ServisID"])] = etiket;
            }
            return etiketler;
        }
        #endregion

        #region Müşteri vazgeçti ve onarılamadı
        /// <summary>
        /// Kabul: teklif verilmeden (Kabul edildi / Ön kontrol) müşteri vazgeçti, 0 ₺ iade. Elden gelen cihaz hemen
        /// İade edildi olur; kargoyla gelen Teslime hazır olur ve dönüş kargosuyla gider. Yeni durumu döndürür.
        /// </summary>
        public static string MusteriVazgecti(int servisId, string gerekce)
        {
            string yeni = null;
            Islem((b, t) =>
            {
                RolKontrol(Rol.Kabul);
                gerekce = GerekceKontrol(gerekce);
                string eski = DurumKontrol(b, t, servisId, Durumlar.KabulEdildi, Durumlar.OnKontrol);
                bool kargo = Tek(b, t, "SELECT GelisSekli FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string == "Kargo";
                yeni = kargo ? Durumlar.TeslimeHazir : Durumlar.IadeEdildi;

                Komut(b, t, "UPDATE ServisKayitlari SET IadeMi = 1, Ucret = 0 WHERE ServisID = @s", ("@s", servisId));
                if (!kargo)
                    Komut(b, t, "UPDATE ServisKayitlari SET TeslimTarihi = @t, DonusSekli = @d WHERE ServisID = @s",
                          ("@t", Simdi()), ("@d", DonusSekli.Elden), ("@s", servisId));
                DurumDegistir(b, t, servisId, eski, yeni,
                              kargo ? "Müşteri onarımdan vazgeçti, cihaz iadeye hazır" : "Müşteri onarımdan vazgeçti, cihaz iade edildi");
                ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Sistem, "Müşteri vazgeçti. Gerekçe: " + gerekce, null, t);
                Bildirim(b, t, servisId, $"{FisNo(b, t, servisId)} numaralı cihazınız " +
                                         (kargo ? "onarılmadan iadeye hazır." : "onarılmadan iade edildi.") + " Servis ücreti alınmaz.");
            });
            return yeni;
        }

        /// <summary>
        /// Atanmış teknisyen: Tamirde / Parça bekliyor → Teslime hazır (iade, 0 ₺). Takılan parça sökülüp stoğa döner,
        /// bekleyen talepler iptal olur. Tedarikçideki sipariş açık kalır; gelince stoğa girer (Geldi).
        /// </summary>
        public static void Onarilamadi(int servisId, string gerekce) => Islem((b, t) =>
        {
            AtananKontrol(b, t, servisId);
            gerekce = GerekceKontrol(gerekce);
            string eski = DurumKontrol(b, t, servisId, Durumlar.Tamirde, Durumlar.ParcaBekliyor);

            Komut(b, t, "UPDATE Parcalar SET StokMiktari = StokMiktari + (SELECT SUM(Adet) FROM ParcaTalepleri t " +
                        "WHERE t.ServisID = @s AND t.ParcaID = Parcalar.ParcaID AND t.Durum = 'Verildi') " +
                        "WHERE ParcaID IN (SELECT ParcaID FROM ParcaTalepleri WHERE ServisID = @s AND Durum = 'Verildi')", ("@s", servisId));
            Komut(b, t, "UPDATE ParcaTalepleri SET Durum = CASE Durum WHEN 'Verildi' THEN 'Söküldü' ELSE 'İptal' END, SonucTarihi = @t " +
                        "WHERE ServisID = @s AND Durum IN ('Verildi','Bekliyor')", ("@t", Simdi()), ("@s", servisId));
            Komut(b, t, "UPDATE ServisKayitlari SET IadeMi = 1, Ucret = 0 WHERE ServisID = @s", ("@s", servisId));
            DurumDegistir(b, t, servisId, eski, Durumlar.TeslimeHazir, "Onarım mümkün olmadı, cihaz iadeye hazır");
            ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Sistem, "Onarılamadı. Gerekçe: " + gerekce, null, t);
            Bildirim(b, t, servisId, $"{FisNo(b, t, servisId)} numaralı cihazınızın onarımı mümkün olmadı. " +
                                     "Cihazınız iadeye hazır, servis ücreti alınmaz.");
        });

        /// <summary>
        /// İadenin nedeni (durum satırında gösterilir): teklif reddi, vazgeçme ya da onarılamama.
        /// Kaydı teslime/iadeye götüren son hareketin geldiği durumdan anlaşılır.
        /// </summary>
        public static string IadeNedeni(int servisId)
        {
            string onceki = Veritabani.Deger(
                "SELECT EskiDurum FROM ServisHareketleri WHERE ServisID = @s AND YeniDurum IN (@th, @ie) " +
                "AND EskiDurum NOT IN (@th, @ie, @te) ORDER BY HareketID DESC LIMIT 1",
                ("@s", servisId), ("@th", Durumlar.TeslimeHazir), ("@ie", Durumlar.IadeEdildi), ("@te", Durumlar.TeslimEdildi)) as string;
            return onceki switch
            {
                Durumlar.TeklifBekliyor => "teklif reddedildi",
                Durumlar.KabulEdildi or Durumlar.OnKontrol => "müşteri vazgeçti",
                Durumlar.Tamirde or Durumlar.ParcaBekliyor => "onarım mümkün olmadı",
                _ => "onarılmadan iade"
            };
        }
        #endregion

        #region Ek teklif
        /// <summary>
        /// Atanmış teknisyen: Tamirde / Parça bekliyor → Teklif bekliyor. Önceki onaylı kalemler korunur;
        /// her ek teklif tek kalemdir ve kendi EkNo'suyla yazılır.
        /// </summary>
        public static void EkTeklifKaydet(int servisId, string aciklama, decimal tutar) => Islem((b, t) =>
        {
            AtananKontrol(b, t, servisId);
            aciklama = GirdiDenetimi.Zorunlu("Ek işin açıklaması", aciklama, GirdiDenetimi.GerekceSiniri, "Ek işin açıklaması boş olamaz.");
            if (tutar <= 0)
                throw new InvalidOperationException("Ek işin tutarı sıfırdan büyük olmalı.");
            string eski = DurumKontrol(b, t, servisId, Durumlar.Tamirde, Durumlar.ParcaBekliyor);

            long ekNo = Convert.ToInt64(Tek(b, t, "SELECT COALESCE(MAX(EkNo), 0) + 1 FROM Teklifler WHERE ServisID = @s", ("@s", servisId)));
            Komut(b, t, "INSERT INTO Teklifler (ServisID, EkNo, Secenek, Aciklama, Tutar, Durum, Tarih) VALUES (@s, @e, @se, @a, @tu, 'Bekliyor', @ta)",
                  ("@s", servisId), ("@e", ekNo), ("@se", ekNo == 1 ? "Ek iş" : "Ek iş " + ekNo), ("@a", aciklama), ("@tu", tutar), ("@ta", Simdi()));
            DurumDegistir(b, t, servisId, eski, Durumlar.TeklifBekliyor, "Ek iş için teklif hazırlandı");
            Bildirim(b, t, servisId, $"{FisNo(b, t, servisId)} numaralı cihazınız için ek iş önerildi: {aciklama} ({Yardimci.Para(tutar)}). " +
                                     "Reddederseniz yalnız önceki iş yapılır.");
        });

        /// <summary>Bekleyen ek iş onaylanırsa ödenecek toplam (SecenegiOnayla'nın yazacağı ücret).</summary>
        public static decimal EkOnayToplami(int servisId) => Convert.ToDecimal(Veritabani.Deger(
            "SELECT COALESCE(SUM(t.Tutar), 0) FROM Teklifler t JOIN ServisKayitlari s ON s.ServisID = t.ServisID " +
            "WHERE t.ServisID = @s AND (t.Durum = 'Bekliyor' AND t.EkNo > 0 " +
            "OR t.Durum = 'Onaylandı' AND (t.EkNo > 0 OR s.GarantiKapsaminda = 0))", ("@s", servisId)));

        private static long BekleyenEkNo(SqliteConnection b, SqliteTransaction t, int servisId) =>
            Convert.ToInt64(Tek(b, t, "SELECT MAX(EkNo) FROM Teklifler WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@s", servisId)) ?? 0L);

        /// <summary>Tamire dönülünce (teklif yanıtı, geri gönderme) geçilecek durum: açık sipariş varsa Parça bekliyor, yoksa Tamirde.</summary>
        private static string TamirDurumu(SqliteConnection b, SqliteTransaction t, int servisId) =>
            AcikSiparis(b, t, servisId) > 0 ? Durumlar.ParcaBekliyor : Durumlar.Tamirde;

        private static long AcikSiparis(SqliteConnection b, SqliteTransaction t, int servisId) => Convert.ToInt64(
            Tek(b, t, "SELECT COUNT(*) FROM ParcaTalepleri WHERE ServisID = @s AND Durum = 'Sipariş edildi'", ("@s", servisId)));

        /// <summary>Ek teklifin reddi: iade değildir, onaylı ilk işle tamire dönülür ve ücret değişmez.</summary>
        private static void EkTeklifReddi(SqliteConnection b, SqliteTransaction t, int servisId, OnayKanali kanal)
        {
            Komut(b, t, "UPDATE Teklifler SET Durum = 'Reddedildi' WHERE ServisID = @s AND Durum = 'Bekliyor'", ("@s", servisId));
            DurumDegistir(b, t, servisId, Durumlar.TeklifBekliyor, TamirDurumu(b, t, servisId), YanitMetni("ek teklifi reddetti", kanal));
            if (kanal == OnayKanali.Telefon)
                Bildirim(b, t, servisId, $"{FisNo(b, t, servisId)} numaralı kaydınızda ek işi telefonda reddettiğiniz kaydedildi. Yalnız önceki iş yapılacak.");
        }
        #endregion

        #region Teklif yanıtının kanalı
        /// <summary>
        /// Müşteri kanalında işlemi kaydın sahibi yapar. Telefonda Kabul ya da Müdür yapar; kiminle, hangi numaradan
        /// görüşüldüğü personel notuna yazılır.
        /// </summary>
        private static void KanalKontrol(SqliteConnection b, SqliteTransaction t, int servisId, OnayKanali kanal, string gorusmeNotu)
        {
            if (kanal == OnayKanali.Musteri)
            {
                object sahip = Tek(b, t, "SELECT c.MusteriID FROM ServisKayitlari s JOIN Cihazlar c ON c.CihazID = s.CihazID WHERE s.ServisID = @s",
                                   ("@s", servisId));
                bool kendisi = Oturum.HizliSorguMu ? Oturum.HizliSorguServisID == servisId
                                                   : sahip != null && Convert.ToInt64(sahip) == Oturum.Id;
                if (Oturum.Rol != Rol.Musteri || !kendisi)
                    throw new InvalidOperationException("Teklifi yalnız kaydın sahibi yanıtlayabilir.");
                return;
            }
            RolKontrol(Rol.Kabul, Rol.Mudur);
            gorusmeNotu = GirdiDenetimi.Zorunlu("Görüşme notu", gorusmeNotu, GirdiDenetimi.GerekceSiniri,
                                                "Görüşme notu zorunlu: kiminle, hangi numaradan görüştünüz?");
            ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Sistem, "Telefon görüşmesi: " + gorusmeNotu, null, t);
        }

        private static string YanitMetni(string islem, OnayKanali kanal) =>
            kanal == OnayKanali.Telefon ? "Müşteri telefonla " + islem : $"Müşteri {islem} (müşteri işlemi)";
        #endregion

        #region Depo
        /// <summary>
        /// Depo: bekleyen ya da sipariş edilmiş talebi "Tedarik edilemiyor" ile kapatır, teknisyene not yazar.
        /// Başka açık sipariş kalmadıysa Parça bekliyor → Tamirde (teknisyen başka parça ister ya da onarılamadı der).
        /// </summary>
        public static void TedarikEdilemiyor(int talepId, string gerekce) => Islem((b, t) =>
        {
            RolKontrol(Rol.Depo);
            gerekce = GerekceKontrol(gerekce);
            string eski = Tek(b, t, "SELECT Durum FROM ParcaTalepleri WHERE TalepID = @id", ("@id", talepId)) as string;
            if (eski != TalepDurumu.Bekliyor && eski != TalepDurumu.SiparisEdildi)
                throw new InvalidOperationException("Talep artık açık değil; ekranı yenileyin.");
            var (parcaId, _, servisId) = Talep(b, t, talepId, eski);

            Komut(b, t, "UPDATE ParcaTalepleri SET Durum = 'Tedarik edilemiyor', SonucTarihi = @t WHERE TalepID = @id", ("@t", Simdi()), ("@id", talepId));
            object parca = Tek(b, t, "SELECT ParcaAdi FROM Parcalar WHERE ParcaID = @p", ("@p", parcaId));
            ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Sistem, $"{parca} tedarik edilemiyor. {gerekce}", Rol.Teknisyen, t);
            if (Durum(b, t, servisId) == Durumlar.ParcaBekliyor && AcikSiparis(b, t, servisId) == 0)
                DurumDegistir(b, t, servisId, Durumlar.ParcaBekliyor, Durumlar.Tamirde, "Parça durumu yeniden değerlendiriliyor");
        });

        /// <summary>Tamiri sürmeyen kayda gelen sipariş: parça stokta kalır, talep kapanır.</summary>
        private static void SiparisiStogaAl(SqliteConnection b, SqliteTransaction t, int talepId, long parcaId, long adet, int servisId)
        {
            Komut(b, t, "UPDATE Parcalar SET StokMiktari = StokMiktari + @a WHERE ParcaID = @p", ("@a", adet), ("@p", parcaId));
            Komut(b, t, "UPDATE ParcaTalepleri SET Durum = 'İptal', SonucTarihi = @t WHERE TalepID = @id", ("@t", Simdi()), ("@id", talepId));
            if (Oturum.PersonelMi)
                ServisNotlari.Ekle(servisId, Oturum.Id, NotTuru.Sistem,
                                   $"Sipariş edilen {Tek(b, t, "SELECT ParcaAdi FROM Parcalar WHERE ParcaID = @p", ("@p", parcaId))} geldi, " +
                                   "kaydın tamiri sürmediği için stoğa alındı.", null, t);
        }

        /// <summary>Gelen parça bu kayda verilmeyecekse (iade ya da tamiri sürmeyen kayıt) true.</summary>
        public static bool SiparisStogaGider(int servisId)
        {
            using var b = Veritabani.Baglanti();
            return SiparisStogaGider(b, null, servisId);
        }

        private static bool SiparisStogaGider(SqliteConnection b, SqliteTransaction t, int servisId) =>
            !TamirSuren.Contains(Durum(b, t, servisId)) ||
            Convert.ToInt64(Tek(b, t, "SELECT IadeMi FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId))) == 1;
        #endregion

        #region Denetimler
        internal static void RolKontrol(params Rol[] roller)
        {
            if (!Oturum.PersonelMi || !roller.Contains(Oturum.Rol))
                throw new InvalidOperationException($"Bu işlemi yalnız şu rol yapabilir: {string.Join(", ", roller.Select(Oturum.RolAdi))}.");
        }

        /// <summary>Zorunlu gerekçenin temizlenmiş hali.</summary>
        internal static string GerekceKontrol(string gerekce) =>
            GirdiDenetimi.Zorunlu("Gerekçe", gerekce, GirdiDenetimi.GerekceSiniri, "Gerekçe zorunlu.");

        private static string Durum(SqliteConnection b, SqliteTransaction t, int servisId) =>
            Tek(b, t, "SELECT Durum FROM ServisKayitlari WHERE ServisID = @s", ("@s", servisId)) as string;

        /// <summary>Kaydın durumu verilenlerden biriyse döndürür, değilse hata.</summary>
        private static string DurumKontrol(SqliteConnection b, SqliteTransaction t, int servisId, params string[] beklenenler)
        {
            string durum = Durum(b, t, servisId);
            return beklenenler.Contains(durum) ? durum : throw new InvalidOperationException(
                $"Kaydın durumu \"{durum}\"; bu işlem için {string.Join(" ya da ", beklenenler.Select(d => $"\"{d}\""))} olmalı. Ekranı yenileyin.");
        }
        #endregion
    }
}
