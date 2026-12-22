using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Para ve sayı kutusu. Yazılanı her Windows ayarında Türkçe okur; belirsiz ya da sınır dışı yazımı
    /// kırpmaz ve düzeltmez, metni olduğu gibi bırakıp Hata'da nedenini söyler. Kaydetmeden önce IlkHata çağrılır.
    /// </summary>
    public class SayiKutusu : NumericUpDown
    {
        private static readonly Regex binlikli = new(@"^-?[1-9][0-9]{0,2}(\.[0-9]{3})+(,[0-9]{1,2})?$");
        private static readonly Regex duz = new(@"^-?[0-9]+(,[0-9]{1,2})?$");
        private string hata;
        private decimal atanan;

        [DefaultValue(false)]
        public bool TamSayi { get; set; }

        /// <summary>Yazılan metin geçerliyse null, değilse kullanıcıya gösterilecek neden.</summary>
        [Browsable(false)]
        public string Hata
        {
            get
            {
                if (UserEdit) ValidateEditText();
                return hata;
            }
        }

        /// <summary>Son geçerli değer. Sınır dışı atama kırpılmaz: metin görünür ve Hata dolar.</summary>
        [DefaultValue(typeof(decimal), "0")]
        public new decimal Value
        {
            get => base.Value;
            set
            {
                atanan = value;
                hata = null;
                UserEdit = false;
                if (value >= Minimum && value <= Maximum && (!TamSayi || value == decimal.Truncate(value)))
                {
                    base.Value = value;
                    UpdateEditText();
                    return;
                }
                Yaz(value);
                UserEdit = true;
                ValidateEditText();
            }
        }

        /// <summary>
        /// Düzenleme formunun "ilk değer" karşılaştırması için: kutu hatalıyken Value önceki geçerli değerde kalır,
        /// burada ise kayıttan atanan sınır dışı değer görülür. Yoksa o önceki değere düzeltmek "değişmedi" sayılır.
        /// </summary>
        [Browsable(false)]
        public decimal AlanDegeri => Hata == null ? base.Value : atanan;

        /// <summary>Etkin kutulardan ilk hatalının iletisini döndürür ve o kutuya odaklanır; hepsi geçerliyse null.</summary>
        public static string IlkHata(params SayiKutusu[] kutular)
        {
            var hatali = kutular.FirstOrDefault(k => k.Enabled && k.Hata != null);
            hatali?.Focus();
            return hatali?.Hata;
        }

        public override void UpButton()
        {
            if (Hata == null) base.UpButton();
        }

        public override void DownButton()
        {
            if (Hata == null) base.DownButton();
        }

        protected override void UpdateEditText()
        {
            if (UserEdit) ValidateEditText();
            else Yaz(base.Value);
        }

        protected override void ValidateEditText()
        {
            hata = Coz(Text.Trim(), out decimal deger);
            if (hata != null) return;
            UserEdit = false;
            base.Value = deger;
            Yaz(deger);
        }

        private void Yaz(decimal deger)
        {
            int basamak = DecimalPlaces == 0 && deger != decimal.Truncate(deger) ? 2 : DecimalPlaces;
            ChangingText = true;
            Text = deger.ToString((ThousandsSeparator ? "N" : "F") + basamak, Yardimci.Turkce);
        }

        private string Coz(string metin, out decimal deger)
        {
            deger = 0;
            if (metin == "") return "Sayı kutusu boş bırakılamaz.";
            if (!binlikli.IsMatch(metin) && !duz.IsMatch(metin)
                || !decimal.TryParse(metin.Replace(".", "").Replace(',', '.'), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out deger))
                return TamSayi
                    ? $"\"{metin}\" geçerli bir tam sayı değil. Nokta yalnız binlik ayracıdır (1.500)."
                    : $"\"{metin}\" geçerli bir tutar değil. Nokta yalnız binlik ayracıdır (1.500); kuruş için virgül kullanın (1500,50).";
            if (TamSayi && deger != decimal.Truncate(deger)) return $"\"{metin}\" yazılamaz; tam sayı girin.";
            if (deger < Minimum || deger > Maximum)
                return $"\"{metin}\" yazılamaz; en az {Minimum.ToString("N0", Yardimci.Turkce)}, en çok {Maximum.ToString("N0", Yardimci.Turkce)} girilebilir.";
            return null;
        }
    }
}
