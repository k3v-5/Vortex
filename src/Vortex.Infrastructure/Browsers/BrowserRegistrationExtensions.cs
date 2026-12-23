using System;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Infrastructure.Browsers.Fleet;
using Vortex.Infrastructure.Browsers.Workshop;
using Vortex.Infrastructure.Browsers.Fuel;
using Vortex.Infrastructure.Browsers.Logistics;
using Vortex.Infrastructure.Browsers.Billing;
using Vortex.Infrastructure.Browsers.Procurement;
using Vortex.Infrastructure.Browsers.Payroll;
using Vortex.Infrastructure.Browsers.Treasury;
using Vortex.Infrastructure.Browsers.Executive;
using Vortex.Infrastructure.Browsers.Master;

namespace Vortex.Infrastructure.Browsers;

public static class BrowserRegistrationExtensions
{
    public static void RegisterAllBrowsers(BrowserRegistrationCallback register)
    {
        FleetBrowserProviders.RegisterAll(register);
        WorkshopBrowserProviders.RegisterAll(register);
        FuelBrowserProviders.RegisterAll(register);
        LogisticsBrowserProviders.RegisterAll(register);
        BillingBrowserProviders.RegisterAll(register);
        ProcurementBrowserProviders.RegisterAll(register);
        PayrollBrowserProviders.RegisterAll(register);
        TreasuryBrowserProviders.RegisterAll(register);
        ExecutiveBrowserProviders.RegisterAll(register);
        MasterBrowserProviders.RegisterAll(register);
    }
}
