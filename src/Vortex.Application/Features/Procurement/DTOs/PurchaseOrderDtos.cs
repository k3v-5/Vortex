namespace Vortex.Application.Features.Procurement.DTOs;

public record PurchaseOrderSummaryDto
{
    public int Id { get; init; }
    public int CompanyId { get; init; }
    public string Folio { get; init; } = string.Empty;
    public DateTime OrderDateUtc { get; init; }
    public DateTime? PromisedDeliveryDateUtc { get; init; }
    public string Status { get; init; } = string.Empty;
    public int SupplierId { get; init; }
    public string SupplierName { get; init; } = string.Empty;
    public int RequesterId { get; init; }
    public string RequesterName { get; init; } = string.Empty;
    public int WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public string Destination { get; init; } = string.Empty;
    public string Currency { get; init; } = "MXN";
    public decimal Subtotal { get; init; }
    public decimal Tax { get; init; }
    public decimal Total { get; init; }
    public bool RequiresApproval { get; init; }
    public bool IsApproved { get; init; }
    public int ItemCount { get; init; }
}

public record PurchaseOrderDetailsDto
{
    public int Id { get; init; }
    public int CompanyId { get; init; }
    public string Folio { get; init; } = string.Empty;
    public DateTime OrderDateUtc { get; init; }
    public DateTime? PromisedDeliveryDateUtc { get; init; }
    public string Status { get; init; } = string.Empty;
    public int SupplierId { get; init; }
    public string SupplierName { get; init; } = string.Empty;
    public int RequesterId { get; init; }
    public string RequesterName { get; init; } = string.Empty;
    public int WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public string Destination { get; init; } = string.Empty;
    public string Currency { get; init; } = "MXN";
    public decimal ExchangeRate { get; init; }
    public string? Notes { get; init; }

    public decimal Subtotal { get; init; }
    public decimal Tax { get; init; }
    public decimal Total { get; init; }
    public bool RequiresApproval { get; init; }
    public bool IsApproved { get; init; }
    public string? ApprovedBy { get; init; }
    public DateTime? ApprovedAtUtc { get; init; }
    public string? ApprovalReason { get; init; }

    public IReadOnlyList<PurchaseOrderItemDto> Items { get; init; } = Array.Empty<PurchaseOrderItemDto>();

    public DateTime CreatedAtUtc { get; init; }
    public string CreatedBy { get; init; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; init; }
    public string? UpdatedBy { get; init; }
}

public record PurchaseOrderItemDto
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public string ProductCode { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal TaxPercentage { get; init; }
    public decimal Subtotal { get; init; }
    public decimal Tax { get; init; }
    public decimal Total { get; init; }
    public string Status { get; init; } = string.Empty;
}

public record CreatePurchaseOrderRequest
{
    public int CompanyId { get; init; }
    public required string Folio { get; init; }
    public int SupplierId { get; init; }
    public required string SupplierName { get; init; }
    public int RequesterId { get; init; }
    public required string RequesterName { get; init; }
    public int WarehouseId { get; init; }
    public required string WarehouseName { get; init; }
    public required string Destination { get; init; }
    public string Currency { get; init; } = "MXN";
    public string? Notes { get; init; }
    public DateTime? PromisedDeliveryDate { get; init; }
}

public record AddPurchaseOrderItemRequest
{
    public int ProductId { get; init; }
    public required string ProductCode { get; init; }
    public required string Description { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal TaxPercentage { get; init; } = 16.0m;
}

public record UpdatePurchaseOrderStatusRequest
{
    public required string NewStatus { get; init; }
    public string? Reason { get; init; }
}
