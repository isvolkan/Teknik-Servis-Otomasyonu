using System.Data;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Depo, müşteri ve profil ekranlarının ortak yardımcıları (fotoğraf, tarih).
    /// </summary>
    public static class DepoMusteriYardimci
    {
        /// <summary>Açılır listeler için id + metin çifti.</summary>
        public sealed record ComboOge(int? Id, string Ad)
        {
            public override string ToString() => Ad;
        }

        /// <summary>Stok talebi karşılıyorsa "Tedarik edilemiyor" demeden önce sorar.</summary>
        public static bool TedarikYokOnayi(IWin32Window sahip, int talepId)
        {
            var t = Veritabani.Tablo("SELECT p.ParcaAdi, p.StokMiktari, t.Adet FROM ParcaTalepleri t " +
                                     "JOIN Parcalar p ON p.ParcaID = t.ParcaID WHERE t.TalepID = @id", ("@id", talepId));
            if (t.Rows.Count == 0) return true;
            var r = t.Rows[0];
            if (Convert.ToInt64(r["StokMiktari"]) < Convert.ToInt64(r["Adet"])) return true;
            return MessageBox.Show(sahip, $"{r["ParcaAdi"]} stokta yeterli (stok: {r["StokMiktari"]}). Yine de \"Tedarik edilemiyor\" denilsin mi?",
                                   "Tedarik edilemiyor", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                   MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /// <summary>Veritabanı tarih metnini "05.12.2026" biçimine çevirir.</summary>
        public static string TarihMetni(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "—";
            string s = deger.ToString();
            if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                return Yardimci.Tarih(dt);
            return s;
        }

        /// <summary>Veritabanı tarih metninden bugüne kaç gün geçtiğini metin olarak döndürür.</summary>
        public static string GunFarkiMetni(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "—";
            if (!DateTime.TryParse(deger.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt)) return "—";
            int gun = Math.Max(0, (DateTime.Today - dt.Date).Days);
            return gun == 0 ? "Bugün" : $"{gun} gündür";
        }

        /// <summary>Fotograflar/ klasöründeki görseli dosyayı kilitlemeden yükler; yoksa null.</summary>
        public static Image FotoYukle(string dosyaAdi)
        {
            if (string.IsNullOrWhiteSpace(dosyaAdi)) return null;
            string yol = Path.Combine(Veritabani.FotoKlasoru, dosyaAdi);
            if (!File.Exists(yol)) return null;
            try
            {
                byte[] baytlar = File.ReadAllBytes(yol);
                using var ms = new MemoryStream(baytlar);
                using var gecici = Image.FromStream(ms);
                return new Bitmap(gecici);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Seçilen görseli Fotograflar/ klasörüne benzersiz adla kopyalar, dosya adını döndürür.</summary>
        public static string FotoKopyala(string kaynakYol, string onEk)
        {
            string uzanti = Path.GetExtension(kaynakYol);
            if (string.IsNullOrWhiteSpace(uzanti)) uzanti = ".png";
            string dosyaAdi = $"{onEk}_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}{uzanti}";
            string hedef = Path.Combine(Veritabani.FotoKlasoru, dosyaAdi);
            FotoKabul.Kopyala(kaynakYol, hedef);
            return dosyaAdi;
        }

        /// <summary>Fotoğrafı olmayan parça veya cihazlar için sade yer tutucu görsel üretir.</summary>
        public static Bitmap YerTutucuResim(int genislik, int yukseklik, string ikon, string altMetin = null)
        {
            var bmp = new Bitmap(Math.Max(16, genislik), Math.Max(16, yukseklik));
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color zemin = Tema.YerTutucuZemin;
            Color kenar = Tema.Cizgi;
            Color yaziRenk = Tema.Soluk;

            g.Clear(zemin);
            using (var kalem = new Pen(kenar))
                g.DrawRectangle(kalem, 0, 0, bmp.Width - 1, bmp.Height - 1);

            if (string.IsNullOrWhiteSpace(altMetin))
            {
                using var fIkon = Tema.IkonFontu(Math.Max(12F, Math.Min(genislik, yukseklik) * 0.42F));
                TextRenderer.DrawText(g, ikon, fIkon, new Rectangle(0, 0, bmp.Width, bmp.Height), yaziRenk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            else
            {
                int ikonYuk = (int)(bmp.Height * 0.58);
                using var fIkon = Tema.IkonFontu(Math.Max(14F, ikonYuk * 0.55F));
                TextRenderer.DrawText(g, ikon, fIkon, new Rectangle(0, 4, bmp.Width, ikonYuk), yaziRenk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                using var fMetin = new Font("Segoe UI", 8.5F);
                TextRenderer.DrawText(g, altMetin, fMetin,
                    new Rectangle(6, ikonYuk, bmp.Width - 12, bmp.Height - ikonYuk - 4), yaziRenk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
            }
            return bmp;
        }

        /// <summary>Kritik stok satır renkleri (açık/koyu tema uyumlu).</summary>
        public static (Color zemin, Color yazi) KritikRenkleri() => (Tema.KritikZemin, Tema.KritikYazi);

        /// <summary>Bekleyen talep rozet renkleri (açık/koyu tema uyumlu).</summary>
        public static (Color zemin, Color kenar, Color yazi) UyariRozetRenkleri() =>
            (Tema.UyariZemin, Tema.UyariKenar, Tema.UyariYazi);
    }
}
