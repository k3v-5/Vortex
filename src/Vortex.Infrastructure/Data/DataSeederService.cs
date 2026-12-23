using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private readonly VortexDbContext _context;
    private readonly ILogger<DataSeederService> _logger;
    private readonly IConfiguration _configuration;
    private readonly Vortex.Application.Features.ScreenControl.ITextEmbeddingProvider? _embeddingProvider;

    private static DateTime nowUtc => DateTime.UtcNow;

    public DataSeederService(
        VortexDbContext context,
        ILogger<DataSeederService>? logger = null,
        IConfiguration? configuration = null,
        Vortex.Application.Features.ScreenControl.ITextEmbeddingProvider? embeddingProvider = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<DataSeederService>.Instance;
        _configuration = configuration ?? BuildDefaultConfiguration();
        _embeddingProvider = embeddingProvider;
    }

    private static IConfiguration BuildDefaultConfiguration()
    {
        var dict = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        Vortex.Common.Security.DotEnvLoader.Load();
        var envVal = Environment.GetEnvironmentVariable("Seed__DefaultPassword")
                  ?? Environment.GetEnvironmentVariable("Seed:DefaultPassword")
                  ?? Environment.GetEnvironmentVariable("SEED_DEFAULT_PASSWORD");
        if (!string.IsNullOrWhiteSpace(envVal))
        {
            dict["Seed:DefaultPassword"] = envVal;
        }

        string[] candidateDirs =
        {
            AppContext.BaseDirectory,
            Directory.GetCurrentDirectory(),
            Path.Combine(Directory.GetCurrentDirectory(), "src/Vortex.Api"),
            Path.Combine(AppContext.BaseDirectory, "../../../../../src/Vortex.Api")
        };

        foreach (var dir in candidateDirs.Distinct())
        {
            if (!Directory.Exists(dir)) continue;

            string[] fileNames = { "appsettings.json", "appsettings.Development.json" };
            foreach (var fileName in fileNames)
            {
                var filePath = Path.Combine(dir, fileName);
                if (File.Exists(filePath))
                {
                    try
                    {
                        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(filePath));
                        if (doc.RootElement.TryGetProperty("Seed", out var seedProp) &&
                            seedProp.TryGetProperty("DefaultPassword", out var pwdProp))
                        {
                            var pwd = pwdProp.GetString();
                            if (!string.IsNullOrWhiteSpace(pwd))
                            {
                                dict["Seed:DefaultPassword"] = pwd;
                            }
                        }
                    }
                    catch (Exception ex) when (ex is IOException or System.Text.Json.JsonException)
                    {
                        System.Diagnostics.Trace.TraceWarning(ex.Message);
                    }
                }
            }
        }

        return new ConfigurationBuilder()
            .AddInMemoryCollection(dict)
            .Build();
    }

    private static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        const int iterations = 350_000;
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            32);
        return $"{Convert.ToBase64String(salt)}:{iterations}:{Convert.ToBase64String(hash)}";
    }

    public async Task SeedCoreAsync(CancellationToken cancellationToken = default)
    {
        await SeedStatusCatalogAsync(cancellationToken);
        await SeedTenantBusinessRulesAsync(cancellationToken);
        await SeedDynamicNavigationAndRbacAsync(cancellationToken);
        await SeedSupportCopilotSettingsAsync(cancellationToken);
        await SeedScreenControlCatalogAsync(cancellationToken);
        await ResyncMasterSequencesAsync(cancellationToken);
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedCoreAsync(cancellationToken);
        await SeedDemoDataAsync(cancellationToken);
    }

    public async Task SeedDemoDataAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Companies.AnyAsync(cancellationToken))
        {
            await ResyncMasterSequencesAsync(cancellationToken);
            _logger.LogInformation("La base de datos ya contiene datos. Omitiendo siembra de demostración.");
            return;
        }

        _logger.LogInformation("Iniciando siembra de datos de demostración...");

        await SeedDemoPart01Async(cancellationToken);
        await SeedDemoPart02Async(cancellationToken);
        await SeedDemoPart03Async(cancellationToken);
        await SeedDemoPart04Async(cancellationToken);
        await SeedDemoPart05Async(cancellationToken);
        await SeedDemoPart06Async(cancellationToken);
        await SeedDemoPart07Async(cancellationToken);
        await SeedDemoPart08Async(cancellationToken);
        await SeedDemoPart09Async(cancellationToken);
        await SeedDemoPart10Async(cancellationToken);
        await SeedDemoPart11Async(cancellationToken);
        await SeedDemoPart12Async(cancellationToken);
        await SeedDemoPart13Async(cancellationToken);
        await SeedDemoPart14Async(cancellationToken);
        await SeedDemoPart15Async(cancellationToken);
        await SeedDemoPart16Async(cancellationToken);
        await SeedDemoPart17Async(cancellationToken);
        await SeedDemoPart18Async(cancellationToken);
        await SeedDemoPart19Async(cancellationToken);
        await SeedDemoPart20Async(cancellationToken);
        await SeedDemoPart21Async(cancellationToken);
        await SeedDemoPart22Async(cancellationToken);
        await SeedDemoPart23Async(cancellationToken);
        await SeedDemoPart24Async(cancellationToken);
        await SeedDemoPart25Async(cancellationToken);
        await SeedDemoPart26Async(cancellationToken);
        await SeedDemoPart27Async(cancellationToken);
        await SeedDemoPart28Async(cancellationToken);
        await SeedDemoPart29Async(cancellationToken);
        await SeedDemoPart30Async(cancellationToken);
        await SeedDemoPart31Async(cancellationToken);
        await SeedDemoPart32Async(cancellationToken);
        await SeedDemoPart33Async(cancellationToken);
        await SeedDemoPart34Async(cancellationToken);
        await SeedDemoPart35Async(cancellationToken);
        await SeedDemoPart36Async(cancellationToken);
        await SeedDemoPart37Async(cancellationToken);
        await SeedDemoPart38Async(cancellationToken);
        await SeedDemoPart39Async(cancellationToken);
        await SeedDemoPart40Async(cancellationToken);
        await SeedDemoPart41Async(cancellationToken);
        await SeedDemoPart42Async(cancellationToken);
        await SeedDemoPart43Async(cancellationToken);
        await SeedDemoPart44Async(cancellationToken);
        await SeedDemoPart45Async(cancellationToken);
        await SeedDemoPart46Async(cancellationToken);
        await SeedDemoPart47Async(cancellationToken);
        await SeedDemoPart48Async(cancellationToken);
        await SeedDemoPart49Async(cancellationToken);
        await SeedDemoPart50Async(cancellationToken);
        await SeedDemoPart51Async(cancellationToken);
        await SeedDemoPart52Async(cancellationToken);
        await SeedDemoPart53Async(cancellationToken);
        await SeedDemoPart54Async(cancellationToken);
        await SeedDemoPart55Async(cancellationToken);
        await SeedDemoPart56Async(cancellationToken);
        await SeedDemoPart57Async(cancellationToken);
        await SeedDemoPart58Async(cancellationToken);
        await SeedDemoPart59Async(cancellationToken);
        await SeedDemoPart60Async(cancellationToken);
        await SeedDemoPart61Async(cancellationToken);
        await SeedDemoPart62Async(cancellationToken);
        await SeedDemoPart63Async(cancellationToken);
        await SeedDemoPart64Async(cancellationToken);
        await SeedDemoPart65Async(cancellationToken);
        await SeedDemoPart66Async(cancellationToken);
        await SeedDemoPart67Async(cancellationToken);
        await SeedDemoPart68Async(cancellationToken);
        await SeedDemoPart69Async(cancellationToken);
        await SeedDemoPart70Async(cancellationToken);
        await Seeders.ServiceCatalogStartupSeeder.SeedAllAsync(_context, 1, cancellationToken);
        await ResyncMasterSequencesAsync(cancellationToken);
    }
}
