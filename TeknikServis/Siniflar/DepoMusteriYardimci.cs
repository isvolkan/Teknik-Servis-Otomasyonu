using System.Data;
using System.Drawing.Drawing2D;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Depo, müşteri ve profil ekranlarının ortak yardımcıları (fotoğraf, tarih, fiş bağlama).
    /// </summary>
    public static class DepoMusteriYardimci
    {
        /// <summary>Açılır listeler için id + metin çifti.</summary>
        public sealed record ComboOge(int? Id, string Ad)
        {
            public override string ToString() => Ad;
        }

        /// <summary>Veritabanı tarih metnini "05.12.2026" biçimine çevirir.</summary>
        public static string TarihMetni(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "—";
            string s = deger.ToString();
            if (DateTime.TryParse(s, out DateTime dt))
                return Yardimci.Tarih(dt);
            return s;
        }

        /// <summary>Veritabanı tarih metninden bugüne kaç gün geçtiğini metin olarak döndürür.</summary>
        public static string GunFarkiMetni(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "—";
            if (!DateTime.TryParse(deger.ToString(), out DateTime dt)) return "—";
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
            Directory.CreateDirectory(Veritabani.FotoKlasoru);
            string uzanti = Path.GetExtension(kaynakYol);
            if (string.IsNullOrWhiteSpace(uzanti)) uzanti = ".png";
            string dosyaAdi = $"{onEk}_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}{uzanti}";
            string hedef = Path.Combine(Veritabani.FotoKlasoru, dosyaAdi);
            File.Copy(kaynakYol, hedef, overwrite: true);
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

        // ================= Müşteri fiş bağlama =================

        /// <summary>
        /// Fiş no ve o kayıttaki telefon ikisi birden tutarsa cihazı üyenin hesabına bağlar.
        /// Tutmazsa false döner (hangi bilginin yanlış olduğu söylenmez).
        /// </summary>
        public static bool FisimiBagla(int musteriId, string fisNo, string telefon)
        {
            fisNo = (fisNo ?? "").Trim();
            string arananTel = Yardimci.TelefonRakam(telefon);
            if (musteriId <= 0 || fisNo.Length == 0 || arananTel.Length < 7)
                return false;

            DataTable dt = Veritabani.Tablo(
                "SELECT c.CihazID, m.Telefon " +
                "FROM ServisKayitlari s " +
                "JOIN Cihazlar c ON c.CihazID = s.CihazID " +
                "JOIN Musteriler m ON m.MusteriID = c.MusteriID " +
                "WHERE UPPER(TRIM(s.FisNo)) = UPPER(@fis)",
                ("@fis", fisNo));

            if (dt.Rows.Count == 0) return false;

            string kayitliTel = Yardimci.TelefonRakam(dt.Rows[0]["Telefon"]?.ToString());
            if (kayitliTel.Length == 0 || kayitliTel != arananTel)
                return false;

            int cihazId = Convert.ToInt32(dt.Rows[0]["CihazID"]);
            Veritabani.Calistir("UPDATE Cihazlar SET MusteriID = @m WHERE CihazID = @c",
                ("@m", musteriId), ("@c", cihazId));
            return true;
        }

    }
}
