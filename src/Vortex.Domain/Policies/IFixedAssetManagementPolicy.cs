using System;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Domain.Policies;

public interface IFixedAssetManagementPolicy
{
    string PolicyName { get; }
    double MaxIdleHoursBeforeAlert { get; }
    bool RequireSupervisorTokenForDisposalInvoice { get; }
    bool AllowBackdatedDepreciation { get; }
    bool RequireHmacForDepreciationCancellation { get; }

    string GenerateApprovalToken(int companyId, int assetId, decimal amount, string user);
    bool ValidateApprovalToken(int companyId, int assetId, decimal amount, string user, string token);
}

public class DefaultFixedAssetPolicy : IFixedAssetManagementPolicy
{
    public string PolicyName { get; set; } = "DEFAULT_FIXED_ASSET_POLICY";
    public double MaxIdleHoursBeforeAlert { get; set; } = 48.0;
    public bool RequireSupervisorTokenForDisposalInvoice { get; set; } = false;
    public bool AllowBackdatedDepreciation { get; set; } = true;
    public bool RequireHmacForDepreciationCancellation { get; set; } = false;

    public string GenerateApprovalToken(int companyId, int assetId, decimal amount, string user)
    {
        var raw = $"ASSET-{companyId}-{assetId}-{amount:F2}-{user}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes)[..32];
    }

    public bool ValidateApprovalToken(int companyId, int assetId, decimal amount, string user, string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;
        var expected = GenerateApprovalToken(companyId, assetId, amount, user);
        return string.Equals(expected, token, StringComparison.OrdinalIgnoreCase);
    }
}

public class StrictProfileFixedAssetPolicy : IFixedAssetManagementPolicy
{
    public string ApprovalSalt { get; set; } = "FIXED_ASSETS_APPROVAL_SALT";

    public string PolicyName { get; set; } = "SPECIALIZED_FIXED_ASSET_POLICY";
    public double MaxIdleHoursBeforeAlert { get; set; } = 24.0;
    public bool RequireSupervisorTokenForDisposalInvoice { get; set; } = true;
    public bool AllowBackdatedDepreciation { get; set; } = false;
    public bool RequireHmacForDepreciationCancellation { get; set; } = true;

    public string GenerateApprovalToken(int companyId, int assetId, decimal amount, string user)
    {
        var salt = string.IsNullOrWhiteSpace(ApprovalSalt) ? "FIXED_ASSETS_APPROVAL_SALT" : ApprovalSalt;
        var raw = $"ASSET-SPEC-{companyId}-{assetId}-{amount:F2}-{user}-{salt}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(salt));
        var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes)[..32];
    }

    public bool ValidateApprovalToken(int companyId, int assetId, decimal amount, string user, string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;
        var expected = GenerateApprovalToken(companyId, assetId, amount, user);
        return string.Equals(expected, token, StringComparison.OrdinalIgnoreCase);
    }
}
