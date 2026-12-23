using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Encabezado de lote de salidas de patio (<c>abcSalidasPatio.aspx</c> / <c>stp_SalidaPatio_Insert_v1</c>).
/// </summary>
public class YardDepartureBatchLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ParkingTerminalId { get; set; }
    public string LicensePlates { get; set; } = string.Empty;
    public string OperationType { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string TruckEconomicNumber { get; set; } = string.Empty;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public DateTime DepartureDateUtc { get; set; } = DateTime.UtcNow;
    public string Comments { get; set; } = string.Empty;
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
/// Detalle de unidades/VIN incluidos en una salida de patio (<c>stp_SalidaPatio_Insert_Detalle_v1</c>).
/// </summary>
public class YardDepartureDetailLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardDepartureBatchId { get; set; }
    public int YardVehicleMovementId { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string PreviousEntryStatus { get; set; } = "EN_PATIO";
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
/// Extensión 1:1 sobre <see cref="TerminalYardSpottingMovement"/> para paridad con <c>abcSeguimientoMovimientosPatio.aspx</c>
/// (<c>stp_SeguimientoMovimientoPatio_insert_v3</c>, <c>stp_SeguimientoMovimientosPatio_select_v2</c>, <c>stp_SeguimientoMovimientosPatioHistorico_select_v1</c>).
/// </summary>
public class TerminalYardSpottingLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SpottingMovementId { get; set; }
    public int? OriginLocationId { get; set; }
    public string OriginName { get; set; } = string.Empty;
    public int? DestinationLocationId { get; set; }
    public string DestinationName { get; set; } = string.Empty;
    public string TripTypeCode { get; set; } = string.Empty;
    public string TripTypeName { get; set; } = string.Empty;
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public string EconomicUnit { get; set; } = string.Empty;
    public string LegacyStatus { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Asociación de pedidos/contenedores a un movimiento de patio (<c>stp_SeguimientoMovimientoPatioPedido_insert_v1</c>,
/// <c>stp_SeguiemientoPatioPedidos_delete_v1</c>).
/// </summary>
public class TerminalYardMovementOrderLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SpottingMovementId { get; set; }
    public int OrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string ContainerNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
