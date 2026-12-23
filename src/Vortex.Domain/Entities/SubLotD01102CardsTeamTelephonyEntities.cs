using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo de sistemas externos con soporte de tarjetas (e_sistemasExternos / stp_TarjetaSistema_list).
/// </summary>
public class ExternalCardSystemCatalogItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ExternalSystemCode { get; set; } = string.Empty;
    public string SystemName { get; set; } = string.Empty;
    public bool HasCards { get; set; } = true;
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
/// Catálogo de productos por sistema externo (stp_ProductosXSistemaExterno).
/// </summary>
public class ExternalCardProductCatalogItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ExternalSystemId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string DefaultCardType { get; set; } = string.Empty;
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
/// Registro canónico de tarjetas de sistemas externos (e_tarjetas_externos / abcTarjetas.aspx).
/// </summary>
public class ExternalSystemCardRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public DateTime RegistrationDateUtc { get; set; }
    public int ExternalSystemId { get; set; }
    public int? ProductId { get; set; }
    public string CardType { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";
    public string? DeactivationReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Relación de asignación de tarjetas externas a trabajadores (r_tarjeta_externos_Trabajador).
/// </summary>
public class ExternalSystemCardWorkerAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ExternalCardId { get; set; }
    public int EmployeeId { get; set; }
    public DateTime AssignmentStartUtc { get; set; }
    public DateTime? AssignmentEndUtc { get; set; }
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
/// Registro canónico de tarjetas comerciales Lowe's (e_tarjetasLowes / abcTarjetasLowes.aspx).
/// </summary>
public class LowesCorporateCard : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public DateTime RegistrationDateUtc { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string? DeactivationReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Relación de asignación de tarjetas Lowe's a trabajadores (r_tarjetaLowes_Trabajador).
/// </summary>
public class LowesCardWorkerAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int LowesCardId { get; set; }
    public int EmployeeId { get; set; }
    public DateTime AssignmentStartUtc { get; set; }
    public DateTime? AssignmentEndUtc { get; set; }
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
/// Bitácora histórica de cambios de conformación Team (e_Team_Historico / abcTeam.aspx).
/// </summary>
public class FleetTeamCompositionHistory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TeamId { get; set; }
    public int TractorUnitId { get; set; }
    public int? DollyId { get; set; }
    public int? Trailer1Id { get; set; }
    public int? Trailer2Id { get; set; }
    public int PrimaryOperatorId { get; set; }
    public int? SecondaryOperatorId { get; set; }
    public bool StatusReg { get; set; } = true;
    public bool IsMultipleTripsAllowed { get; set; }
    public int? ProjectId { get; set; }
    public string ActionType { get; set; } = "CREATE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Relación de accesorios vinculados a una asignación de telefonía (r_Telefono_Asignacion_Accesorios).
/// </summary>
public class MobileTelephonyAssignmentAccessory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AssignmentId { get; set; }
    public int AccessoryId { get; set; }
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
/// Documentos digitales adjuntos a resguardos de telefonía (r_Telefono_Asignacion_Documentos).
/// </summary>
public class MobileTelephonyAssignmentDocument : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AssignmentId { get; set; }
    public string FileType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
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
/// Catálogo de compañías proveedoras de telefonía celular (tipo_CompaniaTelefonia).
/// </summary>
public class MobileTelephonyCarrierCatalogItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CarrierCode { get; set; } = string.Empty;
    public string CarrierName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
