using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        MasterBrowsersPart1.Register(register);
        MasterBrowsersPart2.Register(register);
        MasterBrowsersPart3.Register(register);
        MasterBrowsersPart4.Register(register);
        MasterBrowsersPart5.Register(register);
        MasterBrowsersPart6.Register(register);
        MasterBrowsersPart7.Register(register);
        MasterBrowsersPart8.Register(register);
        MasterBrowsersPart9.Register(register);
        MasterBrowsersPart10.Register(register);
        MasterBrowsersPart11.Register(register);
    }
}
