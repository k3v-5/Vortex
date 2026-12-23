using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFleetPreventiveMaintenancePolicy : IFleetPreventiveMaintenancePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;

    public int GetStandardIntervalKilometers() => 25000;
    public int GetStandardIntervalDays() => 90;
    public int GetToleranceKilometers() => 2500;
    public int GetToleranceDays() => 10;
    public bool DoesOverdueServiceBlockDispatch() => false; 
    public bool RequireGpsAndDtcOnFaultNotice() => false;
    public decimal GetThirdPartyBillingMarkupPercentage() => 15.0m;
    public bool RequireHmacTokenForBilling() => false;

    public string CalculateForecastAlert(int remainingKms, int remainingDays)
    {
        if (remainingKms <= -2500 || remainingDays <= -10)
            return "URGENTE";
        if (remainingKms <= 0 || remainingDays <= 0)
            return "VENCIDO";
        if (remainingKms <= 2500 || remainingDays <= 10)
            return "PROXIMO";
        return "OK";
    }
}

public class StrictProfileFleetPreventiveMaintenancePolicy : IFleetPreventiveMaintenancePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;

    public int GetStandardIntervalKilometers() => 20000;
    public int GetStandardIntervalDays() => 60;
    public int GetToleranceKilometers() => 1000;
    public int GetToleranceDays() => 5;
    public bool DoesOverdueServiceBlockDispatch() => true; 
    public bool RequireGpsAndDtcOnFaultNotice() => true; 
    public decimal GetThirdPartyBillingMarkupPercentage() => 25.0m;
    public bool RequireHmacTokenForBilling() => true; 

    public string CalculateForecastAlert(int remainingKms, int remainingDays)
    {
        if (remainingKms <= -1000 || remainingDays <= -5)
            return "URGENTE";
        if (remainingKms <= 0 || remainingDays <= 0)
            return "VENCIDO";
        if (remainingKms <= 2000 || remainingDays <= 7)
            return "PROXIMO";
        return "OK";
    }
}
