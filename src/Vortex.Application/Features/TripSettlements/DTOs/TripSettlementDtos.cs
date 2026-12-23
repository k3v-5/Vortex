using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.TripSettlements.DTOs;

public record PartnerTripSettlementDto
{
    public int Id { get; init; }
    public string Folio { get; init; } = string.Empty;
    public DateTime SettlementDate { get; init; }
    public int PartnerId { get; init; }
    public string PartnerName { get; init; } = string.Empty;
    public string PartnerTaxId { get; init; } = string.Empty;
    public string SettlementType { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public decimal TotalFreightRevenue { get; init; }
    public decimal TotalPerceptions { get; init; }
    public decimal TotalDeductions { get; init; }
    public decimal NetPayableAmount { get; init; }
    public string Currency { get; init; } = "MXN";
    public decimal ExchangeRate { get; init; }
    public string PaymentMethod { get; init; } = string.Empty;
    public string BankAccountClabe { get; init; } = string.Empty;
    public string? Remarks { get; init; }
    public int CompanyId { get; init; }

    public List<PartnerTripSettlementDetailDto> Details { get; init; } = new();
    public List<PartnerSettlementDeductionExpenseDto> Deductions { get; init; } = new();
    public List<PartnerSettlementAuthorizationLogDto> AuthorizationLogs { get; init; } = new();
}

public record PartnerTripSettlementDetailDto
{
    public int Id { get; init; }
    public int SettlementId { get; init; }
    public int TripId { get; init; }
    public string AssignmentOrderFolio { get; init; } = string.Empty;
    public string WaybillFolio { get; init; } = string.Empty;
    public DateTime TripDate { get; init; }
    public string EconomicNumber { get; init; } = string.Empty;
    public string OperatorName { get; init; } = string.Empty;
    public string RouteOrigin { get; init; } = string.Empty;
    public string RouteDestination { get; init; } = string.Empty;
    public decimal FreightAmount { get; init; }
    public decimal ManeuverCharges { get; init; }
    public decimal OperatorSalaryDeduction { get; init; }
    public decimal PartnerCommissionRate { get; init; }
    public decimal PartnerGrossEarnings { get; init; }
}

public record PartnerSettlementDeductionExpenseDto
{
    public int Id { get; init; }
    public int SettlementId { get; init; }
    public int ExpenseConceptId { get; init; }
    public string ExpenseConceptName { get; init; } = string.Empty;
    public string ExpenseCategory { get; init; } = string.Empty;
    public string VoucherFolio { get; init; } = string.Empty;
    public DateTime ExpenseDate { get; init; }
    public decimal Amount { get; init; }
    public bool IsDeductible { get; init; }
    public string? TaxVoucherUuid { get; init; }
    public string? SupplierTaxId { get; init; }
    public string? SupplierName { get; init; }
}

public record PartnerSettlementAuthorizationLogDto
{
    public int Id { get; init; }
    public int SettlementId { get; init; }
    public int AuthorizedByUserId { get; init; }
    public string AuthorizedByUserName { get; init; } = string.Empty;
    public string AuthorizationLevel { get; init; } = string.Empty;
    public DateTime AuthorizationDateUtc { get; init; }
    public string Decision { get; init; } = string.Empty;
    public string? Reason { get; init; }
    public decimal AuthorizedAmount { get; init; }
    public string PreviousStatus { get; init; } = string.Empty;
    public string NewStatus { get; init; } = string.Empty;
}

public record CargoLasherReceiptDto
{
    public int Id { get; init; }
    public string ReceiptFolio { get; init; } = string.Empty;
    public int LasherWorkerId { get; init; }
    public string LasherWorkerName { get; init; } = string.Empty;
    public string LasherWorkerTaxId { get; init; } = string.Empty;
    public int YardLocationId { get; init; }
    public string YardLocationName { get; init; } = string.Empty;
    public string OperationType { get; init; } = string.Empty;
    public DateTime ManeuverDate { get; init; }
    public string VehiclePlates { get; init; } = string.Empty;
    public string EconomicNumber { get; init; } = string.Empty;
    public string WaybillFolio { get; init; } = string.Empty;
    public decimal GrossPayAmount { get; init; }
    public decimal TaxWithheld { get; init; }
    public decimal NetPayAmount { get; init; }
    public int? ReceiptGroupId { get; init; }
    public string Status { get; init; } = string.Empty;
    public int CompanyId { get; init; }
}

public record CargoLasherReceiptGroupDto
{
    public int Id { get; init; }
    public string GroupFolio { get; init; } = string.Empty;
    public DateTime PeriodStartDate { get; init; }
    public DateTime PeriodEndDate { get; init; }
    public int TotalReceiptsCount { get; init; }
    public decimal TotalGrossAmount { get; init; }
    public decimal TotalWithholdingAmount { get; init; }
    public decimal TotalGroupAmount { get; init; }
    public string GroupStatus { get; init; } = string.Empty;
    public string DispersalMethod { get; init; } = string.Empty;
    public int CompanyId { get; init; }
}

public record CargoLasherConceptCatalogDto
{
    public int Id { get; init; }
    public string ConceptCode { get; init; } = string.Empty;
    public string ConceptName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal StandardRate { get; init; }
    public bool RequiresVehiclePlate { get; init; }
    public bool IsActive { get; init; }
    public int CompanyId { get; init; }

