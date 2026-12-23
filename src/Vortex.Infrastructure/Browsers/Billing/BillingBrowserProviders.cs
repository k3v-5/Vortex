using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowserProviders
{
    public static void RegisterAll(BrowserRegistrationCallback register)
    {
        BillingBrowsersPart1.Register(register);
        BillingBrowsersPart2.Register(register);
        BillingBrowsersPart3.Register(register);
        BillingBrowsersPart4.Register(register);
        BillingBrowsersPart5.Register(register);
        BillingBrowsersPart6.Register(register);
        BillingBrowsersPart7.Register(register);
        BillingBrowsersPart8.Register(register);
        BillingBrowsersPart9.Register(register);
        BillingBrowsersPart10.Register(register);
        BillingBrowsersPart11.Register(register);
        BillingBrowsersPart12.Register(register);
        BillingBrowsersPart13.Register(register);
        BillingBrowsersPart14.Register(register);
        BillingBrowsersPart15.Register(register);
        BillingBrowsersPart16.Register(register);
        BillingBrowsersPart17.Register(register);
        BillingBrowsersPart18.Register(register);
    }
}
