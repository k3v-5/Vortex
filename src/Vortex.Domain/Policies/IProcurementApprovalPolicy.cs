using System;

namespace Vortex.Domain.Policies;

public interface IProcurementApprovalPolicy
{
    int CompanyId { get; }
    decimal SingleLevelApprovalThreshold { get; }
    decimal TwoLevelApprovalThreshold { get; }
    decimal PriceVarianceTolerancePercent { get; }
    bool RequiresFiscalUuidValidation { get; }
    bool RequiresMandatoryWarrantyForCriticalParts { get; }
    int MaxPaymentTermsDaysAllowed { get; }
    int CalculateRequiredApprovalLevels(decimal totalAmount);
    bool CanAutoApprovePurchaseOrder(decimal totalAmount);
    bool IsPriceVarianceAcceptable(decimal agreedUnitPrice, decimal invoicedUnitPrice);
}
