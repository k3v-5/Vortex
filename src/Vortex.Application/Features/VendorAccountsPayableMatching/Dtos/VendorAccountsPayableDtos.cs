using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.VendorAccountsPayableMatching.Dtos
{
    public record VendorPayableInvoiceDto(
        int Id,
        int CompanyId,
        int BeneficiaryId,
        string VendorRfc,
        string VendorName,
        string InvoiceSeries,
        string InvoiceFolio,
        string? UuidFiscal,
        DateTime IssueDate,
        DateTime DueDate,
        DateTime ReceptionDate,
        DateTime? ApprovalDate,
        DateTime? PaymentDate,
        string Currency,
        decimal ExchangeRate,
        decimal Subtotal,
        decimal TaxIva,
        decimal TaxRetIva,
        decimal TaxRetIsr,
        decimal TotalAmount,
        decimal CurrentBalance,
        decimal PaidAmount,
        string Status,
        int? ExpenseConceptId,
        string? ExpenseConceptName,
        bool HasXml,
        bool HasPdf,
        string? XmlStoragePath,
        string? PdfStoragePath,
        bool IsWithoutXml,
        bool IsConsignment,
        bool IsLeasing,
        bool IsExternalMaintenance,
        string? PaymentMethodSat,
        string? PaymentFormSat,
        string? Notes,
        string? ApprovalNotes,
        string? AuthorizedBy,
        int LinkedTripsCount,
        int MatchedOrdersCount
    );

    public record VendorPayableTripAssociationDto(
        int Id,
        int CompanyId,
        int VendorPayableInvoiceId,
        int TripId,
        string TripFolio,
        string? OperatorName,
        string? TractorUnitCode,
        decimal AllocatedAmount,
        string Currency,
        string AssociationType,
        string Status,
        string? ValidatedBy,
        DateTime? ValidatedAtUtc,
        string? ValidationNotes
    );

    public record VendorPayablePurchaseOrderMatchDto(
        int Id,
        int CompanyId,
        int VendorPayableInvoiceId,
        int PurchaseOrderId,
        string PurchaseOrderFolio,
        int? WarehouseReceptionId,
        string? WarehouseReceptionFolio,
        decimal MatchedAmount,
        decimal VarianceAmount,
        decimal TolerancePercentage,
        string MatchStatus,
        string? DiscrepancyReason,
        string? AuthorizedBy,
        DateTime? AuthorizedAtUtc
    );

    public record VendorPayablePaymentApplicationDto(
        int Id,
        int CompanyId,
        int VendorPayableInvoiceId,
        int? DisbursementAccountId,
        string PaymentReference,
        DateTime PaymentDate,
        decimal AppliedAmount,
        decimal ExchangeRate,
        decimal AppliedAmountMxn,
        string PaymentType,
        int? BankLayoutId,
        string? TreasuryTransactionFolio,
        string? PaymentComplementUuid,
        string Status,
        string? AppliedBy,
        string? Notes
    );

    public record VendorPayableCustomerNettingDto(
        int Id,
        int CompanyId,
        int VendorPayableInvoiceId,
        int CustomerReceivableInvoiceId,
        string CustomerFolio,
        string CustomerRfc,
        string CustomerName,
        string NettingFolio,
        DateTime NettingDate,
        decimal NettingAmount,
        string Currency,
        decimal ExchangeRate,
        string? AccountingPolicyNumber,
        string Status,
        string? RequestedBy,
        string? ApprovedBy,
        string? CancellationReason,
        string? Notes
    );

    public record VendorPayableExpenseConceptDto(
        int Id,
        int CompanyId,
        string ConceptCode,
        string ConceptName,
        string? Description,
        string? AccountingAccountCode,
        bool IsDeductible,
        bool RequiresXmlValidation,
        bool RequiresTripAssociation,
        bool IsActive
    );

    public record VendorPayableSplitRecordDto(
        int Id,
        int CompanyId,
        int VendorPayableInvoiceId,
        int SplitSequence,
        decimal SplitAmount,
        DateTime SplitDueDate,
        string? CostCenterCode,
        string? BusinessUnitCode,
        string Status,
        string? Notes
    );

    public record AccountsPayableAgingSummaryDto(
        decimal TotalOutstandingBalance,
        decimal CurrentNotDueAmount,
        decimal Overdue1To30Days,
        decimal Overdue31To60Days,
        decimal Overdue61To90Days,
        decimal OverdueMoreThan90Days,
        int TotalActiveInvoicesCount,
        int PendingValidationInvoicesCount,
        int AuthorizedInvoicesCount
    );

    public record CreateVendorPayableInvoiceRequest(
        int BeneficiaryId,
        string VendorRfc,
        string VendorName,
        string InvoiceSeries,
        string InvoiceFolio,
        string? UuidFiscal,
        DateTime IssueDate,
        DateTime DueDate,
        string Currency,
        decimal ExchangeRate,
        decimal Subtotal,
        decimal TaxIva,
        decimal TaxRetIva,
        decimal TaxRetIsr,
        decimal TotalAmount,
        int? ExpenseConceptId,
        string? ExpenseConceptName,
        bool HasXml,
        bool HasPdf,
        bool IsWithoutXml,
        bool IsConsignment,
        bool IsLeasing,
        bool IsExternalMaintenance,
        string? PaymentMethodSat,
        string? PaymentFormSat,
        string? Notes
    );

    public record ValidateVendorInvoiceRequest(
        int InvoiceId,
        bool IsApproved,
        string? ApprovalNotes
    );

    public record LinkTripToInvoiceRequest(
        int InvoiceId,
        int TripId,
        string TripFolio,
        string? OperatorName,
        string? TractorUnitCode,
        decimal AllocatedAmount,
        string Currency,
        string AssociationType
    );

    public record MatchPurchaseOrderRequest(
        int InvoiceId,
        int PurchaseOrderId,
        string PurchaseOrderFolio,
        int? WarehouseReceptionId,
        string? WarehouseReceptionFolio,
        decimal MatchedAmount
    );

    public record ApplyPaymentToInvoiceRequest(
        int InvoiceId,
        int? DisbursementAccountId,
        string PaymentReference,
        DateTime PaymentDate,
        decimal AppliedAmount,
        decimal ExchangeRate,
        string PaymentType,
        string? TreasuryTransactionFolio,
        string? Notes
    );

    public record CreateCustomerNettingRequest(
        int VendorPayableInvoiceId,
        int CustomerReceivableInvoiceId,
        string CustomerFolio,
        string CustomerRfc,
        string CustomerName,
        decimal NettingAmount,
        string Currency,
        decimal ExchangeRate,
        string? Notes
    );

    public record SplitInvoiceRequest(
        int InvoiceId,
        List<SplitItemRequest> Splits
    );

    public record SplitItemRequest(
        decimal SplitAmount,
        DateTime SplitDueDate,
        string? CostCenterCode,
        string? BusinessUnitCode,
        string? Notes
    );

    public record SaveVendorPayableExpenseConceptLegacyRequest(
        int Id,
        string Concepto,
        string? Descripcion,
        int? IdCuenta,
        string? Cuenta,
        string? User
    );

    public record VendorPayableExpenseConceptLegacyDto(
        int Id,
        int CompanyId,
        string Concepto,
        string? Descripcion,
        int? IdCuenta,
        string? Cuenta,
        string Message
    );
}
