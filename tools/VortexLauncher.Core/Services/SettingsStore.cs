using System.Text;
using System.Text.Json;
using VortexLauncher.Core.Models;

namespace VortexLauncher.Core.Services;

public sealed class SettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static readonly UTF8Encoding Utf8NoBom = new(false);

    public string SettingsPath { get; }

    public SettingsStore(string? customPath = null)
    {
        if (!string.IsNullOrWhiteSpace(customPath))
        {
            SettingsPath = customPath;
        }
        else
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "VortexLauncher");
            SettingsPath = Path.Combine(dir, "settings.json");
        }
    }

    public LauncherSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new LauncherSettings();

            var json = File.ReadAllText(SettingsPath, Encoding.UTF8);
            var parsed = JsonSerializer.Deserialize<LauncherSettings>(json, JsonOptions);
            if (parsed is null) return new LauncherSettings();

            var lang = parsed.Language is "en" ? "en" : "es";
            var theme = parsed.Theme is "light" ? "light" : "dark";
            return parsed with { Language = lang, Theme = theme };
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return new LauncherSettings();
        }
    }

    public LauncherResult<LauncherSettings> Save(LauncherSettings settings)
    {
        try
        {
            var dir = Path.GetDirectoryName(SettingsPath);
            if (!string.IsNullOrWhiteSpace(dir))
            {
                Directory.CreateDirectory(dir);
            }
            var sanitized = settings with
            {
                Language = settings.Language is "en" ? "en" : "es",
                Theme = settings.Theme is "light" ? "light" : "dark"
            };
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(sanitized, JsonOptions), Utf8NoBom);
            return LauncherResult<LauncherSettings>.Ok(sanitized);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return LauncherResult<LauncherSettings>.Fail($"No se pudieron guardar preferencias: {ex.Message}");
        }
    }
}
