using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class PartnerTripSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string Folio { get; set; } = string.Empty;
    public DateTime SettlementDate { get; set; } = DateTime.UtcNow;
    public int PartnerId { get; set; }
    public string PartnerName { get; set; } = string.Empty;
    public string PartnerTaxId { get; set; } = string.Empty;
    public string SettlementType { get; set; } = "SOCIO_PERMISIONARIO"; 
    public string Status { get; set; } = "BORRADOR"; 

    public decimal TotalFreightRevenue { get; set; }
    public decimal TotalPerceptions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPayableAmount { get; set; }

    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public string PaymentMethod { get; set; } = "TRANSFERENCIA_SPEI";
    public string BankAccountClabe { get; set; } = string.Empty;

    public string? Remarks { get; set; }
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<PartnerTripSettlementDetail> Details { get; set; } = new();
    public List<PartnerSettlementDeductionExpense> Deductions { get; set; } = new();
    public List<PartnerSettlementAuthorizationLog> AuthorizationLogs { get; set; } = new();
}

public class PartnerTripSettlementDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int SettlementId { get; set; }
    public int TripId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public string WaybillFolio { get; set; } = string.Empty;
    public DateTime TripDate { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string RouteOrigin { get; set; } = string.Empty;
    public string RouteDestination { get; set; } = string.Empty;

    public decimal FreightAmount { get; set; }
    public decimal ManeuverCharges { get; set; }
    public decimal OperatorSalaryDeduction { get; set; }
    public decimal PartnerCommissionRate { get; set; } = 0.85m;
    public decimal PartnerGrossEarnings { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PartnerSettlementDeductionExpense : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int SettlementId { get; set; }
    public int ExpenseConceptId { get; set; }
    public string ExpenseConceptName { get; set; } = string.Empty;
    public string ExpenseCategory { get; set; } = "Combustible"; 
    public string VoucherFolio { get; set; } = string.Empty;
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }
    public bool IsDeductible { get; set; } = true;
    public string? TaxVoucherUuid { get; set; }
    public string? SupplierTaxId { get; set; }
    public string? SupplierName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PartnerSettlementAuthorizationLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int SettlementId { get; set; }
    public int AuthorizedByUserId { get; set; }
    public string AuthorizedByUserName { get; set; } = string.Empty;
    public string AuthorizationLevel { get; set; } = "FINANZAS"; 
    public DateTime AuthorizationDateUtc { get; set; } = DateTime.UtcNow;
    public string Decision { get; set; } = "AUTORIZADA"; 
    public string? Reason { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public string PreviousStatus { get; set; } = "EN_AUTORIZACION";
    public string NewStatus { get; set; } = "AUTORIZADA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoLasherReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string ReceiptFolio { get; set; } = string.Empty;
    public int LasherWorkerId { get; set; }
    public string LasherWorkerName { get; set; } = string.Empty;
    public string LasherWorkerTaxId { get; set; } = string.Empty;
    public int YardLocationId { get; set; }
    public string YardLocationName { get; set; } = string.Empty;
    public string OperationType { get; set; } = "AMARRE"; 
    public DateTime ManeuverDate { get; set; } = DateTime.UtcNow;
    public string VehiclePlates { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public string WaybillFolio { get; set; } = string.Empty;

    public decimal GrossPayAmount { get; set; }
    public decimal TaxWithheld { get; set; }
    public decimal NetPayAmount { get; set; }

    public int? ReceiptGroupId { get; set; }
    public string Status { get; set; } = "GENERADO"; 
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoLasherReceiptGroup : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string GroupFolio { get; set; } = string.Empty;
    public DateTime PeriodStartDate { get; set; }
    public DateTime PeriodEndDate { get; set; }
    public int TotalReceiptsCount { get; set; }
    public decimal TotalGrossAmount { get; set; }
    public decimal TotalWithholdingAmount { get; set; }
    public decimal TotalGroupAmount { get; set; }

    public string GroupStatus { get; set; } = "ABIERTO"; 
    public string DispersalMethod { get; set; } = "LAYOUT_BANCARIO";
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoLasherConceptCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal StandardRate { get; set; }
    public bool RequiresVehiclePlate { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public int CompanyId { get; set; } = 1;

    public bool IsPerception { get; set; }
    public bool IsExpense { get; set; }
    public bool IsAdvance { get; set; }
    public bool IsDeduction { get; set; }
    public bool IsPromissoryNoteRelated { get; set; }
    public bool RequiresVoucher { get; set; }
    public bool BreakdownTaxes { get; set; }
    public bool SubjectToDiot { get; set; }
    public bool IsExemptVat { get; set; }
    public decimal VatRate { get; set; }
    public decimal IncomeTaxRate { get; set; }
    public decimal VatRetentionRate { get; set; }
    public bool HasIeps { get; set; }
    public bool AppliesToLogbook { get; set; }
    public bool AppliesToTrip { get; set; }
    public bool AppliesToSettlement { get; set; }
    public bool IsExtraExpense { get; set; }
    public string CfdiReportCode { get; set; } = string.Empty;
    public bool IsTaxable { get; set; }
    public bool IsIncome { get; set; }
    public int? RelatedAccountId { get; set; }
    public int? AnnualDeductionId { get; set; }
    public int? GroupDeductionId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TreasurySettlementBankLayout : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string LayoutFolio { get; set; } = string.Empty;
    public string BankEntity { get; set; } = "BBVA"; 
    public string SettlementType { get; set; } = "SOCIOS"; 
    public DateTime GeneratedDateUtc { get; set; } = DateTime.UtcNow;
    public int TotalBeneficiariesCount { get; set; }
    public decimal TotalDispersedAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string FileHashMd5 { get; set; } = string.Empty;
    public string DownloadToken { get; set; } = string.Empty;
    public string LayoutStatus { get; set; } = "GENERADO"; 
    public int CompanyId { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<TreasuryBankLayoutBeneficiaryItem> Items { get; set; } = new();
}

public class TreasuryBankLayoutBeneficiaryItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int LayoutId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryTaxId { get; set; } = string.Empty;
    public string ClabeAccount { get; set; } = string.Empty;
    public string BankCode { get; set; } = string.Empty;
    public decimal DispersedAmount { get; set; }
    public string ConceptReference { get; set; } = string.Empty;
    public string PaymentFolio { get; set; } = string.Empty;
    public string ItemStatus { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PartnerSettlementCompanyConfiguration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public bool RequireDualApprovalAboveThreshold { get; set; } = true;
    public decimal DualApprovalThresholdAmount { get; set; } = 50000m;
    public bool AutoDeductOperatorSalary { get; set; } = true;
    public decimal MaxAdvanceAllowedPercentage { get; set; } = 70m;
    public string TreasuryLayoutBankFormat { get; set; } = "BBVA_MULTICASH";
    public decimal DefaultWithholdingRate { get; set; } = 0.0125m; 
    public bool EnforceExpenseXmlUuidValidation { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
