using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultAdvancedFreightOrderPolicy : IAdvancedFreightOrderPolicy
{
    public decimal AdditionalChargeManagerApprovalThreshold => 3000.00m;
    public bool RequiresPurchaseOrderToAuthorizeDispatch => false;
    public bool RequiresStrictEdiHashValidation => true;
    public int MaximumAllowedEdiErrorThresholdPercentage => 10;

    public bool ValidateDispatchPurchaseOrder(string? purchaseOrderNumber, decimal freightAmount, out string rejectionReason)
    {

        if (string.IsNullOrWhiteSpace(purchaseOrderNumber) && freightAmount > 50000.00m)
        {
            rejectionReason = "Advertencia de riesgo de cobro: El flete supera $50,000 sin Orden de Compra capturada.";
            return true; 
        }

        rejectionReason = string.Empty;
        return true;
    }

    public bool EvaluateAdditionalChargeApprovalRequirement(decimal amount, string chargeConcept, out bool requiresSeniorDirectorApproval)
    {

        requiresSeniorDirectorApproval = amount > 15000.00m;
        return amount >= AdditionalChargeManagerApprovalThreshold;
    }
}

public class StrictProfileAdvancedFreightOrderPolicy : IAdvancedFreightOrderPolicy
{
    public decimal AdditionalChargeManagerApprovalThreshold => 1000.00m;
    public bool RequiresPurchaseOrderToAuthorizeDispatch => true;
    public bool RequiresStrictEdiHashValidation => true;
    public int MaximumAllowedEdiErrorThresholdPercentage => 0; 

    public bool ValidateDispatchPurchaseOrder(string? purchaseOrderNumber, decimal freightAmount, out string rejectionReason)
    {
        if (string.IsNullOrWhiteSpace(purchaseOrderNumber))
        {
            rejectionReason = "Bloqueo estricto Seguridad/Automotriz: Todo despacho requiere Número de Orden de Compra (PO) autorizada.";
            return false;
        }

        rejectionReason = string.Empty;
        return true;
    }

    public bool EvaluateAdditionalChargeApprovalRequirement(decimal amount, string chargeConcept, out bool requiresSeniorDirectorApproval)
    {

        requiresSeniorDirectorApproval = amount > 5000.00m;
        return amount >= AdditionalChargeManagerApprovalThreshold;
    }
}