    public bool IsPerception { get; init; }
    public bool IsExpense { get; init; }
    public bool IsAdvance { get; init; }
    public bool IsDeduction { get; init; }
    public bool IsPromissoryNoteRelated { get; init; }
    public bool RequiresVoucher { get; init; }
    public bool BreakdownTaxes { get; init; }
    public bool SubjectToDiot { get; init; }
    public bool IsExemptVat { get; init; }
    public decimal VatRate { get; init; }
    public decimal IncomeTaxRate { get; init; }
    public decimal VatRetentionRate { get; init; }
    public bool HasIeps { get; init; }
    public bool AppliesToLogbook { get; init; }
    public bool AppliesToTrip { get; init; }
    public bool AppliesToSettlement { get; init; }
    public bool IsExtraExpense { get; init; }
    public string CfdiReportCode { get; init; } = string.Empty;
    public bool IsTaxable { get; init; }
    public bool IsIncome { get; init; }
    public int? RelatedAccountId { get; init; }
    public int? AnnualDeductionId { get; init; }
    public int? GroupDeductionId { get; init; }
}

public record UpsertCargoLasherConceptRequest
{
    public int? Id { get; init; }
    public int CompanyId { get; init; } = 1;
    public string ConceptCode { get; init; } = string.Empty;
    public string ConceptName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal StandardRate { get; init; }
    public bool RequiresVehiclePlate { get; init; } = true;
    public bool IsActive { get; init; } = true;

