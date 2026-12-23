namespace Vortex.Application.Features.AdvancedInventory.Dtos;

public record InventoryMarbeteLookupDto(
    int DetailId,
    int AuditId,
    string AuditFolio,
    string AuditStatus,
    bool IsAuditLocked,
    int TagNumber,
    int CountNumber,
    int ProductId,
    string ProductCode,
    string ProductName,
    string LocationAisleShelf,
    decimal TheoreticalQuantity,
    decimal PhysicalCountQuantity,
    decimal VarianceQuantity,
    decimal UnitCost,
    decimal VarianceAmount,
    string UnitOfMeasure,
    string ItemStatus
);

public record CaptureInventoryMarbeteRequest(
    int? AuditId,
    int TagNumber,
    string LocationAisleShelf,
    decimal? PhysicalCountQuantity,
    int? CountNumber,
    int? AuditorEmployeeId,
    string? AuditorEmployeeName,
    string? DiscrepancyReason,
    string? UpdatedBy
);

public record CaptureInventoryMarbeteResultDto(
    string Message,
    InventoryMarbeteLookupDto Item
);
