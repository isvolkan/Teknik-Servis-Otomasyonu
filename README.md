# TeknikServis Pro — Teknik Servis Ürün Takip Otomasyonu

Bu proje, Görsel Programlama II dersi için hazırladığım **TeknikServis Pro** adlı teknik servis ürün takip otomasyonudur.
Bir teknik servise gelen cihazın kabulünden teslimine kadar bütün süreci takip eder: kabul ve ön kontrol, tamir teklifi,
parça talebi ve stok, tamir, son kontrol, teslim ve ödeme. Personel rollerine göre ayrı ekranlar sunar; müşteriler de
üye olarak ya da üye olmadan fiş numarası ve telefonla cihazlarının durumunu görebilir.

C# (.NET 8) ve Windows Forms ile geliştirildi, veritabanı olarak SQLite kullanıldı.

![Giriş ekranı](gorseller/ekran-01-giris.png)

## Özellikler
- **Giriş:** Personel girişi, Hızlı sorgu, Üye girişi ve Üye ol. Karta tıklanınca form aynı pencerede sağdan açılan panelde görünür.
- **Roller:** Kabul ve ön kontrol, Tamir teknisyeni, Depo sorumlusu, Müdür ve Müşteri. Her rolün kendi menüsü ve rengi vardır.
- **Servis kaydı:** Müşteri, cihaz türü, marka/model, seri no, arıza, aksesuar, görünür hasar, ön kontrol notu ve en çok dört fotoğraf. Kabul fişi yazdırılabilir.
- **Servis akışı:** Kabul edildi → Ön kontrol → Teklif bekliyor → Parça bekliyor → Tamirde → Son kontrol → Teslime hazır → Teslim edildi. Teklif reddedilirse inceleme ücretiyle iade edilir. Her adımı kimin, ne zaman yaptığı durum geçmişinde görünür.
- **Teknisyen:** İşlerim ekranı, tamir teklifi hazırlama, parça isteme, iş yükü.
- **Depo:** Stok, kritik stok uyarısı, parça talepleri ve sipariş.
- **Müdür:** Gösterge paneli (aylık kayıt ve ciro, ortalama tamir süresi, teknisyen iş yükü, en çok gelen markalar) ve Excel'e aktarma.
- **Müşteri:** Cihazlarım, servis detayı, "Fişimi ekle" ile fişi hesaba bağlama.
- **Diğer:** Garanti takibi, teslim fişi ve ödeme, program içi bildirimler, açık/koyu tema, model ve parça görselleri.

![Ana pencere](gorseller/ekran-02-ana-pencere.png)
![Servis detayı](gorseller/ekran-05-servis-detayi.png)
![Gösterge paneli](gorseller/ekran-08-gosterge-paneli.png)
![Cihazlarım](gorseller/ekran-09-cihazlarim.png)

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
| Müdür | admin |
| Kabul ve ön kontrol | ayse |
| Tamir teknisyeni | ali, can |
| Depo sorumlusu | deniz |
| Müşteri (üye) | mehmet |

Hızlı sorgu için örnek fiş numaraları `SRV-2026-0001` biçimindedir; fişteki telefonla birlikte girilir.

## Rapor
Proje raporu: [rapor/TeknikServis-Rapor.pdf](rapor/TeknikServis-Rapor.pdf)

Üniversite projesi olarak hazırlanmıştır.
