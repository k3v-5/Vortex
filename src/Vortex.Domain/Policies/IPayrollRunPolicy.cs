using System;

namespace Vortex.Domain.Policies;

public interface IPayrollRunPolicy
{
        int GetMaxImssSbcCapUmAs();

        decimal GetStatePayrollTaxRate(string stateCode);

        bool RequireStrictSuaConfrontaBeforePayrollClose();

        decimal GetCfoApprovalThreshold();

        bool EnforceCrossBorderUsdValidation();

        bool EnablePerformanceFuelBonus();
}
