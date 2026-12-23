using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum JournalEntryType
{
    Ingreso = 1,
    Egreso = 2,
    Diario = 3,
    Ajuste = 4,
    Cierre = 5
}

public enum JournalEntryStatus
{
    Draft = 1,
    Applied = 2,
    Cancelled = 3
}

public enum AccountNature
{
    Deudora = 1,
    Acreedora = 2
}

public enum AccountClassification
{
    Activo = 1,
    Pasivo = 2,
    Capital = 3,
    ResultadosAcreedoras = 4,
    ResultadosDeudoras = 5,
    Orden = 6
}

public enum GeneralLedgerPeriodStatus
{
    Open = 1,
    Closed = 2,
    Auditing = 3
}

public enum DiotThirdPartyType
{
    ProveedorNacional = 1,
    ProveedorExtranjero = 2,
    ProveedorGlobal = 3
}

public enum DiotOperationType
{
    PrestacionServiciosProfesionales = 1,
    ArrendamientoInmuebles = 2,
    Otros = 3
}

public class AccountingJournalEntry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public JournalEntryType EntryType { get; set; }
    public DateTime EntryDateUtc { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string Concept { get; set; } = string.Empty;
    public decimal TotalDebits { get; set; }
    public decimal TotalCredits { get; set; }
    public bool IsBalanced => Math.Abs(TotalDebits - TotalCredits) < 0.01m;
    public JournalEntryStatus Status { get; set; }
    public string? SourceModule { get; set; }
    public int? SourceEntityId { get; set; }
    public string? BeneficiaryName { get; set; }
    public string? BankAccount { get; set; }
    public bool IsTemplate { get; set; }
    public bool AccountingBalanceEnabled { get; set; } = true;
    public bool FiscalBalanceEnabled { get; set; } = true;
    public string? BeneficiaryType { get; set; }
    public string? OriginSource { get; set; }
    public int? ModuleId { get; set; }
    public int? DirectPaymentPayableInvoiceId { get; set; }
    public int? ReversedFromJournalEntryId { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancelledByUser { get; set; }
    public string CryptographicHash { get; set; } = string.Empty;

    public ICollection<AccountingJournalEntryItem> Items { get; set; } = new List<AccountingJournalEntryItem>();
    public ICollection<AccountingJournalEntryVoucher> Vouchers { get; set; } = new List<AccountingJournalEntryVoucher>();

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccountingJournalEntryItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int AccountingJournalEntryId { get; set; }
    public AccountingJournalEntry? JournalEntry { get; set; }
    public int LineNumber { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? CostCenterCode { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string LineConcept { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AccountingJournalEntryVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int AccountingJournalEntryId { get; set; }
    public AccountingJournalEntry? JournalEntry { get; set; }
    public string FiscalUuid { get; set; } = string.Empty;
    public string IssuerRfc { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime VoucherDateUtc { get; set; }
    public string? PaymentMethodSat { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GeneralLedgerAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? ParentAccountCode { get; set; }
    public int Level { get; set; }
    public AccountNature Nature { get; set; }
    public AccountClassification Classification { get; set; }
    public bool IsPostable { get; set; } 
    public string SatGroupCode { get; set; } = string.Empty; 
    public string? SatGroupDescription { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GeneralLedgerPeriod : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public GeneralLedgerPeriodStatus Status { get; set; } = GeneralLedgerPeriodStatus.Open;

    public bool IsBankingClosed { get; set; }
    public bool IsAccountsPayableClosed { get; set; }
    public bool IsAccountsReceivableClosed { get; set; }
    public bool IsPayrollClosed { get; set; }
    public bool IsBillingClosed { get; set; }

    public DateTime? ClosedAtUtc { get; set; }
    public string? ClosedByUser { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DiotVendorOperationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public DiotThirdPartyType ThirdPartyType { get; set; }
    public DiotOperationType OperationType { get; set; }
    public decimal BasePaidAt16Vat { get; set; }
    public decimal BasePaidAt8VatBorder { get; set; }
    public decimal BasePaidAt0Vat { get; set; }
    public decimal ExemptAmount { get; set; }
    public decimal RetainedVatAmount { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public string FiscalUuid { get; set; } = string.Empty;
    public string CryptographicHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
