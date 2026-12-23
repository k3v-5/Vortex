using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileCreditNoteAndRepPolicy : ICreditNoteAndRepPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;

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

        var requiresDualApproval = note.TotalAmount > 10000m;
        string? approvalReason = null;

        if (requiresDualApproval)
        {
            approvalReason = "Regla estricta E2: Notas de crédito mayores a $10,000 MXN requieren doble autorización obligatoria de Finanzas y Dirección.";
            if (!note.IsApproved)
            {
                errors.Add("No se puede timbrar la nota de crédito: requiere doble visto bueno y aprobación de Dirección Financiera.");
            }
        }

        return new CreditNoteValidationResult(
            IsValid: errors.Count == 0,
            RequiresDualApproval: requiresDualApproval,
            ApprovalReason: approvalReason,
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
                RejectionReason: "Bloqueo estricto: La factura destino se encuentra cancelada o en proceso de cancelación SAT.",
                MaxApplicableAmount: 0m);
        }

        if (invoice.Status != FreightInvoiceStatus.Stamped && invoice.Status != FreightInvoiceStatus.PendingPac)
        {
            return new CreditNoteApplicationValidationResult(
                IsAllowed: false,
                RejectionReason: "Regla estricta E2: Únicamente se pueden aplicar notas de crédito a facturas debidamente timbradas ante el SAT.",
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
                RejectionReason: "La nota de crédito no cuenta con saldo disponible.",
                MaxApplicableAmount: 0m);
        }

        var maxApplicable = Math.Min(note.AvailableBalance, invoice.TotalAmount);
        if (amountToApply > maxApplicable)
        {
            return new CreditNoteApplicationValidationResult(
                IsAllowed: false,
                RejectionReason: $"El importe a aplicar (${amountToApply:N2}) supera el saldo permitido (${maxApplicable:N2}).",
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
            errors.Add("El RFC del receptor es mandatorio.");
        }

        if (string.IsNullOrWhiteSpace(receipt.ReceiverAccountOrClabe))
        {
            errors.Add("Regla estricta E2: La cuenta o CLABE receptora es obligatoria en REP 2.0 para auditoría fiscal.");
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

        if (forceFailover || consecutiveFailuresCount >= 1)
        {
            return new PacRoutingResult(
                SelectedPac: BillingPacProvider.Finkok,
                EndpointUrl: "https://facturacion.finkok.com/servicios/soap/stamp",
                IsFailover: true,
                RoutingReason: "Failover agresivo E2: Redirección inmediata a Finkok para garantizar SLA de timbrado bancario.");
        }

        return new PacRoutingResult(
            SelectedPac: BillingPacProvider.Edicom,
            EndpointUrl: "https://cfdi.edicom.com/v4/timbrado",
            IsFailover: false,
            RoutingReason: "Operación ordinaria PAC primario Edicom.");
    }
}
