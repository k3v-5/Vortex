using Microsoft.Extensions.DependencyInjection;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Services;

namespace Vortex.PacEmulator;

public static class DependencyInjection
{
    public static IServiceCollection AddPacEmulator(this IServiceCollection services)
    {
        services.AddSingleton<IPacTimbradoService, PacTimbradoEmulatorService>();
        return services;
    }
}
