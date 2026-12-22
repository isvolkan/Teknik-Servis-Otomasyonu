using Microsoft.Data.Sqlite;
using System.Globalization;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Veritabanı ilk kez oluşturulunca demo için örnek veri yükler.
    /// Tarihler bugünden geriye son 6 aya yayılır. Tüm kullanıcıların şifresi 1234.
    /// </summary>
    public static class OrnekVeri
    {
        private static SqliteConnection baglanti;
        private static SqliteTransaction islem;
        private static string fotoKlasoru;
        private static DateTime bugun;
        private static double adimSaat; // Akis'ta iki durum arası süre
        private static int geciciNo;
        private const int EnCokFoto = 4; // ekranlarda kabul fotoğrafı için dört kutu var

        /// <summary>Şeması kurulmuş boş veritabanını tek transaction'da doldurur; görselleri verilen klasöre yazar.</summary>
        internal static void Yukle(SqliteConnection hedef, string gorselKlasoru)
        {
            bugun = DateTime.Now;
            adimSaat = 12;
            geciciNo = 0;
            baglanti = hedef;
            fotoKlasoru = gorselKlasoru;
            using (islem = baglanti.BeginTransaction())
            {
                Doldur();
                islem.Commit();
            }
            baglanti = null;
            islem = null;
        }

        private static void Doldur()
        {
            string sifre = Guvenlik.Ozet("1234");

            // ---- Ayarlar ----
            Ekle("INSERT INTO Ayarlar VALUES ('GarantiGun','90')");
            Ekle("INSERT INTO Ayarlar VALUES ('IncelemeUcreti','250')");
            Ekle("INSERT INTO Ayarlar VALUES ('ServisAdi','TeknikServis Pro')");
            Ekle("INSERT INTO Ayarlar VALUES ('KatalogGorselleri','1')");

            // ---- Personel (her rolden) ----
            const string kSql = "INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, SifreHash, Rol, Telefon, TemaKoyu, AktifMi, KayitTarihi) " +
                                "VALUES (@ad, @ka, @s, @rol, @tel, 0, 1, @t)";
            long serkan = Ekle(kSql, ("@ad", "İsmail Serkan Volkan"), ("@ka", "serkan"), ("@s", sifre), ("@rol", "Kabul"), ("@tel", "0532 100 00 01"), ("@t", Gun(240)));
            long berk = Ekle(kSql, ("@ad", "Berk Efe Aktaş"), ("@ka", "berk"), ("@s", sifre), ("@rol", "Teknisyen"), ("@tel", "0532 100 00 02"), ("@t", Gun(240)));
            long can = Ekle(kSql, ("@ad", "Can Öztürk"), ("@ka", "can"), ("@s", sifre), ("@rol", "Teknisyen"), ("@tel", "0532 100 00 03"), ("@t", Gun(230)));
            long ilke = Ekle(kSql, ("@ad", "İlke Ulutürk"), ("@ka", "ilke"), ("@s", sifre), ("@rol", "Depo"), ("@tel", "0532 100 00 04"), ("@t", Gun(240)));
            Ekle(kSql, ("@ad", "Umutcan Batasul"), ("@ka", "umutcan"), ("@s", sifre), ("@rol", "Mudur"), ("@tel", "0532 100 00 05"), ("@t", Gun(250)));

            // ---- Müşteriler: 1 üye + 5 üyesiz ----
            long mehmet = Ekle("INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres, KullaniciAdi, SifreHash, TemaKoyu, KayitTarihi) " +
                               "VALUES ('Mehmet Aydın','0532 111 22 33','mehmet@ornek.com','Kadıköy / İstanbul','mehmet',@s,0,@t)",
                               ("@s", sifre), ("@t", Gun(210)));
            const string mSql = "INSERT INTO Musteriler (AdSoyad, Telefon, TemaKoyu, KayitTarihi) VALUES (@ad, @tel, 0, @t)";
            long zeynep = Ekle(mSql, ("@ad", "Zeynep Çelik"), ("@tel", "0533 222 33 44"), ("@t", Gun(200)));
            long emre = Ekle(mSql, ("@ad", "Emre Koç"), ("@tel", "0535 333 44 55"), ("@t", Gun(195)));
            long elif = Ekle(mSql, ("@ad", "Elif Şen"), ("@tel", "0536 444 55 66"), ("@t", Gun(190)));
            long burak = Ekle(mSql, ("@ad", "Burak Yıldız"), ("@tel", "0537 555 66 77"), ("@t", Gun(180)));
            long hatice = Ekle(mSql, ("@ad", "Hatice Güneş"), ("@tel", "0538 666 77 88"), ("@t", Gun(175)));
            var digerleri = new List<long> { zeynep, emre, elif, burak, hatice };
            foreach (var (ad, tel) in new[] { ("Serkan Aksoy", "0539 120 45 60"), ("Gizem Arslan", "0541 230 56 71"),
                                              ("Onur Polat", "0542 340 67 82"), ("Seda Kurt", "0543 450 78 93"),
                                              ("Kerem Doğan", "0544 560 89 04"), ("Büşra Eren", "0545 670 90 15") })
                digerleri.Add(Ekle(mSql, ("@ad", ad), ("@tel", tel), ("@t", Gun(200))));

            // ---- Cihaz türleri ----
            long telefon = Ekle("INSERT INTO CihazTurleri (TurAdi, TasimaSinifi) VALUES ('Telefon', 'Kucuk')");
            long tv = Ekle("INSERT INTO CihazTurleri (TurAdi) VALUES ('Televizyon')");
            long laptop = Ekle("INSERT INTO CihazTurleri (TurAdi) VALUES ('Laptop')");
            long tablet = Ekle("INSERT INTO CihazTurleri (TurAdi, TasimaSinifi) VALUES ('Tablet', 'Kucuk')");
            long evAleti = Ekle("INSERT INTO CihazTurleri (TurAdi) VALUES ('Küçük ev aleti')");

            // ---- Model kataloğu (15 model) ----
            long iphone13 = Model(telefon, "Apple", "iPhone 13");
            long iphone15 = Model(telefon, "Apple", "iPhone 15");
            long s26 = Model(telefon, "Samsung", "Galaxy S26");
            long redmi = Model(telefon, "Xiaomi", "Redmi Note 13");
            long qn90b = Model(tv, "Samsung", "55\" QN90B");
            long lgOled = Model(tv, "LG", "65\" OLED C3");
            long vestel = Model(tv, "Vestel", "50\" 4K Smart");
            long ideapad = Model(laptop, "Lenovo", "IdeaPad 5");
            long pavilion = Model(laptop, "HP", "Pavilion 15");
            long vivobook = Model(laptop, "Asus", "VivoBook 15");
            long ipad = Model(tablet, "Apple", "iPad 10. nesil");
            long tabS9 = Model(tablet, "Samsung", "Galaxy Tab S9");
            long airfryer = Model(evAleti, "Philips", "Airfryer XXL");
            long dyson = Model(evAleti, "Dyson", "V15 Detect");
            long okka = Model(evAleti, "Arzum", "Okka Minio");

            // ---- Cihazlar (10) ----
            long c1 = Cihaz(mehmet, iphone13, "F2LXK9QJ0D1", "Gece yarısı");
            long c2 = Cihaz(mehmet, ideapad, "PF3ABC12", "Gri");
            long c3 = Cihaz(zeynep, s26, "R5CW80XYZ", "Siyah");
            long c4 = Cihaz(emre, qn90b, "0B7Z3HAT100245", null);
            long c5 = Cihaz(elif, pavilion, "5CD2341XYZ", "Gümüş");
            long c6 = Cihaz(burak, ipad, "DMPXK2LQ1", "Mavi");
            long c7 = Cihaz(hatice, airfryer, "HD9650-22-0457", "Siyah");
            long c8 = Cihaz(zeynep, lgOled, "305KRAB7Y881", null);
            long c9 = Cihaz(emre, redmi, "RN13-88812-TR", "Yeşil");
            long c10 = Cihaz(elif, dyson, "DY-V15-00921", "Sarı");

            // ---- Parçalar (13; SSD kritik stoğun altında) ----
            long pIp13Ekran = Parca("iPhone 13 ekran", telefon, iphone13, 0, 2, 2800, 3900);
            long pIp13Batarya = Parca("iPhone 13 batarya", telefon, iphone13, 5, 2, 900, 1400);
            long pS26Ekran = Parca("Galaxy S26 ekran", telefon, s26, 2, 1, 4200, 5600);
            long pS26Soket = Parca("Galaxy S26 şarj soketi", telefon, s26, 6, 2, 250, 450);
            long pUsbc = Parca("USB-C şarj soketi (genel)", telefon, null, 15, 5, 80, 200);
            long pTcon = Parca("QN90B T-con kartı", tv, qn90b, 0, 0, 1800, 2600);
            long pLedBar = Parca("LED bar seti 65\"", tv, lgOled, 4, 2, 1100, 1700);
            long pKlavye = Parca("IdeaPad 5 klavye", laptop, ideapad, 2, 1, 650, 1100);
            long pSsd = Parca("Laptop SSD 512 GB", laptop, null, 1, 3, 1300, 1900);
            long pAdaptor = Parca("HP Pavilion 15 adaptör", laptop, pavilion, 3, 1, 700, 1150);
            long pIpadEkran = Parca("iPad 10 ekran", tablet, ipad, 2, 1, 2600, 3600);
            long pRezistans = Parca("Airfryer rezistans", evAleti, airfryer, 4, 2, 350, 600);
            long pMacun = Parca("Termal macun", laptop, null, 20, 5, 60, 150);

            // ---- Hizmetler (işçilik tarifesi) ----
            Hizmet(telefon, "Ekran değişimi işçiliği", 600);
            Hizmet(telefon, "Batarya değişimi işçiliği", 400);
            Hizmet(telefon, "Anakart onarımı", 1200);
            Hizmet(tv, "Panel / kart değişimi işçiliği", 900);
            Hizmet(laptop, "Klavye değişimi işçiliği", 450);
            Hizmet(laptop, "Bakım ve temizlik", 500);
            Hizmet(tablet, "Ekran değişimi işçiliği", 700);
            Hizmet(evAleti, "Genel onarım işçiliği", 350);

            // Kişiler (hareket kayıtlarında kimin yaptığı)
            var kisi = new Kisiler(serkan, ilke);

            // ---- Servis kayıtları (her durumdan en az biri) ----
            // 1) Teklif bekliyor — üye müşterinin iPhone'u
            long s1 = Servis(c1, serkan, berk, 6, "Ekran kırık, dokunmatik yer yer çalışmıyor", "Kılıf",
                             "Ekranın sol üst köşesi kırık", true, "Ekran değişimi gerekiyor", Durumlar.TeklifBekliyor, false, "Elden", null);
            Akis(s1, 6, berk, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor);
            Teklif(s1, "A", "Orijinal ekran değişimi (parça + işçilik)", 4500, "Bekliyor", 5);
            Teklif(s1, "B", "Muadil ekran değişimi (parça + işçilik)", 2900, "Bekliyor", 5);
            Bildirim(s1, "{fis} numaralı kaydınız için tamir seçenekleri hazır. Lütfen birini onaylayın.", false, 5);

            // 2) Teslim edildi — üye müşterinin laptopu
            long s2 = Servis(c2, serkan, can, 20, "Bazı tuşlar basmıyor", "Şarj adaptörü",
                             "Yok", true, "Klavyeye sıvı temas izi var", Durumlar.TeslimEdildi, false, "Elden", null);
            DateTime t2 = Akis(s2, 20, can, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor,
                               Durumlar.Tamirde, Durumlar.SonKontrol, Durumlar.TeslimeHazir, Durumlar.TeslimEdildi);
            Teklif(s2, "A", "Klavye değişimi (parça + işçilik)", 1550, "Onaylandı", 19);
            Teklif(s2, "B", "Klavye temizliği ve onarım denemesi", 700, "Reddedildi", 19);
            Talep(s2, pKlavye, 1, can, "Verildi", null, 18, 18);
            Odeme(s2, 1550, "Kart", t2, serkan);
            Teslim(s2, t2, 1550, garanti: true);
            Bildirim(s2, "{fis} numaralı cihazınız teslime hazır.", true, 17);

            // 3) Tamirde — parça talebi depoda bekliyor
            long s3 = Servis(c3, serkan, can, 9, "Telefon düştü, ekran görüntü vermiyor", "Yok",
                             "Kasa köşesinde ezik", true, "Ekran paneli arızalı", Durumlar.Tamirde, false, "Kargo", "YK-458812390");
            Akis(s3, 9, can, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor, Durumlar.Tamirde);
            Teklif(s3, "A", "Orijinal ekran değişimi (parça + işçilik)", 6200, "Onaylandı", 8);
            Ucret(s3, 6200);
            Talep(s3, pS26Ekran, 1, can, "Bekliyor", null, 7, null);
            Bildirim(s3, "{fis} numaralı kaydınız için tamir seçenekleri hazır. Lütfen birini onaylayın.", true, 8);

            // 4) Parça bekliyor — T-con kartı sipariş edildi
            long s4 = Servis(c4, serkan, berk, 12, "Ses var görüntü yok", "Kumanda",
                             "Yok", true, "Arka aydınlatma çalışıyor, görüntü kartı şüpheli", Durumlar.ParcaBekliyor, false, "Elden", null);
            Akis(s4, 12, berk, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor, Durumlar.Tamirde, Durumlar.ParcaBekliyor);
            Teklif(s4, "A", "T-con kartı değişimi (parça + işçilik)", 3500, "Onaylandı", 11);
            Ucret(s4, 3500);
            Talep(s4, pTcon, 1, berk, "Sipariş edildi", "Anadolu Elektronik Parça", 10, null);

            // 5) Kabul edildi — bugün geldi
            long s5 = Servis(c5, serkan, can, 0, "Açılmıyor, şarj ışığı yanıyor", "Şarj adaptörü, çanta",
                             "Menteşe gevşek", false, "Güç düğmesine tepki yok", Durumlar.KabulEdildi, false, "Elden", null);
            Akis(s5, 0, can, kisi, Durumlar.KabulEdildi);

            // 6) Ön kontrol — teknisyenin işlerine düştü
            long s6 = Servis(c6, serkan, berk, 2, "Dokunmatik tepki vermiyor", "Yok",
                             "Ekranda çizikler", true, "Dokunmatik panel arızalı olabilir", Durumlar.OnKontrol, false, "Kargo", "AR-77120045");
            Akis(s6, 2, berk, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol);

            // 7) Son kontrol — tamir bitti, kabulde son test bekliyor
            long s7 = Servis(c7, serkan, can, 10, "Isıtmıyor", "Sepet",
                             "Yok", true, "Rezistans kopuk", Durumlar.SonKontrol, false, "Elden", null);
            Akis(s7, 10, can, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor, Durumlar.Tamirde, Durumlar.SonKontrol);
            Teklif(s7, "A", "Rezistans değişimi (parça + işçilik)", 950, "Onaylandı", 9);
            Ucret(s7, 950);
            Talep(s7, pRezistans, 1, can, "Verildi", null, 8, 8);

            // 8) Teslime hazır
            long s8 = Servis(c8, serkan, berk, 15, "Ekranda karanlık şeritler var", "Kumanda",
                             "Yok", true, "LED barlarda arıza", Durumlar.TeslimeHazir, false, "Elden", null);
            Akis(s8, 15, berk, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor,
                 Durumlar.Tamirde, Durumlar.SonKontrol, Durumlar.TeslimeHazir);
            Teklif(s8, "A", "LED bar seti değişimi (parça + işçilik)", 2600, "Onaylandı", 14);
            Talep(s8, pLedBar, 1, berk, "Verildi", null, 13, 13);
            Bildirim(s8, "{fis} numaralı cihazınız teslime hazır.", false, 11);
            Ucret(s8, 2600);

            // 9) İade edildi — müşteri teklifi reddetti, inceleme ücreti alındı
            long s9 = Servis(c9, serkan, can, 18, "Şarj olmuyor, ısınıyor", "Şarj kablosu",
                             "Arka kapak çatlak", true, "Anakart şarj entegresi şüpheli", Durumlar.IadeEdildi, true, "Elden", null);
            DateTime t9 = Akis(s9, 18, can, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor,
                               Durumlar.TeslimeHazir, Durumlar.IadeEdildi);
            Teklif(s9, "A", "Anakart onarımı", 1800, "Reddedildi", 17);
            Teklif(s9, "B", "Şarj soketi değişimi (denenecek)", 650, "Reddedildi", 17);
            Bildirim(s9, "{fis} numaralı kaydınız için tamir seçenekleri hazır. Lütfen birini onaylayın.", true, 17);
            Odeme(s9, 250, "Nakit", t9, serkan);
            Teslim(s9, t9, 250, garanti: false);

            // 10) Teslim edildi — en eski kayıt
            long s10 = Servis(c10, serkan, berk, 21, "Çekiş gücü düştü, kesik kesik çalışıyor", "Başlıklar, şarj aleti",
                              "Yok", true, "Filtre tıkalı, motor bakımı gerekli", Durumlar.TeslimEdildi, false, "Kargo", "MNG-55102887");
            DateTime t10 = Akis(s10, 21, berk, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor,
                                Durumlar.Tamirde, Durumlar.SonKontrol, Durumlar.TeslimeHazir, Durumlar.TeslimEdildi);
            Teklif(s10, "A", "Motor bakımı ve filtre temizliği", 850, "Onaylandı", 20);
            Odeme(s10, 850, "Nakit", t10, serkan);
            Teslim(s10, t10, 850, garanti: true);

            // ---- Ön kontrol fotoğrafları (DemoFotograflari/<ad> varsa oradan, yoksa çizilen yer tutucular) ----
            Fotolar(s1, "iphone13-ekran-kirik", ("Ön yüz: kırık ekran", Color.SteelBlue), ("Arka yüz", Color.SlateGray));
            Fotolar(s2, "ideapad-klavye");
            Fotolar(s3, "s26-goruntu-yok", ("Kasa köşesindeki ezik", Color.DarkOrange));
            Fotolar(s4, "qn90b-goruntu-yok");
            Fotolar(s5, "pavilion-acilmiyor");
            Fotolar(s6, "ipad-dokunmatik");
            Fotolar(s7, "airfryer-isitmiyor", ("Cihazın geliş hâli", Color.SeaGreen));
            Fotolar(s8, "oled-karanlik-serit");
            Fotolar(s9, "redmi-sarj-olmuyor");
            Fotolar(s10, "dyson-cekis");

            // ---- Diğer açık kayıtlar ----
            // Teklif bekliyor — üç seçenekli
            long a1 = Servis(Cihaz(digerleri[5], pavilion, "5CD9087KLM", "Gümüş"), serkan, can, 3, "Açılışta mavi ekran veriyor", "Şarj adaptörü",
                             "Kapakta çizik", true, "Disk sağlığı kötü", Durumlar.TeklifBekliyor, false, "Elden", null);
            Akis(a1, 3, can, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor);
            Teklif(a1, "A", "SSD değişimi ve işletim sistemi kurulumu", 2400, "Bekliyor", 2);
            Teklif(a1, "B", "SSD değişimi, veri aktarımı ve bakım", 3100, "Bekliyor", 2);
            Teklif(a1, "C", "Yalnız yazılım onarımı (denenecek)", 750, "Bekliyor", 2);
            Bildirim(a1, "{fis} numaralı kaydınız için tamir seçenekleri hazır. Lütfen birini onaylayın.", false, 2);

            // Teslime hazır — üye müşterinin ikinci açık kaydı
            long a2 = Servis(Cihaz(mehmet, ipad, "DMPQW7RT5", "Gümüş"), serkan, berk, 5, "Ekran camı çatlak", "Kılıf",
                             "Sağ alt köşe çatlak", true, "Ekran değişimi gerekiyor", Durumlar.TeslimeHazir, false, "Elden", null);
            Akis(a2, 5, berk, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor,
                 Durumlar.Tamirde, Durumlar.SonKontrol, Durumlar.TeslimeHazir);
            Teklif(a2, "A", "iPad ekran değişimi (parça + işçilik)", 4300, "Onaylandı", 4);
            Talep(a2, pIpadEkran, 1, berk, "Verildi", null, 4, 3);
            Ucret(a2, 4300);
            Bildirim(a2, "{fis} numaralı cihazınız teslime hazır.", true, 2.5);

            // Teslime hazır
            long a3 = Servis(Cihaz(digerleri[6], iphone13, "F2LZM4TT7Q2", "Mavi"), serkan, can, 4, "Batarya çabuk bitiyor", "Yok",
                             "Yok", true, "Batarya sağlığı %68", Durumlar.TeslimeHazir, false, "Elden", null);
            Akis(a3, 4, can, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor,
                 Durumlar.Tamirde, Durumlar.SonKontrol, Durumlar.TeslimeHazir);
            Teklif(a3, "A", "Batarya değişimi (parça + işçilik)", 1800, "Onaylandı", 3);
            Talep(a3, pIp13Batarya, 1, can, "Verildi", null, 3, 2.5);
            Ucret(a3, 1800);

            // Tamirde — stokta bulunan parça için bekleyen talepler
            long a4 = Servis(Cihaz(digerleri[7], vivobook, "M3N0CV11223", "Gri"), serkan, berk, 3, "Çok yavaş açılıyor", "Şarj adaptörü",
                             "Yok", true, "Eski disk arızalı", Durumlar.Tamirde, false, "Elden", null);
            Akis(a4, 3, berk, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor, Durumlar.Tamirde);
            Teklif(a4, "A", "SSD yükseltme (parça + işçilik)", 2400, "Onaylandı", 2);
            Ucret(a4, 2400);
            Talep(a4, pSsd, 1, berk, "Bekliyor", null, 1.2, null);
            Talep(a4, pMacun, 1, berk, "Bekliyor", null, 1.1, null);

            // Parça bekliyor — iPhone ekranı sipariş edildi
            long a5 = Servis(Cihaz(digerleri[8], iphone13, "F2LHH8PL3X9", "Pembe"), serkan, can, 6, "Ekranda yeşil çizgiler", "Yok",
                             "Yok", true, "Ekran paneli arızalı", Durumlar.ParcaBekliyor, false, "Kargo", "YK-460112875");
            Akis(a5, 6, can, kisi, Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor, Durumlar.Tamirde, Durumlar.ParcaBekliyor);
            Teklif(a5, "A", "Orijinal ekran değişimi (parça + işçilik)", 4500, "Onaylandı", 5);
            Ucret(a5, 4500);
            Talep(a5, pIp13Ekran, 1, can, "Sipariş edildi", "Teknoparça Dağıtım", 4, null);

            Fotolar(a1, "pavilion-mavi-ekran");
            Fotolar(a2, "ipad-cam-catlak");
            Fotolar(a3, "iphone13-batarya");
            Fotolar(a4, "vivobook-yavas");
            Fotolar(a5, "iphone13-yesil-cizgi");

            GecmisKayitlar(serkan, berk, can, kisi, digerleri, new Is[]
            {
                new(iphone13, "Batarya çabuk bitiyor", "Batarya değişimi (parça + işçilik)", 1800, pIp13Batarya),
                new(s26, "Şarj olmuyor", "Şarj soketi değişimi", 950, pS26Soket),
                new(ideapad, "Klavyede tuşlar basmıyor", "Klavye değişimi (parça + işçilik)", 1550, pKlavye),
                new(lgOled, "Ekranda karanlık bölge var", "LED bar değişimi (parça + işçilik)", 2600, pLedBar),
                new(redmi, "Şarj soketi temassızlık yapıyor", "Şarj soketi değişimi", 650, pUsbc),
                new(pavilion, "Disk hatası veriyor", "SSD değişimi ve kurulum", 2400, pSsd),
                new(airfryer, "Isıtmıyor", "Rezistans değişimi", 950, pRezistans),
                new(iphone13, "Ekran kırık", "Ekran değişimi (parça + işçilik)", 4500, pIp13Ekran),
                new(ipad, "Cam kırık", "Ekran değişimi (parça + işçilik)", 4300, pIpadEkran),
                new(dyson, "Çekiş gücü düşük", "Motor bakımı ve filtre temizliği", 850, null),
                new(qn90b, "Kendi kendine kapanıyor", "Güç kartı onarımı", 2200, null),
                new(s26, "Ekran kırık", "Ekran değişimi (parça + işçilik)", 6200, pS26Ekran),
                new(vivobook, "Aşırı ısınıyor", "Bakım ve termal macun yenileme", 650, pMacun),
                new(iphone15, "Hoparlör cızırtılı", "Hoparlör değişimi", 1400, null),
                new(vestel, "Açılmıyor", "Besleme kartı onarımı", 1400, null),
                new(tabS9, "Şarj almıyor", "Şarj soketi değişimi", 700, pUsbc),
                new(pavilion, "Adaptör takılıyken şarj olmuyor", "Adaptör değişimi", 1450, pAdaptor),
                new(okka, "Su akıtıyor", "Conta değişimi ve bakım", 600, null),
            }, c1);

            FisNumaralariniVer();
            Gorseller(serkan, berk, mehmet);
        }

        // ================= Geçmiş kayıtlar =================

        private record Is(long Model, string Ariza, string Cozum, decimal Tutar, long? Parca);

        /// <summary>Son 6 aya yayılmış teslim edilmiş ve iade edilmiş kayıtlar (ödeme, hareket, parça kullanımı).</summary>
        private static void GecmisKayitlar(long kabul, long berk, long can, Kisiler kisi, List<long> musteriler, Is[] isler, long uyeCihazi)
        {
            int[] teslimSayisi = { 4, 7, 9, 6, 8, 5 }; // [0] bu ay, [5] beş ay önce
            int[] iadeSayisi = { 0, 1, 1, 0, 1, 0 };
            var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
            int no = 0;

            for (int ay = 5; ay >= 0; ay--)
            {
                int toplam = teslimSayisi[ay] + iadeSayisi[ay];
                for (int i = 0; i < toplam; i++, no++)
                {
                    bool iade = i >= teslimSayisi[ay];
                    // Teslim zamanı ay içine eşit dağıtılır; bu ayda bugünü geçmez
                    DateTime teslim = ay > 0
                        ? ayBasi.AddMonths(-ay).AddDays(1 + i * 26 / toplam).AddHours(11 + i % 6)
                        : ayBasi.AddTicks((bugun - ayBasi).Ticks / (toplam + 1) * (i + 1));

                    var isi = isler[no % isler.Length];
                    long teknisyen = no % 2 == 0 ? berk : can;
                    // Üye müşterinin eski bir kaydı (telefonunun batarya değişimi)
                    long cihaz = no == 18 && isi.Model == isler[0].Model
                        ? uyeCihazi
                        : Cihaz(musteriler[no % musteriler.Count], isi.Model, $"SN{240000 + no * 137}", null);

                    string[] akis = iade
                        ? new[] { Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor, Durumlar.TeslimeHazir, Durumlar.IadeEdildi }
                        : new[] { Durumlar.KabulEdildi, Durumlar.OnKontrol, Durumlar.TeklifBekliyor, Durumlar.Tamirde,
                                  Durumlar.SonKontrol, Durumlar.TeslimeHazir, Durumlar.TeslimEdildi };
                    double sure = 2 + no * 3 % 5; // gün
                    adimSaat = sure * 24 / (akis.Length - 1);
                    double gunOnce = (bugun - teslim).TotalDays + sure;
                    double teklifGunu = gunOnce - 2 * adimSaat / 24;

                    long s = Servis(cihaz, kabul, teknisyen, gunOnce, isi.Ariza, "Yok", "Yok", true, "Arıza doğrulandı",
                                    akis[^1], iade, "Elden", null);
                    Akis(s, gunOnce, teknisyen, kisi, akis);
                    Teklif(s, "A", isi.Cozum, isi.Tutar, iade ? "Reddedildi" : "Onaylandı", teklifGunu);
                    if (!iade && isi.Parca is long parca)
                    {
                        double parcaGunu = gunOnce - 3 * adimSaat / 24;
                        Talep(s, parca, 1, teknisyen, "Verildi", null, parcaGunu, parcaGunu - 0.1);
                    }

                    decimal ucret = iade ? 250 : isi.Tutar;
                    Odeme(s, ucret, no % 3 == 0 ? "Nakit" : "Kart", teslim, kabul);
                    Teslim(s, teslim, ucret, garanti: !iade);
                }
            }
            adimSaat = 12;
        }

        /// <summary>Fiş numaralarını geliş sırasına göre verir ve bildirim metinlerine yazar.</summary>
        private static void FisNumaralariniVer()
        {
            var kayitlar = new List<(long id, string yil)>();
            using (var komut = baglanti.CreateCommand())
            {
                komut.Transaction = islem;
                komut.CommandText = "SELECT ServisID, substr(GelisTarihi, 1, 4) FROM ServisKayitlari ORDER BY GelisTarihi, ServisID";
                using var okuyucu = komut.ExecuteReader();
                while (okuyucu.Read())
                    kayitlar.Add((okuyucu.GetInt64(0), okuyucu.GetString(1)));
            }

            var sayac = new Dictionary<string, int>();
            foreach (var (id, yil) in kayitlar)
            {
                sayac[yil] = sayac.GetValueOrDefault(yil) + 1;
                Ekle("UPDATE ServisKayitlari SET FisNo = @f WHERE ServisID = @s", ("@f", $"SRV-{yil}-{sayac[yil]:0000}"), ("@s", id));
            }
            Ekle("UPDATE Bildirimler SET Mesaj = replace(Mesaj, '{fis}', " +
                 "(SELECT FisNo FROM ServisKayitlari s WHERE s.ServisID = Bildirimler.ServisID))");
        }

        // ================= Görseller =================

        /// <summary>Model ve parça görselleri ile iki personelin ve üye müşterinin avatarı.</summary>
        private static void Gorseller(long serkan, long berk, long mehmet)
        {
            foreach (var r in Satirlar("SELECT m.ModelID, t.TurAdi, m.Marka, m.ModelAdi FROM Modeller m JOIN CihazTurleri t ON t.TurID = m.TurID"))
            {
                string dosya = $"model_ornek_{r[0]}.png";
                OrnekGorsel.Model(Path.Combine(fotoKlasoru, dosya), (string)r[1], (string)r[2], (string)r[3]);
                Ekle("UPDATE Modeller SET FotoDosya = @f WHERE ModelID = @id", ("@f", dosya), ("@id", r[0]));
            }
            foreach (var r in Satirlar("SELECT p.ParcaID, t.TurAdi FROM Parcalar p JOIN CihazTurleri t ON t.TurID = p.TurID"))
            {
                string dosya = $"parca_ornek_{r[0]}.png";
                OrnekGorsel.Parca(Path.Combine(fotoKlasoru, dosya), (string)r[1]);
                Ekle("UPDATE Parcalar SET FotoDosya = @f WHERE ParcaID = @id", ("@f", dosya), ("@id", r[0]));
            }

            OrnekGorsel.Avatar(Path.Combine(fotoKlasoru, "avatar_serkan.png"), "İsmail Serkan Volkan", "#0D9488");
            OrnekGorsel.Avatar(Path.Combine(fotoKlasoru, "avatar_berk.png"), "Berk Efe Aktaş", "#2563EB");
            OrnekGorsel.Avatar(Path.Combine(fotoKlasoru, "avatar_mehmet.png"), "Mehmet Aydın", "#7C3AED");
            Ekle("UPDATE Kullanicilar SET FotoDosya = 'avatar_serkan.png' WHERE KullaniciID = @id", ("@id", serkan));
            Ekle("UPDATE Kullanicilar SET FotoDosya = 'avatar_berk.png' WHERE KullaniciID = @id", ("@id", berk));
            Ekle("UPDATE Musteriler SET FotoDosya = 'avatar_mehmet.png' WHERE MusteriID = @id", ("@id", mehmet));
        }

        private static List<object[]> Satirlar(string sql)
        {
            using var komut = baglanti.CreateCommand();
            komut.Transaction = islem;
            komut.CommandText = sql;
            using var okuyucu = komut.ExecuteReader();
            var liste = new List<object[]>();
            while (okuyucu.Read())
            {
                var degerler = new object[okuyucu.FieldCount];
                okuyucu.GetValues(degerler);
                liste.Add(degerler);
            }
            return liste;
        }

        // ================= Yardımcılar =================

        private record Kisiler(long Kabul, long Depo);

        private static string Gun(double gunOnce) => Yardimci.VeritabaniTarihi(bugun.AddDays(-gunOnce));

        private static long Ekle(string sql, params (string ad, object deger)[] parametreler)
        {
            using var komut = baglanti.CreateCommand();
            komut.Transaction = islem;
            komut.CommandText = sql + "; SELECT last_insert_rowid();";
            foreach (var (ad, deger) in parametreler)
                komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
            return (long)komut.ExecuteScalar();
        }

        private static long Model(long tur, string marka, string ad) =>
            Ekle("INSERT INTO Modeller (TurID, Marka, ModelAdi) VALUES (@t, @m, @a)", ("@t", tur), ("@m", marka), ("@a", ad));

        private static long Cihaz(long musteri, long model, string seri, string renk) =>
            Ekle("INSERT INTO Cihazlar (MusteriID, ModelID, SeriNo, Renk) VALUES (@mu, @mo, @s, @r)",
                 ("@mu", musteri), ("@mo", model), ("@s", seri), ("@r", renk));

        private static long Parca(string ad, long tur, long? model, int stok, int kritik, decimal alis, decimal satis) =>
            Ekle("INSERT INTO Parcalar (ParcaAdi, TurID, UyumluModelID, StokMiktari, KritikStok, AlisFiyati, SatisFiyati) " +
                 "VALUES (@a, @t, @m, @s, @k, @al, @sa)",
                 ("@a", ad), ("@t", tur), ("@m", model), ("@s", stok), ("@k", kritik), ("@al", alis), ("@sa", satis));

        private static long Hizmet(long tur, string ad, decimal ucret) =>
            Ekle("INSERT INTO Hizmetler (TurID, HizmetAdi, Ucret) VALUES (@t, @a, @u)", ("@t", tur), ("@a", ad), ("@u", ucret));

        private static long Servis(long cihaz, long kabulEden, long teknisyen, double gunOnce, string ariza, string aksesuar,
                                   string hasar, bool aciliyor, string onKontrol, string durum, bool iade, string gelis, string kargoNo)
        {
            return Ekle("INSERT INTO ServisKayitlari (FisNo, CihazID, KabulEdenID, TeknisyenID, ArizaTanimi, Aksesuarlar, GorunurHasar, " +
                        "AciliyorMu, OnKontrolNotu, Durum, IadeMi, GelisSekli, KargoTakipNo, GelisTarihi, GarantiKapsaminda) " +
                        "VALUES (@f, @c, @k, @t, @a, @ak, @h, @ac, @o, @d, @i, @g, @kn, @gt, 0)",
                        ("@f", $"gecici-{++geciciNo}"), ("@c", cihaz), ("@k", kabulEden), ("@t", teknisyen), ("@a", ariza),
                        ("@ak", aksesuar), ("@h", hasar), ("@ac", aciliyor ? 1 : 0), ("@o", onKontrol), ("@d", durum),
                        ("@i", iade ? 1 : 0), ("@g", gelis), ("@kn", kargoNo), ("@gt", Gun(gunOnce)));
        }

        /// <summary>
        /// Verilen durum sırasını ServisHareketleri'ne yazar (kim, ne zaman, açıklama).
        /// Adımlar geliş zamanından itibaren adimSaat arayla dizilir. Son adımın zamanını döndürür.
        /// </summary>
        private static DateTime Akis(long servis, double gunOnce, long teknisyen, Kisiler kisi, params string[] durumlar)
        {
            DateTime zaman = bugun.AddDays(-gunOnce);
            string eski = null;
            for (int i = 0; i < durumlar.Length; i++)
            {
                string yeni = durumlar[i];
                if (i > 0) zaman = zaman.AddHours(adimSaat);

                (long? kim, string aciklama) = yeni switch
                {
                    Durumlar.KabulEdildi => (kisi.Kabul, "Cihaz kabul edildi, kabul fişi verildi"),
                    Durumlar.OnKontrol => (kisi.Kabul, "Ön kontrol tamamlandı, teknisyene atandı"),
                    Durumlar.TeklifBekliyor => (teknisyen, "Tamir seçenekleri hazırlandı"),
                    Durumlar.Tamirde when eski == Durumlar.ParcaBekliyor => (kisi.Depo, "Sipariş edilen parça geldi"),
                    Durumlar.Tamirde => ((long?)null, "Müşteri A seçeneğini onayladı (müşteri işlemi)"),
                    Durumlar.ParcaBekliyor => (kisi.Depo, "Parça stokta yok, tedarikçiden sipariş edildi"),
                    Durumlar.SonKontrol => (teknisyen, "Tamir bitti"),
                    Durumlar.TeslimeHazir when eski == Durumlar.TeklifBekliyor => ((long?)null, "Müşteri teklifi reddetti (müşteri işlemi)"),
                    Durumlar.TeslimeHazir => (kisi.Kabul, "Son kontrol tamam"),
                    Durumlar.TeslimEdildi => (kisi.Kabul, "Ödeme alındı, cihaz teslim edildi"),
                    Durumlar.IadeEdildi => (kisi.Kabul, "İnceleme ücreti alındı, cihaz iade edildi"),
                    _ => ((long?)null, "")
                };

                Ekle("INSERT INTO ServisHareketleri (ServisID, KullaniciID, EskiDurum, YeniDurum, Aciklama, Tarih) " +
                     "VALUES (@s, @k, @e, @y, @a, @t)",
                     ("@s", servis), ("@k", kim), ("@e", eski), ("@y", yeni), ("@a", aciklama),
                     ("@t", Yardimci.VeritabaniTarihi(zaman)));
                eski = yeni;
            }
            return zaman;
        }

        private static void Teklif(long servis, string secenek, string aciklama, decimal tutar, string durum, double gunOnce) =>
            Ekle("INSERT INTO Teklifler (ServisID, Secenek, Aciklama, Tutar, Durum, Tarih) VALUES (@s, @se, @a, @t, @d, @ta)",
                 ("@s", servis), ("@se", secenek), ("@a", aciklama), ("@t", tutar), ("@d", durum), ("@ta", Gun(gunOnce)));

        private static void Talep(long servis, long parca, int adet, long talepEden, string durum, string tedarikci, double gunOnce, double? sonucGunOnce) =>
            Ekle("INSERT INTO ParcaTalepleri (ServisID, ParcaID, Adet, TalepEdenID, Durum, Tedarikci, TalepTarihi, SonucTarihi, BirimAlis, BirimSatis) " +
                 "SELECT @s, @p, @a, @te, @d, @td, @tt, @st, CASE WHEN @d = 'Verildi' THEN AlisFiyati END, " +
                 "CASE WHEN @d = 'Verildi' THEN SatisFiyati END FROM Parcalar WHERE ParcaID = @p",
                 ("@s", servis), ("@p", parca), ("@a", adet), ("@te", talepEden), ("@d", durum), ("@td", tedarikci),
                 ("@tt", Gun(gunOnce)), ("@st", sonucGunOnce.HasValue ? Gun(sonucGunOnce.Value) : null));

        private static void Odeme(long servis, decimal tutar, string tur, DateTime zaman, long alan) =>
            Ekle("INSERT INTO Odemeler (ServisID, Tutar, OdemeTuru, OdemeTarihi, AlanKullaniciID) VALUES (@s, @t, @tu, @z, @a)",
                 ("@s", servis), ("@t", tutar), ("@tu", tur), ("@z", Yardimci.VeritabaniTarihi(zaman)), ("@a", alan));

        private static void Bildirim(long servis, string mesaj, bool okundu, double gunOnce) =>
            Ekle("INSERT INTO Bildirimler (ServisID, Mesaj, Okundu, Tarih) VALUES (@s, @m, @o, @t)",
                 ("@s", servis), ("@m", mesaj), ("@o", okundu ? 1 : 0), ("@t", Gun(gunOnce)));

        /// <summary>Kaydın gerçek fotoğraflarını ekler; hiçbiri yoksa verilen yer tutucuları çizer.</summary>
        private static void Fotolar(long servis, string kayitAdi, params (string aciklama, Color renk)[] cizimler)
        {
            int no = 0;
            foreach (var (kaynak, aciklama) in DemoFotograflari.Listele(kayitAdi))
            {
                if (FotoKabul.Hata(kaynak) != null) continue; // bozuk resim örnek verinin kurulmasını engellemesin
                string dosya = $"ornek_kontrol_{servis}_{no + 1}{Path.GetExtension(kaynak).ToLowerInvariant()}";
                FotoKabul.Kopyala(kaynak, Path.Combine(fotoKlasoru, dosya));
                FotoSatiri(servis, dosya, aciklama);
                if (++no == EnCokFoto) break;
            }
            if (no > 0) return;
            foreach (var (aciklama, renk) in cizimler)
            {
                string dosya = $"ornek_kontrol_{servis}_{++no}.png";
                YerTutucuCiz(Path.Combine(fotoKlasoru, dosya), aciklama, renk);
                FotoSatiri(servis, dosya, aciklama);
            }
        }

        private static void YerTutucuCiz(string yol, string aciklama, Color renk)
        {
            using var resim = new Bitmap(640, 480);
            using var g = Graphics.FromImage(resim);
            g.Clear(renk);
            using var yazi = new Font("Segoe UI", 28F, FontStyle.Bold);
            TextRenderer.DrawText(g, aciklama, yazi, new Rectangle(0, 0, 640, 480), Color.White,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            resim.Save(yol, System.Drawing.Imaging.ImageFormat.Png);
        }

        private static void FotoSatiri(long servis, string dosya, string aciklama) =>
            Ekle("INSERT INTO ServisFotograflari (ServisID, FotoDosya, Aciklama) VALUES (@s, @f, @a)",
                 ("@s", servis), ("@f", dosya), ("@a", aciklama));

        private static void Ucret(long servis, decimal ucret) =>
            Ekle("UPDATE ServisKayitlari SET Ucret = @u WHERE ServisID = @s", ("@u", ucret), ("@s", servis));

        /// <summary>Teslim tarihi, ücret ve (normal teslimde) 90 günlük garanti bitişi.</summary>
        private static void Teslim(long servis, DateTime zaman, decimal ucret, bool garanti) =>
            Ekle("UPDATE ServisKayitlari SET TeslimTarihi = @t, Ucret = @u, GarantiBitis = @g WHERE ServisID = @s",
                 ("@t", Yardimci.VeritabaniTarihi(zaman)), ("@u", ucret),
                 ("@g", garanti ? zaman.AddDays(90).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null), ("@s", servis));
    }
}
