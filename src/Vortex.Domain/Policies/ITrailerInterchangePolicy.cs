using System;

namespace Vortex.Domain.Policies;

public interface ITrailerInterchangePolicy
{
    int GetFreeDaysAllowed(string lineCountry);
    decimal GetDefaultDailyPerDiemUsd(string lineCountry);
    bool RequiresHighSecurityCtpatInspection();
    bool RequiresPhotographicEvidenceForAllDamages();
    int GetMinimumInspectionQuadrants();
    decimal GetMaximumMinorDamageThresholdUsd();
    bool AllowInterchangeWithPreExistingDamage(decimal totalEstimatedDamageUsd);
    string GenerateEirDigitalSignature(string interchangeFolio, string trailerNumber, string driverSignature, string inspectorSignature);
}

public class DefaultTrailerInterchangePolicy : ITrailerInterchangePolicy
{
    public int GetFreeDaysAllowed(string lineCountry) => 5; 
    public decimal GetDefaultDailyPerDiemUsd(string lineCountry) => 45.00m;
    public bool RequiresHighSecurityCtpatInspection() => false;
    public bool RequiresPhotographicEvidenceForAllDamages() => false; 
    public int GetMinimumInspectionQuadrants() => 4; 
    public decimal GetMaximumMinorDamageThresholdUsd() => 150.00m;
    public bool AllowInterchangeWithPreExistingDamage(decimal totalEstimatedDamageUsd) => totalEstimatedDamageUsd <= 500.00m;

    public string GenerateEirDigitalSignature(string interchangeFolio, string trailerNumber, string driverSignature, string inspectorSignature)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var raw = $"VTX-EIR:{interchangeFolio}:{trailerNumber}:{driverSignature}:{inspectorSignature}:{DateTime.UtcNow:yyyyMMdd}";
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}

public class StrictProfileTrailerInterchangePolicy : ITrailerInterchangePolicy
{
    public int GetFreeDaysAllowed(string lineCountry) => 3; 
    public decimal GetDefaultDailyPerDiemUsd(string lineCountry) => 75.00m;
    public bool RequiresHighSecurityCtpatInspection() => true;
    public bool RequiresPhotographicEvidenceForAllDamages() => true; 
    public int GetMinimumInspectionQuadrants() => 7; 
    public decimal GetMaximumMinorDamageThresholdUsd() => 50.00m;
    public bool AllowInterchangeWithPreExistingDamage(decimal totalEstimatedDamageUsd) => totalEstimatedDamageUsd <= 200.00m;

    public string GenerateEirDigitalSignature(string interchangeFolio, string trailerNumber, string driverSignature, string inspectorSignature)
    {
        using var hmac = System.Security.Cryptography.SHA256.Create();
        var raw = $"VTX-EIR-SPEC:{interchangeFolio}:{trailerNumber}:{driverSignature}:{inspectorSignature}:{DateTime.UtcNow:yyyyMMddHH}";
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash = hmac.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}
