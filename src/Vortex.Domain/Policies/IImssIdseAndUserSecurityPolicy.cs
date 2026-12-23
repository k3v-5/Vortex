namespace Vortex.Domain.Policies;

public interface IImssIdseAndUserSecurityPolicy
{
        string GetDefaultIdseBatchFormatVersion(string movementType);

        bool RequireStrictCurpAndNssChecksum(int companyId);

        int GetPasswordExpiryDays(int companyId);

        bool IsAutomaticReportDispatchEnabled(int companyId);

        bool ValidateAfiliatoryMovementEligibility(DateTime movementDate, string movementType);
}
