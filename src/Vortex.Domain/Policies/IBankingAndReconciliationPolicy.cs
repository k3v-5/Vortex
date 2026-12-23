using System;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Domain.Policies;

public interface IBankingAndReconciliationPolicy
{
    string PolicyName { get; }
    decimal MaximumAllowedReconciliationDiscrepancy { get; }
    bool RequireSupervisorTokenForReconciliationClose { get; }
    decimal InterbankTransferApprovalThreshold { get; }
    bool RequireHmacValidationOnTransfers { get; }

    string GenerateApprovalToken(int companyId, int periodId, decimal closingBalance, string user);
    bool ValidateApprovalToken(int companyId, int periodId, decimal closingBalance, string user, string token);
}

public class DefaultBankingPolicy : IBankingAndReconciliationPolicy
{
    public string PolicyName { get; set; } = "DEFAULT_BANKING_POLICY";
    public decimal MaximumAllowedReconciliationDiscrepancy { get; set; } = 1.00m;
    public bool RequireSupervisorTokenForReconciliationClose { get; set; } = false;
    public decimal InterbankTransferApprovalThreshold { get; set; } = 500000m;
    public bool RequireHmacValidationOnTransfers { get; set; } = false;

    public string GenerateApprovalToken(int companyId, int periodId, decimal closingBalance, string user)
    {
        var raw = $"BANK-{companyId}-{periodId}-{closingBalance:F2}-{user}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes)[..32];
    }

    public bool ValidateApprovalToken(int companyId, int periodId, decimal closingBalance, string user, string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;
        var expected = GenerateApprovalToken(companyId, periodId, closingBalance, user);
        return string.Equals(expected, token, StringComparison.OrdinalIgnoreCase);
    }
}

public class StrictProfileBankingPolicy : IBankingAndReconciliationPolicy
{
    public string ApprovalSalt { get; set; } = "BANKING_APPROVAL_SALT";

    public string PolicyName { get; set; } = "SPECIALIZED_BANKING_POLICY";
    public decimal MaximumAllowedReconciliationDiscrepancy { get; set; } = 0.00m;
    public bool RequireSupervisorTokenForReconciliationClose { get; set; } = true;
    public decimal InterbankTransferApprovalThreshold { get; set; } = 100000m;
    public bool RequireHmacValidationOnTransfers { get; set; } = true;

    public string GenerateApprovalToken(int companyId, int periodId, decimal closingBalance, string user)
    {
        var salt = string.IsNullOrWhiteSpace(ApprovalSalt) ? "BANKING_APPROVAL_SALT" : ApprovalSalt;
        var raw = $"BANK-SPEC-{companyId}-{periodId}-{closingBalance:F2}-{user}-{salt}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(salt));
        var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }

    public bool ValidateApprovalToken(int companyId, int periodId, decimal closingBalance, string user, string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;
        var expected = GenerateApprovalToken(companyId, periodId, closingBalance, user);
        return string.Equals(expected, token, StringComparison.OrdinalIgnoreCase);
    }
}
