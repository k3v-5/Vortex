using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCreditNoteAndRepPolicy : ICreditNoteAndRepPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;

    public CreditNoteTaxCalculation CalculateCreditNoteTaxes(
        decimal subtotal,
        decimal vatRate,
        bool applyRetention)
    {
        var vatAmount = Math.Round(subtotal * vatRate, 2, MidpointRounding.AwayFromZero);
        var retentionVatAmount = applyRetention
            ? Math.Round(subtotal * 0.04m, 2, MidpointRounding.AwayFromZero)
            : 0m;
        var totalAmount = subtotal + vatAmount - retentionVatAmount;

        return new CreditNoteTaxCalculation(
            Subtotal: subtotal,
            VatRate: vatRate,
            VatAmount: vatAmount,
            RetentionVatAmount: retentionVatAmount,
            TotalAmount: totalAmount);
    }

    public CreditNoteValidationResult ValidateCreditNoteForStamping(
        CreditNote note,
        decimal invoiceOriginalTotal)
    {
        var errors = new List<string>();

        if (note.TotalAmount <= 0)
        {
            errors.Add("El monto total de la nota de crédito debe ser estrictamente mayor a cero.");
        }

        if (string.IsNullOrWhiteSpace(note.CustomerRfc))
        {
            errors.Add("El RFC del cliente es obligatorio para el timbrado CFDI 4.0 tipo Egreso.");
        }

        if (note.Items.Count == 0)
        {
            errors.Add("La nota de crédito debe contener al menos un concepto de bonificación o descuento.");
        }

        var requiresApproval = invoiceOriginalTotal > 0 && note.TotalAmount > (invoiceOriginalTotal * 0.20m);
        string? reason = requiresApproval
            ? "El importe de la nota de crédito supera el 20% de la factura original y requiere visto bueno de jefatura."
            : null;

        return new CreditNoteValidationResult(
            IsValid: errors.Count == 0,
            RequiresDualApproval: requiresApproval,
            ApprovalReason: reason,
            ValidationErrors: errors);
    }

    public CreditNoteApplicationValidationResult ValidateCreditNoteApplication(
        CreditNote note,
        FreightInvoice invoice,
        decimal amountToApply)
    {
        if (invoice.Status == FreightInvoiceStatus.Cancelled || invoice.Status == FreightInvoiceStatus.CancellationRequested)
        {
            return new CreditNoteApplicationValidationResult(
                IsAllowed: false,
                RejectionReason: "No es posible aplicar notas de crédito a una factura cancelada o en proceso de cancelación SAT.",
                MaxApplicableAmount: 0m);
        }

        if (note.Status == CreditNoteStatus.Cancelled)
        {
            return new CreditNoteApplicationValidationResult(
                IsAllowed: false,
                RejectionReason: "La nota de crédito se encuentra cancelada.",
                MaxApplicableAmount: 0m);
        }

        if (note.AvailableBalance <= 0)
        {
            return new CreditNoteApplicationValidationResult(
                IsAllowed: false,
                RejectionReason: "La nota de crédito no cuenta con saldo disponible para aplicar.",
                MaxApplicableAmount: 0m);
        }

        var maxApplicable = Math.Min(note.AvailableBalance, invoice.TotalAmount);
        if (amountToApply > maxApplicable)
        {
            return new CreditNoteApplicationValidationResult(
                IsAllowed: false,
                RejectionReason: $"El importe a aplicar (${amountToApply:N2}) excede el límite disponible (${maxApplicable:N2}).",
                MaxApplicableAmount: maxApplicable);
        }

        return new CreditNoteApplicationValidationResult(
            IsAllowed: true,
            RejectionReason: null,
            MaxApplicableAmount: maxApplicable);
    }

    public PaymentReceiptValidationResult ValidatePaymentReceiptForStamping(
        PaymentReceiptComplement receipt)
    {
        var errors = new List<string>();

        if (receipt.TotalAmountPaid <= 0)
        {
            errors.Add("El monto total pagado en el complemento de pago debe ser mayor a cero.");
        }

        if (string.IsNullOrWhiteSpace(receipt.CustomerRfc))
        {
            errors.Add("El RFC del cliente receptor es mandatorio.");
        }

        if (receipt.RelatedDocuments.Count == 0)
        {
            errors.Add("El complemento de pago (REP 2.0) debe relacionar al menos una factura amparada (DoctoRelacionado).");
        }

        return new PaymentReceiptValidationResult(
            IsValid: errors.Count == 0,
            ValidationErrors: errors);
    }

    public PacRoutingResult DeterminePacRouting(
        BillingPacProvider requestedPac,
        bool forceFailover,
        int consecutiveFailuresCount)
    {
        if (forceFailover || consecutiveFailuresCount >= 2)
        {
            return new PacRoutingResult(
                SelectedPac: BillingPacProvider.Diverza,
                EndpointUrl: "https://pac-contingencia.diverza.com/v4/stamp",
                IsFailover: true,
                RoutingReason: "Conmutación por indisponibilidad o falla reiterada del PAC primario Edicom.");
        }

        return new PacRoutingResult(
            SelectedPac: BillingPacProvider.Edicom,
            EndpointUrl: "https://cfdi.edicom.com/v4/timbrado",
            IsFailover: false,
            RoutingReason: "Operación ordinaria PAC primario Edicom.");
    }
}
