using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace Vortex.Infrastructure.Secrets;

public class OpenBaoOptions
{
    public string Address { get; set; } = "http://localhost:8200";
    public string MountPoint { get; set; } = "vortex";
    public string SecretPath { get; set; } = "api/secrets";
    public string? RoleId { get; set; }
    public string? SecretId { get; set; }
    public string? Token { get; set; }
    public bool Enabled { get; set; }
    public bool IsProduction { get; set; }
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(5);
}

public class OpenBaoConfigurationSource : IConfigurationSource
{
    public OpenBaoOptions Options { get; } = new();

    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new OpenBaoConfigurationProvider(Options);
    }
}

public class OpenBaoConfigurationProvider : ConfigurationProvider
{
    private readonly OpenBaoOptions _options;
    private static readonly HttpClient HttpClient = new();

    public OpenBaoConfigurationProvider(OpenBaoOptions options)
    {
        _options = options;
    }

    public override void Load()
    {
        var providerSetting = Environment.GetEnvironmentVariable("Secrets__Provider")
                              ?? Environment.GetEnvironmentVariable("Secrets:Provider");

        // Solo intentar cargar si está explícitamente configurado como OpenBao
        if (!_options.Enabled && !string.Equals(providerSetting, "OpenBao", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var address = Environment.GetEnvironmentVariable("OPENBAO_ADDR") ?? _options.Address;
        var mountPoint = Environment.GetEnvironmentVariable("OPENBAO_MOUNT") ?? _options.MountPoint;
        var secretPath = Environment.GetEnvironmentVariable("OPENBAO_SECRET_PATH") ?? _options.SecretPath;
        var token = ResolveToken(address);

        if (string.IsNullOrWhiteSpace(token))
        {
            if (_options.IsProduction)
            {
                throw new InvalidOperationException("Zero Trust: OpenBao authentication failed. RoleId/SecretId or Token is required in Production.");
            }
            return;
        }

        try
        {
            using var cts = new System.Threading.CancellationTokenSource(_options.Timeout);
            var requestUrl = $"{address.TrimEnd('/')}/v1/{mountPoint.Trim('/')}/data/{secretPath.TrimStart('/')}";
            using var req = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            req.Headers.Add("X-Vault-Token", token);

            using var response = HttpClient.Send(req, cts.Token);
            if (!response.IsSuccessStatusCode)
            {
                if (_options.IsProduction)
                {
                    throw new InvalidOperationException($"Zero Trust: Failed to fetch secrets from OpenBao at {requestUrl}. Status: {response.StatusCode}");
                }
                return;
            }

            using var stream = response.Content.ReadAsStream(cts.Token);
            using var doc = JsonDocument.Parse(stream);
            
            // KV v2 format: data.data.{key}
            if (doc.RootElement.TryGetProperty("data", out var dataWrapper) &&
                dataWrapper.TryGetProperty("data", out var secretData))
            {
                foreach (var prop in secretData.EnumerateObject())
                {
                    var mappedKey = MapOpenBaoKeyToConfigKey(prop.Name);
                    var value = prop.Value.GetString() ?? prop.Value.ToString();
                    Data[mappedKey] = value;
                }

                if (Data.TryGetValue("Valkey:ConnectionString", out var valkeyConn) && !Data.ContainsKey("Cache:ConnectionString"))
                {
                    Data["Cache:ConnectionString"] = valkeyConn;
                }
                else if (Data.TryGetValue("Cache:ConnectionString", out var cacheConn) && !Data.ContainsKey("Valkey:ConnectionString"))
                {
                    Data["Valkey:ConnectionString"] = cacheConn;
                }
            }
        }
        catch (Exception ex) when (!_options.IsProduction)
        {
            // En desarrollo, fallo de conexión a OpenBao no bloquea el arranque
            Console.WriteLine($"[WARN] OpenBao secrets provider warning: {ex.Message}");
        }
    }

    private string? ResolveToken(string address)
    {
        // 1. Token explícito en entorno
        var envToken = Environment.GetEnvironmentVariable("OPENBAO_TOKEN")
                       ?? Environment.GetEnvironmentVariable("BAO_TOKEN")
                       ?? _options.Token;
        if (!string.IsNullOrWhiteSpace(envToken))
        {
            return envToken;
        }

        // 2. AppRole desde variables de entorno
        var roleId = Environment.GetEnvironmentVariable("OPENBAO_ROLE_ID") ?? _options.RoleId;
        var secretId = Environment.GetEnvironmentVariable("OPENBAO_SECRET_ID") ?? _options.SecretId;

        // 3. Fallback a archivo approle.json generado por script bootstrap
        if (string.IsNullOrWhiteSpace(roleId) || string.IsNullOrWhiteSpace(secretId))
        {
            var approleFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "infra", "openbao", ".secrets", "approle.json");
            if (!File.Exists(approleFile))
            {
                // Buscar subiendo directorios
                var currentDir = new DirectoryInfo(Directory.GetCurrentDirectory());
                for (int i = 0; i < 5 && currentDir != null; i++)
                {
                    var candidate = Path.Combine(currentDir.FullName, "infra", "openbao", ".secrets", "approle.json");
                    if (File.Exists(candidate))
                    {
                        approleFile = candidate;
                        break;
                    }
                    currentDir = currentDir.Parent;
                }
            }

            if (File.Exists(approleFile))
            {
                try
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(approleFile));
                    if (doc.RootElement.TryGetProperty("role_id", out var r) &&
                        doc.RootElement.TryGetProperty("secret_id", out var s))
                    {
                        roleId = r.GetString();
                        secretId = s.GetString();
                    }
                }
                catch (Exception ex) when (ex is IOException or JsonException)
                {
                    System.Diagnostics.Trace.TraceWarning(ex.Message);
                }
            }
        }

