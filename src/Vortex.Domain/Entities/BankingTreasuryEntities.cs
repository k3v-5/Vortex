using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BankInternalTransfer : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TransferFolio { get; set; } = string.Empty; 

    public int SourceBankAccountId { get; set; }
    public string SourceAccountNumber { get; set; } = string.Empty;
    public string SourceBankName { get; set; } = string.Empty;
    public string SourceCurrency { get; set; } = "MXN";
    public string SourceDebitReference { get; set; } = string.Empty;
    public int? SourceBankMovementId { get; set; }

    public int DestinationBankAccountId { get; set; }
    public string DestinationAccountNumber { get; set; } = string.Empty;
    public string DestinationBankName { get; set; } = string.Empty;
    public string DestinationCurrency { get; set; } = "MXN";
    public string DestinationCreditReference { get; set; } = string.Empty;
    public int? DestinationBankMovementId { get; set; }

    public decimal TransferAmount { get; set; }
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal DestinationCreditedAmount { get; set; } 
    public bool IsCurrencyExchange { get; set; } = false;

    public DateTime TransferDateUtc { get; set; } = DateTime.UtcNow;
    public string SpeiTrackingKey { get; set; } = string.Empty;
    public string Concept { get; set; } = string.Empty;
    public string PurposeCategory { get; set; } = "ConcentracionSaldos"; 

    public string Status { get; set; } = "APLICADO"; 
    public bool RequiresDualApproval { get; set; } = false;
    public bool DualApprovalGranted { get; set; } = false;
    public string? AuthorizedByUsername { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public int? AccountingJournalEntryId { get; set; }
    public string? AccountingJournalEntryFolio { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankElectronicStatementBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty; 
    public int BankAccountId { get; set; }
    public string BankAccountAlias { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;

    public int PeriodYear { get; set; }
    public int PeriodMonth { get; set; }
    public DateTime CutoffDateUtc { get; set; }
    public string SourceFileName { get; set; } = string.Empty;
    public string FileFormat { get; set; } = "CSV"; 
    public string FileChecksumSha256 { get; set; } = string.Empty;

    public decimal StatementOpeningBalance { get; set; }
    public decimal TotalDebitsAmount { get; set; }
    public decimal TotalCreditsAmount { get; set; }
    public decimal StatementClosingBalance { get; set; }

    public int TotalItemsCount { get; set; }
    public int AutomaticallyReconciledCount { get; set; }
    public int ManuallyReconciledCount { get; set; }
    public int UnreconciledItemsCount { get; set; }

    public string Status { get; set; } = "PROCESADO"; 
    public string? ProcessingSummary { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankBeneficiaryAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? BeneficiaryId { get; set; }
    public string BeneficiaryType { get; set; } = "PROVEEDOR"; 
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryRfc { get; set; } = string.Empty;

    public string InstitutionCodeSat { get; set; } = "012"; 
    public string InstitutionName { get; set; } = "BBVA México";
    public string AccountNumber { get; set; } = string.Empty;
    public string Clabe18Digits { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public string BranchOffice { get; set; } = string.Empty;
    public string AccountAlias { get; set; } = string.Empty;

    public bool IsDefault { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public bool IsValidatedWithBanxicoCep { get; set; } = false;
    public DateTime? ValidatedAtUtc { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankDisbursementLayout : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string LayoutFolio { get; set; } = string.Empty; 
    public int SourceBankAccountId { get; set; }
    public string SourceAccountNumber { get; set; } = string.Empty;
    public string BankFormatCode { get; set; } = "BBVA_PAGO_INTERBANCARIO"; 
    public string TargetPurpose { get; set; } = "PAGO_PROVEEDORES_CXP"; 

    public DateTime ExecutionDateUtc { get; set; } = DateTime.UtcNow;
    public int TotalOperationsCount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";

    public string GeneratedFilePayload { get; set; } = string.Empty;
    public string Status { get; set; } = "GENERADO"; 
    public string? BankAckTrackingFolio { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankConciliationAuditRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ConciliationFolio { get; set; } = string.Empty;
    public int BankAccountId { get; set; }
    public string BankAccountAlias { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty; 

    public decimal StatementClosingBalance { get; set; }
    public decimal BookClosingBalance { get; set; }
    public decimal DepositsInTransit { get; set; }
    public decimal OutstandingChecksInTransit { get; set; }
    public decimal AdjustedStatementBalance { get; set; }
    public decimal VarianceAmount { get; set; }
    public bool IsBalancedSquare { get; set; }

    public int TotalReconciledItems { get; set; }
    public string DigitalSealSha256 { get; set; } = string.Empty;
    public string ClosedByUsername { get; set; } = string.Empty;
    public DateTime ClosedAtUtc { get; set; } = DateTime.UtcNow;
    public string AuditComments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
