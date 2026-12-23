using System;

namespace Vortex.Infrastructure.Lookups.Procurement;

public static class ProcurementLookupProviders
{
    public static void RegisterAll(LookupRegistrationCallback register)
    {
        ProcurementLookupsPart1.Register(register);
        ProcurementLookupsPart2.Register(register);
        ProcurementLookupsPart3.Register(register);
        ProcurementLookupsPart4.Register(register);
    }
}
