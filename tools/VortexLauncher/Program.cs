using VortexLauncher.Core.Services;

namespace VortexLauncher;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        var smokeTest = args.Any(a => a.Equals("--smoke-test", StringComparison.OrdinalIgnoreCase));
        if (smokeTest)
        {
            return RunSmokeTest();
        }

        try
        {
            using var form = new MainForm();
            Application.Run(form);
            return 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"No se pudo iniciar Vortex Launcher:\n\n{ex.Message}",
                "Vortex ERP Launcher",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return 1;
        }
    }

    private static int RunSmokeTest()
    {
        var asm = typeof(Program).Assembly;
        var requiredAssets = new[]
        {
            "wwwroot.index.html",
            "wwwroot.styles.css",
            "wwwroot.i18n.js",
            "wwwroot.renderers.js",
            "wwwroot.quickSetup.js",
            "wwwroot.app.js",
            "wwwroot.icon.svg"
        };

        var names = asm.GetManifestResourceNames().ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var req in requiredAssets)
        {
            if (!names.Contains(req))
            {
                Console.Error.WriteLine($"MISSING_ASSET={req}");
                return 2;
            }
        }

        var wv = MainForm.GetInstalledWebView2Version();
        var repo = RepoLocator.FindRepoRoot(AppContext.BaseDirectory, Environment.CurrentDirectory);
        var tools = EnvironmentScanner.ScanToolsAsync(repo ?? string.Empty, wv).GetAwaiter().GetResult();

        using var form = new MainForm(headlessCheck: true);
        Console.WriteLine($"VORTEX_LAUNCHER_SMOKE_OK Assets={requiredAssets.Length} Tools={tools.Count} WebView2={wv ?? "none"} RepoValid={repo is not null}");
        return 0;
    }
}
