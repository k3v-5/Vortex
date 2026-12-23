using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IVendorInvoicingPolicy
{
    int ValidationSlaHours { get; }
    decimal MaxAutoApprovalLimit { get; }

    (bool IsAllowed, string? BlockReason) ValidateTaxBlacklist(VendorTaxBlacklistStatus blacklistStatus);
    (bool IsValid, string? ErrorMessage) ValidatePurchaseOrderMatch(decimal invoiceTotal, decimal purchaseOrderTotal);
    (bool RequiresCarrierComplement, string? Reason) EvaluateCarrierComplementRequirement(VendorExpenseCategory category, decimal invoiceTotal);
    (bool RequiresDualApproval, string? ApproverRoleRequired) EvaluateApprovalRequirement(decimal invoiceTotal);
    decimal CalculateFreightIvaWithholding(decimal subtotal, VendorExpenseCategory category, bool isFreightCarrier);
}

public class DefaultVendorInvoicingPolicy : IVendorInvoicingPolicy
{
    public int ValidationSlaHours => 72;
    public decimal MaxAutoApprovalLimit => 15000.0m;

    public (bool IsAllowed, string? BlockReason) ValidateTaxBlacklist(VendorTaxBlacklistStatus blacklistStatus)
    {
        if (blacklistStatus == VendorTaxBlacklistStatus.Definitivo)
        {
            return (false, "Proveedor clasificado como EFOS Definitivo en Lista Negra del SAT (Art. 69-B CFF). Recepción estrictamente bloqueada.");
        }

        if (blacklistStatus == VendorTaxBlacklistStatus.Presunto)
        {
            return (true, "Advertencia: Proveedor en estatus Presunto en Lista Negra 69-B. Se requiere monitoreo preventivo.");
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidatePurchaseOrderMatch(decimal invoiceTotal, decimal purchaseOrderTotal)
    {
        var variance = Math.Abs(invoiceTotal - purchaseOrderTotal);
        var allowedVariance = Math.Max(50.0m, purchaseOrderTotal * 0.01m);

        if (variance > allowedVariance && invoiceTotal > purchaseOrderTotal)
        {
            return (false, $"Discrepancia en Orden de Compra: La factura (${invoiceTotal:F2}) excede la OC (${purchaseOrderTotal:F2}) por ${variance:F2}, superando la tolerancia permitida (${allowedVariance:F2}).");
        }

        return (true, null);
    }

    public (bool RequiresCarrierComplement, string? Reason) EvaluateCarrierComplementRequirement(VendorExpenseCategory category, decimal invoiceTotal)
    {
        if (category == VendorExpenseCategory.FletePermisionarioTercero && invoiceTotal > 30000.0m)
        {
            return (true, "Flete permisionario mayor a $30,000 MXN requiere Complemento Carta Porte adjunto.");
        }

        return (false, null);
    }

    public (bool RequiresDualApproval, string? ApproverRoleRequired) EvaluateApprovalRequirement(decimal invoiceTotal)
    {
        if (invoiceTotal > 100000.0m)
        {
            return (true, "Gerente de Finanzas y Contraloría (Factura superior a $100,000 MXN)");
        }

        return (false, "Jefe de Compras y CXP");
    }

    public decimal CalculateFreightIvaWithholding(decimal subtotal, VendorExpenseCategory category, bool isFreightCarrier)
    {
        if (category == VendorExpenseCategory.FletePermisionarioTercero || isFreightCarrier)
        {
            return Math.Round(subtotal * 0.04m, 2);
        }

        return 0m;
    }
}

public class StrictProfileVendorInvoicingPolicy : IVendorInvoicingPolicy
{
    public int ValidationSlaHours => 24;
    public decimal MaxAutoApprovalLimit => 0m;

    public (bool IsAllowed, string? BlockReason) ValidateTaxBlacklist(VendorTaxBlacklistStatus blacklistStatus)
    {
        if (blacklistStatus != VendorTaxBlacklistStatus.Limpio && blacklistStatus != VendorTaxBlacklistStatus.SentenciaFavorable)
        {
            return (false, $"Proveedor con irregularidad fiscal ante SAT ({blacklistStatus}). Se prohíbe recepción o trámite de pago.");
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidatePurchaseOrderMatch(decimal invoiceTotal, decimal purchaseOrderTotal)
    {
        var variance = Math.Abs(invoiceTotal - purchaseOrderTotal);
        if (variance > 0.01m)
        {
            return (false, $"Política estricta: La factura (${invoiceTotal:F2}) no coincide exactamente con la Orden de Compra autorizada (${purchaseOrderTotal:F2}). Discrepancia detectada: ${variance:F2}.");
        }

        return (true, null);
    }

    public (bool RequiresCarrierComplement, string? Reason) EvaluateCarrierComplementRequirement(VendorExpenseCategory category, decimal invoiceTotal)
    {
        if (category == VendorExpenseCategory.FletePermisionarioTercero || category == VendorExpenseCategory.ManiobrasYPensiones)
        {
            return (true, "Política estricta: Todo flete o maniobra tercerizada requiere Complemento Carta Porte con trazabilidad completa de orígenes, destinos y sellos de seguridad.");
        }

        return (false, null);
    }

    public (bool RequiresDualApproval, string? ApproverRoleRequired) EvaluateApprovalRequirement(decimal invoiceTotal)
    {
        if (invoiceTotal > 25000.0m)
        {
            return (true, "Doble Autorización Mancomunada Obligatoria: Gerente de Finanzas + Auditor de Cuentas por Pagar (Monto superior a $25,000 MXN)");
        }

        return (false, "Auditor de Cuentas por Pagar");
    }

    public decimal CalculateFreightIvaWithholding(decimal subtotal, VendorExpenseCategory category, bool isFreightCarrier)
    {
        if (category == VendorExpenseCategory.FletePermisionarioTercero || isFreightCarrier)
        {
            return Math.Round(subtotal * 0.04m, 2);
        }

        return 0m;
    }
}
