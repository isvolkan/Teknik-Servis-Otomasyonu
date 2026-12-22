# TeknikServis Pro — Teknik Servis Ürün Takip Otomasyonu

Bu proje, Görsel Programlama II dersi için hazırladığımız **TeknikServis Pro** adlı teknik servis ürün takip otomasyonudur.
Bir teknik servise gelen cihazın kabulünden teslimine kadar bütün süreci takip eder: kabul ve ön kontrol, tamir teklifi,
parça talebi ve stok, tamir, son kontrol, teslim ya da kargo ve ödeme. Personel rollerine göre ayrı ekranlar sunar; müşteriler de
üye olarak ya da üye olmadan fiş numarası ve telefonla cihazlarının durumunu görebilir.

C# (.NET 8) ve Windows Forms ile geliştirildi, veritabanı olarak SQLite kullanıldı.

![Giriş ekranı](gorseller/ekran-01-giris.png)

## Özellikler
- **Giriş:** Personel girişi, Hızlı sorgu, Üye girişi ve Üye ol. Karta tıklanınca form aynı pencerede sağdan açılan panelde görünür.
- **Roller:** Kabul ve ön kontrol, Tamir teknisyeni, Depo sorumlusu, Müdür ve Müşteri. Her rolün kendi menüsü ve rengi vardır.
- **Servis kaydı:** Müşteri, cihaz türü, marka/model, seri no, arıza, aksesuar, görünür hasar, ön kontrol notu ve en çok dört fotoğraf. Kabul fişi yazdırılabilir.
- **Servis akışı:** Kabul edildi → Ön kontrol → Teklif bekliyor → Parça bekliyor → Tamirde → Son kontrol → Teslime hazır → Teslim edildi. Teklif reddedilirse inceleme ücretiyle iade edilir. Her adımı kimin, ne zaman yaptığı durum geçmişinde görünür. Son kontrolde de en çok dört fotoğraf eklenir; cihazın geldiği ve teslim edildiği hâli yan yana durur.
- **Garanti:** Seri numarası garantisi süren cihaz yeni kayıtta sarı uyarıyla gösterilir. Teknisyen kapsamda ya da garanti dışı kararı verir; kapsamdaki iş müşteri onayı beklemeden ücretsiz yapılır. Müdür kararı değiştirebilir.
- **Teknisyen:** İşlerim ekranı, seçenekli tamir teklifi, tamir sürerken ek teklif, parça isteme, onarılamadı işlemi, iş yükü.
- **Depo:** Stok, kritik stok uyarısı, parça talepleri ve sipariş. Depo sorumlusu teknisyen talebi olmadan da stok siparişi verebilir; yoldaki adet stok ekranında görünür.
- **Kargo:** Kargoyla geliş ve dönüş, firma tarifesi, takip numarası, geri dönen kargonun yeniden gönderilmesi.
- **Müdür:** Gösterge paneli (aylık kayıt ve ciro, ortalama tamir süresi, teknisyen iş yükü, en çok gelen markalar), tarih aralığına göre raporlar, Excel'e aktarma, personel ve ayarlar.
- **Müşteri:** Cihazlarım, servis detayı, teklif onaylama ve bildirimler.
- **Üyelik:** Serviste kaydı olan müşteri fiş numarasıyla üye olur ya da sonradan "Fişimi ekle" der. Fiş no, telefon ve ad soyad tutarsa kayıtlar birleşir, aynı müşteri iki kez kaydedilmez.
- **Veri:** Eski veritabanı ilk açılışta yeni sürüme geçirilir. Müdür demo verisine sıfırlayabilir ya da yedekten geri yükleyebilir; ikisinden önce de yedek alınır.
- **Pencere:** Ana pencere son boyutunda ve yerinde açılır, küçük ekrana sığar.
- **Diğer:** Teslim fişi ve ödeme (nakit, kart, havale), açık/koyu tema, model ve parça görselleri.

![Ana pencere](gorseller/ekran-02-ana-pencere.png)
![Servis detayı](gorseller/ekran-05-servis-detayi.png)
![Gösterge paneli](gorseller/ekran-08-gosterge-paneli.png)
![Cihazlarım](gorseller/ekran-09-cihazlarim.png)
![Teslim ve ödeme](gorseller/ekran-13-teslim-odeme.png)
![Raporlar](gorseller/ekran-21-raporlar.png)

## Çalıştırma
Visual Studio 2022 ile `TeknikServis.sln` açılıp çalıştırılabilir ya da komut satırından:

```
dotnet run --project TeknikServis
```

Veritabanı (`teknikservis.db`) exe'nin yanında tutulur; yoksa ilk açılışta örnek veriyle oluşturulur.

## Kullanıcılar
Tüm örnek hesapların şifresi `1234`.

| Rol | Kullanıcı adı |
|---|---|
| Müdür | umutcan |
| Kabul ve ön kontrol | serkan |
| Tamir teknisyeni | berk, can |
| Depo sorumlusu | ilke |
| Müşteri (üye) | mehmet |

Hızlı sorgu için örnek fiş numaraları `SRV-2026-0001` biçimindedir; fişteki telefonla birlikte girilir.

## Rapor
Proje raporu: [rapor/TeknikServis-Rapor.pdf](rapor/TeknikServis-Rapor.pdf)

Üniversite projesi olarak hazırlanmıştır.
