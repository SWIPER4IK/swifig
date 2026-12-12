using System.Drawing;
using System.Runtime.InteropServices;

namespace SWIFIG;

internal static class TitleBar
{
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    const int USE_IMMERSIVE_DARK_MODE = 20;
    const int CAPTION_COLOR = 35;
    const int TEXT_COLOR = 36;

    public static void Apply(IntPtr hwnd, string theme)
    {
        if (hwnd == IntPtr.Zero) return;
        bool light = theme == "light";
        Color bg = light ? Color.White : theme == "black" ? Color.Black : Color.FromArgb(11, 11, 14);
        Color fg = light ? Color.Black : Color.White;
        try
        {
            int dark = light ? 0 : 1;
            DwmSetWindowAttribute(hwnd, USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));
            int cap = bg.R | (bg.G << 8) | (bg.B << 16);
            DwmSetWindowAttribute(hwnd, CAPTION_COLOR, ref cap, sizeof(int));
            int txt = fg.R | (fg.G << 8) | (fg.B << 16);
            DwmSetWindowAttribute(hwnd, TEXT_COLOR, ref txt, sizeof(int));
        }
        catch { }
    }
}