    public bool IsPerception { get; init; }
    public bool IsExpense { get; init; }
    public bool IsAdvance { get; init; }
    public bool IsDeduction { get; init; }
    public bool IsPromissoryNoteRelated { get; init; }
    public bool RequiresVoucher { get; init; }
    public bool BreakdownTaxes { get; init; }
    public bool SubjectToDiot { get; init; }
    public bool IsExemptVat { get; init; }
    public decimal VatRate { get; init; }
    public decimal IncomeTaxRate { get; init; }
    public decimal VatRetentionRate { get; init; }
    public bool HasIeps { get; init; }
    public bool AppliesToLogbook { get; init; }
    public bool AppliesToTrip { get; init; }
    public bool AppliesToSettlement { get; init; }
    public bool IsExtraExpense { get; init; }
    public string CfdiReportCode { get; init; } = string.Empty;
    public bool IsTaxable { get; init; }
    public bool IsIncome { get; init; }
    public int? RelatedAccountId { get; init; }
    public int? AnnualDeductionId { get; init; }
    public int? GroupDeductionId { get; init; }
}

public record TreasurySettlementBankLayoutDto
{
    public int Id { get; init; }
    public string LayoutFolio { get; init; } = string.Empty;
    public string BankEntity { get; init; } = string.Empty;
    public string SettlementType { get; init; } = string.Empty;
    public DateTime GeneratedDateUtc { get; init; }
    public int TotalBeneficiariesCount { get; init; }
    public decimal TotalDispersedAmount { get; init; }
    public string Currency { get; init; } = "MXN";
    public string FileHashMd5 { get; init; } = string.Empty;
    public string DownloadToken { get; init; } = string.Empty;
    public string LayoutStatus { get; init; } = string.Empty;
    public int CompanyId { get; init; }
    public List<TreasuryBankLayoutBeneficiaryItemDto> Items { get; init; } = new();
}

public record TreasuryBankLayoutBeneficiaryItemDto
{
    public int Id { get; init; }
    public int LayoutId { get; init; }
    public string BeneficiaryName { get; init; } = string.Empty;
    public string BeneficiaryTaxId { get; init; } = string.Empty;
    public string ClabeAccount { get; init; } = string.Empty;
    public string BankCode { get; init; } = string.Empty;
    public decimal DispersedAmount { get; init; }
    public string ConceptReference { get; init; } = string.Empty;
    public string PaymentFolio { get; init; } = string.Empty;
    public string ItemStatus { get; init; } = string.Empty;
}

public record CreatePartnerTripSettlementRequest
{
    public int PartnerId { get; init; }
    public string PartnerName { get; init; } = string.Empty;
    public string PartnerTaxId { get; init; } = string.Empty;
    public string SettlementType { get; init; } = "SOCIO_PERMISIONARIO";
    public string BankAccountClabe { get; init; } = string.Empty;
    public string? Remarks { get; init; }
    public int CompanyId { get; init; } = 1;
    public List<CreatePartnerTripDetailItem> Trips { get; init; } = new();
    public List<CreatePartnerDeductionItem> Deductions { get; init; } = new();
}

public record CreatePartnerTripDetailItem
{
    public int TripId { get; init; }
    public string AssignmentOrderFolio { get; init; } = string.Empty;
    public string WaybillFolio { get; init; } = string.Empty;
    public DateTime TripDate { get; init; }
    public string EconomicNumber { get; init; } = string.Empty;
    public string OperatorName { get; init; } = string.Empty;
    public string RouteOrigin { get; init; } = string.Empty;
    public string RouteDestination { get; init; } = string.Empty;
    public decimal FreightAmount { get; init; }
    public decimal ManeuverCharges { get; init; }
    public decimal OperatorSalaryDeduction { get; init; }
    public decimal PartnerCommissionRate { get; init; } = 0.85m;
}

public record CreatePartnerDeductionItem
{
    public int ExpenseConceptId { get; init; }
    public string ExpenseConceptName { get; init; } = string.Empty;
    public string ExpenseCategory { get; init; } = "Combustible";
    public string VoucherFolio { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public bool IsDeductible { get; init; } = true;
    public string? TaxVoucherUuid { get; init; }
    public string? SupplierTaxId { get; init; }
    public string? SupplierName { get; init; }
}

public record AuthorizePartnerTripSettlementRequest
{
    public int SettlementId { get; init; }
    public int UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string UserRole { get; init; } = "FINANZAS"; 
    public string Decision { get; init; } = "AUTORIZADA"; 
    public string? Reason { get; init; }
    public int CompanyId { get; init; } = 1;
}

public record CreateCargoLasherReceiptRequest
{
    public int LasherWorkerId { get; init; }
    public string LasherWorkerName { get; init; } = string.Empty;
    public string LasherWorkerTaxId { get; init; } = string.Empty;
    public int YardLocationId { get; init; }
    public string YardLocationName { get; init; } = string.Empty;
    public string OperationType { get; init; } = "AMARRE";
    public string VehiclePlates { get; init; } = string.Empty;
    public string EconomicNumber { get; init; } = string.Empty;
    public string WaybillFolio { get; init; } = string.Empty;
    public decimal GrossPayAmount { get; init; }
    public int CompanyId { get; init; } = 1;
}

public record GroupCargoLasherReceiptsRequest
{
    public DateTime PeriodStartDate { get; init; }
    public DateTime PeriodEndDate { get; init; }
    public List<int> ReceiptIds { get; init; } = new();
    public int CompanyId { get; init; } = 1;
}

public record GenerateTreasuryLayoutRequest
{
    public string BankEntity { get; init; } = "BBVA";
    public string SettlementType { get; init; } = "SOCIOS";
    public List<int> SourceIds { get; init; } = new();
    public int CompanyId { get; init; } = 1;
}
