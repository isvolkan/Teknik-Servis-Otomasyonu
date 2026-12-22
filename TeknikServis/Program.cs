using TeknikServis.Formlar;
using TeknikServis.Siniflar;

namespace TeknikServis
{
    internal static class Program
    {
        /// <summary>
        /// Akış: Açılış (veritabanı hazırlanır) → Giriş seçenekleri → Ana pencere.
        /// Ana pencereden "Çıkış" yapılırsa giriş seçeneklerine dönülür; pencere kapatılırsa program biter.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            Kultur.Kur();
            if (args.Length >= 2 && args[0] == "--ekran-goruntusu")
            {
                // Rapor görselleri: ölçeklemesiz (96 dpi), hata penceresi açmadan
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
                return EkranGoruntusu.Calistir(args[1]);
            }

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => HataBildirimi.Beklenmeyen(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                // Program artık sürdürülemez: Windows'un çökme penceresi yerine kendi iletimizle kapan
                if (e.ExceptionObject is Exception hata) HataBildirimi.Beklenmeyen(hata);
                Environment.Exit(1);
            };
            ApplicationConfiguration.Initialize();
            Application.AddMessageFilter(new TekerlekSuzgeci());

            using (var acilis = new Acilis())
            {
                if (acilis.ShowDialog() != DialogResult.OK)
                    return 0;
            }

            while (true)
            {
                Tema.Koyu = false;
                Tema.Vurgu = Tema.Renk("#2563EB");

                using (var giris = new GirisSecenekleri())
                {
                    if (giris.ShowDialog() != DialogResult.OK)
                        break;
                }

                using var ana = new AnaForm();
                PencereYeri.Uygula(ana);
                ana.ShowDialog();
                if (!ana.CikisYapildi)
                    break;
                Oturum.Kapat();
            }

            return 0;
        }
    }
}
