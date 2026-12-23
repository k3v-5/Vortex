using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultItAssetsPolicy : IItAssetsPolicy
{
    public int GetMaxActiveAssignmentsPerWorker(int companyId) => 3;

    public bool RequireSignedDocumentForAssetAssignment(int companyId) => false;

    public int GetStandardDepreciationPeriodYears(int companyId) => 3;

    public bool RequireSha256VerificationForVaultFiles(int companyId) => true;

    public int GetSecurityTokenExpirationMinutes(int companyId) => 120;

    public bool EnforceVehicleTechAccessoryInspection(int companyId) => false;
}

public class StrictProfileItAssetsPolicy : IItAssetsPolicy
{
    public int GetMaxActiveAssignmentsPerWorker(int companyId) => 2;

    public bool RequireSignedDocumentForAssetAssignment(int companyId) => true;

    public int GetStandardDepreciationPeriodYears(int companyId) => 2;

    public bool RequireSha256VerificationForVaultFiles(int companyId) => true;

    public int GetSecurityTokenExpirationMinutes(int companyId) => 30;

    public bool EnforceVehicleTechAccessoryInspection(int companyId) => true;
}
