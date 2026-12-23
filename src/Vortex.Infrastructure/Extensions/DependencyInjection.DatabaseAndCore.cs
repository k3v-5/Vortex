using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Common.Fiscal;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.Services;
using Vortex.Application.Features.Lookups.Services;
using Vortex.Application.Features.Navigation;
using Vortex.Application.Features.Screens.Services;
using Vortex.Application.Features.SystemCutover.Services;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Fiscal.Pac;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Contracts;

namespace Vortex.Infrastructure;

public static partial class DependencyInjection
{
    internal static IServiceCollection AddDatabaseAndCoreServices(this IServiceCollection services, IConfiguration configuration, DatabaseOptions dbOptions)
    {
            services.AddScoped<ITenantContext, TenantContext>();
            services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

            services.Configure<PacGatewayOptions>(configuration.GetSection(PacGatewayOptions.SectionName));
            services.AddSingleton<SandboxPacProviderAdapter>();
            services.AddSingleton<IPacProviderAdapter>(sp => sp.GetRequiredService<SandboxPacProviderAdapter>());
            services.AddScoped<IPacProviderAdapter, HttpPacProviderAdapter>();
            services.AddScoped<PacGatewayTimbradoService>();
            services.AddScoped<IPacTimbradoService>(sp => sp.GetRequiredService<PacGatewayTimbradoService>());
            services.AddScoped<IPacProviderInfoService>(sp => sp.GetRequiredService<PacGatewayTimbradoService>());
    
            services.AddSingleton<CanonicalScreenRegistry>(_ => CanonicalScreenRegistry.Default);
            services.AddSingleton<IScreenNameResolver>(sp => sp.GetRequiredService<CanonicalScreenRegistry>());
            services.AddSingleton<ISqlProcedureResolver>(sp => sp.GetRequiredService<CanonicalScreenRegistry>());
            services.AddScoped<ISqlProcedureExecutor, SqlProcedureExecutor>();
            services.AddScoped<ILookupService, DynamicLookupService>();
            services.AddScoped<IBrowserService, DynamicBrowserService>();
            services.AddScoped<IDynamicMenuNavigationService, DynamicMenuNavigationService>();
            var provider = configuration.GetValue<string>("Database:Provider") ?? (dbOptions.Provider ?? "PostgreSQL");
            var useInMemory = configuration.GetValue<bool>("Database:UseInMemoryDatabase", defaultValue: false)
                              || provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase);
            bool enableSensitiveLogging = dbOptions.EnableSensitiveDataLogging
                && ResolveEnvironmentName(configuration).Equals("Development", StringComparison.OrdinalIgnoreCase);

            if (useInMemory)
            {
                var inMemoryDbName = configuration.GetValue<string>("Database:InMemoryDatabaseName");
                services.AddDbContext<VortexDbContext>(options =>
                    options.UseInMemoryDatabase(string.IsNullOrWhiteSpace(inMemoryDbName) ? "VortexDevDb" : inMemoryDbName));
            }
            else if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                services.AddDbContext<VortexDbContext>(options =>
                    options.UseSqlServer(dbOptions.ConnectionString, sql =>
                        sql.CommandTimeout(dbOptions.CommandTimeoutSeconds))
                    .EnableSensitiveDataLogging(enableSensitiveLogging));
            }
            else
            {
                // Default: PostgreSQL
                services.AddDbContext<VortexDbContext>(options =>
                    options.UseNpgsql(dbOptions.ConnectionString, npgsql =>
                    {
                        npgsql.CommandTimeout(dbOptions.CommandTimeoutSeconds);
                        npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "master");
                    })
                    .EnableSensitiveDataLogging(enableSensitiveLogging));
            }
    
            services.AddScoped<DataSeederService>();
            services.AddScoped<IDatabaseMigrationRunner, Vortex.Infrastructure.Data.Migrations.DatabaseMigrationRunner>();
            services.AddScoped<Vortex.Application.Features.SystemCutover.Services.ICutoverService, CutoverService>();
    
        return services;
    }
}
