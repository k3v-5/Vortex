using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure;

public static partial class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var dbOptions = new DatabaseOptions();
        configuration.GetSection(DatabaseOptions.SectionName).Bind(dbOptions);

        if (string.IsNullOrWhiteSpace(dbOptions.ConnectionString))
        {
            dbOptions.ConnectionString = configuration.GetConnectionString("DefaultConnection")
                ?? Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING")
                ?? Environment.GetEnvironmentVariable("Database__ConnectionString")
                ?? "Host=localhost;Port=5432;Database=vortex_db;Username=vortex_user;Password=;";
        }

        string envName = ResolveEnvironmentName(configuration);
        bool isDevelopment = envName.Equals("Development", StringComparison.OrdinalIgnoreCase);
        bool isTesting = envName.Equals("Testing", StringComparison.OrdinalIgnoreCase);
        bool requireExplicitSecrets = configuration.GetValue<bool?>("Security:RequireExplicitSecrets")
            ?? !(isDevelopment || isTesting);
        bool allowEmptyPassword = configuration.GetValue<bool>("Database:AllowEmptyPassword", false);
        bool useInMemory = dbOptions.UseInMemoryDatabase
            || dbOptions.Provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase);

        if (!useInMemory && RequiresDatabasePassword(dbOptions.ConnectionString))
        {
            string? pwd = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")
                ?? configuration["Database:Password"];

            if (!string.IsNullOrWhiteSpace(pwd))
            {
                dbOptions.ConnectionString = InjectPassword(dbOptions.ConnectionString, pwd);
            }
            else if (!isTesting && (requireExplicitSecrets || !isDevelopment || !allowEmptyPassword))
            {
                throw new InvalidOperationException(
                    "Database password is required. Set POSTGRES_PASSWORD or Password in Database:ConnectionString.");
            }
        }

        services.AddSingleton(dbOptions);

        services.AddDatabaseAndCoreServices(configuration, dbOptions);
        services.AddStorageAndMessagingServices(configuration, dbOptions);
        services.AddIntegrationServices(configuration);
        services.AddCorePolicies();
        services.AddCoreDomainServices();
        services.AddFeatureServicesPart01();
        services.AddFeatureServicesPart02();
        services.AddFeatureServicesPart03();
        services.AddFeatureServicesPart04();
        services.AddFeatureServicesPart05();
        services.AddFeatureServicesPart06();
        services.AddFeatureServicesPart07();
        services.AddFeatureServicesPart08();
        services.AddFeatureServicesPart09();
        services.AddFeatureServicesPart10();
        services.AddFeatureServicesPart11();
        services.AddFeatureServicesPart12();

        return services;
    }

    internal static string ResolveEnvironmentName(IConfiguration configuration)
        => configuration["environment"]
            ?? configuration["ASPNETCORE_ENVIRONMENT"]
            ?? configuration["DOTNET_ENVIRONMENT"]
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? "Production";

    private static bool RequiresDatabasePassword(string connectionString)
        => !connectionString.Contains("Password=", StringComparison.OrdinalIgnoreCase)
            || connectionString.Contains("Password=;", StringComparison.OrdinalIgnoreCase)
            || connectionString.TrimEnd().EndsWith("Password=", StringComparison.OrdinalIgnoreCase);

    private static string InjectPassword(string connectionString, string pwd)
    {
        if (connectionString.Contains("Password=;", StringComparison.OrdinalIgnoreCase))
        {
            return connectionString.Replace("Password=;", $"Password={pwd};", StringComparison.OrdinalIgnoreCase);
        }

        if (connectionString.TrimEnd().EndsWith("Password=", StringComparison.OrdinalIgnoreCase))
        {
            return connectionString.TrimEnd() + $"{pwd};";
        }

        return connectionString.TrimEnd(';') + $";Password={pwd};";
    }
}
