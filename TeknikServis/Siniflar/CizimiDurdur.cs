using System.Runtime.InteropServices;

namespace TeknikServis.Siniflar
{
    /// <summary>Verilen kontrolün ve içindekilerin çizimini Dispose edilene kadar durdurur, sonra hepsini bir seferde çizer.</summary>
    public sealed class CizimiDurdur : IDisposable
    {
        private const int WM_SETREDRAW = 0x000B, GWL_EXSTYLE = -20, WS_EX_COMPOSITED = 0x02000000;
        private const uint RDW_INVALIDATE = 0x1, RDW_ERASE = 0x4, RDW_ALLCHILDREN = 0x80, RDW_UPDATENOW = 0x100, RDW_FRAME = 0x400;

        private readonly Control kontrol;
        private readonly IntPtr pencere;

        public CizimiDurdur(Control kontrol)
        {
            // Henüz görünmeyen kontrol zaten çizilmez; ona gönderilen ileti gizli kalması gerekeni gösterebilir
            if (!kontrol.IsHandleCreated || !kontrol.Visible) return;
            this.kontrol = kontrol;
            pencere = kontrol.Handle;
            SendMessage(pencere, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
        }

        public void Dispose()
        {
            if (kontrol == null || kontrol.IsDisposed || !kontrol.IsHandleCreated || kontrol.Handle != pencere) return;
            SendMessage(pencere, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
            Birlestir(kontrol, true);
            try { RedrawWindow(pencere, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_FRAME | RDW_ALLCHILDREN | RDW_UPDATENOW); }
            finally { Birlestir(kontrol, false); }
        }

        /// <summary>Pencere ilk açılırken kutuları teker teker değil, hepsi hazır olunca birlikte görünür.</summary>
        public static void IlkGosterimiBirlestir(Form pencere)
        {
            pencere.Load += (_, _) => Birlestir(pencere, true);
            pencere.Shown += (_, _) =>
            {
                try { pencere.Update(); }
                finally { Birlestir(pencere, false); }
            };
        }

        // Açık kaldığı sürece Windows bütün alt kontrolleri bellekte birleştirip ekrana bir kerede koyar.
        // Sürekli açık bırakılmaz: tablo kaydırmayı yavaşlatır
        private static void Birlestir(Control kontrol, bool acik)
        {
            int stil = GetWindowLong(kontrol.Handle, GWL_EXSTYLE);
            SetWindowLong(kontrol.Handle, GWL_EXSTYLE, acik ? stil | WS_EX_COMPOSITED : stil & ~WS_EX_COMPOSITED);
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int sira);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int sira, int deger);

        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr hWnd, IntPtr alan, IntPtr bolge, uint bayrak);
    }
}
