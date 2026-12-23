using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        PayrollBrowsersPart1.Register(register);
        PayrollBrowsersPart2.Register(register);
        PayrollBrowsersPart3.Register(register);
        PayrollBrowsersPart4.Register(register);
        PayrollBrowsersPart5.Register(register);
        PayrollBrowsersPart6.Register(register);
        PayrollBrowsersPart7.Register(register);
        PayrollBrowsersPart8.Register(register);
        PayrollBrowsersPart9.Register(register);
        PayrollBrowsersPart10.Register(register);
        PayrollBrowsersPart11.Register(register);
    }
}
