using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        FleetBrowsersPart1.Register(register);
        FleetBrowsersPart2.Register(register);
        FleetBrowsersPart3.Register(register);
        FleetBrowsersPart4.Register(register);
        FleetBrowsersPart5.Register(register);
        FleetBrowsersPart6.Register(register);
        FleetBrowsersPart7.Register(register);
        FleetBrowsersPart8.Register(register);
        FleetBrowsersPart9.Register(register);
        FleetBrowsersPart10.Register(register);
        FleetBrowsersPart11.Register(register);
        FleetBrowsersPart12.Register(register);
        FleetBrowsersPart13.Register(register);
        FleetBrowsersPart14.Register(register);
        FleetBrowsersPart15.Register(register);
        FleetBrowsersPart16.Register(register);
        FleetBrowsersPart17.Register(register);
    }
}
