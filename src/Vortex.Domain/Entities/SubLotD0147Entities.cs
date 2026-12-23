using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Ajustes y recepciones de entrada a almacén con o sin orden de compra (e_EntradaAlmacen / e_TemporalEntradaAlmacen).
/// Paridad 1:1 con abcEntradaAlmacen.aspx y abcEntradasAlmacenSinOrdenesdeCompra.aspx.
/// </summary>
public class WarehouseReceiptAdjustmentRecord : Entity<long>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public long WarehouseStoreId { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty;
    public string? PurchaseOrderFolio { get; set; }
    public string? InvoiceSeries { get; set; }
    public string? InvoiceFolio { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public decimal InvoiceSubtotal { get; set; }
    public decimal InvoiceTaxAmount { get; set; }
    public decimal InvoiceTotal { get; set; }
    public bool WithoutInvoice { get; set; }
    public bool WithoutPurchaseOrder { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int? SupplierId { get; set; }
    public string ReceivedByEmployee { get; set; } = string.Empty;
    public string Status { get; set; } = "APLICADO";
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Bitácora y asignación de movimientos de entrada y salida de vehículos en patio (e_EntradaSalidaPatio).
/// Paridad 1:1 con abcEntradasSalidasPatios.aspx y stp_EntradaSalidaPatio_Insert_v2 / stp_validaEspacioEnPatio_v1.
/// </summary>
public class YardVehicleMovementRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ParkingTerminalId { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string TruckEconomicNumber { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string LicensePlates { get; set; } = string.Empty;
    public string OperationType { get; set; } = "ENTRADA";
    public string BlockName { get; set; } = string.Empty;
    public string StallName { get; set; } = string.Empty;
    public string RowName { get; set; } = string.Empty;
    public string WarehouseLocation { get; set; } = string.Empty;
    public DateTime? VesselDepartureDate { get; set; }
    public string Status { get; set; } = "EN_PATIO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
