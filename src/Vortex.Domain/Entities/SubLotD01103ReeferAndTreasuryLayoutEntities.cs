using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Canonical fleet unit subtype class (maps legacy e_ClaseSubTipoUnidades).
/// </summary>
public class FleetUnitSubTypeClass : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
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
/// Canonical treasury layout template (maps legacy e_Layout_Tesoreria).
/// </summary>
public class TreasuryLayoutTemplate : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BankId { get; set; }
    public string BankCode { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string LayoutName { get; set; } = string.Empty;
    public string TreasuryType { get; set; } = "ANTICIPOS_GASTOS";
    public bool IsSameBank { get; set; } = true;
    public string FileExtension { get; set; } = "txt";
    public string FieldDelimiter { get; set; } = "|";
    public bool IncludeHeader { get; set; }
    public bool IncludeSummary { get; set; }
    public string? LegacyLayoutCode { get; set; }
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
/// Canonical treasury layout generation archive (maps legacy e_HistoricoLayout_Tesoreria).
/// </summary>
public class TreasuryLayoutExecutionArchive : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TreasuryScope { get; set; } = "ANTICIPOS_GASTOS";
    public string BatchToken { get; set; } = string.Empty;
    public int? TreasuryLayOutBatchId { get; set; }
    public int WithdrawalBankAccountId { get; set; }
    public int? LayoutTemplateId { get; set; }
    public bool IsSameBank { get; set; } = true;
    public int ItemsCount { get; set; }
    public decimal TotalAmount { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string LayoutContent { get; set; } = string.Empty;
    public string ContentSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
    public string GeneratedBy { get; set; } = "SYSTEM";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Canonical treasury layout deposit lifecycle item for petty cash and advance/expense dispersal.
/// </summary>
public class TreasuryLayoutDepositItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TreasuryScope { get; set; } = "ANTICIPOS_GASTOS";
    public string SourceEntityType { get; set; } = "ADVANCE_DEPOSIT";
    public int SourceEntityId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string DepositKind { get; set; } = "ANTICIPO";
    public string BusinessUnitName { get; set; } = string.Empty;

    public int BeneficiaryEmployeeId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public int DestinationBankId { get; set; }
    public string DestinationBankName { get; set; } = string.Empty;
    public string BeneficiaryBankAccount { get; set; } = string.Empty;
    public string BeneficiaryClabe { get; set; } = string.Empty;
    public string BeneficiaryCardNumber { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public bool BankReadyFlag { get; set; } = true;
    public bool AccountingReadyFlag { get; set; } = true;

    public string? BatchToken { get; set; }
    public int? WithdrawalBankAccountId { get; set; }
    public int? LayoutTemplateId { get; set; }
    public string PaymentMethodCode { get; set; } = "TRANSFERENCIA";
    public int? CheckNumber { get; set; }
    public string? CheckFormatCode { get; set; }
    public string? ReferenceNumber { get; set; }

    public DateTime? DepositDateUtc { get; set; }
    public DateTime? MovementDateUtc { get; set; }
    public DateTime? LayoutGeneratedAtUtc { get; set; }
    public string? LayoutGeneratedBy { get; set; }
    public DateTime? ReferenceSavedAtUtc { get; set; }
    public string? ReferenceSavedBy { get; set; }

    public int? LinkedBankMovementId { get; set; }
    public int? LinkedJournalVoucherId { get; set; }
    public bool HasJournalVoucher { get; set; }
    public int? LinkedAgreementId { get; set; }
    public int? LinkedSettlementId { get; set; }
    public bool HasPendingExpenseSettlement { get; set; }

    public string Status { get; set; } = "PENDIENTE";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
