namespace Vortex.Domain.Entities;

public class CommercialLitigationCase
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CaseFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public string LawFirmOrAttorneyName { get; set; } = string.Empty;
    public string CourtJurisdiction { get; set; } = string.Empty; 
    public string DocketNumber { get; set; } = string.Empty; 
    public decimal TotalDebtClaimedMxn { get; set; }
    public decimal InterestRateMoratoriaMonthlyPercentage { get; set; }
    public decimal AccumulatedMoratoriumInterestMxn { get; set; }
    public string LitigationStage { get; set; } = "DemandDrafted"; 

    public DateTime FilingDateUtc { get; set; }
    public DateTime? LastActionDateUtc { get; set; }
    public DateTime? ClosedDateUtc { get; set; }
    public string LegalStrategyNotes { get; set; } = string.Empty;
    public string DigitalSignatureSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVE"; 

    public ICollection<LitigationInvoiceAttachment> Invoices { get; set; } = new List<LitigationInvoiceAttachment>();
    public ICollection<PrecautionaryEmbargoAsset> EmbargoAssets { get; set; } = new List<PrecautionaryEmbargoAsset>();
    public ICollection<RestructuredDebtAgreement> RestructuredAgreements { get; set; } = new List<RestructuredDebtAgreement>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class LitigationInvoiceAttachment
{
    public int Id { get; set; }
    public int LitigationCaseId { get; set; }
    public CommercialLitigationCase? LitigationCase { get; set; }
    public int InvoiceId { get; set; }
    public string InvoiceSeries { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public DateTime EmissionDateUtc { get; set; }
    public DateTime DueDateUtc { get; set; }
    public decimal InvoicedAmountMxn { get; set; }
    public decimal OutstandingBalanceMxn { get; set; }
    public int OverdueDaysCount { get; set; }
    public bool IsIncludedInLawsuit { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
}

public class PrecautionaryEmbargoAsset
{
    public int Id { get; set; }
    public int LitigationCaseId { get; set; }
    public CommercialLitigationCase? LitigationCase { get; set; }
    public string EmbargoFolio { get; set; } = string.Empty;
    public string AssetType { get; set; } = "BankAccounts"; 

    public string AssetDescription { get; set; } = string.Empty;
    public decimal EstimatedAssetValueMxn { get; set; }
    public DateTime EmbargoDateUtc { get; set; }
    public string OfficialActuatorName { get; set; } = string.Empty; 
    public string DepositaryTrusteeName { get; set; } = string.Empty; 
    public string CourtOrderFolio { get; set; } = string.Empty;
    public bool IsSecured { get; set; } = true;
    public DateTime? ReleasedDateUtc { get; set; }
    public string? ReleaseCourtOrderFolio { get; set; }
    public string DigitalSealSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "SECURED"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}

public class RestructuredDebtAgreement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public int? LitigationCaseId { get; set; }
    public CommercialLitigationCase? LitigationCase { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string AgreementType { get; set; } = "JudicialCourtSettlement"; 

    public decimal OriginalTotalDebtMxn { get; set; }
    public decimal AgreedDiscountQuitaMxn { get; set; }
    public decimal NetRestructuredDebtMxn { get; set; }
    public int InstallmentsCount { get; set; }
    public string PaymentFrequency { get; set; } = "Monthly"; 
    public DateTime FirstDueDateUtc { get; set; }
    public bool IsPromissoryNoteBacked { get; set; } = true;
    public int PromissoryNoteCount { get; set; }
    public bool IsApprovedByCourt { get; set; }
    public DateTime? CourtApprovalDateUtc { get; set; }
    public string CourtAgreementFolio { get; set; } = string.Empty;
    public bool IsSuspendedDueToDefault { get; set; }
    public DateTime? SuspendedDateUtc { get; set; }
    public string? SuspensionReason { get; set; }
    public string DigitalSignatureSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVE"; 

    public ICollection<PromissoryNoteInstallment> Installments { get; set; } = new List<PromissoryNoteInstallment>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PromissoryNoteInstallment
{
    public int Id { get; set; }
    public int AgreementId { get; set; }
    public RestructuredDebtAgreement? Agreement { get; set; }
    public int InstallmentNumber { get; set; }
    public string PromissoryNoteFolio { get; set; } = string.Empty;
    public DateTime DueDateUtc { get; set; }
    public decimal PrincipalAmountMxn { get; set; }
    public decimal InterestAmountMxn { get; set; }
    public decimal TotalInstallmentAmountMxn { get; set; }
    public decimal PaidAmountMxn { get; set; }
    public decimal RemainingBalanceMxn { get; set; }
    public DateTime? PaymentDateUtc { get; set; }
    public string? BankDepositReference { get; set; }
    public string Status { get; set; } = "PENDING"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}

public class UncollectibleDebtWriteOff
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string WriteOffFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int InvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public decimal OutstandingAmountMxn { get; set; }
    public string UncollectibleReason { get; set; } = "DebtorInsolvencyBankruptcy";

    public bool TaxDeductionApproved { get; set; } = true;
    public string AccountingJournalEntryFolio { get; set; } = string.Empty;
    public string AuthorizedByUser { get; set; } = string.Empty;
    public DateTime AuthorizedAtUtc { get; set; } = DateTime.UtcNow;
    public string Notes { get; set; } = string.Empty;
    public string DigitalSealSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "WRITTEN_OFF"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
