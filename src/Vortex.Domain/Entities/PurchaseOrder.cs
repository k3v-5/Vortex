using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class PurchaseOrder : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; private set; }
    public string Folio { get; private set; } = string.Empty;
    public DateTime OrderDateUtc { get; private set; } = DateTime.UtcNow;
    public DateTime? PromisedDeliveryDateUtc { get; private set; }
    public string Status { get; private set; } = "BORRADOR"; 

    public int SupplierId { get; private set; }
    public string SupplierName { get; private set; } = string.Empty;

    public int RequesterId { get; private set; }
    public string RequesterName { get; private set; } = string.Empty;
    public int WarehouseId { get; private set; }
    public string WarehouseName { get; private set; } = string.Empty;
    public string Destination { get; private set; } = string.Empty; 
    public string Currency { get; private set; } = "MXN";
    public decimal ExchangeRate { get; private set; } = 1.0m;
    public string? Notes { get; private set; }

    public PurchaseOrderTotals Totals { get; private set; } = null!;

    private readonly List<PurchaseOrderItem> _items = new();
    public IReadOnlyCollection<PurchaseOrderItem> Items => _items.AsReadOnly();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    private PurchaseOrder() { }

    public PurchaseOrder(
        int companyId,
        string folio,
        int supplierId,
        string supplierName,
        int requesterId,
        string requesterName,
        int warehouseId,
        string warehouseName,
        string destination,
        string currency,
        string? notes,
        string currentUser,
        DateTime? promisedDeliveryDate = null)
    {
        CompanyId = companyId;
        Folio = folio.Trim();
        SupplierId = supplierId;
        SupplierName = supplierName.Trim();
        RequesterId = requesterId;
        RequesterName = requesterName.Trim();
        WarehouseId = warehouseId;
        WarehouseName = warehouseName.Trim();
        Destination = destination.Trim();
        Currency = string.IsNullOrWhiteSpace(currency) ? "MXN" : currency.Trim().ToUpperInvariant();
        Notes = notes?.Trim();
        PromisedDeliveryDateUtc = promisedDeliveryDate;
        CreatedBy = currentUser;
        CreatedAtUtc = DateTime.UtcNow;

        Totals = new PurchaseOrderTotals(this);
    }

    public void AddItem(
        int productId,
        string productCode,
        string description,
        decimal quantity,
        decimal unitPrice,
        decimal taxPercentage,
        string currentUser)
    {
        if (Status is "RECIBIDA" or "CANCELADA")
            throw new InvalidOperationException($"No se pueden agregar partidas a una orden con estatus '{Status}'.");

        var item = new PurchaseOrderItem(
            this,
            productId,
            productCode,
            description,
            quantity,
            unitPrice,
            taxPercentage,
            currentUser);

        _items.Add(item);
        RecalculateTotals(currentUser);
    }

    public void RecalculateTotals(string currentUser)
    {
        var subtotal = _items.Sum(i => i.Subtotal);
        var tax = _items.Sum(i => i.Tax);
        var total = subtotal + tax;

        Totals.UpdateAmounts(subtotal, tax, total, currentUser);
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = currentUser;
    }

    public void SetApprovalStatus(bool requiresApproval, bool isApproved, string? approver, string? reason, string currentUser)
    {
        Totals.SetApproval(requiresApproval, isApproved, approver, reason, currentUser);

        if (requiresApproval && !isApproved)
        {
            Status = "PENDIENTE_AUTORIZACION";
        }
        else if (isApproved)
        {
            Status = "AUTORIZADA";
        }
        else if (Status != "RECIBIDA" && Status != "CANCELADA")
        {
            Status = "BORRADOR";
        }

        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = currentUser;
    }

    public void Authorize(string approver)
    {
        if (Status != "PENDIENTE_AUTORIZACION" && Status != "BORRADOR")
            throw new InvalidOperationException($"Solo se pueden autorizar órdenes en estatus BORRADOR o PENDIENTE_AUTORIZACION. Actual: '{Status}'.");

        Totals.Authorize(approver);
        Status = "AUTORIZADA";
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = approver;
    }

    public void MarkReceived(string currentUser)
    {
        if (Status != "AUTORIZADA" && Status != "PARCIAL")
            throw new InvalidOperationException($"Solo se puede recibir mercancía de una orden AUTORIZADA o PARCIAL. Estatus actual: '{Status}'.");

        Status = "RECIBIDA";
        foreach (var item in _items)
        {
            item.MarkReceived(currentUser);
        }
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = currentUser;
    }

    public void Cancel(string reason, string currentUser)
    {
        if (Status is "RECIBIDA" or "CANCELADA")
            throw new InvalidOperationException($"No se puede cancelar una orden con estatus '{Status}'.");

        Status = "CANCELADA";
        Notes = string.IsNullOrEmpty(Notes) ? $"Cancelada: {reason}" : $"{Notes} | Cancelada: {reason}";
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = currentUser;
    }
}

