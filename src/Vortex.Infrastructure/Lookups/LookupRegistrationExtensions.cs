using System;
using Vortex.Infrastructure.Lookups.Fleet;
using Vortex.Infrastructure.Lookups.Workshop;
using Vortex.Infrastructure.Lookups.Fuel;
using Vortex.Infrastructure.Lookups.Logistics;
using Vortex.Infrastructure.Lookups.Billing;
using Vortex.Infrastructure.Lookups.Procurement;
using Vortex.Infrastructure.Lookups.Payroll;
using Vortex.Infrastructure.Lookups.Treasury;
using Vortex.Infrastructure.Lookups.Executive;
using Vortex.Infrastructure.Lookups.Master;

namespace Vortex.Infrastructure.Lookups;

public static class LookupRegistrationExtensions
{
    public static void RegisterAllLookups(LookupRegistrationCallback register)
    {
        FleetLookupProviders.RegisterAll(register);
        WorkshopLookupProviders.RegisterAll(register);
        FuelLookupProviders.RegisterAll(register);
        LogisticsLookupProviders.RegisterAll(register);
        BillingLookupProviders.RegisterAll(register);
        ProcurementLookupProviders.RegisterAll(register);
        PayrollLookupProviders.RegisterAll(register);
        TreasuryLookupProviders.RegisterAll(register);
        ExecutiveLookupProviders.RegisterAll(register);
        MasterLookupProviders.RegisterAll(register);
    }
}
