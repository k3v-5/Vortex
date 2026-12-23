using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultProcurementPolicy : IProcurementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public decimal Level1ApprovalLimit => 25000.00m;
    public decimal Level2ApprovalLimit => 100000.00m;
    public decimal DualApprovalThreshold => 100000.00m;
    public bool RequiresStrictCostCenterOrUnit => false;
    public bool RequiresCertifiedVendor => false;

    public int GetRequiredQuotationsCount(decimal estimatedAmount)
    {
        if (estimatedAmount < 10000.00m) return 1;
        if (estimatedAmount < 50000.00m) return 2;
        return 3;
    }

    public bool RequiresDualApproval(decimal totalAmount)
    {
        return totalAmount > DualApprovalThreshold;
    }

    public bool ValidateOrderApproval(decimal amount, string? firstAuthorizer, string? secondAuthorizer)
    {
        if (string.IsNullOrWhiteSpace(firstAuthorizer))
            return false;

        if (RequiresDualApproval(amount))
        {
            return !string.IsNullOrWhiteSpace(secondAuthorizer) &&
                   !string.Equals(firstAuthorizer.Trim(), secondAuthorizer.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        return true;
    }
}
