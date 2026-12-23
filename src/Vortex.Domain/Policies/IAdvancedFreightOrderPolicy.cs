using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IAdvancedFreightOrderPolicy
{
    decimal AdditionalChargeManagerApprovalThreshold { get; }
    bool RequiresPurchaseOrderToAuthorizeDispatch { get; }
    bool RequiresStrictEdiHashValidation { get; }
    int MaximumAllowedEdiErrorThresholdPercentage { get; }

        bool ValidateDispatchPurchaseOrder(string? purchaseOrderNumber, decimal freightAmount, out string rejectionReason);

        bool EvaluateAdditionalChargeApprovalRequirement(decimal amount, string chargeConcept, out bool requiresSeniorDirectorApproval);
}
