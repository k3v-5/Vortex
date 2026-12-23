using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultLoadPlanningAndLogisticsPolicy : ILoadPlanningAndLogisticsPolicy
{
    public bool EnforceStrictIsoVinValidation(int companyId) => true;

    public bool EnforceRiggingEquipmentPreInspection(int companyId) => false;

    public int GetMaxVehicleCapacityPerCarHauler(int companyId) => 10;

    public bool AllowPartialOrderBilling(int companyId) => true;

    public int GetMaxLoadConsolidationWindowHours(int companyId) => 48;
}

public class StrictProfileLoadPlanningAndLogisticsPolicy : ILoadPlanningAndLogisticsPolicy
{
    public bool EnforceStrictIsoVinValidation(int companyId) => true;

    public bool EnforceRiggingEquipmentPreInspection(int companyId) => true;

    public int GetMaxVehicleCapacityPerCarHauler(int companyId) => 8;

    public bool AllowPartialOrderBilling(int companyId) => false;

    public int GetMaxLoadConsolidationWindowHours(int companyId) => 24;
}
