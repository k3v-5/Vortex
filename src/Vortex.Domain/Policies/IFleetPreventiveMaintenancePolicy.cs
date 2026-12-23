namespace Vortex.Domain.Policies;

public interface IFleetPreventiveMaintenancePolicy
{
    int CompanyId { get; }

        int GetStandardIntervalKilometers();

        int GetStandardIntervalDays();

        int GetToleranceKilometers();

        int GetToleranceDays();

        bool DoesOverdueServiceBlockDispatch();

        bool RequireGpsAndDtcOnFaultNotice();

        decimal GetThirdPartyBillingMarkupPercentage();

        bool RequireHmacTokenForBilling();

        string CalculateForecastAlert(int remainingKms, int remainingDays);
}
