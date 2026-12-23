using System;

namespace Vortex.Infrastructure.Lookups.Fuel;

public static class FuelLookupProviders
{
    public static void RegisterAll(LookupRegistrationCallback register)
    {
        FuelLookupsPart1.Register(register);
        FuelLookupsPart2.Register(register);
        FuelLookupsPart3.Register(register);
    }
}
