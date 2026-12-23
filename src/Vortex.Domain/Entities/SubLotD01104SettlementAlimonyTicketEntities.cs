using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Settlement-specific 1:1 treasury layout extension (origin LI/GE, evidence upload, CFDI uuid, label printing).
/// Maps legacy abcTesoreriaLayOutLiquidaciones, abcTesoreriaLayoutLiquidacionesNF and abcTesoreriaLayOutLiquidacionesSocios.
/// </summary>
public class SettlementTreasuryDepositExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TreasuryLayoutDepositItemId { get; set; }
    public string SettlementScope { get; set; } = "LIQUIDACIONES_FISCAL";
    public string OriginType { get; set; } = "LI";
    public int SettlementId { get; set; }
    public int? PartnerId { get; set; }

    public string? EvidenceFileName { get; set; }
    public string? EvidenceFileExtension { get; set; }
    public string? EvidenceContentBase64 { get; set; }
    public string? EvidenceSha256 { get; set; }

    public string? CfdiFiscalUuid { get; set; }
    public bool IsCfdiStamped { get; set; }
    public int CheckLabelPrintCount { get; set; }
    public DateTime? LastCheckLabelPrintedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Court-ordered alimony treasury disbursement deposit queue item.
/// Corresponds to legacy screen abcTesoreriaPensionAlimenticia.aspx.
/// </summary>
public class PayrollAlimonyTreasuryDepositLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ReceiptId { get; set; }
    public string Trabajador { get; set; } = string.Empty;
    public string NombrePensionado { get; set; } = string.Empty;
    public string? NoOficio { get; set; }
    public int IdBanco { get; set; }
    public string BancoNombre { get; set; } = string.Empty;
    public int IdCuentaRetiro { get; set; }
    public string Periodo { get; set; } = string.Empty;
    public int NoNomina { get; set; }
    public decimal ImporteNeto { get; set; }
    public DateTime FechaAplicacion { get; set; }
    public string? ConsecutivoBajio { get; set; }
    public string? Referencia { get; set; }
    public int? IdPoliza { get; set; }
    public bool EsFiniquito { get; set; }
    public bool EsTimbrado { get; set; }
    public string? BatchToken { get; set; }
    public string Estatus { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy 1:1 support/TI ticket metadata extension for abcTicket.aspx and abcTicketTI.aspx parity.
/// </summary>
public class ServiceDeskLegacyTicketMetadata : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ServiceDeskTicketId { get; set; }
    public string OriginScreen { get; set; } = "abcTicket";
    public int LegacyClientPriorityId { get; set; } = 3;
    public bool IsVisibleToClient { get; set; } = true;
    public string RequesterArea { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public string? EmailNotificationRuleCode { get; set; }
    public bool EmailNotificationQueued { get; set; }
    public string? EmailNotificationRecipient { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy binary attachment detail extension for e_DocumentosTareaTI and abcTicket uploads.
/// </summary>
public class ServiceDeskTaskAttachmentDetail : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ServiceDeskAttachmentId { get; set; }
    public string DocumentType { get; set; } = "Evidencia";
    public string FileExtension { get; set; } = ".bin";
    public string ContentBase64 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
