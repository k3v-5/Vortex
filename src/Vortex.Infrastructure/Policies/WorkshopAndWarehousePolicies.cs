using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultWorkshopAndWarehousePolicy : IWorkshopAndWarehousePolicy
{
    public bool EnforceStockVerificationBeforeDispatch(int companyId) => true;

    public bool AllowEmergencyDirectRequisitionsWithoutOpenWorkOrder(int companyId) => true;

    public decimal GetStandardMechanicHourlyRate(int companyId) => 180.00m;

    public bool EnforcePreventiveKitUsageForScheduledServices(int companyId) => false;

    public int GetMinimumStockAlertThresholdPercentage(int companyId) => 15;
}

public class StrictProfileWorkshopAndWarehousePolicy : IWorkshopAndWarehousePolicy
{
    public bool EnforceStockVerificationBeforeDispatch(int companyId) => true;

    public bool AllowEmergencyDirectRequisitionsWithoutOpenWorkOrder(int companyId) => false;

    public decimal GetStandardMechanicHourlyRate(int companyId) => 250.00m;

    public bool EnforcePreventiveKitUsageForScheduledServices(int companyId) => true;

    public int GetMinimumStockAlertThresholdPercentage(int companyId) => 25;
}
