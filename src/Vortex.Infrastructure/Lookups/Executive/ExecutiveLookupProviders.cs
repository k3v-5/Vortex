using System;

namespace Vortex.Infrastructure.Lookups.Executive;

public static class ExecutiveLookupProviders
{
    public static void RegisterAll(LookupRegistrationCallback register)
    {
        ExecutiveLookupsPart1.Register(register);
        ExecutiveLookupsPart2.Register(register);
        ExecutiveLookupsPart3.Register(register);
        ExecutiveLookupsPart4.Register(register);
    }
}
