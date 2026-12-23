using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        WorkshopBrowsersPart1.Register(register);
        WorkshopBrowsersPart2.Register(register);
        WorkshopBrowsersPart3.Register(register);
        WorkshopBrowsersPart4.Register(register);
        WorkshopBrowsersPart5.Register(register);
        WorkshopBrowsersPart6.Register(register);
        WorkshopBrowsersPart7.Register(register);
        WorkshopBrowsersPart8.Register(register);
        WorkshopBrowsersPart9.Register(register);
        WorkshopBrowsersPart10.Register(register);
        WorkshopBrowsersPart11.Register(register);
        WorkshopBrowsersPart12.Register(register);
    }
}
