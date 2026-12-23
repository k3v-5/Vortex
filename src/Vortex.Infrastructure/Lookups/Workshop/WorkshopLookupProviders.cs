using System;

namespace Vortex.Infrastructure.Lookups.Workshop;

public static class WorkshopLookupProviders
{
    public static void RegisterAll(LookupRegistrationCallback register)
    {
        WorkshopLookupsPart1.Register(register);
        WorkshopLookupsPart2.Register(register);
        WorkshopLookupsPart3.Register(register);
        WorkshopLookupsPart4.Register(register);
        WorkshopLookupsPart5.Register(register);
    }
}
