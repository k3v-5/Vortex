namespace Vortex.Domain.Policies;

public interface IFleetWarrantiesAndDealersPolicy
{
        int GetMaxDaysToSubmitWarrantyClaim(int companyId);

        bool RequirePhotographicEvidenceAndScannerReport(int companyId, decimal claimedAmount);

        int GetMaxDaysForCorePartReturn(int companyId);

        int GetMaxRoadsideAssistanceResponseHours(int companyId);

        bool RequireQualityInspectionForRecoveredParts(int companyId);
}
