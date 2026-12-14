using TeknikServis.Siniflar;

namespace TeknikServis.Formlar.Giris
{
    /// <summary>
    /// Giriş ekranında (GirisSecenekleri) sağdan kayan panellerin ortak sözleşmesi.
    /// Uygulayanlar: PersonelGirisPaneli, UyeGirisPaneli, UyeOlPaneli, HizliSorguPaneli (hepsi UserControl).
    /// Kurallar ve eski formlarla birebir davranış eşlemesi: docs/ai/giris-sozlesmesi.md.
    ///
    /// Sorumluluk bölümü:
    ///  - Panel: alanlar, doğrulama, hata etiketi, Oturum'u doldurma; sonunda GirisBasarili yükseltir.
    ///    Panel ana formu AÇMAZ, DialogResult vermez, ParentForm'a dokunmaz.
    ///  - GirisSecenekleri: paneli kaydırır, AcceptButton'u VarsayilanDugme'ye bağlar,
    ///    GirisBasarili'da DialogResult.OK verir (Program.cs AnaForm'u zaten oradan açıyor),
    ///    KapatIstendi'de paneli kapatıp kartlara döner.
    /// </summary>
    public interface IGirisPaneli
    {
        /// <summary>Başarılı akış sonu (giriş, hızlı sorgu eşleşmesi ya da hesap oluşturma). Oturum bu olaydan ÖNCE doldurulmuş olur.</summary>
        event EventHandler<GirisSonucuEventArgs> GirisBasarili;

        /// <summary>Vazgeç düğmesi / Esc: panelin kapatılıp kartlara dönülmesi istenir. Program kapanmaz.</summary>
        event EventHandler KapatIstendi;

        /// <summary>Panel görünür olduğunda çağrılır: ilk alana odak verir, hata etiketini gizler/temizler.</summary>
        void PaneleGirildi();

        /// <summary>Panel kapanırken çağrılır: şifre alanlarını (ve hata etiketini) temizler; kullanıcı adı vb. kalabilir.</summary>
        void PaneldenCikildi();

        /// <summary>
        /// Enter ile tetiklenecek düğme (eski AcceptButton). GirisSecenekleri paneli açarken
        /// AcceptButton'u buna çevirir, kapatınca eski değerine döndürür. Nullable kapalı olduğu için '?' yok; null olabilir.
        /// </summary>
        Button VarsayilanDugme { get; }

        /// <summary>Panel başlığı (eski formun lblBaslik metni): "Personel girişi", "Hızlı sorgu", "Üye girişi", "Üye ol".</summary>
        string Baslik { get; }
    }
}
