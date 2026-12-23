using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultWarehousePartsRequisitionPolicy : IWarehousePartsRequisitionPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public decimal MaxDirectEntryWithoutPurchaseOrderAmount => 15000.00m;
    public bool RequiresSerialNumberForMajorComponents => true;
    public bool RequiresInspectionCertificateForRecoveredParts => true;
    public bool RequiresDualApprovalForDirectEntries => false;
    public int MaxTransferTransitDaysAllowed => 3;

    public bool IsStockBelowMinimumAlert(decimal currentStock, decimal minimumStock)
    {
        return currentStock <= minimumStock;
    }

    public bool CanAutoApproveRequisition(decimal totalEstimatedCost, string priority)
    {
        if (string.Equals(priority, "URGENT_TRIP_STOPPED", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return totalEstimatedCost <= 5000.00m;
    }

    public bool ValidateTransferDiscrepancy(decimal sentQuantity, decimal receivedQuantity)
    {
        return sentQuantity == receivedQuantity;
    }
}

public class StrictProfileWarehousePartsRequisitionPolicy : IWarehousePartsRequisitionPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public decimal MaxDirectEntryWithoutPurchaseOrderAmount => 50000.00m;
    public bool RequiresSerialNumberForMajorComponents => true;
    public bool RequiresInspectionCertificateForRecoveredParts => true;
    public bool RequiresDualApprovalForDirectEntries => true;
    public int MaxTransferTransitDaysAllowed => 5;

    public bool IsStockBelowMinimumAlert(decimal currentStock, decimal minimumStock)
    {

        return currentStock <= (minimumStock * 1.15m);
    }

    public bool CanAutoApproveRequisition(decimal totalEstimatedCost, string priority)
    {
        if (string.Equals(priority, "URGENT_TRIP_STOPPED", StringComparison.OrdinalIgnoreCase))
        {
            return totalEstimatedCost <= 25000.00m;
        }

        return totalEstimatedCost <= 2500.00m;
    }

    public bool ValidateTransferDiscrepancy(decimal sentQuantity, decimal receivedQuantity)
    {
        return sentQuantity == receivedQuantity;
    }
}
