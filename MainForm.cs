using System.Drawing;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using NAudio.MediaFoundation;
using NAudio.Wave;

namespace SWIFIG;

public sealed record Source(string Kind, string Path);

public sealed record TrackInfo(
    string Path, string Url, string Title, string Artist, string Album,
    uint TrackNo, double Duration, string? Cover, string? CoverColor,
    string Ext, long Size, string Folder);

public sealed class MainForm : Form
{
    static readonly string DataDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SWIFIG");
    static readonly string SourcesPath = Path.Combine(DataDir, "sources.json");
    static readonly string CoversDir = Path.Combine(DataDir, "covers");
    static readonly string[] AudioExt = { ".mp3", ".flac", ".wav", ".ogg", ".opus", ".m4a", ".aac" };
    static readonly JsonSerializerOptions JsonOpts = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    readonly WebView2 _web = new() { Dock = DockStyle.Fill };
    readonly List<Source> _sources = new();
    readonly Dictionary<string, string> _colors = new();
    readonly Dictionary<string, string> _audio = new();
    MiniPlayer? _mini;
    static readonly object _scanLock = new();
    string _lang = "ru";
    bool _fullscreen;
    FormBorderStyle _prevBorder = FormBorderStyle.Sizable;
    FormWindowState _prevState = FormWindowState.Normal;
    Rectangle _prevBounds;

        static string NormLang(string s) => s == "es" ? "es" : s == "en" ? "en" : s == "fr" ? "fr" : s == "de" ? "de" : s == "it" ? "it" : "ru";

    static readonly Dictionary<string, Dictionary<string, string>> Dialogs = new()
    {
        ["es"] = new()
        {
            ["Choose a music folder"] = "Elige una carpeta con música",
            ["Audio|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|All files|*.*"] = "Audio|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|Todos los archivos|*.*",
            ["Images|*.jpg;*.jpeg;*.png;*.bmp"] = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp",
        },
        ["de"] = new()
        {
            ["Choose a music folder"] = "Musikordner auswählen",
            ["Audio|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|All files|*.*"] = "Audio|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|Alle Dateien|*.*",
            ["Images|*.jpg;*.jpeg;*.png;*.bmp"] = "Bilder|*.jpg;*.jpeg;*.png;*.bmp",
        },        ["it"] = new()
        {
            ["Choose a music folder"] = "Scegli una cartella di musica",
            ["Audio|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|All files|*.*"] = "Audio|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|Tutti i file|*.*",
            ["Images|*.jpg;*.jpeg;*.png;*.bmp"] = "Immagini|*.jpg;*.jpeg;*.png;*.bmp",
        },        ["fr"] = new()
        {
            ["Choose a music folder"] = "Choisissez un dossier de musique",
            ["Audio|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|All files|*.*"] = "Audio|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|Tous les fichiers|*.*",
            ["Images|*.jpg;*.jpeg;*.png;*.bmp"] = "Images|*.jpg;*.jpeg;*.png;*.bmp",
        },
    };

    string T(string ru, string en)
    {
        if (_lang != "ru" && Dialogs.TryGetValue(_lang, out var d) && d.TryGetValue(en, out var v)) return v;
        return _lang == "en" ? en : ru;
    }
    public MainForm()
    {
        Text = "SWIFIG";
        Icon = LoadIcon() ?? Icon;
        Width = 1240;
        Height = 800;
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(10, 10, 12);
        Controls.Add(_web);
        Load += async (_, _) => await InitAsync();
        FormClosing += (_, _) => ShutdownWeb();
    }

