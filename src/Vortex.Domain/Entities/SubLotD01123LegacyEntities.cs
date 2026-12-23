using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Alerta preventiva de quinta rueda y frenado en dollys (brwalertasmantenimientodollys).
/// </summary>
public class DollyMaintenanceAlertRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DollyId { get; set; }
    public string DollyNumber { get; set; } = string.Empty;
    public string DollyType { get; set; } = "A";
    public decimal FifthWheelSlackMm { get; set; }
    public string DrawbarEyeCondition { get; set; } = "OK";
    public string SafetyChainsStatus { get; set; } = "COMPLETAS";
    public decimal AirBrakeResponseMs { get; set; }
    public string OperationalStatus { get; set; } = "PREVENTIVO";
    public bool IsResolved { get; set; }
    public string? ResolvedBy { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Registro normalizado de existencias en almacén de llantas para consulta de 11 filtros (brwAlmacenLlantas).
/// </summary>
public class TireWarehouseStockLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string SubWarehouseName { get; set; } = string.Empty;
    public string TireCode { get; set; } = string.Empty;
    public string DotSerialNumber { get; set; } = string.Empty;
    public string TireName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? UnitEconomicNumber { get; set; }
    public DateTime EntryDateUtc { get; set; } = DateTime.UtcNow;
    public decimal TreadDepthMm { get; set; }
    public decimal UnitCost { get; set; }
    public string Status { get; set; } = "DISPONIBLE";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Relación 1:1 activa entre tarjeta de gastos y trabajador por empresa (brwAltaTarjetas).
/// </summary>
public class WorkerCardAssignmentLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CardId { get; set; }
    public string CardNumberMasked { get; set; } = string.Empty;
    public string CardLabel { get; set; } = string.Empty;
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public string AssignedBy { get; set; } = "SYSTEM";
    public DateTime AssignedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Relación entre comprobantes fiscales y pedidos de flete (equivalente de r_ComprobanteFiscal_Pedidos).
/// </summary>
public class InvoiceFreightOrderLinkRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int InvoiceId { get; set; }
    public int FreightOrderId { get; set; }
    public string RelationType { get; set; } = "FACTURA_PEDIDO";
    public string SourceComponent { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public bool IsReshipment { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Configuración de rangos de días para cálculo de antigüedad de saldos CxC (e_rangoFechasAntiguedadSaldos).
/// </summary>
public class ReceivableAgingBucketRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BucketName { get; set; } = string.Empty;
    public int StartDays { get; set; }
    public int EndDays { get; set; }
    public int SortOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
