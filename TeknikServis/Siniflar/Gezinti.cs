using TeknikServis.Ekranlar;
using TeknikServis.Formlar;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Ekranlar arası gezinti: açık ana pencerenin sağ panelindeki ekranı değiştirir.
    /// Önceki ekran Dispose edilir; çağırdıktan sonra eski ekranın kontrolleri kullanılmamalı.
    /// </summary>
    public static class Gezinti
    {
        private static AnaForm Pencere =>
            AnaForm.Aktif ?? throw new InvalidOperationException("Açık bir ana pencere yok.");

        /// <summary>
        /// Hazır bir ekranı gösterir. Yenile, parametresiz yapıcıyla yeni bir kopya üretir
        /// (ServisDetayi'de kayıt korunur). Parametreyle açılan başka ekranlar için Func alan sürümü kullanın.
        /// </summary>
        public static void EkranAc(UserControl ekran, string baslik)
        {
            ArgumentNullException.ThrowIfNull(ekran);
            Pencere.Goster(ekran, baslik, Olusturucu(ekran));
        }

        /// <summary>Ekranı verilen metotla oluşturur; Yenile de aynı metodu çağırır.</summary>
        public static void EkranAc(Func<UserControl> olustur, string baslik)
        {
            ArgumentNullException.ThrowIfNull(olustur);
            var pencere = Pencere;
            pencere.Goster(olustur(), baslik, olustur);
        }

        /// <summary>Verilen kaydın servis detayını açar.</summary>
        public static void ServisDetayiAc(int servisId) =>
            EkranAc(() => new ServisDetayi(servisId), "Servis detayı");

        /// <summary>Açık ekranı yeniden oluşturur (ör. durum değişince).</summary>
        public static void Yenile() => Pencere.EkraniYenile();

        /// <summary>Tema değişince ana pencereyi (menü, avatar, tema düğmesi) yeniden boyar.</summary>
        public static void TemayiUygula() => AnaForm.Aktif?.TemayiUygula();

        /// <summary>Profil adı/avatarı ve bildirim rozetini tazeler.</summary>
        public static void UstBilgiyiYenile() => AnaForm.Aktif?.UstBilgiyiYenile();

        private static Func<UserControl> Olusturucu(UserControl ekran)
        {
            if (ekran is ServisDetayi { ServisId: > 0 } detay)
            {
                int id = detay.ServisId;
                return () => new ServisDetayi(id);
            }

            var tip = ekran.GetType();
            if (tip.GetConstructor(Type.EmptyTypes) == null) return null; // yenilenemez
            return () => (UserControl)Activator.CreateInstance(tip);
        }
    }
}
