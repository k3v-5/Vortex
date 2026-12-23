using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Vortex.Infrastructure.Data;

namespace Vortex.Api.HostedServices;

/// <summary>
/// Pre-compila el modelo EF Core de VortexDbContext en segundo plano al iniciar la API
/// para evitar latencia de arranque en frío en la primera petición de usuario.
/// </summary>
public sealed class DbModelWarmupHostedService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<DbModelWarmupHostedService> _logger;

    public DbModelWarmupHostedService(
        IServiceScopeFactory scopeFactory,
        IHostEnvironment environment,
        ILogger<DbModelWarmupHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _environment = environment;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (_environment.IsEnvironment("Testing"))
        {
            return Task.CompletedTask;
        }

        _ = Task.Run(() =>
        {
            try
            {
                var sw = Stopwatch.StartNew();
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
                _ = db.Model;
                sw.Stop();
                _logger.LogInformation("DbModelWarmupHostedService: Modelo EF Core pre-compilado en {ElapsedMs} ms.", sw.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "DbModelWarmupHostedService: No se pudo pre-compilar el modelo EF Core en segundo plano.");
            }
        }, cancellationToken);

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
