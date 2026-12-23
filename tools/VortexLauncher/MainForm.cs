using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using VortexLauncher.Core.Services;

namespace VortexLauncher;

internal sealed class MainForm : Form
{
    private const string VirtualOrigin = "https://vortex.launcher";
    private const int DwmUseImmersiveDarkMode = 20;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static readonly Dictionary<string, string> MimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".html"] = "text/html; charset=utf-8",
        [".css"] = "text/css; charset=utf-8",
        [".js"] = "application/javascript; charset=utf-8",
        [".svg"] = "image/svg+xml",
        [".png"] = "image/png",
        [".json"] = "application/json; charset=utf-8"
    };

    private readonly WebView2 _webView = new() { Dock = DockStyle.Fill };
    private readonly SettingsStore _settingsStore = new();
    private readonly WebBridge _bridge;
    private readonly bool _headlessCheck;
    private bool _closingCleanupDone;

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int attrValue, int attrSize);

    public MainForm(bool headlessCheck = false)
    {
        _headlessCheck = headlessCheck;
        var settings = _settingsStore.Load();

        Text = "Vortex ERP — Launcher";
        Width = 1140;
        Height = 760;
        MinimumSize = new Size(940, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = settings.Theme == "light" ? Color.FromArgb(237, 241, 242) : Color.FromArgb(14, 17, 20);
        ApplyNativeTitlebarTheme(settings.Theme == "dark");

        _bridge = new WebBridge(
            _settingsStore,
            PostEvent,
            BrowseForFolderOnUiThread,
            CopyTextOnUiThread,
            ApplyThemeOnUiThread);

        if (!_headlessCheck)
        {
            Controls.Add(_webView);
            Load += async (_, _) => await InitializeWebViewAsync();
            FormClosing += OnMainFormClosing;
        }
    }

    public static string? GetInstalledWebView2Version()
    {
        try
        {
            var version = CoreWebView2Environment.GetAvailableBrowserVersionString();
            return string.IsNullOrWhiteSpace(version) ? null : version;
        }
        catch (Exception ex) when (ex is WebView2RuntimeNotFoundException or COMException or DllNotFoundException)
        {
            return null;
        }
    }

    private async Task InitializeWebViewAsync()
    {
        try
        {
            var userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "VortexLauncher",
                "WebView2");
            Directory.CreateDirectory(userDataFolder);

            var env = await CoreWebView2Environment.CreateAsync(userDataFolder: userDataFolder);
            await _webView.EnsureCoreWebView2Async(env);

            var core = _webView.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = false;

            core.AddWebResourceRequestedFilter($"{VirtualOrigin}/*", CoreWebView2WebResourceContext.All);
            core.WebResourceRequested += OnWebResourceRequested;
            core.WebMessageReceived += OnWebMessageReceived;
            core.NavigationStarting += (_, e) =>
            {
                if (!e.Uri.StartsWith(VirtualOrigin, StringComparison.OrdinalIgnoreCase))
                {
                    e.Cancel = true;
                }
            };

            core.Navigate($"{VirtualOrigin}/index.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"No se pudo inicializar WebView2 Runtime.\nInstala Microsoft Edge WebView2 o usa VortexLauncher.cmd.\n\nDetalle: {ex.Message}",
                "Vortex ERP Launcher",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            Close();
        }
    }

    private void OnWebResourceRequested(object? sender, CoreWebView2WebResourceRequestedEventArgs e)
    {
        if (_webView.CoreWebView2 is null) return;
        var uri = new Uri(e.Request.Uri);
        var rel = uri.AbsolutePath.TrimStart('/');
        if (string.IsNullOrEmpty(rel)) rel = "index.html";
        var resName = "wwwroot." + rel.Replace('/', '.').Replace('\\', '.');

        var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resName);
        if (stream is null)
        {
            e.Response = _webView.CoreWebView2.Environment.CreateWebResourceResponse(
                Stream.Null, 404, "Not Found", "Content-Type: text/plain");
            return;
        }

        var ext = Path.GetExtension(rel);
        var mime = MimeTypes.TryGetValue(ext, out var found) ? found : "application/octet-stream";
        var headers = $"Content-Type: {mime}\r\nCache-Control: no-store\r\n" +
                      "Content-Security-Policy: default-src 'self' https://vortex.launcher; style-src 'self' 'unsafe-inline'; script-src 'self'; img-src 'self' data:;";
        e.Response = _webView.CoreWebView2.Environment.CreateWebResourceResponse(stream, 200, "OK", headers);
    }

    private async void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        var raw = e.TryGetWebMessageAsString();
        if (string.IsNullOrWhiteSpace(raw)) return;

        var response = await _bridge.HandleAsync(raw);
        var json = JsonSerializer.Serialize(new { type = "response", payload = response }, JsonOptions);
        PostRawJson(json);
    }

    private void PostEvent(string eventName, object payload)
    {
        var json = JsonSerializer.Serialize(new { type = "event", name = eventName, payload }, JsonOptions);
        PostRawJson(json);
    }

    private void PostRawJson(string json)
    {
        if (IsDisposed || !IsHandleCreated) return;
        if (InvokeRequired)
        {
            BeginInvoke(() => PostRawJson(json));
            return;
        }
        _webView.CoreWebView2?.PostWebMessageAsJson(json);
    }

    private string? BrowseForFolderOnUiThread(string? initialPath)
    {
        string? picked = null;
        void Open()
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Selecciona la carpeta raíz de Vortex ERP (donde está Vortex.sln)",
                UseDescriptionForTitle = true,
                SelectedPath = !string.IsNullOrWhiteSpace(initialPath) && Directory.Exists(initialPath)
                    ? initialPath
                    : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                picked = dlg.SelectedPath;
            }
        }
        if (InvokeRequired) Invoke(Open);
        else Open();
        return picked;
    }

    private void CopyTextOnUiThread(string text)
    {
        void Copy()
        {
            if (!string.IsNullOrEmpty(text)) Clipboard.SetText(text);
        }
        if (InvokeRequired) Invoke(Copy);
        else Copy();
    }

    private void ApplyThemeOnUiThread(string theme)
    {
        void Apply()
        {
            var isDark = theme != "light";
            BackColor = isDark ? Color.FromArgb(14, 17, 20) : Color.FromArgb(237, 241, 242);
            ApplyNativeTitlebarTheme(isDark);
        }
        if (InvokeRequired) BeginInvoke(Apply);
        else Apply();
    }

    private void ApplyNativeTitlebarTheme(bool isDark)
    {
        try
        {
            if (!IsHandleCreated) CreateHandle();
            var value = isDark ? 1 : 0;
            _ = DwmSetWindowAttribute(Handle, DwmUseImmersiveDarkMode, ref value, sizeof(int));
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Older Windows without dark titlebar DWM attribute
        }
    }

    private async void OnMainFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_closingCleanupDone) return;
        var rt = _bridge.Orchestrator.GetState();
        if (rt.ApiManaged || rt.FrontendManaged || rt.LocalPgManaged || rt.DockerManaged)
        {
            e.Cancel = true;
            _closingCleanupDone = true;
            await _bridge.Orchestrator.StopAllAsync();
            Close();
        }
    }
}
