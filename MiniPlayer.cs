using System.Drawing;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace SWIFIG;

// Мини-окно без рамки. Скругление углов делает Windows 11 (DWM), размер меняет страница по краям,
// перетаскивание работает за любое место. Страница занимает всё окно без отступов, поэтому цвета не расходятся.
internal sealed class MiniPlayer : Form
{
    static readonly string PosPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SWIFIG", "mini.json");

    [DllImport("user32.dll")]
    static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    const int WM_NCLBUTTONDOWN = 0x00A1;
    const int WM_NCCALCSIZE = 0x0083;
    const int WS_THICKFRAME = 0x00040000;
    const int HTCAPTION = 2;
    const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    const int DWMWCP_ROUND = 2;
    const int DWMWA_BORDER_COLOR = 34;
    const int DWMWA_COLOR_NONE = unchecked((int)0xFFFFFFFE);

    readonly WebView2 _web = new() { Dock = DockStyle.Fill };
    readonly CoreWebView2Environment _env;
    readonly string _webDir;
    readonly string _coversDir;
    readonly Action<string> _toMain;
    readonly Action _showMain;
    bool _ready;
    bool _geoReady;
    string? _last;

    public MiniPlayer(CoreWebView2Environment env, string webDir, string coversDir,
                      Action<string> toMain, Action showMain)
    {
        _env = env;
        _webDir = webDir;
        _coversDir = coversDir;
        _toMain = toMain;
        _showMain = showMain;

        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        Text = "SWIFIG";
        BackColor = Color.FromArgb(11, 11, 14);
        MinimumSize = new Size(200, 220);
        StartPosition = FormStartPosition.Manual;
        _web.DefaultBackgroundColor = Color.FromArgb(11, 11, 14);
        Controls.Add(_web);

        LoadGeometry();
        _geoReady = true;

        SizeChanged += (_, _) => SaveGeometry();
        LocationChanged += (_, _) => SaveGeometry();
        VisibleChanged += (_, _) =>
            _toMain("{\"type\":\"miniVisible\",\"on\":" + (Visible ? "true" : "false") + "}");
        Load += async (_, _) => await InitAsync();
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.Style |= WS_THICKFRAME; // нужен, чтобы Windows позволяла менять размер и скруглял углы
            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ApplyWindowLook();
    }

    // Скругление и обводка: Windows 11 рисует сглаженные углы. Обводку убираем, на старых системах атрибуты не сработают.
    void ApplyWindowLook()
    {
        try
        {
            int round = DWMWCP_ROUND;
            DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref round, sizeof(int));

            int none = DWMWA_COLOR_NONE;
            if (DwmSetWindowAttribute(Handle, DWMWA_BORDER_COLOR, ref none, sizeof(int)) != 0)
            {
                int black = 0x000000;
                DwmSetWindowAttribute(Handle, DWMWA_BORDER_COLOR, ref black, sizeof(int));
            }
        }
        catch { }
    }

    // Не резервируем место под системную рамку: весь объём окна отдаём клиенту
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_NCCALCSIZE && m.WParam != IntPtr.Zero)
        {
            m.Result = IntPtr.Zero;
            return;
        }
        base.WndProc(ref m);
    }

    void LoadGeometry()
    {
        var wa = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
        int w = 320, h = 360;
        var pt = new Point(wa.Right - w - 24, wa.Bottom - h - 24);
        try
        {
            if (File.Exists(PosPath))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(PosPath));
                var r = doc.RootElement;
                int x = r.GetProperty("x").GetInt32();
                int y = r.GetProperty("y").GetInt32();
                int rw = r.TryGetProperty("w", out var pw) ? pw.GetInt32() : w;
                int rh = r.TryGetProperty("h", out var ph) ? ph.GetInt32() : h;
                rw = Math.Clamp(rw, 200, 1000);
                rh = Math.Clamp(rh, 220, 1200);
                var rect = new Rectangle(x, y, rw, rh);
                if (Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(rect)))
                {
                    w = rw;
                    h = rh;
                    pt = new Point(x, y);
                }
            }
        }
        catch { }
        Size = new Size(w, h);
        Location = pt;
    }

    void SaveGeometry()
    {
        if (!_geoReady) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(PosPath)!);
            File.WriteAllText(PosPath, JsonSerializer.Serialize(new { x = Left, y = Top, w = Width, h = Height }));
        }
        catch { }
    }

    async Task InitAsync()
    {
        try
        {
            await _web.EnsureCoreWebView2Async(_env);
            var core = _web.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = false;
            core.SetVirtualHostNameToFolderMapping("swifig.app", _webDir, CoreWebView2HostResourceAccessKind.Allow);
            core.SetVirtualHostNameToFolderMapping("covers.swifig", _coversDir, CoreWebView2HostResourceAccessKind.Allow);
            core.WebMessageReceived += OnMsg;
            core.Navigate("https://swifig.app/mini.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "SWIFIG", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Состояние трека приходит из главного окна. Цвет фона формы берём из темы, чтобы он совпадал со страницей.
    public void Push(string json)
    {
        _last = json;
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("bg", out var b))
            {
                var s = b.GetString();
                if (!string.IsNullOrEmpty(s) && s.Length == 7 && s[0] == '#')
                    BackColor = ColorTranslator.FromHtml(s);
            }
        }
        catch { }
        if (_ready) Post(json);
    }

    void Post(string json)
    {
        try { _web.CoreWebView2?.PostWebMessageAsJson(json); } catch { }
    }

    void OnMsg(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        using var doc = JsonDocument.Parse(e.TryGetWebMessageAsString());
        var r = doc.RootElement;
        var type = r.TryGetProperty("type", out var t) ? t.GetString() : "";
        switch (type)
        {
            case "ready":
                _ready = true;
                if (_last != null) Post(_last);
                break;
            case "drag":
                StartNcDrag(HTCAPTION);
                break;
            case "resize":
                {
                    int dir = r.TryGetProperty("dir", out var d) ? d.GetInt32() : 0;
                    StartNcDrag(dir);
                    break;
                }
            case "miniCmd":
                {
                    var cmd = r.TryGetProperty("cmd", out var c) ? c.GetString() : "";
                    if (cmd == "hide") { Hide(); break; }
                    if (cmd == "expand") _showMain();
                    _toMain(r.GetRawText());
                    break;
                }
        }
    }

    // Системное перетаскивание или изменение размера (HTCAPTION или код стороны/угла)
    void StartNcDrag(int hitCode)
    {
        if (hitCode == 0) return;
        ReleaseCapture();
        SendMessage(Handle, WM_NCLBUTTONDOWN, (IntPtr)hitCode, IntPtr.Zero);
    }
}
