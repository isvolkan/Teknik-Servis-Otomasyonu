using TeknikServis.Siniflar;

namespace TeknikServis.Formlar.Giris
{
    /// <summary>Panelin hangi akışı tamamladığı.</summary>
    public enum GirisTuru
    {
        /// <summary>Personel girişi başarılı; Oturum doldu.</summary>
        Personel,
        /// <summary>Üye girişi başarılı; Oturum doldu.</summary>
        Uye,
        /// <summary>Hızlı sorgu eşleşti; Oturum "hızlı sorgu" modunda doldu.</summary>
        HizliSorgu,
        /// <summary>Hesap oluşturuldu. Oturum DOLMAZ; kullanıcı henüz giriş yapmadı.</summary>
        UyeOlundu
    }

    /// <summary>
    /// GirisBasarili olayının verisi. Oturum'u panel zaten doldurmuştur (eski formlardaki gibi);
    /// bu sınıf yalnız ana formun karar vermesi için bilgi taşır. Ayrıntı: docs/ai/giris-sozlesmesi.md.
    /// </summary>
    public sealed class GirisSonucuEventArgs : EventArgs
    {
        public GirisSonucuEventArgs(GirisTuru tur)
        {
            Tur = tur;
        }

        public GirisTuru Tur { get; }

        /// <summary>
        /// Ana pencereye geçilmeli mi? Personel, Uye ve HizliSorgu için true; UyeOlundu için false
        /// (üye ol sonrası giriş ekranında kalınır, bilgi mesajı gösterilir).
        /// </summary>
        public bool AnaFormaGecilsin => Tur != GirisTuru.UyeOlundu;
    }
}
