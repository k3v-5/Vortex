using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record CreditNoteTaxCalculation(
    decimal Subtotal,
    decimal VatRate,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount);

public record CreditNoteValidationResult(
    bool IsValid,
    bool RequiresDualApproval,
    string? ApprovalReason,
    List<string> ValidationErrors);

public record CreditNoteApplicationValidationResult(
    bool IsAllowed,
    string? RejectionReason,
    decimal MaxApplicableAmount);

public record PaymentReceiptValidationResult(
    bool IsValid,
    List<string> ValidationErrors);

public interface ICreditNoteAndRepPolicy
{
    int CompanyId { get; }

    CreditNoteTaxCalculation CalculateCreditNoteTaxes(
        decimal subtotal,
        decimal vatRate,
        bool applyRetention);

    CreditNoteValidationResult ValidateCreditNoteForStamping(
        CreditNote note,
        decimal invoiceOriginalTotal);

    CreditNoteApplicationValidationResult ValidateCreditNoteApplication(
        CreditNote note,
        FreightInvoice invoice,
        decimal amountToApply);

    PaymentReceiptValidationResult ValidatePaymentReceiptForStamping(
        PaymentReceiptComplement receipt);

    PacRoutingResult DeterminePacRouting(
        BillingPacProvider requestedPac,
        bool forceFailover,
        int consecutiveFailuresCount);
}
