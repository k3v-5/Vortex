using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IVendorContraReceiptPolicy
{
    int CompanyId { get; }
    int DefaultCreditDays { get; }
    bool RequiresPurchaseOrderForContraReceipt { get; }
    decimal MinimumAmountRequiringPurchaseOrder { get; }
    bool AllowPresumedEfosForContraReceipt { get; }
    decimal MaxRoundingToleranceTaxRetention { get; }
    bool RequiresWarehouseInboundReceiptVerification { get; }
    string GetDiotDefaultVendorOperationCode(DiotVendorOperationType operationType);
    bool ValidateTaxInvoiceEligibility(VendorTaxInvoiceValidation invoice, out string validationError);
}

public class DefaultVendorContraReceiptPolicy : IVendorContraReceiptPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId; 
    public int DefaultCreditDays => 30;
    public bool RequiresPurchaseOrderForContraReceipt => true;
    public decimal MinimumAmountRequiringPurchaseOrder => 5000.0m;
    public bool AllowPresumedEfosForContraReceipt => false;
    public decimal MaxRoundingToleranceTaxRetention => 0.10m;
    public bool RequiresWarehouseInboundReceiptVerification => false;

    public string GetDiotDefaultVendorOperationCode(DiotVendorOperationType operationType) =>
        operationType switch
        {
            DiotVendorOperationType.GeneralServices => "85",
            DiotVendorOperationType.LeaseRent => "85",
            DiotVendorOperationType.GoodsAcquisition => "03",
            DiotVendorOperationType.ForeignImports => "03",
            _ => "85"
        };

    public bool ValidateTaxInvoiceEligibility(VendorTaxInvoiceValidation invoice, out string validationError)
    {
        if (invoice.SatStatus != "Vigente")
        {
            validationError = $"El CFDI {invoice.Series}-{invoice.Folio} no se encuentra 'Vigente' en el SAT (Estatus: {invoice.SatStatus}).";
            return false;
        }

        if (invoice.IsEfosBlacklisted)
        {
            validationError = $"El emisor {invoice.IssuerRfc} se encuentra listado en el Art. 69-B del CFF como EFOS: {invoice.EfosStatusDescription}.";
            return false;
        }

        if (invoice.Total <= 0)
        {
            validationError = $"El importe total del CFDI debe ser mayor a cero.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }
}

public class StrictProfileVendorContraReceiptPolicy : IVendorContraReceiptPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId; 
    public int DefaultCreditDays => 45;
    public bool RequiresPurchaseOrderForContraReceipt => true;
    public decimal MinimumAmountRequiringPurchaseOrder => 0.0m; 
    public bool AllowPresumedEfosForContraReceipt => false;
    public decimal MaxRoundingToleranceTaxRetention => 0.01m; 
    public bool RequiresWarehouseInboundReceiptVerification => true;

    public string GetDiotDefaultVendorOperationCode(DiotVendorOperationType operationType) =>
        operationType switch
        {
            DiotVendorOperationType.GeneralServices => "85",
            DiotVendorOperationType.LeaseRent => "85",
            DiotVendorOperationType.GoodsAcquisition => "03",
            DiotVendorOperationType.ForeignImports => "03",
            _ => "85"
        };

    public bool ValidateTaxInvoiceEligibility(VendorTaxInvoiceValidation invoice, out string validationError)
    {
        if (invoice.SatStatus != "Vigente")
        {
            validationError = $"El CFDI {invoice.Series}-{invoice.Folio} está cancelado o no vigente en SAT.";
            return false;
        }

        if (invoice.IsEfosBlacklisted)
        {
            validationError = $"Proveedor {invoice.IssuerRfc} bloqueado por auditoría de EFOS (CFF 69-B).";
            return false;
        }

        if (invoice.Total <= 0)
        {
            validationError = $"El total de factura debe ser estrictamente positivo.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }
}
