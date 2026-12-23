using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record PurchaseApprovalResult(bool RequiresApproval, bool IsApproved, string? Reason = null);

public interface IPurchaseApprovalPolicy
{
    PurchaseApprovalResult Evaluate(PurchaseOrder order, int companyId);
}