    async Task InitAsync()
    {
        try
        {
            Directory.CreateDirectory(DataDir);
            Directory.CreateDirectory(CoversDir);
            LoadSources();
            var webDir = ExtractWeb();

            var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(DataDir, "webview"));
            await _web.EnsureCoreWebView2Async(env);
            var core = _web.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = false;
            core.SetVirtualHostNameToFolderMapping("swifig.app", webDir, CoreWebView2HostResourceAccessKind.Allow);
            core.SetVirtualHostNameToFolderMapping("covers.swifig", CoversDir, CoreWebView2HostResourceAccessKind.Allow);
            core.AddWebResourceRequestedFilter("https://audio.swifig/*", CoreWebView2WebResourceContext.All);
            core.WebResourceRequested += OnAudioRequest;
            core.WebMessageReceived += OnWebMessage;
            core.Navigate("https://swifig.app/index.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "SWIFIG", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }






    System.Drawing.Icon? LoadIcon()
    {
        var asm = Assembly.GetExecutingAssembly();
        foreach (var name in asm.GetManifestResourceNames())
        {
            if (!name.Replace('\\', '/').Equals("web/assets/logo.ico", StringComparison.OrdinalIgnoreCase)) continue;
            using var s = asm.GetManifestResourceStream(name);
            if (s != null) return new System.Drawing.Icon(s);
        }
        return null;
    }

    // ---------- Страница, встроенная в exe ----------
    string ExtractWeb()
    {
        var asm = Assembly.GetExecutingAssembly();
        var files = new List<(string Rel, byte[] Data)>();
        foreach (var name in asm.GetManifestResourceNames())
        {
            var norm = name.Replace('\\', '/');
            if (!norm.StartsWith("web/", StringComparison.OrdinalIgnoreCase)) continue;
            using var src = asm.GetManifestResourceStream(name)!;
            using var ms = new MemoryStream();
            src.CopyTo(ms);
            files.Add((norm.Substring(4), ms.ToArray()));
        }

        var sb = new StringBuilder();
        foreach (var f in files.OrderBy(f => f.Rel, StringComparer.Ordinal))
            sb.Append(f.Rel).Append(Convert.ToHexString(SHA256.HashData(f.Data)));
        var tag = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString())))[..12];

        var target = Path.Combine(DataDir, "app-" + tag);
        if (!Directory.Exists(target))
        {
            foreach (var f in files)
            {
                var path = Path.Combine(target, f.Rel.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllBytes(path, f.Data);
            }
        }
        foreach (var d in Directory.GetDirectories(DataDir, "app-*"))
            if (!string.Equals(d, target, StringComparison.OrdinalIgnoreCase))
                try { Directory.Delete(d, true); } catch { }
        return target;
    }

