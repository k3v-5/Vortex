using System;

namespace Vortex.Infrastructure.Lookups.Fleet;

public static class FleetLookupProviders
{
    public static void RegisterAll(LookupRegistrationCallback register)
    {
        FleetLookupsPart1.Register(register);
        FleetLookupsPart2.Register(register);
        FleetLookupsPart3.Register(register);
        FleetLookupsPart4.Register(register);
        FleetLookupsPart5.Register(register);
        FleetLookupsPart6.Register(register);
    }
}
