using System.Security.Cryptography;
using System.Text;
using VortexLauncher.Core.Models;

namespace VortexLauncher.Core.Services;

public static class EnvFileService
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    public static string GenerateBase64Secret(int byteLength = 48)
    {
        var buffer = new byte[byteLength];
        RandomNumberGenerator.Fill(buffer);
        return Convert.ToBase64String(buffer);
    }

    public static string GenerateAlphaNumericSecret(int byteLength = 24)
    {
        var raw = GenerateBase64Secret(byteLength);
        var clean = new string(raw.Where(char.IsLetterOrDigit).ToArray());
        return clean.Length >= 16 ? clean : clean + GenerateAlphaNumericSecret(byteLength);
    }

    public static string GenerateSeedPassword()
    {
        var core = GenerateAlphaNumericSecret(18);
        return string.Concat(core.AsSpan(0, 12), "!9aZ");
    }

    public static LauncherResult<EnvFileResult> EnsureEnvFile(string repoRoot, string? requestedSeedPassword = null, bool forceOverwrite = false)
    {
        var envPath = Path.Combine(repoRoot, ".env");
        var examplePath = Path.Combine(repoRoot, ".env.example");

        if (File.Exists(envPath) && !forceOverwrite)
        {
            return LauncherResult<EnvFileResult>.Ok(new EnvFileResult(
                Created: false,
                Path: envPath,
                GeneratedSeedPassword: string.Empty,
                MessageEs: "Archivo .env existente conservado.",
                MessageEn: "Existing .env file preserved."
            ));
        }

        if (!File.Exists(examplePath))
        {
            return LauncherResult<EnvFileResult>.Fail("No se encontró .env.example en la raíz del proyecto.");
        }

        var jwtKey = GenerateBase64Secret(64);
        var pgPass = GenerateAlphaNumericSecret(24);
        var valkeyPass = GenerateAlphaNumericSecret(24);
        var rabbitPass = GenerateAlphaNumericSecret(24);
        var grafanaPass = GenerateAlphaNumericSecret(24);
        var seaweedSecret = GenerateAlphaNumericSecret(24);
        var openBaoRoot = GenerateAlphaNumericSecret(24);

        var generatedPw = string.Empty;
        var effectiveSeedPw = requestedSeedPassword?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(effectiveSeedPw))
        {
            effectiveSeedPw = GenerateSeedPassword();
            generatedPw = effectiveSeedPw;
        }

        var overrides = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["SEED_DEMO_DATA"] = "true",
            ["JWT_SIGNING_KEY"] = jwtKey,
            ["SEED_DEFAULT_PASSWORD"] = effectiveSeedPw,
            ["POSTGRES_PASSWORD"] = pgPass,
            ["DATABASE_CONNECTION_STRING"] = $"Host=localhost;Port=5432;Database=vortex_db;Username=vortex_user;Password={pgPass};Include Error Detail=true;",
            ["VALKEY_PASSWORD"] = valkeyPass,
            ["VALKEY_CONNECTION_STRING"] = $"localhost:6379,password={valkeyPass},abortConnect=false",
            ["RABBITMQ_DEFAULT_PASS"] = rabbitPass,
            ["SEAWEEDFS_S3_SECRET_KEY"] = seaweedSecret,
            ["OPENBAO_DEV_ROOT_TOKEN_ID"] = openBaoRoot,
            ["GRAFANA_ADMIN_PASSWORD"] = grafanaPass,
            ["Cors__AllowedOrigins__0"] = "http://localhost:3000",
            ["Cors__AllowedOrigins__1"] = "http://127.0.0.1:3000"
        };

        var rawLines = File.ReadAllLines(examplePath, Encoding.UTF8);
        var output = new List<string>(rawLines.Length + overrides.Count);
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var line in rawLines)
        {
            var trimmed = line.Trim();
            if (trimmed.Length > 0 && !trimmed.StartsWith('#'))
            {
                var eq = line.IndexOf('=');
                if (eq > 0)
                {
                    var key = line[..eq].Trim();
                    if (overrides.TryGetValue(key, out var replacement))
                    {
                        output.Add($"{key}={replacement}");
                        seen.Add(key);
                        continue;
                    }
                }
            }
            output.Add(line);
        }

        foreach (var (key, val) in overrides)
        {
            if (!seen.Contains(key))
            {
                output.Add($"{key}={val}");
            }
        }

        File.WriteAllText(envPath, string.Join(Environment.NewLine, output) + Environment.NewLine, Utf8NoBom);

        return LauncherResult<EnvFileResult>.Ok(new EnvFileResult(
            Created: true,
            Path: envPath,
            GeneratedSeedPassword: generatedPw,
            MessageEs: "Archivo .env creado con claves criptográficas aleatorias (UTF-8 sin BOM).",
            MessageEn: ".env file created with random cryptographic keys (UTF-8 without BOM)."
        ));
    }

    public static Dictionary<string, string> ReadDotEnv(string repoRoot)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var envPath = Path.Combine(repoRoot, ".env");
        if (!File.Exists(envPath)) return result;

        foreach (var raw in File.ReadAllLines(envPath, Encoding.UTF8))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var eq = line.IndexOf('=');
            if (eq <= 0) continue;

            var key = line[..eq].Trim();
            var value = line[(eq + 1)..].Trim();
            if (value.Length >= 2 &&
                ((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\'')))
            {
                value = value[1..^1];
            }
            result[key] = value;
        }

        return result;
    }

    public static string? ReadSeedPassword(string repoRoot)
    {
        var map = ReadDotEnv(repoRoot);
        return map.TryGetValue("SEED_DEFAULT_PASSWORD", out var value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : null;
    }
}
