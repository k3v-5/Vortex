using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Procurement;

public static class ProcurementBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        ProcurementBrowsersPart1.Register(register);
        ProcurementBrowsersPart2.Register(register);
        ProcurementBrowsersPart3.Register(register);
        ProcurementBrowsersPart4.Register(register);
        ProcurementBrowsersPart5.Register(register);
        ProcurementBrowsersPart6.Register(register);
        ProcurementBrowsersPart7.Register(register);
    }
}
