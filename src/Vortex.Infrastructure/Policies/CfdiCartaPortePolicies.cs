using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCfdiCartaPortePolicy : ICfdiCartaPortePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;

    public string GetDefaultCcpVersion() => "3.1";
    public bool RequireStrictInsuranceValidation() => false;
    public bool AllowSelfTransportTraslado() => true;
    public decimal GetMaxAllowableWeightDeviationPercentage() => 5.0m;
    public bool RequireHmacTokenForOperations() => false;

    public string GenerateCartaPorteHmac(string folio, string satUuid, decimal totalWeightKg, string secretKey)
    {
        var rawData = $"{folio}|{satUuid}|{totalWeightKg:F2}|{CompanyId}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(hash);
    }
}

public class StrictProfileCfdiCartaPortePolicy : ICfdiCartaPortePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;

    public string GetDefaultCcpVersion() => "3.1";
    public bool RequireStrictInsuranceValidation() => true;
    public bool AllowSelfTransportTraslado() => true;
    public decimal GetMaxAllowableWeightDeviationPercentage() => 0.0m; 
    public bool RequireHmacTokenForOperations() => true;

    public string GenerateCartaPorteHmac(string folio, string satUuid, decimal totalWeightKg, string secretKey)
    {
        var rawData = $"VTX-SECURE|{folio}|{satUuid}|{totalWeightKg:F2}|{CompanyId}|Seguridad-FAST";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(hash);
    }
}
