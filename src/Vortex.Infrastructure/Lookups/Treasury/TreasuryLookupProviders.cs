using System;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupProviders
{
    public static void RegisterAll(LookupRegistrationCallback register)
    {
        TreasuryLookupsPart1.Register(register);
        TreasuryLookupsPart2.Register(register);
        TreasuryLookupsPart3.Register(register);
        TreasuryLookupsPart4.Register(register);
        TreasuryLookupsPart5.Register(register);
        TreasuryLookupsPart6.Register(register);
        TreasuryLookupsPart7.Register(register);
        TreasuryLookupsPart8.Register(register);
        TreasuryLookupsPart9.Register(register);
        TreasuryLookupsPart10.Register(register);
    }
}
