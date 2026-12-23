using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Vortex.Application.Contracts;
using Vortex.Infrastructure.Data;

namespace Vortex.Api.Extensions;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        if (app.Environment.IsEnvironment("Testing"))
        {
            return;
        }

        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<Program>>();
        var dbOptions = services.GetRequiredService<DatabaseOptions>();
        var configuration = services.GetRequiredService<IConfiguration>();

        var configuredFailFast = configuration.GetValue<bool?>("Database:FailFastOnStartupError");
        var failFast = configuredFailFast ?? !app.Environment.IsDevelopment();

        if (dbOptions.AutoEnsureCreated)
        {
            try
            {
                var dbContext = services.GetRequiredService<VortexDbContext>();
                if (!dbContext.Database.IsInMemory())
                {
                    logger.LogInformation("Verificando/asegurando esquema de base de datos PostgreSQL...");
                    await dbContext.Database.EnsureCreatedAsync();
                    logger.LogInformation("Esquema de base de datos asegurado.");
                }
            }
            catch (Exception ex)
            {
                HandleInitializationFailure(
                    logger,
                    ex,
                    "EnsureCreatedAsync en PostgreSQL",
                    failFast,
                    configuredFailFast);
            }
        }

        try
        {
            var migrationRunner = services.GetService<IDatabaseMigrationRunner>();
            if (migrationRunner != null)
            {
                logger.LogInformation("Ejecutando verificador de migraciones versionadas...");
                await migrationRunner.ApplyPendingMigrationsAsync();
            }
        }
        catch (Exception ex)
        {
            HandleInitializationFailure(
                logger,
                ex,
                "migraciones SQL incrementales",
                failFast,
                configuredFailFast,
                allowDegradeOnlyOnConnectivityError: true);
        }

        try
        {
            var seeder = services.GetRequiredService<DataSeederService>();
            logger.LogInformation("Verificando y sembrando catálogos base, navegación, roles y usuarios iniciales...");
            await seeder.SeedCoreAsync();

            bool shouldSeedDemo = dbOptions.SeedDemoData ?? app.Environment.IsDevelopment();
            if (shouldSeedDemo)
            {
                await seeder.SeedDemoDataAsync();
            }

            logger.LogInformation("Siembra de base de datos verificada y completada (SeedDemo={SeedDemo}).", shouldSeedDemo);
        }
        catch (Exception ex)
        {
            HandleInitializationFailure(
                logger,
                ex,
                "siembra inicial de base de datos",
                failFast,
                configuredFailFast);
        }
    }

    private static void HandleInitializationFailure(
        ILogger logger,
        Exception ex,
        string phase,
        bool failFast,
        bool? configuredFailFast,
        bool allowDegradeOnlyOnConnectivityError = false)
    {
        var isConnectivityError = IsTransientConnectivityError(ex);

        if (failFast)
        {
            logger.LogError(ex, "Fallo crítico durante {Phase} (FailFastOnStartupError=true). Abortando arranque.", phase);
            throw new InvalidOperationException($"Fallo crítico durante {phase}: {ex.Message}", ex);
        }

        if (allowDegradeOnlyOnConnectivityError && configuredFailFast != false && !isConnectivityError)
        {
            logger.LogError(ex, "Error DDL/SQL durante {Phase}. No se permite continuar ante errores de esquema o SPs.", phase);
            throw new InvalidOperationException($"Error DDL/SQL durante {phase}: {ex.Message}", ex);
        }

        if (isConnectivityError)
        {
            logger.LogWarning(
                ex,
                "Conectividad de base de datos no disponible durante {Phase} en entorno no estricto (FailFastOnStartupError={FailFast}).",
                phase,
                failFast);
            return;
        }

        logger.LogError(
            ex,
            "Error explícito durante {Phase} (Database:FailFastOnStartupError=false). Revise la causa raíz.",
            phase);
    }

    private static bool IsTransientConnectivityError(Exception ex)
    {
        for (var current = ex; current != null; current = current.InnerException)
        {
            if (current is PostgresException)
            {
                return false;
            }

            if (current is SocketException or TimeoutException or IOException)
            {
                return true;
            }
        }

        return false;
    }
}
