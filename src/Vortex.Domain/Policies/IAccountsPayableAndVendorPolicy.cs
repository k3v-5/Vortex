using System;

namespace Vortex.Domain.Policies;

public record TaxWithholdingCalculationResult(
    decimal Subtotal,
    decimal VatAmount,
    decimal VatRetentionRate,
    decimal VatRetentionAmount,
    decimal IncomeTaxRetentionRate,
    decimal IncomeTaxRetentionAmount,
    decimal TotalAmount,
    string LegalBasis
);

public record ThreeWayMatchEvaluationResult(
    bool IsMatched,
    decimal VarianceAmount,
    decimal VariancePercent,
    string Status, 
    string Message
);

public record VendorComplianceEvaluationResult(
    bool IsApprovedForPayment,
    bool HasSatBlacklistWarning,
    bool Has32DExpirada,
    bool HasPendingComplements,
    string Status, 
    string Message
);

public interface IAccountsPayableAndVendorPolicy
{
    string PolicyName { get; }

        TaxWithholdingCalculationResult CalculateTaxWithholdings(
        decimal subtotal,
        bool isFreightService,
        bool isResicoVendor);

        ThreeWayMatchEvaluationResult ValidateThreeWayMatching(
        decimal invoiceTotal,
        decimal purchaseOrderTotal,
        decimal receivedQuantity,
        decimal billedQuantity);

        DateTime CalculateVendorPaymentDueDate(DateTime issueDate, int creditDays);

        VendorComplianceEvaluationResult ValidateVendorComplianceStatus(
        string vendorRfc,
        bool hasPositiveSatOpinion32D,
        int pendingComplementsCount);
}