    // ---------- Раздача аудио с поддержкой перемотки ----------
    void OnAudioRequest(object? sender, CoreWebView2WebResourceRequestedEventArgs e)
    {
        var env = _web.CoreWebView2.Environment;
        var id = Path.GetFileNameWithoutExtension(new Uri(e.Request.Uri).AbsolutePath);
        if (!_audio.TryGetValue(id, out var path) || !File.Exists(path))
        {
            e.Response = env.CreateWebResourceResponse(null, 404, "Not Found", "");
            return;
        }

        long total = new FileInfo(path).Length;
        long start = 0, end = total - 1;
        int status = 200;
        var range = e.Request.Headers.GetHeader("Range");
        if (!string.IsNullOrEmpty(range) && range.StartsWith("bytes=", StringComparison.OrdinalIgnoreCase))
        {
            var parts = range[6..].Split('-');
            if (parts[0].Length > 0 && long.TryParse(parts[0], out var s)) start = s;
            if (parts.Length > 1 && parts[1].Length > 0 && long.TryParse(parts[1], out var en)) end = en;
            end = Math.Min(end, total - 1);
            if (start > end)
            {
                e.Response = env.CreateWebResourceResponse(null, 416, "Range Not Satisfiable", "");
                return;
            }
            status = 206;
        }

        long length = end - start + 1;
        var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, FileOptions.SequentialScan);
        fileStream.Seek(start, SeekOrigin.Begin);
        var body = new LimitStream(fileStream, length);
        var headers = new StringBuilder();
        headers.Append("Content-Type: ").Append(MimeOf(path)).Append("\r\n");
        headers.Append("Content-Length: ").Append(length).Append("\r\n");
        headers.Append("Accept-Ranges: bytes\r\n");
        headers.Append("Access-Control-Allow-Origin: *\r\n");
        if (status == 206) headers.Append("Content-Range: bytes ").Append(start).Append("-").Append(end).Append("/").Append(total).Append("\r\n");
        e.Response = env.CreateWebResourceResponse(body, status, status == 206 ? "Partial Content" : "OK", headers.ToString());
    }

    static string MimeOf(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".flac" => "audio/flac",
        ".wav" => "audio/wav",
        ".ogg" or ".opus" => "audio/ogg",
        ".m4a" => "audio/mp4",
        ".aac" => "audio/aac",
        _ => "audio/mpeg"
    };

    static string AudioId(string full) =>
        Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(full.ToLowerInvariant())))[..20];

    // ---------- Источники ----------
    void LoadSources()
    {
        try
        {
            if (File.Exists(SourcesPath))
            {
                var list = JsonSerializer.Deserialize<List<Source>>(File.ReadAllText(SourcesPath), JsonOpts);
                if (list != null) _sources.AddRange(list);
            }
        }
        catch { }
    }

    void SaveSources() => File.WriteAllText(SourcesPath, JsonSerializer.Serialize(_sources, JsonOpts));

    void AddSource(string kind, string path)
    {
        if (_sources.Any(s => string.Equals(s.Path, path, StringComparison.OrdinalIgnoreCase))) return;
        _sources.Add(new Source(kind, path));
        SaveSources();
    }

    static bool IsAudio(string p) => AudioExt.Contains(Path.GetExtension(p).ToLowerInvariant());

    List<string> Enumerate()
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var s in _sources)
        {
            try
            {
                if (s.Kind == "dir")
                {
                    foreach (var f in Directory.EnumerateFiles(s.Path, "*", SearchOption.AllDirectories))
                        if (IsAudio(f) && seen.Add(f)) result.Add(f);
                }
                else if (File.Exists(s.Path) && IsAudio(s.Path) && seen.Add(s.Path))
                {
                    result.Add(s.Path);
                }
            }
            catch { }
        }
        return result;
    }

    // ---------- Теги и обложки ----------
    TrackInfo ReadTrack(string full)
    {
        string title = Path.GetFileNameWithoutExtension(full);
        string artist = "";
        string folderName = Path.GetFileName(Path.GetDirectoryName(full) ?? "");
        string album = folderName;
        uint trackNo = 0;
        double duration = 0;
        string? cover = null, coverColor = null;

        try
        {
            using var tf = TagLib.File.Create(full);
            var tag = tf.Tag;
            if (!string.IsNullOrWhiteSpace(tag.Title)) title = tag.Title.Trim();
            if (!string.IsNullOrWhiteSpace(tag.FirstPerformer)) artist = tag.FirstPerformer.Trim();
            if (!string.IsNullOrWhiteSpace(tag.Album)) album = tag.Album.Trim();
            trackNo = tag.Track;
            duration = tf.Properties?.Duration.TotalSeconds ?? 0;
            var pic = tag.Pictures.FirstOrDefault();
            if (pic != null) (cover, coverColor) = SaveCover(pic.Data.Data);
        }
        catch { }

        var id = AudioId(full);
        // сопоставляется в Scan
        var url = $"https://audio.swifig/{id}{Path.GetExtension(full).ToLowerInvariant()}";

        return new TrackInfo(full, url, title, artist, album, trackNo, duration, cover, coverColor,
            Path.GetExtension(full).TrimStart('.').ToUpperInvariant(),
            new FileInfo(full).Length, folderName);
    }

    (string Url, string Color) SaveCover(byte[] data)
    {
        var hash = Convert.ToHexString(SHA1.HashData(data))[..16];
        var ext = data.Length > 4 && data[0] == 0x89 ? ".png" : ".jpg";
        var file = Path.Combine(CoversDir, hash + ext);
        if (!File.Exists(file)) File.WriteAllBytes(file, data);
        if (!_colors.TryGetValue(hash, out var color))
        {
            color = AverageHex(data);
            _colors[hash] = color;
        }
        return ($"https://covers.swifig/{hash}{ext}", color);
    }

    static string AverageHex(byte[] data)
    {
        try
        {
            using var ms = new MemoryStream(data);
            using var src = new Bitmap(ms);
            using var small = new Bitmap(src, new Size(16, 16));
            long r = 0, g = 0, b = 0;
            for (int x = 0; x < 16; x++)
                for (int y = 0; y < 16; y++)
                {
                    var c = small.GetPixel(x, y);
                    r += c.R; g += c.G; b += c.B;
                }
            return $"#{r / 256:X2}{g / 256:X2}{b / 256:X2}";
        }
        catch
        {
            return "#6E5BD6";
        }
    }

    // ---------- Связь со страницей ----------
    void Post(object message) =>
        PostRaw(JsonSerializer.Serialize(message, JsonOpts));

    void Scan()
    {
        var files = Enumerate();
        Task.Run(() =>
        {
            lock (_scanLock)
            {
                var tracks = new List<TrackInfo>();
                var map = new Dictionary<string, string>();
                foreach (var full in files)
                {
                    try
                    {
                        tracks.Add(ReadTrack(full));
                        map[AudioId(full)] = full;
                    }
                    catch { }
                }
                BeginInvoke(new Action(() =>
                {
                    foreach (var kv in map) _audio[kv.Key] = kv.Value;
                    Post(new { type = "library", tracks, folders = _sources });
                }));
            }
        });
    }

    static string Str(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    void OnWebMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        using var doc = JsonDocument.Parse(e.TryGetWebMessageAsString());
        var root = doc.RootElement;
        switch (Str(root, "type"))
        {
            case "ready":
                _lang = NormLang(Str(root, "lang"));
                Scan();
                break;
            case "lang":
                _lang = NormLang(Str(root, "lang"));
                break;
            case "addFolder": PickFolder(); break;
            case "addFiles": PickFiles(); break;
            case "pickCover": PickCover(Str(root, "key")); break;
            case "removeSource":
                {
                    var path = Str(root, "path");
                    _sources.RemoveAll(s => s.Path == path);
                    SaveSources();
                    Scan();
                    break;
                }
            case "resetLibrary":
                _sources.Clear();
                SaveSources();
                Scan();
                break;
            case "peaks": GetPeaks(Str(root, "path")); break;
            case "openMini": ToggleMini(); break;
            case "miniState": _mini?.Push(root.GetRawText()); break;
            case "ensureFull": if (root.TryGetProperty("on", out var onProp) && onProp.GetBoolean() && FormBorderStyle != FormBorderStyle.None) ToggleFullscreen(); break;
            case "titleTheme": TitleBar.Apply(Handle, root.TryGetProperty("theme", out var thProp) ? (thProp.GetString() ?? "dark") : "dark"); break;
            case "getLyrics": GetLyrics(root.GetProperty("path").GetString() ?? ""); break;
            case "checkUpdate": CheckUpdate(); break;
            case "diagLog": DiagLog(root.GetProperty("text").GetString() ?? ""); break;
            case "getLibCache": { var __lp = Path.Combine(DataDir, "library.json"); if (File.Exists(__lp)) _web.CoreWebView2.PostWebMessageAsJson(File.ReadAllText(__lp)); break; }
            case "toggleFullscreen": ToggleFullscreen(); break;
            case "exitApp": BeginInvoke(new Action(Close)); break;
            case "openUrl": OpenUrl(Str(root, "url")); break;
        }
    }

    void PickFolder()
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = T("Выберите папку с музыкой", "Choose a music folder")
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        AddSource("dir", dlg.SelectedPath);
        Scan();
    }

    void PickFiles()
    {
        using var dlg = new OpenFileDialog
        {
            Multiselect = true,
            Filter = T("Аудио|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|Все файлы|*.*",
                       "Audio|*.mp3;*.flac;*.wav;*.ogg;*.opus;*.m4a;*.aac|All files|*.*")
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        foreach (var f in dlg.FileNames) AddSource("file", f);
        Scan();
    }

    void PickCover(string key)
    {
        using var dlg = new OpenFileDialog
        {
            Filter = T("Изображения|*.jpg;*.jpeg;*.png;*.bmp", "Images|*.jpg;*.jpeg;*.png;*.bmp")
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        var (url, color) = SaveCover(File.ReadAllBytes(dlg.FileName));
        Post(new { type = "cover", key, url, color });
    }

    // ---------- Волна (считается по файлу) ----------
    static float[]? PeaksCached(string path)
    {
        var fi = new FileInfo(path);
        var key = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(path + "|" + fi.Length + "|" + fi.LastWriteTimeUtc.Ticks)))[..24];
        var dir = Path.Combine(DataDir, "peaks");
        Directory.CreateDirectory(dir);
        var file = Path.Combine(dir, key + ".bin");
        if (File.Exists(file))
        {
            var bytes = File.ReadAllBytes(file);
            if (bytes.Length == 160 * 4)
            {
                var arr = new float[160];
                Buffer.BlockCopy(bytes, 0, arr, 0, bytes.Length);
                return arr;
            }
        }
        var peaks = Waveform.Compute(path, 160);
        if (peaks != null)
        {
            var outBytes = new byte[peaks.Length * 4];
            Buffer.BlockCopy(peaks, 0, outBytes, 0, outBytes.Length);
            File.WriteAllBytes(file, outBytes);
        }
        return peaks;
    }
    // Текст песни из тегов файла
    void GetLyrics(string path)
    {
        Task.Run(() =>
        {
            string text = "";
            try
            {
                using var f = TagLib.File.Create(path);
                text = f.Tag.Lyrics ?? "";
            }
            catch { }
            var msg = new { type = "lyrics", path, text };
            BeginInvoke(new Action(() => Post(msg)));
        });
    }
    // Последний релиз на GitHub: тег и ссылка на страницу релиза
    async void CheckUpdate()
    {
        string? tag = null;
        string? url = null;
        try
        {
            using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("SWIFIG");
            http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            var body = await http.GetStringAsync("https://api.github.com/repos/SWIPER4IK/swifig/releases?per_page=5");
            using var doc = System.Text.Json.JsonDocument.Parse(body);
            foreach (var rel in doc.RootElement.EnumerateArray())
            {
                if (rel.TryGetProperty("draft", out var dr) && dr.GetBoolean()) continue;
                tag = rel.GetProperty("tag_name").GetString();
                url = rel.GetProperty("html_url").GetString();
                break;
            }
        }
        catch { }
        Post(new { type = "updateInfo", tag, url });
    }
    // Журнал этапов запуска: %APPDATA%\SWIFIG\startup.log
    void DiagLog(string text) { }
    // Отправляет JSON в страницу; библиотеку дополнительно сохраняет в library.json
    void PostRaw(string json)
    {
        _web.CoreWebView2.PostWebMessageAsJson(json);
        if (json.Contains("\"type\":\"library\"")) { try { File.WriteAllText(Path.Combine(DataDir, "library.json"), json); } catch { } }
    }
    // Освобождает WebView2 при закрытии, чтобы процессы не держали папку профиля
    void ShutdownWeb()
    {
        try { _mini?.Dispose(); } catch { }
        try { _web.Dispose(); } catch { }
        
    }
    void GetPeaks(string path)
    {
        Task.Run(() =>
        {
            float[]? peaks = null;
            try { peaks = PeaksCached(path); } catch { }
            var msg = new { type = "peaks", path, peaks };
            BeginInvoke(new Action(() => Post(msg)));
        });
    }

    // ---------- Полноэкранный режим ----------
    void OpenUrl(string url)
    {
        if (!url.StartsWith("https://swipr.framer.media", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("https://github.com/SWIPER4IK/swifig", StringComparison.OrdinalIgnoreCase)) return;
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
    }
    void ToggleMini()
    {
        if (_mini == null)
        {
            _mini = new MiniPlayer(
                _web.CoreWebView2.Environment,
                ExtractWeb(),
                CoversDir,
                raw => _web.CoreWebView2.PostWebMessageAsJson(raw),
                () => BeginInvoke(new Action(() =>
                {
                    if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                    Activate();
                })));
        }
        if (_mini.Visible) _mini.Hide(); else _mini.Show();
    }
    void ToggleFullscreen()
    {
        if (!_fullscreen)
        {
            _prevBorder = FormBorderStyle;
            _prevState = WindowState;
            _prevBounds = Bounds;
            WindowState = FormWindowState.Normal;
            FormBorderStyle = FormBorderStyle.None;
            Bounds = Screen.FromControl(this).Bounds;
            _fullscreen = true;
        }
        else
        {
            FormBorderStyle = _prevBorder;
            WindowState = FormWindowState.Normal;
            Bounds = _prevBounds;
            if (_prevState == FormWindowState.Maximized) WindowState = FormWindowState.Maximized;
            _fullscreen = false;
        }
        Post(new { type = "fullscreen", on = _fullscreen });
    }
}

