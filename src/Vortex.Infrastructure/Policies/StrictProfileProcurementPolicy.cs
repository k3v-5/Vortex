using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileProcurementPolicy : IProcurementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public decimal Level1ApprovalLimit => 15000.00m;
    public decimal Level2ApprovalLimit => 50000.00m;
    public decimal DualApprovalThreshold => 50000.00m;
    public bool RequiresStrictCostCenterOrUnit => true;
    public bool RequiresCertifiedVendor => true;

    public int GetRequiredQuotationsCount(decimal estimatedAmount)
    {
        if (estimatedAmount < 5000.00m) return 1;
        if (estimatedAmount < 20000.00m) return 2;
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
