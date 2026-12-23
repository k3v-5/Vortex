using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy e_DocumentosISO_DisposicionAlTermino parity entity (abcDocumentosISODisposicionalTermino.aspx / stp_DocumentosISO_DisposicionAlTerminodeRetencionGuardar).
/// Represents final document disposition action catalogs upon retention expiration.
/// </summary>
public class IsoDocumentFinalDispositionCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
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
/// Legacy e_DocumentosISO_RegistoControl parity entity (abcDocumentosISORegistroSinControl.aspx / stp_DocumentosISO_Registro_SinControlImpreso_Guardar_v1).
/// Represents uncontrolled printed document copy control catalog items.
/// </summary>
public class IsoDocumentUncontrolledCopyControlCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
