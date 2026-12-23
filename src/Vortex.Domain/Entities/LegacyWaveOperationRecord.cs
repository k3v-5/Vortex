using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Registro operacional desacoplado para flujos legados Wave 17-26 multi-módulo.
/// Sustituye el almacenamiento polimórfico previo sobre DigitalAttachmentRecords.
/// </summary>
public class LegacyWaveOperationRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ModuleKey { get; set; } = string.Empty;
    public string ReferenceId { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string OperationCategory { get; set; } = string.Empty;
    public string OperationSubType { get; set; } = string.Empty;
    public string OperationName { get; set; } = string.Empty;
    public string FormatTag { get; set; } = string.Empty;
    public string ReferencePath { get; set; } = string.Empty;
    public DateTime? EffectiveDate { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Activo";
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
