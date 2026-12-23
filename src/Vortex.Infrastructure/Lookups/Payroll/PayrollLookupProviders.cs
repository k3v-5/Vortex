using System;

namespace Vortex.Infrastructure.Lookups.Payroll;

public static class PayrollLookupProviders
{
    public static void RegisterAll(LookupRegistrationCallback register)
    {
        PayrollLookupsPart1.Register(register);
        PayrollLookupsPart2.Register(register);
        PayrollLookupsPart3.Register(register);
        PayrollLookupsPart4.Register(register);
        PayrollLookupsPart5.Register(register);
        PayrollLookupsPart6.Register(register);
        PayrollLookupsPart7.Register(register);
        PayrollLookupsPart8.Register(register);
    }
}
