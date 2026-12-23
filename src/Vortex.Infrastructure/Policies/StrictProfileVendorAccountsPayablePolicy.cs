using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileVendorAccountsPayablePolicy : IVendorAccountsPayablePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public decimal DualApprovalThreshold => 30000m;

    public VendorInvoiceValidationResult ValidateVendorInvoiceForAcceptance(VendorFiscalInvoice invoice)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(invoice.VendorRfc))
        {
            errors.Add("Regla E2: RFC del proveedor emisor es mandatorio.");
        }

        if (string.IsNullOrWhiteSpace(invoice.FiscalUuid))
        {
            errors.Add("Regla E2: UUID fiscal SAT es obligatorio para ingresar a programación de CxP.");
        }

        if (invoice.TotalAmount <= 0)
        {
            errors.Add("Regla E2: El importe de la factura debe ser positivo.");
        }

        if (invoice.SatStatus == SatValidationStatus.ListedInEfosArt69B)
        {
            errors.Add("BLOQUEO DE ALTA GRAVEDAD E2: Proveedor detectado en lista negra SAT EFOS (Art. 69-B CFF). Prohibida su recepción y pago.");
        }

        if (invoice.SatStatus == SatValidationStatus.CancelledInSat)
        {
            errors.Add("Rechazo fiscal E2: La factura del proveedor se encuentra cancelada en los servidores del SAT.");
        }

        return new VendorInvoiceValidationResult(
            IsAcceptable: errors.Count == 0,
            ValidationErrors: errors);
    }

    public PaymentAuthorizationValidationResult ValidatePaymentAuthorization(
        VendorFiscalInvoice invoice,
        decimal amountToAuthorize)
    {
        var errors = new List<string>();

        if (amountToAuthorize <= 0)
        {
            errors.Add("El importe a autorizar debe ser mayor a cero.");
        }

        if (amountToAuthorize > invoice.PendingBalance)
        {
            errors.Add($"El importe solicitado (${amountToAuthorize:N2}) supera el saldo pendiente de la factura (${invoice.PendingBalance:N2}).");
        }

        if (invoice.SatStatus != SatValidationStatus.ValidActive)
        {
            errors.Add("Bloqueo de pago E2: Solo se pueden programar pagos a facturas con estatus SAT Vigente verificado.");
        }

        bool requiresDualApproval = amountToAuthorize > 30000m;
        string? approvalReason = requiresDualApproval
            ? "Regla estricta E2 (AUTORIZACION_DUAL_CXP_MAYOR_30K): Todo pago a proveedor mayor a $30,000 MXN requiere doble autorización formal de Compras y Dirección de Finanzas."
            : null;

        return new PaymentAuthorizationValidationResult(
            IsAllowed: errors.Count == 0,
            RequiresDualApproval: requiresDualApproval,
            ApprovalReason: approvalReason,
            ValidationErrors: errors);
    }

    public NeteoValidationResult ValidateNeteoApplication(
        FreightInvoice customerInvoice,
        VendorFiscalInvoice vendorInvoice,
        decimal amountToNeteo,
        string agreementReference)
    {
        if (amountToNeteo <= 0)
        {
            return new NeteoValidationResult(
                IsAllowed: false,
                RejectionReason: "El monto a netear debe ser mayor a cero.",
                MaxPermittedNeteoAmount: 0m);
        }

        if (string.IsNullOrWhiteSpace(agreementReference) || agreementReference.Trim().Length < 5)
        {
            return new NeteoValidationResult(
                IsAllowed: false,
                RejectionReason: "Regla estricta E2: La compensación mercantil requiere folio de convenio formal de compensación recíproca firmado entre las partes.",
                MaxPermittedNeteoAmount: 0m);
        }

        decimal maxApplicable = Math.Min(customerInvoice.TotalAmount, vendorInvoice.PendingBalance);

        if (amountToNeteo > maxApplicable)
        {
            return new NeteoValidationResult(
                IsAllowed: false,
                RejectionReason: $"El importe a netear (${amountToNeteo:N2}) supera el saldo disponible cruzado (${maxApplicable:N2}).",
                MaxPermittedNeteoAmount: maxApplicable);
        }

        return new NeteoValidationResult(
            IsAllowed: true,
            RejectionReason: null,
            MaxPermittedNeteoAmount: maxApplicable);
    }
}
