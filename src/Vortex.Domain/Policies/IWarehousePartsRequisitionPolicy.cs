using System;

namespace Vortex.Domain.Policies;

public interface IWarehousePartsRequisitionPolicy
{
    int CompanyId { get; }
    decimal MaxDirectEntryWithoutPurchaseOrderAmount { get; }
    bool RequiresSerialNumberForMajorComponents { get; }
    bool RequiresInspectionCertificateForRecoveredParts { get; }
    bool RequiresDualApprovalForDirectEntries { get; }
    int MaxTransferTransitDaysAllowed { get; }
    bool IsStockBelowMinimumAlert(decimal currentStock, decimal minimumStock);
    bool CanAutoApproveRequisition(decimal totalEstimatedCost, string priority);
    bool ValidateTransferDiscrepancy(decimal sentQuantity, decimal receivedQuantity);
}
