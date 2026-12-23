using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        TreasuryBrowsersPart1.Register(register);
        TreasuryBrowsersPart2.Register(register);
        TreasuryBrowsersPart3.Register(register);
        TreasuryBrowsersPart4.Register(register);
        TreasuryBrowsersPart5.Register(register);
        TreasuryBrowsersPart6.Register(register);
        TreasuryBrowsersPart7.Register(register);
        TreasuryBrowsersPart8.Register(register);
        TreasuryBrowsersPart9.Register(register);
        TreasuryBrowsersPart10.Register(register);
    }
}
