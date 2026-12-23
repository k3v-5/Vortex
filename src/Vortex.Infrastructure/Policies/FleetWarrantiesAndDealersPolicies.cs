using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFleetWarrantiesAndDealersPolicy : IFleetWarrantiesAndDealersPolicy
{
    public int GetMaxDaysToSubmitWarrantyClaim(int companyId) => 30;

    public bool RequirePhotographicEvidenceAndScannerReport(int companyId, decimal claimedAmount) =>
        claimedAmount >= 15000m;

    public int GetMaxDaysForCorePartReturn(int companyId) => 15;

    public int GetMaxRoadsideAssistanceResponseHours(int companyId) => 4;

    public bool RequireQualityInspectionForRecoveredParts(int companyId) => false;
}

public class StrictProfileFleetWarrantiesAndDealersPolicy : IFleetWarrantiesAndDealersPolicy
{
    public int GetMaxDaysToSubmitWarrantyClaim(int companyId) => 10;

    public bool RequirePhotographicEvidenceAndScannerReport(int companyId, decimal claimedAmount) => true;

    public int GetMaxDaysForCorePartReturn(int companyId) => 7;

    public int GetMaxRoadsideAssistanceResponseHours(int companyId) => 2;

    public bool RequireQualityInspectionForRecoveredParts(int companyId) => true;
}
