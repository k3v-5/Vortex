using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        FuelBrowsersPart1.Register(register);
        FuelBrowsersPart2.Register(register);
        FuelBrowsersPart3.Register(register);
        FuelBrowsersPart4.Register(register);
        FuelBrowsersPart5.Register(register);
        FuelBrowsersPart6.Register(register);
        FuelBrowsersPart7.Register(register);
        FuelBrowsersPart8.Register(register);
        FuelBrowsersPart9.Register(register);
        FuelBrowsersPart10.Register(register);
        FuelBrowsersPart11.Register(register);
    }
}
