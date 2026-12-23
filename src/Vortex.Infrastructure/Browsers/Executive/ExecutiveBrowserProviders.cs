using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        ExecutiveBrowsersPart1.Register(register);
        ExecutiveBrowsersPart2.Register(register);
        ExecutiveBrowsersPart3.Register(register);
        ExecutiveBrowsersPart4.Register(register);
        ExecutiveBrowsersPart5.Register(register);
        ExecutiveBrowsersPart6.Register(register);
        ExecutiveBrowsersPart7.Register(register);
        ExecutiveBrowsersPart8.Register(register);
        ExecutiveBrowsersPart9.Register(register);
        ExecutiveBrowsersPart10.Register(register);
        ExecutiveBrowsersPart11.Register(register);
    }
}
