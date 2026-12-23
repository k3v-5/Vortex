namespace Vortex.Domain.Policies;

public interface ILoadPlanningAndLogisticsPolicy
{
        bool EnforceStrictIsoVinValidation(int companyId);

        bool EnforceRiggingEquipmentPreInspection(int companyId);

        int GetMaxVehicleCapacityPerCarHauler(int companyId);

        bool AllowPartialOrderBilling(int companyId);

        int GetMaxLoadConsolidationWindowHours(int companyId);
}
