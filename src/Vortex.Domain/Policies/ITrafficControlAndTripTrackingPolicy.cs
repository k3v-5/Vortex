namespace Vortex.Domain.Policies;

public interface ITrafficControlAndTripTrackingPolicy
{
        int GetMaxMinutesWithoutGpsReport(int companyId);

        int GetCheckpointArrivalToleranceMinutes(int companyId);

        bool RequirePodEvidenceForTripClosure(int companyId);

        bool AllowInterCompanyReShipment(int companyId);

        (bool IsValid, string Reason) ValidateTripTrackingAlert(string alertCategory, int delayMinutes, int companyId);

        (bool IsValid, string Reason) ValidateReShipmentTransfer(int originCompanyId, int targetCompanyId, string originUnit, string targetUnit, int companyId);

        (bool IsValid, string Reason) ValidatePodSubmission(string documentType, bool isSigned, string fileUri, int companyId);
}
