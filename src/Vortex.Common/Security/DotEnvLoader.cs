using System;
using System.IO;

namespace Vortex.Common.Security;

/// <summary>
/// Carga variables de entorno locales desde archivos .env para desarrollo seguro (Zero Trust).
/// Evita la necesidad de credenciales hardcodeadas en archivos rastreados por git.
/// </summary>
public static class DotEnvLoader
{
    private static bool _loaded;
    private static readonly object Lock = new();

    public static int Load(string? explicitPath = null)
    {
        lock (Lock)
        {
            if (_loaded && explicitPath == null)
            {
                return 0;
            }

            var envPath = explicitPath ?? FindEnvFile();
            if (string.IsNullOrWhiteSpace(envPath) || !File.Exists(envPath))
            {
                _loaded = true;
                return 0;
            }

            int count = 0;
            try
            {
                var lines = File.ReadAllLines(envPath);
                foreach (var rawLine in lines)
                {
                    var line = rawLine.Trim();
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
                    {
                        continue;
                    }

                    var equalsIndex = line.IndexOf('=');
                    if (equalsIndex <= 0)
                    {
                        continue;
                    }

                    var key = line[..equalsIndex].Trim();
                    var value = line[(equalsIndex + 1)..].Trim();

                    // Eliminar comillas envolventes si existen
                    if (value.Length >= 2 &&
                        ((value.StartsWith('"') && value.EndsWith('"')) ||
                         (value.StartsWith('\'') && value.EndsWith('\''))))
                    {
                        value = value[1..^1];
                    }

                    // Establecer variable de entorno solo si ni la clave ni sus alias canónicos fueron fijados previamente
                    if (!HasCanonicalOverride(key))
                    {
                        Environment.SetEnvironmentVariable(key, value);
                        count++;
                    }

                    // Mapeos canónicos para soporte dual de ASP.NET Core
                    MapConfigurationAlias(key, value);
                }
            }
            catch (IOException ex)
            {
                System.Diagnostics.Trace.TraceWarning(ex.Message);
            }

            _loaded = true;
            return count;
        }
    }

    private static bool HasCanonicalOverride(string key)
    {
        if (Environment.GetEnvironmentVariable(key) != null)
            return true;

        return key switch
        {
            "JWT_SIGNING_KEY" => AnyEnvSet("Jwt:SigningKey", "Jwt__SigningKey"),
            "SEED_DEFAULT_PASSWORD" => AnyEnvSet("Seed:DefaultPassword", "Seed__DefaultPassword"),
            "DATABASE_CONNECTION_STRING" => AnyEnvSet("Database:ConnectionString", "Database__ConnectionString", "ConnectionStrings__DefaultConnection", "ConnectionStrings:DefaultConnection"),
            "VALKEY_CONNECTION_STRING" => AnyEnvSet("Valkey:ConnectionString", "Valkey__ConnectionString"),
            "RABBITMQ_HOST" => AnyEnvSet("RabbitMQ:Host", "RabbitMQ__Host"),
            _ => false
        };
    }

    private static void MapConfigurationAlias(string key, string value)
    {
        switch (key)
        {
            case "JWT_SIGNING_KEY":
                if (!AnyEnvSet("Jwt:SigningKey", "Jwt__SigningKey"))
                {
                    Environment.SetEnvironmentVariable("Jwt__SigningKey", value);
                }
                break;
            case "SEED_DEFAULT_PASSWORD":
                if (!AnyEnvSet("Seed:DefaultPassword", "Seed__DefaultPassword"))
                {
                    Environment.SetEnvironmentVariable("Seed__DefaultPassword", value);
                }
                break;
            case "DATABASE_CONNECTION_STRING":
                if (!AnyEnvSet("Database:ConnectionString", "Database__ConnectionString", "ConnectionStrings__DefaultConnection", "ConnectionStrings:DefaultConnection"))
                {
                    Environment.SetEnvironmentVariable("Database__ConnectionString", value);
                    Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", value);
                }
                break;
            case "VALKEY_CONNECTION_STRING":
                if (!AnyEnvSet("Valkey:ConnectionString", "Valkey__ConnectionString"))
                {
                    Environment.SetEnvironmentVariable("Valkey__ConnectionString", value);
                }
                break;
            case "RABBITMQ_HOST":
                if (!AnyEnvSet("RabbitMQ:Host", "RabbitMQ__Host"))
                {
                    Environment.SetEnvironmentVariable("RabbitMQ__Host", value);
                }
                break;
        }
    }

    private static bool AnyEnvSet(params string[] keys)
    {
        foreach (var k in keys)
        {
            if (Environment.GetEnvironmentVariable(k) != null)
                return true;
        }
        return false;
    }

    private static string? FindEnvFile()
    {
        var currentDir = new DirectoryInfo(Directory.GetCurrentDirectory());
        for (int i = 0; i < 6 && currentDir != null; i++)
        {
            var candidate = Path.Combine(currentDir.FullName, ".env");
            if (File.Exists(candidate))
            {
                return candidate;
            }
            currentDir = currentDir.Parent;
        }

        // Buscar también en AppDomain BaseDirectory
        var baseDir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
        for (int i = 0; i < 6 && baseDir != null; i++)
        {
            var candidate = Path.Combine(baseDir.FullName, ".env");
            if (File.Exists(candidate))
            {
                return candidate;
            }
            baseDir = baseDir.Parent;
        }

        return null;
    }
}
