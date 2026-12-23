using System;

namespace Vortex.Domain.Policies;

public interface IItAssetsPolicy
{
    int GetMaxActiveAssignmentsPerWorker(int companyId);
    bool RequireSignedDocumentForAssetAssignment(int companyId);
    int GetStandardDepreciationPeriodYears(int companyId);
    bool RequireSha256VerificationForVaultFiles(int companyId);
    int GetSecurityTokenExpirationMinutes(int companyId);
    bool EnforceVehicleTechAccessoryInspection(int companyId);
}
