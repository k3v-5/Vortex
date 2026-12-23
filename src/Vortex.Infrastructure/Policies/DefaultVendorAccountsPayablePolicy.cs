using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultVendorAccountsPayablePolicy : IVendorAccountsPayablePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public decimal DualApprovalThreshold => 50000m;

    public VendorInvoiceValidationResult ValidateVendorInvoiceForAcceptance(VendorFiscalInvoice invoice)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(invoice.VendorRfc))
        {
            errors.Add("El RFC del emisor/proveedor es mandatorio.");
        }

        if (string.IsNullOrWhiteSpace(invoice.FiscalUuid))
        {
            errors.Add("El UUID fiscal SAT del comprobante es mandatorio.");
        }

        if (invoice.TotalAmount <= 0)
        {
            errors.Add("El total de la factura del proveedor debe ser mayor a cero.");
        }

        if (invoice.SatStatus == SatValidationStatus.ListedInEfosArt69B)
        {
            errors.Add("Bloqueo fiscal: El RFC del proveedor se encuentra listado en presunción o definitivo EFOS Art. 69-B del CFF.");
        }

        if (invoice.SatStatus == SatValidationStatus.CancelledInSat)
        {
            errors.Add("Bloqueo fiscal: El comprobante del proveedor se encuentra cancelado ante el SAT.");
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
            errors.Add("El monto a autorizar para pago debe ser mayor a cero.");
        }

        if (amountToAuthorize > invoice.PendingBalance)
        {
            errors.Add($"El monto a autorizar (${amountToAuthorize:N2}) no puede exceder el saldo insoluto de la factura (${invoice.PendingBalance:N2}).");
        }

        bool requiresDualApproval = amountToAuthorize > 50000m;
        string? approvalReason = requiresDualApproval
            ? "Política E1: Pagos mayores a $50,000 MXN requieren autorización del Gerente Administrativo."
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

        decimal maxApplicable = Math.Min(customerInvoice.TotalAmount, vendorInvoice.PendingBalance);

        if (amountToNeteo > maxApplicable)
        {
            return new NeteoValidationResult(
                IsAllowed: false,
                RejectionReason: $"El importe a compensar (${amountToNeteo:N2}) excede el tope de los saldos insolutos disponibles (${maxApplicable:N2}).",
                MaxPermittedNeteoAmount: maxApplicable);
        }

        return new NeteoValidationResult(
            IsAllowed: true,
            RejectionReason: null,
            MaxPermittedNeteoAmount: maxApplicable);
    }
}
