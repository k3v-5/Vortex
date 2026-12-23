namespace Vortex.Domain.Policies;

public interface IWorkshopAndWarehousePolicy
{
        bool EnforceStockVerificationBeforeDispatch(int companyId);

        bool AllowEmergencyDirectRequisitionsWithoutOpenWorkOrder(int companyId);

        decimal GetStandardMechanicHourlyRate(int companyId);

        bool EnforcePreventiveKitUsageForScheduledServices(int companyId);

        int GetMinimumStockAlertThresholdPercentage(int companyId);
}
