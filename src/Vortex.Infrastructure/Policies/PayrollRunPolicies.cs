using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultPayrollRunPolicy : IPayrollRunPolicy
{
    public int GetMaxImssSbcCapUmAs() => 25;

    public decimal GetStatePayrollTaxRate(string stateCode)
    {
        return (stateCode?.ToUpperInvariant()) switch
        {
            "NL" or "NUEVO LEON" => 0.03m,
            "TAM" or "TAMAULIPAS" => 0.03m,
            "COA" or "COAHUILA" => 0.02m,
            "CDMX" or "CIUDAD DE MEXICO" => 0.03m,
            "JAL" or "JALISCO" => 0.025m,
            "QRO" or "QUERETARO" => 0.023m,
            _ => 0.03m
        };
    }

    public bool RequireStrictSuaConfrontaBeforePayrollClose() => false;

    public decimal GetCfoApprovalThreshold() => 250000.00m;

    public bool EnforceCrossBorderUsdValidation() => false;

    public bool EnablePerformanceFuelBonus() => true;
}

public class StrictProfilePayrollRunPolicy : IPayrollRunPolicy
{
    public int GetMaxImssSbcCapUmAs() => 25;

    public decimal GetStatePayrollTaxRate(string stateCode)
    {
        return (stateCode?.ToUpperInvariant()) switch
        {
            "NL" or "NUEVO LEON" => 0.035m, 
            "TAM" or "TAMAULIPAS" => 0.035m,
            "COA" or "COAHUILA" => 0.025m,
            "CDMX" or "CIUDAD DE MEXICO" => 0.03m,
            "JAL" or "JALISCO" => 0.03m,
            "QRO" or "QUERETARO" => 0.025m,
            _ => 0.035m
        };
    }

    public bool RequireStrictSuaConfrontaBeforePayrollClose() => true;

    public decimal GetCfoApprovalThreshold() => 50000.00m;

    public bool EnforceCrossBorderUsdValidation() => true;

    public bool EnablePerformanceFuelBonus() => true;
}
