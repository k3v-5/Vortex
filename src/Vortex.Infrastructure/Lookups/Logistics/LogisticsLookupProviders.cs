using System;

namespace Vortex.Infrastructure.Lookups.Logistics;

public static class LogisticsLookupProviders
{
    public static void RegisterAll(LookupRegistrationCallback register)
    {
        LogisticsLookupsPart1.Register(register);
        LogisticsLookupsPart2.Register(register);
        LogisticsLookupsPart3.Register(register);
        LogisticsLookupsPart4.Register(register);
        LogisticsLookupsPart5.Register(register);
        LogisticsLookupsPart6.Register(register);
    }
}
