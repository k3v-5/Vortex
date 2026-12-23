using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Extensión contable, bancaria y de compensación para solicitudes completas de depósito directo
/// (<c>abcSolicitudDepositosDirectosCompleto.aspx</c>, tabla normalizada desde <c>e_SolicitudDepositoDirecto</c>).
/// </summary>
[Table("DirectDepositCompleteProfiles", Schema = "Treasury")]
public class DirectDepositCompleteProfile : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DirectDepositRequestId { get; set; }
    public DirectDepositRequest? DirectDepositRequest { get; set; }

    public int? WithdrawalBankAccountId { get; set; }

    [Required]
    [MaxLength(20)]
    public string Currency { get; set; } = "PESOS";

    [Column(TypeName = "decimal(18, 6)")]
    public decimal ExchangeRate { get; set; } = 1.000000m;

    public int? CheckNumber { get; set; }

    [MaxLength(60)]
    public string CheckFormatCode { get; set; } = "FORMATO-STD";

    public DateTime DepositDateUtc { get; set; } = DateTime.UtcNow;

    public int? ExpenseConceptId { get; set; }
    public int? OperatorAgreementId { get; set; }

    [MaxLength(60)]
    public string? DepositReference { get; set; }

    public int? TreasuryDepositId { get; set; }
    public int? LinkedJournalVoucherId { get; set; }
    public int? LinkedBankMovementId { get; set; }
    public int? LinkedVendorPayableId { get; set; }

    public bool IsBalanceCompensation { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal CompensationAmount { get; set; }

    [MaxLength(300)]
    public string CompensationNotes { get; set; } = string.Empty;

    public bool CreateVendorPayableCxp { get; set; }
    public bool SkipPolicyByBankAccount { get; set; }
    public int? AccountingFiscalYear { get; set; }
    public int? AccountingPeriodNumber { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Archivo de evidencia adjunto a una solicitud de depósito directo (<c>pickDepDirectosAdjuntarEvidencia.aspx</c>).
/// </summary>
[Table("DirectDepositEvidenceFiles", Schema = "Treasury")]
public class DirectDepositEvidenceFile : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DirectDepositRequestId { get; set; }
    public DirectDepositRequest? DirectDepositRequest { get; set; }

    [Required]
    [MaxLength(200)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ContentType { get; set; } = "application/octet-stream";

    [MaxLength(20)]
    public string FileExtension { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }
    public byte[] FileContentBytes { get; set; } = Array.Empty<byte>();

    [MaxLength(500)]
    public string StoragePath { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Bitácora histórica de impresiones de etiquetas/cheques (<c>stp_Historial_FormatoEtiqueta_Select</c>).
/// </summary>
[Table("DirectDepositLabelPrintHistories", Schema = "Treasury")]
public class DirectDepositLabelPrintHistory : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DirectDepositRequestId { get; set; }
    public DirectDepositRequest? DirectDepositRequest { get; set; }

    public int? BankAccountId { get; set; }
    public int? CheckNumber { get; set; }

    [Required]
    [MaxLength(120)]
    public string LabelFormatName { get; set; } = "FORMATO-STD";

    [Required]
    [MaxLength(100)]
    public string PrintedBy { get; set; } = "SYSTEM";

    public DateTime PrintedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(300)]
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Solicitud de depósito de reembolso con candados de estatus (<c>abcSolicitudDepositosReembolso.aspx</c>).
/// </summary>
[Table("DirectDepositReimbursementRequests", Schema = "Treasury")]
public class DirectDepositReimbursementRequest : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(40)]
    public string Folio { get; set; } = string.Empty;

    public int EmployeeId { get; set; }

    [Required]
    [MaxLength(200)]
    public string EmployeeName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string CostCenterOrArea { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string ExpenseConceptName { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string ReimbursementCategory { get; set; } = "GASTOS_RUTA";

    [MaxLength(60)]
    public string PeriodLabel { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(20)]
    public string Currency { get; set; } = "MXN";

    [Required]
    [MaxLength(30)]
    public string WorkflowStatus { get; set; } = "CAPTURADA";

    public DateTime? RequestedAtUtc { get; set; }
    [MaxLength(100)]
    public string? RequestedBy { get; set; }
    public bool NotificationDispatched { get; set; }
    public int? LinkedDirectDepositRequestId { get; set; }

    [MaxLength(500)]
    public string Observations { get; set; } = string.Empty;

    [MaxLength(128)]
    public string AuditDigestSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
