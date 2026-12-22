namespace TeknikServis.Siniflar
{
    /// <summary>Katalogdan bulunan öneri: FotoDosya'ya yazılacak göreli ad, tam yol ve düzey.</summary>
    public sealed record KatalogOnerisi(string GoreliAd, string TamYol, GorselDuzeyi Duzey);

    /// <summary>
    /// Model/parça formlarının katalog görseli önerme mantığı (form dışı, test edilebilir).
    /// Kullanıcı kendi fotoğrafını seçince ya da kaldırınca (Durdur) o form için öneri kalıcı olarak durur;
    /// "KatalogGorselleri" ayarı kapalıysa hiç öneri çıkmaz.
    /// </summary>
    public sealed class KatalogOnerici
    {
        /// <summary>Kullanıcı kendi fotoğrafını seçti/kaldırdı ya da mevcut kayıtta kullanıcı fotoğrafı var: öneri durdu.</summary>
        public bool Durdu { get; private set; }

        /// <summary>Katalog bulunamayınca dönülecek değer: kayıttaki özgün yer tutucu/boş (katalog adıysa boş).</summary>
        public string Taban { get; private set; }

        public void Durdur() => Durdu = true;

        /// <summary>Düzenlenen kaydın mevcut FotoDosya'sı verilir: kullanıcı fotoğrafıysa öneri hiç başlamaz.</summary>
        public void Baslat(string mevcutFoto)
        {
            if (!Degistirilebilir(mevcutFoto)) { Durdur(); return; }
            Taban = GorselKatalogu.DuzeyBul(mevcutFoto) == null && !string.IsNullOrWhiteSpace(mevcutFoto) ? mevcutFoto : null;
        }

        /// <summary>Boş, katalog görseli ya da örnek yer tutucu ise otomatik değişebilir; kullanıcı fotoğrafı ise değişemez.</summary>
        public static bool Degistirilebilir(string foto)
        {
            if (string.IsNullOrWhiteSpace(foto)) return true;
            if (GorselKatalogu.DuzeyBul(foto) != null) return true;
            string ad = foto.Replace('/', '\\');
            ad = ad.Substring(ad.LastIndexOf('\\') + 1);
            return ad.EndsWith(".png", StringComparison.OrdinalIgnoreCase) &&
                   (ad.StartsWith("model_ornek_", StringComparison.OrdinalIgnoreCase) ||
                    ad.StartsWith("parca_ornek_", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Öneri yapılabilir mi: kullanıcı durdurmadı ve ayar açık.</summary>
        public bool Etkin => !Durdu && GorselKatalogu.OtomatikAcikMi();

        public KatalogOnerisi ModelOner(string tur, string marka, string modelAdi)
        {
            if (!Etkin || Bos(tur) || Bos(marka) || Bos(modelAdi)) return null;
            return Sar(GorselKatalogu.Katalog.ModelGorseli(tur.Trim(), marka.Trim(), modelAdi.Trim()));
        }

        public KatalogOnerisi ParcaOner(string parcaAdi, string marka, string modelAdi, string tur)
        {
            if (!Etkin || Bos(parcaAdi)) return null;
            return Sar(GorselKatalogu.Katalog.ParcaGorseli(parcaAdi.Trim(), marka, modelAdi, tur));
        }

        private static bool Bos(string s) => string.IsNullOrWhiteSpace(s);

        private static KatalogOnerisi Sar(GorselSonuc s) =>
            s == null ? null : new KatalogOnerisi(GorselKatalogu.GoreliAd(s), s.TamYol, s.Duzey);

        /// <summary>FotoDosya katalog görseliyse düzey etiketi; kullanıcı fotoğrafı, yer tutucu ya da boşsa null.</summary>
        public static string EtiketMetni(string fotoDosya) => GorselKatalogu.DuzeyBul(fotoDosya) switch
        {
            GorselDuzeyi.Birebir => "Katalog görseli",
            GorselDuzeyi.AyniAile => "Benzer model görseli",
            GorselDuzeyi.Temsili => "Temsili görsel",
            _ => null
        };

        /// <summary>Etiketi ayarlar: metin yoksa gizler.</summary>
        public static void EtiketGoster(Label etiket, string fotoDosya)
        {
            string metin = EtiketMetni(fotoDosya);
            etiket.Text = metin ?? "";
            etiket.Visible = metin != null;
        }

        /// <summary>Önizlemenin hemen altına, onunla aynı genişlikte, temaya uyan (soluk renk) gizli bir etiket ekler.</summary>
        public static Label EtiketOlustur(Control onizleme)
        {
            var font = new Font(onizleme.Font.FontFamily, 8.5F);
            var et = new Label
            {
                AutoSize = false,
                Tag = "soluk",
                Font = font,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Visible = false,
                ForeColor = Tema.Soluk
            };
            void Yerlestir() => et.Bounds = new Rectangle(onizleme.Left, onizleme.Bottom + 2, onizleme.Width, et.Font.Height + 4);
            // Sayfa kaydırılırken etiket zaten önizlemeyle birlikte kayar; yeniden yerleştirmek her adımda sayfanın yerleşimini baştan hesaplatır
            void Izle()
            {
                if (!et.Visible) return; // görünürken yerleştirilir
                var hedef = onizleme.Parent.PointToScreen(new Point(onizleme.Left, onizleme.Bottom + 2));
                if (et.Width != onizleme.Width || et.PointToScreen(Point.Empty) != hedef) Yerlestir();
            }
            et.Disposed += (_, _) => font.Dispose(); // Label kendisine atanan Font'u serbest bırakmaz
            Yerlestir();
            onizleme.LocationChanged += (_, _) => Izle();
            onizleme.SizeChanged += (_, _) => Izle();
            et.VisibleChanged += (_, _) => Izle();
            onizleme.Parent.Controls.Add(et);
            return et;
        }
    }
}