public class PurchaseOrderTotals : Entity<int>, IAuditableEntity
{
    public int PurchaseOrderId { get; private set; }
    public PurchaseOrder PurchaseOrder { get; private set; } = null!;

    public decimal Subtotal { get; private set; }
    public decimal Tax { get; private set; }
    public decimal Total { get; private set; }

    public bool RequiresApproval { get; private set; }
    public bool IsApproved { get; private set; }
    public string? ApprovedBy { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public string? ApprovalReason { get; private set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    private PurchaseOrderTotals() { }

    public PurchaseOrderTotals(PurchaseOrder order)
    {
        PurchaseOrder = order;
        CreatedAtUtc = DateTime.UtcNow;
        CreatedBy = order.CreatedBy;
    }

    public void UpdateAmounts(decimal subtotal, decimal tax, decimal total, string currentUser)
    {
        Subtotal = decimal.Round(subtotal, 2, MidpointRounding.AwayFromZero);
        Tax = decimal.Round(tax, 2, MidpointRounding.AwayFromZero);
        Total = decimal.Round(total, 2, MidpointRounding.AwayFromZero);
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = currentUser;
    }

    public void SetApproval(bool requiresApproval, bool isApproved, string? approver, string? reason, string currentUser)
    {
        RequiresApproval = requiresApproval;
        IsApproved = isApproved;
        ApprovedBy = isApproved ? approver : null;
        ApprovedAtUtc = isApproved ? DateTime.UtcNow : null;
        ApprovalReason = reason;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = currentUser;
    }

    public void Authorize(string approver)
    {
        RequiresApproval = true;
        IsApproved = true;
        ApprovedBy = approver;
        ApprovedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = approver;
    }
}

public class PurchaseOrderItem : Entity<int>, IAuditableEntity
{
    public int PurchaseOrderId { get; private set; }
    public PurchaseOrder PurchaseOrder { get; private set; } = null!;

    public int ProductId { get; private set; }
    public string ProductCode { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TaxPercentage { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal Tax { get; private set; }
    public decimal Total { get; private set; }
    public string Status { get; private set; } = "PENDIENTE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    private PurchaseOrderItem() { }

    public PurchaseOrderItem(
        PurchaseOrder purchaseOrder,
        int productId,
        string productCode,
        string description,
        decimal quantity,
        decimal unitPrice,
        decimal taxPercentage,
        string currentUser)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "La cantidad debe ser mayor a cero.");
        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "El precio unitario no puede ser negativo.");

        PurchaseOrder = purchaseOrder;
        ProductId = productId;
        ProductCode = productCode.Trim();
        Description = description.Trim();
        Quantity = quantity;
        UnitPrice = decimal.Round(unitPrice, 4, MidpointRounding.AwayFromZero);
        TaxPercentage = decimal.Round(taxPercentage, 2, MidpointRounding.AwayFromZero);

        Subtotal = decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);
        Tax = decimal.Round(Subtotal * (taxPercentage / 100m), 2, MidpointRounding.AwayFromZero);
        Total = Subtotal + Tax;

        CreatedBy = currentUser;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkReceived(string currentUser)
    {
        Status = "RECIBIDO";
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = currentUser;
    }
}
