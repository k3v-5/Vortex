using System;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupProviders
{
    public static void RegisterAll(LookupRegistrationCallback register)
    {
        BillingLookupsPart1.Register(register);
        BillingLookupsPart2.Register(register);
        BillingLookupsPart3.Register(register);
        BillingLookupsPart4.Register(register);
        BillingLookupsPart5.Register(register);
        BillingLookupsPart6.Register(register);
        BillingLookupsPart7.Register(register);
        BillingLookupsPart8.Register(register);
        BillingLookupsPart9.Register(register);
    }
}
