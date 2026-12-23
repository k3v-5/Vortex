using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy e_DocumentosCliente parity entity (abcDocumentosCliente.aspx / stp_DocumentosCliente_Guarda_v1 / stp_DocumentosCliente_Elimina).
/// Represents required client documentation types, personal protective equipment (PPE) flags, and damage generation requirements.
/// </summary>
public class CustomerDocumentCatalogItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool PPE { get; set; }
    public bool GenerateDamage { get; set; }
    public int Orden { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
