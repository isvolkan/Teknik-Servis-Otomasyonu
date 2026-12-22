using System.Runtime.InteropServices;

namespace TeknikServis.Siniflar
{
    /// <summary>
    /// Fare tekerleği: imleç bir kutunun üstüne gelince sayfa kaydırması takılmasın ve kapalı açılır listenin ya da sayı
    /// kutusunun değeri kendiliğinden değişmesin. Kaydıracak yeri olan metin, liste ve tablo tekerleği kendi kullanır;
    /// olmayanda tekerlek, onu içeren ve o yöne kayabilen en yakın sayfaya gider.
    /// </summary>
    public sealed class TekerlekSuzgeci : IMessageFilter
    {
        private const int WM_MOUSEWHEEL = 0x020A, SB_VERT = 1, SIF_ALL = 0x17;

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg != WM_MOUSEWHEEL || Control.FromChildHandle(m.HWnd) is not { } hedef) return false;
            bool asagi = (short)((long)m.WParam >> 16) < 0;
            bool degerDegisir = false;

            for (Control c = hedef; c != null; c = c.Parent)
            {
                switch (c)
                {
                    case ComboBox { DroppedDown: true }:
                        return false;
                    case ComboBox or UpDownBase:
                        degerDegisir = true;
                        break;
                    case TextBoxBase or ListBox when CubukKayar(c.Handle, asagi):
                    case DataGridView tablo when tablo.Controls.OfType<VScrollBar>().Any(s => s.Visible && Kayar(s.Value, s.Maximum - s.LargeChange + 1, asagi)):
                        return false;
                    case ScrollableControl { AutoScroll: true, VerticalScroll: { Visible: true } cubuk }
                        when Kayar(cubuk.Value, cubuk.Maximum - cubuk.LargeChange + 1, asagi):
                        if (c == hedef) return false; // kendi üstünde: olağan yol
                        SendMessage(c.Handle, m.Msg, m.WParam, m.LParam);
                        return true;
                }
            }
            return degerDegisir;
        }

        private static bool Kayar(int deger, int enCok, bool asagi) => asagi ? deger < enCok : deger > 0;

        private static bool CubukKayar(IntPtr pencere, bool asagi)
        {
            var b = new SCROLLINFO { cbSize = Marshal.SizeOf<SCROLLINFO>(), fMask = SIF_ALL };
            return GetScrollInfo(pencere, SB_VERT, ref b) && Kayar(b.nPos, b.nMax - Math.Max(b.nPage - 1, 0), asagi);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SCROLLINFO { public int cbSize, fMask, nMin, nMax, nPage, nPos, nTrackPos; }

        [DllImport("user32.dll")]
        private static extern bool GetScrollInfo(IntPtr hWnd, int cubuk, ref SCROLLINFO bilgi);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    }
}
