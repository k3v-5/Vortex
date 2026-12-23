using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        LogisticsBrowsersPart1.Register(register);
        LogisticsBrowsersPart2.Register(register);
        LogisticsBrowsersPart3.Register(register);
        LogisticsBrowsersPart4.Register(register);
        LogisticsBrowsersPart5.Register(register);
        LogisticsBrowsersPart6.Register(register);
        LogisticsBrowsersPart7.Register(register);
        LogisticsBrowsersPart8.Register(register);
        LogisticsBrowsersPart9.Register(register);
        LogisticsBrowsersPart10.Register(register);
        LogisticsBrowsersPart11.Register(register);
        LogisticsBrowsersPart12.Register(register);
        LogisticsBrowsersPart13.Register(register);
        LogisticsBrowsersPart14.Register(register);
    }
}