internal sealed class LimitStream : Stream
{
    readonly Stream _inner;
    long _left;
    public LimitStream(Stream inner, long length) { _inner = inner; _left = length; }
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count)
    {
        if (_left <= 0) return 0;
        int n = _inner.Read(buffer, offset, (int)Math.Min(count, _left));
        _left -= n;
        return n;
    }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    protected override void Dispose(bool disposing) { if (disposing) _inner.Dispose(); base.Dispose(disposing); }
}
internal static class Waveform
{
    public static float[]? Compute(string path, int bins)
    {
        MediaFoundationApi.Startup();
        using var reader = new MediaFoundationReader(path);
        var fmt = reader.WaveFormat;
        if (fmt.Encoding != WaveFormatEncoding.Pcm || fmt.BitsPerSample != 16) return null;
        long total = reader.Length;
        if (total <= 0) return null;

        var peaks = new float[bins];
        var buffer = new byte[1 << 16];
        long pos = 0;
        int n;
        while ((n = reader.Read(buffer, 0, buffer.Length)) > 0)
        {
            for (int i = 0; i + 1 < n; i += 2)
            {
                int sample = (short)(buffer[i] | (buffer[i + 1] << 8));
                float v = Math.Abs(sample) / 32768f;
                int bin = (int)Math.Min(bins - 1, (pos + i) * bins / total);
                if (v > peaks[bin]) peaks[bin] = v;
            }
            pos += n;
        }

        float max = peaks.Max();
        if (max <= 0) return null;
        for (int i = 0; i < bins; i++) peaks[i] = Math.Max(0.08f, peaks[i] / max);
        return peaks;
    }
}




























