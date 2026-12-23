using System;

namespace Vortex.Domain.Policies;

public interface IWorkforcePolicy
{
    int CompanyId { get; }
    string CompanyName { get; }

    bool RequiresMandatoryBackgroundCheck { get; }

    bool RequiresDualAuthorizationApproval { get; }

    int MedicalCertificateToleranceDays { get; }

    int MinimumProbationDays { get; }

    bool ValidateDriverHazMatLicense(string workerType, string licenseType, bool endorsementHazmat, bool isHazMatTransport);

    bool IsMedicalCertificateValid(DateTime? expirationDate);
}

public class WorkforceDefaultPolicy : IWorkforcePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string CompanyName => "Vortex Transportes (VTX)";

    public bool RequiresMandatoryBackgroundCheck => false;
    public bool RequiresDualAuthorizationApproval => false;
    public int MedicalCertificateToleranceDays => 30;
    public int MinimumProbationDays => 90;

    public bool ValidateDriverHazMatLicense(string workerType, string licenseType, bool endorsementHazmat, bool isHazMatTransport)
    {
        if (workerType != "OPERATOR_LONG_HAUL" && workerType != "OPERATOR_LOCAL")
            return true;

        if (isHazMatTransport)
        {
            return licenseType == "FEDERAL_E_HAZMAT" || endorsementHazmat;
        }

        return licenseType.StartsWith("FEDERAL_");
    }

    public bool IsMedicalCertificateValid(DateTime? expirationDate)
    {
        if (!expirationDate.HasValue) return false;
        return expirationDate.Value.AddDays(MedicalCertificateToleranceDays) >= DateTime.UtcNow.Date;
    }
}

public class WorkforceStrictPolicy : IWorkforcePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string CompanyName => "Vortex Logística Especializada (VLE)";

    public bool RequiresMandatoryBackgroundCheck => true;
    public bool RequiresDualAuthorizationApproval => true;
    public int MedicalCertificateToleranceDays => 0;
    public int MinimumProbationDays => 180;

    public bool ValidateDriverHazMatLicense(string workerType, string licenseType, bool endorsementHazmat, bool isHazMatTransport)
    {
        if (workerType != "OPERATOR_LONG_HAUL" && workerType != "OPERATOR_LOCAL")
            return true;

        if (isHazMatTransport)
        {
            return licenseType == "FEDERAL_E_HAZMAT" && endorsementHazmat;
        }

        return licenseType == "FEDERAL_B" || licenseType == "FEDERAL_C" || licenseType == "FEDERAL_E_HAZMAT";
    }

    public bool IsMedicalCertificateValid(DateTime? expirationDate)
    {
        if (!expirationDate.HasValue) return false;

        return expirationDate.Value >= DateTime.UtcNow.Date;
    }
}
