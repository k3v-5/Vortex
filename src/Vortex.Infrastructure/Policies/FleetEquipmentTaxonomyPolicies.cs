using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFleetEquipmentTaxonomyPolicy : IFleetEquipmentTaxonomyPolicy
{
    public bool RequireOemCertificationForBrands(int companyId) => false;

    public bool EnforceChassisVinPrefixValidation(int companyId) => false;

    public decimal GetFuelTargetTolerancePercentage(int companyId) => 5.0m;

    public bool RequireHazmatAndColdChainCertifications(int companyId) => false;

    public decimal GetMaxAllowableGrossWeightTon(int companyId, string vehicleConfigCode)
    {
        return vehicleConfigCode?.ToUpperInvariant() switch
        {
            "T3-S2" => 46.5m,
            "T3-S3" => 50.0m,
            "T3-S2-R4" => 66.5m,
            "C2" => 17.5m,
            "C3" => 25.0m,
            _ => 46.5m
        };
    }

    public bool RequireBatchTrackingForCriticalFamilies(int companyId) => false;
}

public class StrictProfileFleetEquipmentTaxonomyPolicy : IFleetEquipmentTaxonomyPolicy
{
    public bool RequireOemCertificationForBrands(int companyId) => true;

    public bool EnforceChassisVinPrefixValidation(int companyId) => true;

    public decimal GetFuelTargetTolerancePercentage(int companyId) => 3.0m;

    public bool RequireHazmatAndColdChainCertifications(int companyId) => true;

    public decimal GetMaxAllowableGrossWeightTon(int companyId, string vehicleConfigCode)
    {
        return vehicleConfigCode?.ToUpperInvariant() switch
        {
            "T3-S2" => 46.5m,
            "T3-S3" => 50.0m,
            "T3-S2-R4" => 75.5m, 
            "C2" => 17.5m,
            "C3" => 25.0m,
            _ => 46.5m
        };
    }

    public bool RequireBatchTrackingForCriticalFamilies(int companyId) => true;
}
