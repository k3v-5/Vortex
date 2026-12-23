using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultProcurementApprovalPolicy : IProcurementApprovalPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public decimal SingleLevelApprovalThreshold => 25000.0m;
    public decimal TwoLevelApprovalThreshold => 100000.0m;
    public decimal PriceVarianceTolerancePercent => 5.0m;
    public bool RequiresFiscalUuidValidation => true;
    public bool RequiresMandatoryWarrantyForCriticalParts => false;
    public int MaxPaymentTermsDaysAllowed => 60;

    public int CalculateRequiredApprovalLevels(decimal totalAmount)
    {
        if (totalAmount <= SingleLevelApprovalThreshold) return 1;
        if (totalAmount <= TwoLevelApprovalThreshold) return 2;
        return 3;
    }

    public bool CanAutoApprovePurchaseOrder(decimal totalAmount)
    {
        return totalAmount <= 5000.0m;
    }

    public bool IsPriceVarianceAcceptable(decimal agreedUnitPrice, decimal invoicedUnitPrice)
    {
        if (agreedUnitPrice <= 0) return true;
        var diff = Math.Abs(invoicedUnitPrice - agreedUnitPrice);
        var percent = (diff / agreedUnitPrice) * 100.0m;
        return percent <= PriceVarianceTolerancePercent;
    }
}

public class StrictProfileProcurementApprovalPolicy : IProcurementApprovalPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public decimal SingleLevelApprovalThreshold => 10000.0m;
    public decimal TwoLevelApprovalThreshold => 50000.0m;
    public decimal PriceVarianceTolerancePercent => 0.0m; 
    public bool RequiresFiscalUuidValidation => true;
    public bool RequiresMandatoryWarrantyForCriticalParts => true;
    public int MaxPaymentTermsDaysAllowed => 30;

    public int CalculateRequiredApprovalLevels(decimal totalAmount)
    {
        if (totalAmount <= SingleLevelApprovalThreshold) return 1;
        if (totalAmount <= TwoLevelApprovalThreshold) return 2;
        return 3;
    }

    public bool CanAutoApprovePurchaseOrder(decimal totalAmount)
    {
        return false; 
    }

    public bool IsPriceVarianceAcceptable(decimal agreedUnitPrice, decimal invoicedUnitPrice)
    {
        return invoicedUnitPrice <= agreedUnitPrice;
    }
}
