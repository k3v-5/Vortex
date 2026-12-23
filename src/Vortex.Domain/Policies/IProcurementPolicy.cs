using System;

namespace Vortex.Domain.Policies;

public interface IProcurementPolicy
{
    int CompanyId { get; }
    decimal Level1ApprovalLimit { get; }
    decimal Level2ApprovalLimit { get; }
    decimal DualApprovalThreshold { get; }
    bool RequiresStrictCostCenterOrUnit { get; }
    bool RequiresCertifiedVendor { get; }

    int GetRequiredQuotationsCount(decimal estimatedAmount);
    bool RequiresDualApproval(decimal totalAmount);
    bool ValidateOrderApproval(decimal amount, string? firstAuthorizer, string? secondAuthorizer);
}