        if (string.IsNullOrWhiteSpace(roleId) || string.IsNullOrWhiteSpace(secretId))
        {
            return null;
        }

        // Autenticar con AppRole
        try
        {
            using var cts = new System.Threading.CancellationTokenSource(_options.Timeout);
            var loginUrl = $"{address.TrimEnd('/')}/v1/auth/approle/login";
            var payload = JsonSerializer.Serialize(new { role_id = roleId, secret_id = secretId });
            using var content = new StringContent(payload, Encoding.UTF8, "application/json");

            using var response = HttpClient.PostAsync(loginUrl, content, cts.Token).GetAwaiter().GetResult();
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            using var stream = response.Content.ReadAsStream(cts.Token);
            using var doc = JsonDocument.Parse(stream);
            if (doc.RootElement.TryGetProperty("auth", out var auth) &&
                auth.TryGetProperty("client_token", out var tokenProp))
            {
                return tokenProp.GetString();
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            System.Diagnostics.Trace.TraceWarning(ex.Message);
        }

        return null;
    }

    internal static string MapOpenBaoKeyToConfigKey(string key)
    {
        return key.Trim().ToLowerInvariant() switch
        {
            "jwt_signing_key" or "jwt:signingkey" or "jwtsigningkey" => "Jwt:SigningKey",
            "seed_default_password" or "seed:defaultpassword" or "seeddefaultpassword" => "Seed:DefaultPassword",
            "database_connection_string" or "database:connectionstring" => "Database:ConnectionString",
            "cache_connection_string" or "cache:connectionstring" => "Cache:ConnectionString",
            "valkey_connection_string" or "valkey:connectionstring" => "Valkey:ConnectionString",
            "rabbitmq_host" or "rabbitmq:host" => "RabbitMQ:Host",
            "rabbitmq_port" or "rabbitmq:port" => "RabbitMQ:Port",
            "rabbitmq_username" or "rabbitmq_user" or "rabbitmq:username" => "RabbitMQ:Username",
            "rabbitmq_password" or "rabbitmq_pass" or "rabbitmq:password" => "RabbitMQ:Password",
            "rabbitmq_virtualhost" or "rabbitmq_vhost" or "rabbitmq:virtualhost" => "RabbitMQ:VirtualHost",
            "email_provider" or "email:provider" => "Email:Provider",
            "email_host" or "smtp_host" or "email:host" or "email:smtp:host" => "Email:Host",
            "email_port" or "smtp_port" or "email:port" or "email:smtp:port" => "Email:Port",
            "email_username" or "smtp_user" or "email:username" or "email:smtp:username" => "Email:Username",
            "email_password" or "smtp_password" or "email:password" or "email:smtp:password" => "Email:Password",
            "email_from_address" or "smtp_from" or "email:fromaddress" => "Email:FromAddress",
            "email_from_name" or "email:fromname" => "Email:FromName",
            "email_enable_ssl" or "email_use_ssl" or "email:enablessl" or "email:usessl" => "Email:EnableSsl",
            "objectstorage_provider" or "objectstorage:provider" => "ObjectStorage:Provider",
            "objectstorage_serviceurl" or "s3_endpoint" or "seaweedfs_s3_endpoint" or "objectstorage:serviceurl" => "ObjectStorage:ServiceUrl",
            "seaweedfs_access_key" or "s3_access_key" or "objectstorage_accesskey" or "objectstorage:accesskey" => "ObjectStorage:AccessKey",
            "seaweedfs_secret_key" or "s3_secret_key" or "objectstorage_secretkey" or "objectstorage:secretkey" => "ObjectStorage:SecretKey",
            "pac_provider" or "pac:provider" => "Pac:Provider",
            "pac_environment" or "pac:environment" => "Pac:Environment",
            "pac_baseurl" or "pac:baseurl" => "Pac:BaseUrl",
            "pac_apikey" or "pac:apikey" => "Pac:ApiKey",
            "pac_username" or "pac:username" => "Pac:Username",
            "pac_password" or "pac:password" => "Pac:Password",
            "pac_csd_cer_base64" or "pac:csdcerbase64" => "Pac:CsdCerBase64",
            "pac_csd_key_base64" or "pac:csdkeybase64" => "Pac:CsdKeyBase64",
            "pac_csd_password" or "pac:csdpassword" => "Pac:CsdPassword",
            "copilot_active_provider" or "copilot:activeprovider" => "Copilot:ActiveProvider",
            "copilot_force_global_provider" or "copilot:forceglobalprovider" => "Copilot:ForceGlobalProvider",
            "copilot_openai_apikey" or "copilot:providers:openai:apikey" => "Copilot:Providers:OPENAI:ApiKey",
            "copilot_openai_compatible_apikey" or "copilot:providers:openai_compatible:apikey" => "Copilot:Providers:OPENAI_COMPATIBLE:ApiKey",
            "copilot_azure_openai_apikey" or "copilot:providers:azure_openai:apikey" => "Copilot:Providers:AZURE_OPENAI:ApiKey",
            "copilot_anthropic_apikey" or "copilot:providers:anthropic:apikey" => "Copilot:Providers:ANTHROPIC:ApiKey",
            "copilot_gemini_apikey" or "copilot:providers:gemini:apikey" => "Copilot:Providers:GEMINI:ApiKey",
            _ => key.Replace("__", ":")
        };
    }
}

public static class OpenBaoConfigurationExtensions
{
    public static IConfigurationBuilder AddOpenBao(this IConfigurationBuilder builder, Action<OpenBaoOptions>? configure = null)
    {
        var source = new OpenBaoConfigurationSource();
        configure?.Invoke(source.Options);
        return builder.Add(source);
    }
}
