using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy entity for international drayage transfer movements (e_MovimientosTransfer).
/// Corresponds to legacy screen abcMovimientoTransfer.aspx.
/// </summary>
public class DrayageTransferMovementLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string? QuienSolicita { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty;
    public DateTime FechaMovimiento { get; set; }
    public int HoraMovimiento { get; set; }
    public int MinutosMovimiento { get; set; }
    public int? IdRemolque { get; set; }
    public string? Remolque { get; set; }
    public string? Linea { get; set; }
    public string TipoCarga { get; set; } = "CARGADA";
    public string Moneda { get; set; } = "MXN";
    public int IdOrigen { get; set; }
    public string? Origen { get; set; }
    public int IdDestino { get; set; }
    public string? Destino { get; set; }
    public int? IdPedido { get; set; }
    public int? IdCliente { get; set; }
    public string? Cliente { get; set; }
    public int? IdProveedorTransfer { get; set; }
    public string? ProveedorTransfer { get; set; }
    public decimal Costo { get; set; }
    public bool EsPropio { get; set; }
    public int? IdTracto { get; set; }
    public string? Tracto { get; set; }
    public string? Operador { get; set; }
    public bool EsMovimientoEnFalso { get; set; }
    public DateTime? FechaMovimientoEnFalso { get; set; }
    public string? UserMovimientoEnFalso { get; set; }
    public string? Observaciones { get; set; }
    public int? IdSolicitudServicio { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy entity for transfer segment tracking & checkpoints (e_MovimientoTransfer_Tramos).
/// Corresponds to legacy screen abcmovimientotransfertramo.aspx / brwSeguimientoMovimientoTransfer.aspx.
/// </summary>
public class DrayageTransferSegmentTrackingLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdMovimientoTransfer { get; set; }
    public string Accion { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
    public int? IdOrden { get; set; }
    public int? IdBitacora { get; set; }
    public int? IdRemolque { get; set; }
    public string? Observaciones { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy entity for preventive maintenance program header (e_Mtto_Preventivo).
/// Corresponds to legacy screen abcMttoPreventivo.aspx.
/// </summary>
public class PreventiveMaintenanceHeaderLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int CadaKM { get; set; }
    public int Aviso1 { get; set; }
    public int Aviso2 { get; set; }
    public string? Comentarios { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy entity for preventive maintenance program task detail (e_Mtto_Preventivo_Detalle).
/// Corresponds to legacy screen abcMttoPreventivo.aspx.
/// </summary>
public class PreventiveMaintenanceDetailLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdPreventivo { get; set; }
    public int IdTarea { get; set; }
    public string? Observaciones { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy entity for workshop mechanical systems (e_MTTO_Sistema).
/// Corresponds to legacy screen abcMTTOsistema.aspx.
/// </summary>
public class WorkshopMechanicalSystemLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool IsGlobalSystemRecord { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy entity for workshop maintenance tasks (e_Mtto_Tarea).
/// Corresponds to legacy screen abcMttoTarea.aspx.
/// </summary>
public class WorkshopMaintenanceTaskLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public int IdClasificacion { get; set; }
    public bool AnexarAOrdenMtto { get; set; }
    public int IdMttoSistema { get; set; }
    public int HorasEstandar { get; set; }
    public int MinutosEstandar { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
