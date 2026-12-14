using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TeknikServis.Siniflar
{
    /// <summary>Eşleştirme stratejisi (artan gevşeklik; her biri öncekini kapsar).</summary>
    public enum EslestirmeStratejisi
    {
        /// <summary>Yalnız kesin normalleştirilmiş anahtar: küçük harf, Türkçe sadeleştirme, boşluk/tire birleştirme, marka öneki, inç/nesil yazımı.</summary>
        Kesin,
        /// <summary>Kesin + eş adlar: "pil"="batarya", "S26"="Galaxy S26", gövde (15IAL7 eki atılmış) vb.</summary>
        EsAd,
        /// <summary>EşAd + eşikli bulanık (belirteç hizalı yazım hatası toleransı; sayılar ve varyant sözcükleri birebir olmalı).</summary>
        Bulanik
    }

    public enum GorselDuzeyi { Birebir, AyniAile, Temsili }

    /// <summary>Katalogda bulunan görsel; TamYol diskte var olan dosyadır.</summary>
    public sealed class GorselSonuc
    {
        public string TamYol { get; set; }
        public string Dosya { get; set; }
        public GorselDuzeyi Duzey { get; set; }
        public string Lisans { get; set; }
        public string KaynakUrl { get; set; }
        public string Aciklama { get; set; }
    }

    /// <summary>
    /// TeknikServis/Katalog/katalog.csv içindeki cihaz ve parça görsellerini model/parça adına göre bulur.
    /// Formlardan bağımsızdır; klasör yolunu çağıran verir. Yanlış görsel göstermektense null döner.
    /// </summary>
    public sealed partial class GorselKatalogu
    {
        /// <summary>Ana programın kullandığı strateji (testler/GorselKatalogu/SONUC.md'ye bakın).</summary>
        public const EslestirmeStratejisi VarsayilanStrateji = EslestirmeStratejisi.EsAd;
        /// <summary>Bulanık stratejide belirteç başına en düşük benzerlik (1 = birebir).</summary>
        public const double VarsayilanBulanikEsik = 0.80;

        private readonly List<Satir> _cihazlar = new();
        private readonly List<Satir> _parcalar = new();
        private readonly List<(string[] Sozcukler, string Kanon)> _turFrazlari = new();
        private readonly List<string> _tekSozcukTurler = new();
        private readonly Dictionary<string, string> _markalar;

        public EslestirmeStratejisi Strateji { get; }
        public double BulanikEsik { get; }
        public string KlasorYolu { get; }
        public int CihazSayisi => _cihazlar.Count;
        public int ParcaSayisi => _parcalar.Count;

        public GorselKatalogu(string klasorYolu, EslestirmeStratejisi strateji = VarsayilanStrateji, double bulanikEsik = VarsayilanBulanikEsik)
        {
            KlasorYolu = klasorYolu ?? throw new ArgumentNullException(nameof(klasorYolu));
            Strateji = strateji;
            BulanikEsik = bulanikEsik;
            _markalar = new Dictionary<string, string>(SabitMarkalar);

            string csv = Path.Combine(klasorYolu, "katalog.csv");
            if (!File.Exists(csv)) return;
            var satirlar = CsvOku(File.ReadAllText(csv, Encoding.UTF8));
            if (satirlar.Count == 0) return;
            var baslik = new Dictionary<string, int>();
            for (int i = 0; i < satirlar[0].Length; i++) baslik[satirlar[0][i].Trim().TrimStart('﻿')] = i;
            string Al(string[] r, string ad) => baslik.TryGetValue(ad, out int k) && k < r.Length ? r[k].Trim() : "";

            var hamlar = new List<Satir>();
            for (int i = 1; i < satirlar.Count; i++)
            {
                var r = satirlar[i];
                string dosya = Al(r, "dosya");
                if (dosya.Length == 0 || !File.Exists(Path.Combine(klasorYolu, dosya))) continue;
                var s = new Satir
                {
                    Dosya = dosya,
                    TamYol = Path.Combine(klasorYolu, dosya),
                    Parca = Al(r, "satir_turu") == "parca",
                    MarkaHam = Al(r, "marka"),
                    ModelHam = Al(r, "model"),
                    TurHam = Al(r, "parca_turu"),
                    Duzey = DuzeyOku(Al(r, "eslesme_duzeyi")),
                    KaynakUrl = Al(r, "kaynak_url"),
                    Lisans = Al(r, "lisans"),
                    Karsilik = Al(r, "programdaki_karsilik"),
                    Grup = TurGrubu(Al(r, "kaynak_klasor")) ?? ModelGrubu(Al(r, "marka") + " " + Al(r, "model") + " " + Al(r, "parca_turu")),
                };
                hamlar.Add(s);
                string m = Katla(s.MarkaHam);
                if (m.Length > 0 && !_markalar.ContainsKey(m)) _markalar[m] = m;
            }

            foreach (var s in hamlar) Hazirla(s);
            _cihazlar.AddRange(hamlar.Where(s => !s.Parca));
            _parcalar.AddRange(hamlar.Where(s => s.Parca));
            TurFrazlariniKur();
            foreach (var s in _parcalar) GenelMi(s);
        }

        // ------------------------------------------------------------------ genel API

        /// <summary>Cihaz (model) görseli; yoksa ya da emin değilse null. tur: Telefon, Televizyon, Laptop, Tablet, Küçük ev aleti (yalnız çapraz tür korkuluğu).</summary>
        public GorselSonuc ModelGorseli(string tur, string marka, string modelAdi)
        {
            if (string.IsNullOrWhiteSpace(modelAdi)) return null;
            var (sozcuk, ma) = SorguSozcukleri(modelAdi, marka);
            if (sozcuk.Length == 0) return null;
            return Ara(_cihazlar, ma, sozcuk, tur, null);
        }

        /// <summary>
        /// Parça görseli. parcaAdi programdaki ad olabilir ("iPhone 13 ekran") ya da yalnız tür ("pil"); marka/modelAdi/tur boş olabilir.
        /// Parça türü tutmalıdır (batarya ≠ ekran); model yoksa tur ("Telefon") genel parça için kullanılır.
        /// </summary>
        public GorselSonuc ParcaGorseli(string parcaAdi, string marka, string modelAdi, string tur)
        {
            if (string.IsNullOrWhiteSpace(parcaAdi)) return null;

            // 1) programın kendi adı: katalogdaki programdaki_karsilik ile birebir
            string kk = Birlestir(Tokenla(Katla(parcaAdi).Replace('(', ' ').Replace(')', ' ')));
            var kHit = _parcalar.Where(s => s.KarsilikAnahtari == kk).ToList();
            // kısa devre yalnız verilen marka/model/tür satırla çelişmiyorsa geçerli ("iPhone 13 batarya" + uyumlu model iPhone 15 → uygulanmaz)
            if (kHit.Count == 1 && KisaDevreUyar(kHit[0], marka, modelAdi, tur)) return Sonuc(kHit[0], kHit[0].Duzey, "programdaki adla birebir");

            // 2) tür + model ayrıştırma
            var tokenlar = Tokenla(Hazirla(parcaAdi, out _));
            if (!TurBul(tokenlar, out string kanon, out string[] kalan)) return null;

            var (kalanSozcuk, kalanMarka) = SorguSozcukleri(string.Join(' ', kalan), null);
            string[] modelSozcuk = kalanSozcuk;
            string ma = kalanMarka;
            if (!string.IsNullOrWhiteSpace(modelAdi))
            {
                var (ms, mm) = SorguSozcukleri(modelAdi, marka);
                if (ms.Length == 0) return null;
                if (kalanSozcuk.Length > 0 && ModelAnahtari(kalanSozcuk) != ModelAnahtari(ms)) return null; // parça adı başka modeli söylüyor
                modelSozcuk = ms; ma = mm ?? kalanMarka;
            }
            else if (!string.IsNullOrWhiteSpace(marka)) ma ??= MarkaAnahtari(marka);
            return Ara(_parcalar, ma, modelSozcuk, tur, kanon);
        }

        // ------------------------------------------------------------------ arama

        private GorselSonuc Ara(List<Satir> adaylar, string marka, string[] sozcuk, string tur, string turKanon)
        {
            bool parca = turKanon != null;
            string grup = TurGrubu(tur);
            bool modelBos = sozcuk.Length == 0;
            if (modelBos) sozcuk = Tokenla(Katla(tur)); // model yok: tür ("Telefon") genel satırı ister
            else if (sozcuk.Length >= 3 && sozcuk.Contains("absolute") && sozcuk.Any(x => x.Any(char.IsDigit)))
                sozcuk = sozcuk.Where(x => x != "absolute").ToArray(); // paket eki (Dyson V15 Detect Absolute = V15 Detect); rakamlı ad şart
            if (marka != null && marka.StartsWith('?') && Strateji == EslestirmeStratejisi.Bulanik) marka = BulanikMarka(marka); // yazım hatalı marka
            var havuz = adaylar.Where(s =>
                (!parca || TurUyar(s, turKanon)) &&
                (marka == null || s.Marka == null || s.Marka == "genel" || s.Marka == marka) &&
                (grup == null || s.Grup == null || s.Grup == grup)).ToList();
            if (havuz.Count == 0) return null;

            string tam = Birlestir(sozcuk);
            string seri = SeriDus(sozcuk);

            // varyant işaretleri (plus/pro/mini/…) iki yanda birebir aynı olmalı; model koduyla sorgulanırsa (QE55QN90B) aranmaz
            if (!modelBos)
            {
                var qv = Varyantlar(sozcuk);
                havuz = havuz.Where(s => s.Kodlar.Contains(tam) || s.Varyant.SetEquals(qv)).ToList();
                if (havuz.Count == 0) return null;
            }

            // Katman 1: kesin anahtar
            var hit = havuz.Where(s => s.Kesin.Contains(tam)).ToList();
            if (hit.Count > 0) return Sec(hit, null, "kesin");
            if (Strateji == EslestirmeStratejisi.Kesin) return null;

            // Katman 2: eş adlar / gövde
            var ekHit = new List<Satir>();
            var govdeHit = new List<Satir>();
            foreach (var s in havuz)
            {
                if (s.Ek.Contains(tam) || s.Ek.Contains(seri) || s.Kesin.Contains(seri)) ekHit.Add(s);
                else if (s.Govde.Contains(tam) || s.Govde.Contains(seri)) govdeHit.Add(s);
            }
            if (ekHit.Count > 0) return Sec(ekHit, null, "eş ad");
            if (govdeHit.Count > 0) return Sec(govdeHit, GorselDuzeyi.AyniAile, "model ailesi (varyant eki atıldı)");
            if (!modelBos)
            {
                // sorgudaki kod eki ("IdeaPad 5 15IAL7") atılınca katalogdaki aile satırı ("IdeaPad 5 15") tutuyorsa: aynı aile
                var qg = Govde(string.Join(' ', sozcuk));
                if (qg != null)
                {
                    string g1 = Birlestir(qg), g2 = SeriDus(qg);
                    var aile = havuz.Where(s => s.Kesin.Contains(g1) || s.Kesin.Contains(g2) || s.Ek.Contains(g1) || s.Ek.Contains(g2)).ToList();
                    if (aile.Count > 0) return Sec(aile, GorselDuzeyi.AyniAile, "model ailesi (sorgudaki varyant eki atıldı)");
                }
            }
            if (modelBos && parca)
            {
                var g = havuz.Where(s => s.Genel).ToList();
                if (g.Count > 0) return Sec(g, null, "genel parça");
            }
            if (Strateji == EslestirmeStratejisi.EsAd || modelBos) return null;

            // Katman 3: bulanık
            var bs = BulanikSozcuk(sozcuk, ref marka);
            if (marka != null) havuz = havuz.Where(s => s.Marka == null || s.Marka == "genel" || s.Marka == marka).ToList();
            var bHit = havuz.Where(s => s.Belirtecler.Any(r => BelirtecUyar(bs, r, BulanikEsik))).ToList();
            return bHit.Count > 0 ? Sec(bHit, null, $"bulanık (eşik {BulanikEsik:0.00})") : null;
        }

        private GorselSonuc Sec(List<Satir> hit, GorselDuzeyi? ust, string yol)
        {
            // Aynı dosya olan satırlar tekrar sayılmaz; birden çok farklı dosya tutuyorsa belirsizdir = null
            // (görsel düzeyi satırın kendi sadakatidir, sorguya yakınlığı değil; onunla belirsizlik kırılmaz).
            var gruplu = hit.GroupBy(s => s.Dosya).Select(g => g.First()).ToList();
            if (gruplu.Count != 1) return null;
            var d = gruplu[0].Duzey;
            if (ust.HasValue && d < ust.Value) d = ust.Value; // Birebir < AyniAile < Temsili: daha zayıf olanı koru
            return Sonuc(gruplu[0], d, yol);
        }

        private GorselSonuc Sonuc(Satir s, GorselDuzeyi duzey, string yol)
        {
            string ad = DuzeyAdi(duzey);
            string konu = s.Parca ? $"{s.MarkaHam} {s.ModelHam} {s.TurHam}" : $"{s.MarkaHam} {s.ModelHam}";
            return new GorselSonuc
            {
                TamYol = s.TamYol, Dosya = s.Dosya, Duzey = duzey, Lisans = s.Lisans, KaynakUrl = s.KaynakUrl,
                Aciklama = $"{ad} görsel: {konu.Trim()} ({yol})"
            };
        }

        private static bool TurUyar(Satir s, string kanon) => s.TurKanon.Contains(kanon);

        // ------------------------------------------------------------------ katalog satırı hazırlığı

        private sealed class Satir
        {
            public string Dosya, TamYol, MarkaHam, ModelHam, TurHam, KaynakUrl, Lisans, Karsilik, Grup, Marka, KarsilikAnahtari;
            public bool Parca, Genel;
            public string[] ModelSozcuk = Array.Empty<string>();
            public GorselDuzeyi Duzey;
            public HashSet<string> Kesin = new(), Ek = new(), Govde = new(), TurKanon = new(), TurKesin = new(), Kodlar = new(), Varyant = new();
            public List<string[]> Belirtecler = new();
        }

        private void Hazirla(Satir s)
        {
            s.Marka = MarkaBul(Katla(s.MarkaHam));
            var sozcuk = BaglantiAt(MarkaCikar(Tokenla(Hazirla(s.ModelHam, out var kodlar, true)), out _));
            s.Kodlar.UnionWith(kodlar);
            s.ModelSozcuk = sozcuk;
            s.Varyant.UnionWith(Varyantlar(sozcuk));
            string tam = Birlestir(sozcuk);
            if (tam.Length > 0) s.Kesin.Add(tam);
            foreach (var k in kodlar) s.Kesin.Add(k);

            if (!s.Parca && s.Karsilik.Length > 0) // cihazlarda karşılık programdaki model adıdır
            {
                var ks = MarkaCikar(Tokenla(Hazirla(s.Karsilik, out _)), out _);
                if (ks.Length > 0) s.Kesin.Add(Birlestir(ks));
            }
            if (s.Parca && s.Karsilik.Length > 0)
                s.KarsilikAnahtari = Birlestir(Tokenla(Katla(s.Karsilik).Replace('(', ' ').Replace(')', ' ')));

            // eş ad anahtarları
            s.Ek.Add(SeriDus(sozcuk));
            foreach (var k in kodlar) s.Ek.Add(k);
            string govdeMetin = Katla(Regex.Replace(s.ModelHam, @"\([^)]*\)", " "));
            bool inc = InchRe.IsMatch(govdeMetin);
            var nesilsiz = sozcuk.Select(t => Regex.Replace(t, @"^(\d+)nesil$", "$1")).ToArray();
            if (!nesilsiz.SequenceEqual(sozcuk)) s.Ek.Add(Birlestir(nesilsiz));
            if (inc && sozcuk.Length > 1 && Regex.IsMatch(sozcuk[0], @"^\d{2,3}$") && Regex.IsMatch(sozcuk[1], @"^[a-z]"))
                s.Ek.Add(Birlestir(sozcuk.Skip(1)));
            var govde = Govde(Katla(Regex.Replace(s.ModelHam, @"\([^)]*\)", " ")));
            if (govde != null) { s.Govde.Add(Birlestir(govde)); s.Govde.Add(SeriDus(govde)); }
            foreach (var grup in EsAdGruplari)
                if (s.Kesin.Overlaps(grup) || s.Ek.Overlaps(grup) || s.Govde.Overlaps(grup))
                    foreach (var g in grup) s.Ek.Add(g);
            s.Ek.ExceptWith(s.Kesin);
            s.Ek.Remove("");

            // bulanık belirteçler
            s.Belirtecler.Add(Bol(SeriDusDizi(sozcuk)));
            if (govde != null) s.Belirtecler.Add(Bol(SeriDusDizi(govde)));

            // parça türü
            foreach (var parca in TurParcalari(s.TurHam))
            {
                s.TurKesin.Add(parca.Kesin);
                s.TurKanon.Add(parca.Kanon);
            }
        }

        private void TurFrazlariniKur()
        {
            var kesin = new HashSet<string>();
            var ham = new Dictionary<string, string>();
            foreach (var (kanon, esler) in TurEsAdlari)
                foreach (var e in esler) ham[e] = kanon;
            foreach (var s in _parcalar)
                foreach (var p in TurParcalari(s.TurHam))
                {
                    if (!ham.ContainsKey(p.Kesin)) ham[p.Kesin] = p.Kanon;
                    kesin.Add(p.Kesin);
                }
            _kesinTurler = kesin;
            foreach (var kv in ham)
                _turFrazlari.Add((kv.Key.Split(' ', StringSplitOptions.RemoveEmptyEntries), kv.Value));
            _turFrazlari.Sort((a, b) => b.Sozcukler.Length.CompareTo(a.Sozcukler.Length));
            _tekSozcukTurler.AddRange(ham.Keys.Where(k => !k.Contains(' ') && k.Length >= 5));
        }

        private HashSet<string> _kesinTurler = new();

        // Parça türü hücresi: "şarj soketi/alt bord", "ekran (OLED panel)", "motor / ana govde" -> parçalar
        private IEnumerable<(string Kesin, string Kanon)> TurParcalari(string hucre)
        {
            var sonuc = new List<(string, string)>();
            string f = Katla(hucre);
            var parenIc = Regex.Matches(f, @"\(([^)]*)\)").Select(m => m.Groups[1].Value).ToList();
            string disi = Regex.Replace(f, @"\([^)]*\)", " ");
            foreach (var parca in disi.Split('/'))
            {
                string k = Birlestir2(Tokenla(parca));
                if (k.Length > 0) sonuc.Add((k, KanonaCevir(k)));
            }
            foreach (var ic in parenIc)
            {
                string k = Birlestir2(Tokenla(ic));
                if (k.Length > 0 && TurKanonTablosu.ContainsKey(k)) sonuc.Add((k, TurKanonTablosu[k]));
            }
            return sonuc;
        }

        private static string KanonaCevir(string k) => TurKanonTablosu.TryGetValue(k, out var c) ? c : k;

        // Çok sözcüklü genel parça mı (marka/model yok): "Termal macun", "Laptop SSD 512 GB", "USB-C şarj soketi (genel)"
        private void GenelMi(Satir s)
        {
            if (s.Marka == "genel") { s.Genel = true; return; }
            if (s.Karsilik.Length == 0) return;
            var t = Tokenla(Katla(s.Karsilik).Replace('(', ' ').Replace(')', ' '));
            if (!TurBulIcinde(t, out var kalan)) return;
            // yalın sayı (boyut: "LED bar seti 65\"") genel parça sayılmaz; yalnız birimli kapasite ("512 GB", "4300 mAh") sayılır
            s.Genel = kalan.Select((w, i) => (w, i)).All(x => GenelSozcukler.Contains(x.w) || Regex.IsMatch(x.w, @"^\d+(gb|tb|mah|w|g|mm)$") || x.w is "gb" or "tb"
                || (Regex.IsMatch(x.w, @"^\d+$") && x.i + 1 < kalan.Length && kalan[x.i + 1] is "gb" or "tb" or "mah" or "w" or "g" or "mm"));
        }

        private bool TurBulIcinde(string[] tokenlar, out string[] kalan)
        {
            foreach (var (soz, _) in _turFrazlari)
            {
                int i = Bul(tokenlar, soz);
                if (i >= 0) { kalan = tokenlar.Take(i).Concat(tokenlar.Skip(i + soz.Length)).ToArray(); return true; }
            }
            kalan = tokenlar; return false;
        }

        // ------------------------------------------------------------------ sorgu ayrıştırma

        private (string[] Sozcuk, string Marka) SorguSozcukleri(string model, string marka)
        {
            var sozcuk = Tokenla(Hazirla(model ?? "", out _, true));
            sozcuk = BaglantiAt(MarkaCikar(sozcuk, out string ma));
            string mp = string.IsNullOrWhiteSpace(marka) ? null : MarkaAnahtari(marka);
            return (sozcuk, mp ?? ma);
        }

        /// <summary>Kısa devre ("programdaki adla birebir") yalnız verilen marka/tür/model satırla çelişmiyorsa geçerlidir; genel parça (macun, SSD) her modele uyar.</summary>
        private static bool SayilarUyar(Satir s, string[] sozcuk)
        {
            var sayilar = sozcuk.Where(w => w.All(char.IsDigit)).ToList();
            return sayilar.Count > 0 && sayilar.All(s.ModelSozcuk.Contains);
        }

        private bool KisaDevreUyar(Satir s, string marka, string modelAdi, string tur)
        {
            string grup = TurGrubu(tur);
            if (grup != null && s.Grup != null && s.Grup != grup) return false;
            if (s.Genel) return true;
            string ma = null;
            // "temsili" satır programdaki adla bilerek başka bir modele bağlanmıştır (65" LED TV → LG OLED C3 LED bar seti): model aranmaz, marka/tür yine zorunlu
            // (yalnız ortak bir boyut sayısı varsa: sorgudaki sayılar satırın model sözcüklerinde bulunmalı)
            if (!string.IsNullOrWhiteSpace(modelAdi) && s.Duzey == GorselDuzeyi.Temsili && SayilarUyar(s, SorguSozcukleri(modelAdi, marka).Sozcuk))
                ma = SorguSozcukleri(modelAdi, marka).Marka;
            else if (!string.IsNullOrWhiteSpace(modelAdi))
            {
                var (ms, mm) = SorguSozcukleri(modelAdi, marka);
                if (ms.Length == 0) return false;
                ma = mm;
                string tam = Birlestir(ms), seri = SeriDus(ms);
                bool modelUyar = s.Kesin.Contains(tam) || s.Kesin.Contains(seri) || s.Ek.Contains(tam) || s.Ek.Contains(seri) || s.Govde.Contains(tam) || s.Govde.Contains(seri);
                if (!modelUyar || !(s.Kodlar.Contains(tam) || s.Varyant.SetEquals(Varyantlar(ms)))) return false;
            }
            else if (!string.IsNullOrWhiteSpace(marka)) ma = MarkaAnahtari(marka);
            return ma == null || s.Marka == null || s.Marka == "genel" || s.Marka == ma;
        }

        private bool TurBul(string[] tokenlar, out string kanon, out string[] kalan)
        {
            // En uzun tür ifadesini ara; Kesin stratejide yalnız katalogdaki birebir yazımlar geçerli.
            foreach (var (soz, kn) in _turFrazlari)
            {
                if (soz[0] == "oled") continue; // "VivoBook 15 OLED ekran": OLED model varyantıdır, tür ifadesine yutulmaz
                string ifade = string.Join(' ', soz);
                if (Strateji == EslestirmeStratejisi.Kesin && !_kesinTurler.Contains(ifade)) continue;
                int i = Bul(tokenlar, soz);
                if (i < 0) continue;
                kanon = kn;
                kalan = tokenlar.Take(i).Concat(tokenlar.Skip(i + soz.Length)).ToArray();
                return true;
            }
            if (Strateji == EslestirmeStratejisi.Bulanik)
            {
                // yazım hatalı tür ("bataraya", "ekrann"): tek sözcük, en az 5 harf, eşik üstü ve tek en iyi
                (double sim, int idx, string kn) en = (0, -1, null);
                bool belirsiz = false;
                for (int i = 0; i < tokenlar.Length; i++)
                {
                    if (tokenlar[i].Length < 5 || char.IsDigit(tokenlar[i][0])) continue;
                    foreach (var f in _tekSozcukTurler)
                    {
                        double sim = Benzerlik(tokenlar[i], f);
                        if (sim < BulanikEsik || sim >= 1) continue;
                        string kn = TurKanonTablosu.TryGetValue(f, out var c) ? c : f;
                        if (sim > en.sim) { en = (sim, i, kn); belirsiz = false; }
                        else if (sim == en.sim && kn != en.kn) belirsiz = true;
                    }
                }
                if (en.idx >= 0 && !belirsiz)
                {
                    kanon = en.kn;
                    kalan = tokenlar.Where((_, j) => j != en.idx).ToArray();
                    return true;
                }
            }
            kanon = null; kalan = tokenlar; return false;
        }

        private static int Bul(string[] t, string[] soz)
        {
            for (int i = 0; i + soz.Length <= t.Length; i++)
            {
                int j = 0;
                while (j < soz.Length && t[i + j] == soz[j]) j++;
                if (j == soz.Length) return i;
            }
            return -1;
        }

        // ------------------------------------------------------------------ normalleştirme (test edilebilsin diye internal)

        private static readonly Regex InchRe = new(@"(\d)\s*(?:""|”|“|″|''|’’|inc|inch|inches)(?![a-z])", RegexOptions.Compiled);
        private static readonly Regex NesilRe = new(@"(\d+)\s*\.?\s*(?:nesil|gen|generation)(?![a-z])", RegexOptions.Compiled);

        /// <summary>Küçük harf + Türkçe sadeleştirme (I/ı/İ/i → i; ç ğ ö ş ü → c g o s u). Kültüre bağlı değildir.</summary>
        internal static string Katla(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
                sb.Append(c is 'İ' or 'I' or 'ı' ? 'i' : char.ToLowerInvariant(c));
            string d = sb.ToString().Normalize(NormalizationForm.FormD);
            sb.Clear();
            foreach (char c in d)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>Parantez içi açıklamayı atar ("(görsel: QN65QN90B)"); "(10. nesil)" gibi model parçası olanı korur; kod benzeri içeriği kodlar listesine koyar.</summary>
        private static string Hazirla(string ham, out List<string> kodlar, bool varyantKoru = false)
        {
            kodlar = new List<string>();
            var kod = kodlar;
            string f = Katla(ham ?? "");
            return Regex.Replace(f, @"\(([^)]*)\)", m =>
            {
                string ic = m.Groups[1].Value;
                if (ic.Contains("gorsel")) return " ";
                if (NesilRe.IsMatch(ic)) return " " + ic + " ";
                var varyant = new List<string>();
                foreach (var t in Tokenla(ic))
                {
                    if (t.Length >= 5 && t.Any(char.IsDigit) && t.Any(char.IsLetter)) kod.Add(t);
                    else if (varyantKoru && Ayirt.Contains(t)) varyant.Add(t); // "iPhone 13 (Mini)": parantez içi varyant sözcüğü atılmaz
                }
                return varyant.Count > 0 ? " " + string.Join(' ', varyant) + " " : " ";
            });
        }

        private static string[] Tokenla(string katlanmis)
        {
            string s = InchRe.Replace(katlanmis, "$1 ");
            s = NesilRe.Replace(s, "$1nesil");
            s = Regex.Replace(s, @"(?<=[a-z0-9])\+", " plus "); // "S26+" → "s26 plus": artı işareti varyanttır, atılmaz
            s = Regex.Replace(s, @"[^a-z0-9]+", " ").Trim();
            return s.Length == 0 ? Array.Empty<string>() : s.Split(' ');
        }

        private static string Birlestir(IEnumerable<string> t) => string.Concat(t);
        private static string Birlestir2(IEnumerable<string> t) => string.Join(' ', t);

        /// <summary>Ayırt edici varyant sözcükleri: biri yalnız bir yanda varsa model farklıdır ("S26+" ≠ "S26", "13 mini" ≠ "13").</summary>
        private static readonly HashSet<string> Ayirt = new()
        {
            "plus", "pro", "max", "mini", "ultra", "lite", "fe", "edge", "air", "slim", "x360", "oled", "qled", "amoled",
            "xl", "xxl", "se", "neo", "fold", "flip",
        };

        /// <summary>Bağlantı ekleri varyant SAYILMAZ (A56 5G = A56): bilinçli liste.</summary>
        private static readonly HashSet<string> BaglantiEkleri = new() { "5g", "4g", "lte", "wifi", "cellular" };

        private static string[] BaglantiAt(string[] t)
        {
            var r = new List<string>();
            for (int i = 0; i < t.Length; i++)
            {
                if (BaglantiEkleri.Contains(t[i])) continue;
                if (t[i] == "wi" && i + 1 < t.Length && t[i + 1] == "fi") { i++; continue; }
                r.Add(t[i]);
            }
            return r.Count == t.Length ? t : r.ToArray();
        }

        private static HashSet<string> Varyantlar(string[] sozcuk)
        {
            var h = new HashSet<string>();
            foreach (var w in sozcuk)
            {
                if (Ayirt.Contains(w)) h.Add(w);
                foreach (var p in Bol(new[] { w })) if (Ayirt.Contains(p)) h.Add(p);
            }
            return h;
        }

        /// <summary>Model karşılaştırma anahtarı: galaxy/core ve "10. nesil" → "10" farkı yok sayılır.</summary>
        private static string ModelAnahtari(string[] t) => SeriDus(t.Select(x => Regex.Replace(x, @"^(\d+)nesil$", "$1")).ToArray());

        private static readonly string[] SeriSozcukleri = { "galaxy", "core" };
        private static string SeriDus(string[] t) => Birlestir(SeriDusDizi(t));
        private static string[] SeriDusDizi(string[] t) => t.Where(x => !SeriSozcukleri.Contains(x)).ToArray();
        private static string[] Bol(string[] t) => t.SelectMany(x => Regex.Matches(x, @"[a-z]+|\d+").Select(m => m.Value)).ToArray();

        // Varyant eki: 15IAL7, X512DA, 15-eg gibi kod sözcükleri atılır; geriye en az bir sayı ve 4+ harfli sözcük kalmalı.
        private static string[] Govde(string katlanmis)
        {
            var kelimeler = Regex.Replace(katlanmis, @"[""'”“″’]", " ").Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            bool dustu = false;
            while (kelimeler.Count > 1)
            {
                string son = kelimeler[^1];
                var tireli = Regex.Match(son, @"^(\d+)-[a-z]{1,3}$"); // 15-eg -> 15
                if (tireli.Success) { kelimeler[^1] = tireli.Groups[1].Value; dustu = true; break; }
                bool kod = (son.Length >= 5 && Regex.IsMatch(son, @"^[a-z0-9]+$") && son.Any(char.IsDigit) && son.Any(char.IsLetter));
                if (!kod) break;
                kelimeler.RemoveAt(kelimeler.Count - 1); dustu = true;
            }
            if (!dustu) return null;
            var t = Tokenla(string.Join(' ', kelimeler));
            return t.Any(x => x.Any(char.IsDigit)) && t.Any(x => x.Length >= 4 && x.All(char.IsLetter)) ? t : null;
        }

        private string[] MarkaCikar(string[] t, out string marka)
        {
            marka = null;
            for (int n = Math.Min(2, t.Length); n >= 1; n--)
            {
                string adi = string.Join(' ', t.Take(n));
                if (_markalar.TryGetValue(adi, out var m) && t.Length > n) { marka = m; return t.Skip(n).ToArray(); }
            }
            return t;
        }

        private string MarkaBul(string katlanmis) =>
            katlanmis.Length > 0 && _markalar.TryGetValue(string.Join(' ', Tokenla(katlanmis)), out var m) ? m : null;

        /// <summary>Verilen marka biliniyorsa kanonik adı; bilinmiyorsa "?ad" (hiçbir satırın markasıyla tutmaz). Boşsa null.</summary>
        private string MarkaAnahtari(string marka)
        {
            string f = Katla(marka);
            string bilinen = MarkaBul(f);
            if (bilinen != null) return bilinen;
            var t = Tokenla(f);
            if (t.Length == 0) return null;
            for (int n = Math.Min(2, t.Length - 1); n >= 1; n--) // "Samsung Electronics" → samsung
                if (_markalar.TryGetValue(string.Join(' ', t.Take(n)), out var m)) return m;
            return "?" + Birlestir(t);
        }

        private string BulanikMarka(string bilinmeyen)
        {
            string ad = bilinmeyen[1..];
            string en = null; double enSim = BulanikEsik; bool belirsiz = false;
            foreach (var k in _markalar.Keys.Where(k => !k.Contains(' ')))
            {
                if (ad.Length < 5 || k.Length < 5) continue;
                double sim = Benzerlik(ad, k);
                if (sim < enSim) continue;
                if (en != null && sim == enSim && _markalar[k] != _markalar[en]) belirsiz = true;
                else if (sim > enSim || en == null) { en = k; enSim = sim; belirsiz = false; }
            }
            return en != null && !belirsiz ? _markalar[en] : bilinmeyen;
        }

        private static GorselDuzeyi DuzeyOku(string s) => s switch
        {
            "birebir" => GorselDuzeyi.Birebir,
            "ayni-aile" => GorselDuzeyi.AyniAile,
            _ => GorselDuzeyi.Temsili,
        };

        private static string DuzeyAdi(GorselDuzeyi d) => d switch
        {
            GorselDuzeyi.Birebir => "Birebir",
            GorselDuzeyi.AyniAile => "Aynı aile",
            _ => "Temsili",
        };

        /// <summary>Cihaz türü ya da katalog kaynak klasöründen kaba grup (mobil / tv-ev / pc); bilinmiyorsa null.</summary>
        private static string TurGrubu(string tur)
        {
            string f = Katla(tur);
            if (f.Length == 0) return null;
            if (f.Contains("telefon") || f.Contains("tablet")) return "mobil";
            if (f.Contains("televizyon") || Regex.IsMatch(f, @"\btv\b") || f.Contains("ev aleti") || f.Contains("evaleti") || f.Contains("beyaz esya")) return "tv-ev";
            if (f.Contains("laptop") || f.Contains("dizustu") || f.Contains("masaustu") || f.Contains("bilgisayar") || f.Contains("notebook") || Regex.IsMatch(f, @"\bpc\b")) return "pc";
            return null;
        }

        /// <summary>kaynak_klasor tür söylemiyorsa (dalga2-temiz-apple…) marka/model/parça sözcüklerinden kaba grup; emin değilse null.</summary>
        private static string ModelGrubu(string metin)
        {
            string f = Katla(metin);
            if (Regex.IsMatch(f, @"\b(iphone|ipad|galaxy|redmi|pixel)\b")) return "mobil";
            if (Regex.IsMatch(f, @"\b(ideapad|vivobook|pavilion|thinkpad|macbook|laptop|dizustu|masaustu|rtx|geforce|ddr[345]|ssd|nvme|udimm|sodimm|psu)\b")) return "pc";
            if (Regex.IsMatch(f, @"\b(oled|qled|qn\d+\w*|airfryer|dyson)\b")) return "tv-ev";
            return null;
        }

        // ------------------------------------------------------------------ bulanık eşleştirme

        private string[] BulanikSozcuk(string[] sozcuk, ref string marka)
        {
            var t = sozcuk.ToList();
            if (marka == null && t.Count > 1 && t[0].Length >= 5)
                foreach (var m in _markalar.Keys.Where(k => !k.Contains(' ')))
                    if (m.Length >= 5 && Benzerlik(t[0], m) >= BulanikEsik) { marka = _markalar[m]; t.RemoveAt(0); break; }
            var r = t.Where(x => !SeriSozcukleri.Any(s => x == s || (x.Length >= 5 && Benzerlik(x, s) >= BulanikEsik))).ToArray();
            return Bol(r);
        }

        private static readonly HashSet<string> VaryantSozcukleri = new()
        {
            "pro", "plus", "max", "ultra", "mini", "lite", "fe", "xl", "xxl", "se", "air", "edge", "note", "tab", "prime",
            "neo", "fold", "flip", "turbo", "power", "go", "ti", "super", "oled", "qled", "uhd", "hd", "gt", "gs", "ex",
        };

        private static bool BelirtecUyar(string[] q, string[] r, double esik)
        {
            if (q.Length != r.Length || q.Length == 0) return false;
            for (int i = 0; i < q.Length; i++)
            {
                string a = q[i], b = r[i];
                if (a == b) continue;
                if (char.IsDigit(a[0]) || char.IsDigit(b[0])) return false;        // sayılar birebir
                if (VaryantSozcukleri.Contains(a) || VaryantSozcukleri.Contains(b)) return false; // pro/plus/ultra ayırt edicidir
                if (a.Length < 5 || b.Length < 5) return false;                      // kısa sözcükte yazım hatası aranmaz
                if (Benzerlik(a, b) < esik) return false;
            }
            return true;
        }

        /// <summary>1 - (Damerau-OSA uzaklığı / uzun olanın boyu).</summary>
        internal static double Benzerlik(string a, string b)
        {
            int n = a.Length, m = b.Length;
            if (n == 0 || m == 0) return 0;
            var d = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;
            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= m; j++)
                {
                    int c = a[i - 1] == b[j - 1] ? 0 : 1;
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + c);
                    if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1])
                        d[i, j] = Math.Min(d[i, j], d[i - 2, j - 2] + 1);
                }
            return 1.0 - (double)d[n, m] / Math.Max(n, m);
        }

        // ------------------------------------------------------------------ tablolar (eş adlar)

        private static readonly HashSet<string> GenelSozcukler = new() { "genel", "laptop", "notebook", "telefon", "tablet", "tv", "televizyon", "pc", "bilgisayar", "dizustu", "usb", "c", "type" };

        /// <summary>Aynı ürünü gösteren model yazımı grupları (birleştirilmiş anahtarlar).</summary>
        private static readonly string[][] EsAdGruplari =
        {
            new[] { "oled65c3", "65oledc3", "lgoled65c3" },
            new[] { "ideapad5", "ideapad515" },
            new[] { "ip13", "iphone13" },
            new[] { "ip15", "iphone15" },
        };

        /// <summary>Kanonik parça türü → eş adları (katlanmış, boşlukla ayrılmış).</summary>
        private static readonly (string Kanon, string[] Esler)[] TurEsAdlari =
        {
            ("batarya", new[] { "batarya", "pil", "battery", "aku", "bataryasi" }),
            ("ekran", new[] { "ekran", "lcd", "display", "panel", "dokunmatik", "ekran paneli", "oled panel", "oled ekran", "amoled", "ekran grubu", "dokunmatik ekran", "lcd ekran" }),
            ("ekran karti", new[] { "ekran karti", "gpu", "vga", "grafik karti" }),
            ("hoparlor", new[] { "hoparlor", "speaker", "alt hoparlor", "hoparlor alt hoparlor" }),
            ("anakart", new[] { "anakart", "ana kart", "main board", "mainboard", "motherboard", "dizustu anakart", "masaustu anakart", "logic board", "mobo", "ana kart main board" }),
            ("sarj soketi", new[] { "sarj soketi", "sarj girisi", "sarj portu", "usb c sarj soketi", "usb c soketi", "usb c sarj girisi", "type c soketi", "alt bord", "sarj konnektoru", "sarj soketi alt bord" }),
            ("arka kamera", new[] { "arka kamera", "arka kamera modulu" }),
            ("guc karti", new[] { "guc karti", "power board", "besleme karti", "power supply board", "guc besleme karti", "guc karti power board" }),
            ("tcon", new[] { "t con karti", "t con", "tcon", "tcon karti", "t con board" }),
            ("led bar", new[] { "led bar seti", "led bar", "led strip", "arka isik", "backlight" }),
            ("adaptor", new[] { "adaptor", "sarj adaptoru", "power adapter", "sarj aleti", "ac adaptor", "adapter" }),
            ("klavye", new[] { "klavye", "keyboard" }),
            ("rezistans", new[] { "rezistans", "isitici eleman", "isitici", "heating element", "rezistans isitici eleman" }),
            ("islemci", new[] { "islemci", "cpu", "processor" }),
            ("fan", new[] { "fan", "fani", "islemci fani", "cpu fani", "sogutucu fan" }),
            ("filtre", new[] { "filtre", "hepa filtre", "hepa", "filter", "filtre hepa" }),
            ("motor", new[] { "motor", "ana govde", "motor ana govde" }),
            ("conta", new[] { "conta", "silikon conta", "gasket", "conta silikon" }),
            ("termal macun", new[] { "termal macun", "macun", "termal pasta" }),
            ("ssd", new[] { "ssd", "nvme ssd", "m 2 ssd", "nvme", "m 2 nvme ssd" }),
            ("hdd", new[] { "hdd", "hard disk", "sabit disk", "harddisk" }),
            ("ram", new[] { "ram", "bellek", "memory" }),
            ("psu", new[] { "psu", "guc kaynagi", "power supply" }),
        };

        private static readonly Dictionary<string, string> TurKanonTablosu =
            TurEsAdlari.SelectMany(t => t.Esler.Select(e => (e, t.Kanon))).ToDictionary(x => x.e, x => x.Kanon);

        private static readonly Dictionary<string, string> SabitMarkalar = new[]
        {
            "apple", "samsung", "xiaomi", "lenovo", "hp", "asus", "lg", "vestel", "philips", "dyson", "arzum", "intel", "kingston",
            "seagate", "corsair", "arctic", "genel", "huawei", "oppo", "sony", "arcelik", "beko", "tcl", "casper", "msi", "acer", "dell",
            "toshiba", "nvidia", "amd", "sandisk", "crucial", "skhynix",
        }.ToDictionary(x => x, x => x);

        static GorselKatalogu()
        {
            SabitMarkalar["hewlett packard"] = "hp";
            SabitMarkalar["sk hynix"] = "skhynix";
        }

        // ------------------------------------------------------------------ CSV

        /// <summary>Tırnaklı alan, "" kaçışı ve alan içi virgül/satır sonu destekleyen küçük CSV okuyucu.</summary>
        internal static List<string[]> CsvOku(string metin)
        {
            var satirlar = new List<string[]>();
            var satir = new List<string>();
            var alan = new StringBuilder();
            bool tirnak = false;
            for (int i = 0; i < metin.Length; i++)
            {
                char c = metin[i];
                if (tirnak)
                {
                    if (c == '"')
                    {
                        if (i + 1 < metin.Length && metin[i + 1] == '"') { alan.Append('"'); i++; }
                        else tirnak = false;
                    }
                    else alan.Append(c);
                }
                else if (c == '"') tirnak = true;
                else if (c == ',') { satir.Add(alan.ToString()); alan.Clear(); }
                else if (c == '\r') { }
                else if (c == '\n')
                {
                    satir.Add(alan.ToString()); alan.Clear();
                    if (satir.Count > 1 || satir[0].Length > 0) satirlar.Add(satir.ToArray());
                    satir = new List<string>();
                }
                else alan.Append(c);
            }
            if (alan.Length > 0 || satir.Count > 0)
            {
                satir.Add(alan.ToString());
                satirlar.Add(satir.ToArray());
            }
            return satirlar;
        }
    }
}
