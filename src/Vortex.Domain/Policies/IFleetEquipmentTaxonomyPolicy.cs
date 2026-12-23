namespace Vortex.Domain.Policies;

public interface IFleetEquipmentTaxonomyPolicy
{
        bool RequireOemCertificationForBrands(int companyId);

        bool EnforceChassisVinPrefixValidation(int companyId);

        decimal GetFuelTargetTolerancePercentage(int companyId);

        bool RequireHazmatAndColdChainCertifications(int companyId);

        decimal GetMaxAllowableGrossWeightTon(int companyId, string vehicleConfigCode);

        bool RequireBatchTrackingForCriticalFamilies(int companyId);
}
