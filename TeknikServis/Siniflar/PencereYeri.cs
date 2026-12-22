using System.Globalization;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Ana pencerenin son boyutunu, yerini ve tam ekran hâlini exe'nin yanındaki pencere.txt'de tutar; açılışta geri koyar.
    /// Kayıtlı yer bu ekrana sığmıyorsa (düşük çözünürlük, çıkarılmış ikinci ekran, başka bilgisayar) pencere ekrana sığdırılır.
    /// </summary>
    public static class PencereYeri
    {
        internal static readonly string DosyaYolu = Path.Combine(AppContext.BaseDirectory, "pencere.txt");

        /// <summary>Pencere gösterilmeden önce çağrılır; kapanınca son hâlini kaydeder.</summary>
        public static void Uygula(Form pencere)
        {
            var kayit = Oku();
            Rectangle yer;
            if (kayit != null) yer = kayit.Value.yer;
            else
            {
                var alan = Screen.FromPoint(Cursor.Position).WorkingArea;
                yer = new Rectangle(alan.Left + (alan.Width - pencere.Width) / 2, alan.Top + (alan.Height - pencere.Height) / 2, pencere.Width, pencere.Height);
            }
            Yerlestir(pencere, yer, Screen.FromRectangle(yer).WorkingArea);
            if (kayit is { tamEkran: true }) pencere.WindowState = FormWindowState.Maximized;

            // Simge durumunda kapatılırsa ondan önceki hâl geçerlidir
            bool tamEkran = pencere.WindowState == FormWindowState.Maximized;
            pencere.Resize += (_, _) => { if (pencere.WindowState != FormWindowState.Minimized) tamEkran = pencere.WindowState == FormWindowState.Maximized; };
            pencere.FormClosed += (_, _) =>
            {
                var son = pencere.WindowState == FormWindowState.Normal ? pencere.Bounds : pencere.RestoreBounds;
                if (son.Width > 0 && son.Height > 0) Yaz(son, tamEkran);
            };
        }

        /// <summary>Ekran, pencerenin en küçük boyutundan da darsa o sınır ekrana iner; yoksa alttaki düğmeler görev çubuğunun arkasında kalır.</summary>
        internal static void Yerlestir(Form pencere, Rectangle yer, Rectangle ekran)
        {
            pencere.MinimumSize = new Size(Math.Min(pencere.MinimumSize.Width, ekran.Width), Math.Min(pencere.MinimumSize.Height, ekran.Height));
            pencere.StartPosition = FormStartPosition.Manual;
            // En küçük boyuta büyütme konumdan önce yapılır; sonra olursa pencere ekranın dışına uzar
            var boyut = new Size(Math.Max(yer.Width, pencere.MinimumSize.Width), Math.Max(yer.Height, pencere.MinimumSize.Height));
            pencere.Bounds = Sigdir(new Rectangle(yer.Location, boyut), ekran);
        }

        /// <summary>Boyutu ekrana küçültür, pencereyi ekranın içine çeker.</summary>
        internal static Rectangle Sigdir(Rectangle yer, Rectangle ekran)
        {
            int en = Math.Min(yer.Width, ekran.Width), boy = Math.Min(yer.Height, ekran.Height);
            return new Rectangle(Math.Max(ekran.Left, Math.Min(yer.Left, ekran.Right - en)),
                                 Math.Max(ekran.Top, Math.Min(yer.Top, ekran.Bottom - boy)), en, boy);
        }

        // Satır: sol üst en boy tamEkran. Eksik ya da bozuk dosya yok sayılır
        private static (Rectangle yer, bool tamEkran)? Oku()
        {
            try
            {
                var s = File.ReadAllText(DosyaYolu).Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => int.TryParse(p, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int n) && Math.Abs((long)n) <= 100000 ? n : (int?)null).ToArray();
                return s.Length == 5 && s.All(n => n != null) && s[2] > 0 && s[3] > 0
                    ? (new Rectangle(s[0].Value, s[1].Value, s[2].Value, s[3].Value), s[4] == 1) : null;
            }
            catch (Exception h) when (h is IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        private static void Yaz(Rectangle yer, bool tamEkran)
        {
            try
            {
                File.WriteAllText(DosyaYolu, FormattableString.Invariant($"{yer.X} {yer.Y} {yer.Width} {yer.Height} {(tamEkran ? 1 : 0)}"));
            }
            catch (Exception h) when (h is IOException or UnauthorizedAccessException)
            {
                // Hatırlanamazsa bir sonraki açılış varsayılan boyda olur
            }
        }
    }
}
