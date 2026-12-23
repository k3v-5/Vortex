using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultImssIdseAndUserSecurityPolicy : IImssIdseAndUserSecurityPolicy
{
    public string GetDefaultIdseBatchFormatVersion(string movementType) => "IDSE_DISPMAG_V2.1";

    public bool RequireStrictCurpAndNssChecksum(int companyId) => true;

    public int GetPasswordExpiryDays(int companyId) => 90;

    public bool IsAutomaticReportDispatchEnabled(int companyId) => true;

    public bool ValidateAfiliatoryMovementEligibility(DateTime movementDate, string movementType)
    {
        var now = DateTime.UtcNow.Date;
        var diffDays = (now - movementDate.Date).TotalDays;

        if (diffDays > 7)
            return false;

        if ((movementDate.Date - now).TotalDays > 1)
            return false;

        return true;
    }
}

public class StrictProfileImssIdseAndUserSecurityPolicy : IImssIdseAndUserSecurityPolicy
{
    public string GetDefaultIdseBatchFormatVersion(string movementType) => "IDSE_DISPMAG_V2.2_STRICT";

    public bool RequireStrictCurpAndNssChecksum(int companyId) => true;

    public int GetPasswordExpiryDays(int companyId) => 60; 

    public bool IsAutomaticReportDispatchEnabled(int companyId) => true;

    public bool ValidateAfiliatoryMovementEligibility(DateTime movementDate, string movementType)
    {
        var now = DateTime.UtcNow.Date;
        var diffDays = (now - movementDate.Date).TotalDays;

        if (diffDays > 3)
            return false;

        if (movementDate.Date > now)
            return false;

        return true;
    }
}
