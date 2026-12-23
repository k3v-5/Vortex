using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.OperatorTripSettlements.Dtos
{
    public class OperatorTripSettlementDashboardKpisDto
    {
        public decimal TotalDispersedAmountMxn { get; set; }
        public decimal TotalDispersedAmountUsd { get; set; }
        public int TotalSettlementsCount { get; set; }
        public int PendingAuthorizationCount { get; set; }
        public int ActiveDocumentHoldsCount { get; set; }
        public decimal TotalRetainedAmount { get; set; }
        public int SettledTripsCount { get; set; }
        public decimal TotalFuelDeductionsAmount { get; set; }
        public decimal TotalAdvancesDeducted { get; set; }
        public int ActivePeriodsCount { get; set; }
    }

    public class OperatorTripSettlementDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string SettlementFolio { get; set; } = string.Empty;
        public int SettlementPeriodId { get; set; }
        public string PeriodName { get; set; } = string.Empty;
        public int OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;
        public int TractorId { get; set; }
        public string TractorEconomicNumber { get; set; } = string.Empty;
        public string SettlementType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime SettlementDateUtc { get; set; }
        public decimal TotalFreightAmount { get; set; }
        public decimal TotalLoadedKm { get; set; }
        public decimal TotalEmptyKm { get; set; }
        public decimal GrossPayAmount { get; set; }
        public decimal TotalBonusesAmount { get; set; }
        public decimal TotalAdvancesDeduction { get; set; }
        public decimal TotalExpensesDeduction { get; set; }
        public decimal TotalFuelExcessDeduction { get; set; }
        public decimal TotalOtherDeductions { get; set; }
        public decimal NetPayableAmount { get; set; }
        public string Currency { get; set; } = "MXN";
        public decimal ExchangeRate { get; set; }
        public string? BankAccount { get; set; }
        public string? BankClabe { get; set; }
        public string? BankCode { get; set; }
        public bool HasDocumentHold { get; set; }
        public int PendingDocumentHoldCount { get; set; }
        public string? AuthorizedBy { get; set; }
        public DateTime? AuthorizedDateUtc { get; set; }
        public string? DigitalStamp { get; set; }
        public string? Observations { get; set; }
        public List<OperatorTripSettlementLineDto> Lines { get; set; } = new();
        public List<OperatorTripSettlementExpenseDto> Expenses { get; set; } = new();
        public List<OperatorTripSettlementDocumentHoldDto> DocumentHolds { get; set; } = new();
        public List<OperatorTripSettlementAuditCommentDto> Comments { get; set; } = new();
    }

    public class OperatorTripSettlementLineDto
    {
        public int Id { get; set; }
        public int OperatorTripSettlementId { get; set; }
        public int TripAssignmentOrderId { get; set; }
        public string TripFolio { get; set; } = string.Empty;
        public string WaybillNumber { get; set; } = string.Empty;
        public string OriginLocation { get; set; } = string.Empty;
        public string DestinationLocation { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public DateTime TripStartDateUtc { get; set; }
        public DateTime TripEndDateUtc { get; set; }
        public decimal LoadedKm { get; set; }
        public decimal EmptyKm { get; set; }
        public decimal BaseFreightAmount { get; set; }
        public decimal DriverCommissionRate { get; set; }
        public decimal DriverTripPayAmount { get; set; }
        public decimal SafetyBonusAmount { get; set; }
        public decimal ManeuverBonusAmount { get; set; }
        public bool IsB1CrossBorder { get; set; }
        public decimal B1CrossBorderBonusUsd { get; set; }
        public string? TrailerPlate { get; set; }
    }

    public class OperatorTripSettlementExpenseDto
    {
        public int Id { get; set; }
        public int OperatorTripSettlementId { get; set; }
        public string ConceptCode { get; set; } = string.Empty;
        public string ConceptName { get; set; } = string.Empty;
        public string ExpenseCategory { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "MXN";
        public bool HasProofVoucher { get; set; }
        public string? VoucherNumberOrUuid { get; set; }
        public string? VendorName { get; set; }
        public bool IsTaxDeductible { get; set; }
        public DateTime ExpenseDateUtc { get; set; }
        public string? Comments { get; set; }
    }

    public class OperatorTripSettlementPeriodDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int FiscalYear { get; set; }
        public int Month { get; set; }
        public int PeriodNumber { get; set; }
        public string PeriodType { get; set; } = string.Empty;
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDateUtc { get; set; }
        public DateTime EndDateUtc { get; set; }
        public DateTime CutoffDateUtc { get; set; }
        public bool IsClosed { get; set; }
        public DateTime? ClosedDateUtc { get; set; }
        public string? ClosedBy { get; set; }
        public string? DigitalClosureStamp { get; set; }
        public int TotalSettlementsCount { get; set; }
        public decimal TotalDispersedAmount { get; set; }
    }

    public class OperatorTripSettlementAuditCommentDto
    {
        public int Id { get; set; }
        public int OperatorTripSettlementId { get; set; }
        public string CommentType { get; set; } = string.Empty;
        public string CommentText { get; set; } = string.Empty;
        public string? StatusBefore { get; set; }
        public string? StatusAfter { get; set; }
        public string AuthorUserName { get; set; } = string.Empty;
        public string? AuthorRole { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }

    public class OperatorTripSettlementDocumentHoldDto
    {
        public int Id { get; set; }
        public int OperatorTripSettlementId { get; set; }
        public int TripAssignmentOrderId { get; set; }
        public string TripFolio { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string DocumentDescription { get; set; } = string.Empty;
        public bool IsDelivered { get; set; }
        public DateTime? DeliveredDateUtc { get; set; }
        public string? ReceivedBy { get; set; }
        public decimal RetentionAmount { get; set; }
        public bool IsReleased { get; set; }
        public DateTime? ReleaseDateUtc { get; set; }
        public string? ReleasedBy { get; set; }
        public string? ReasonOrNotes { get; set; }
    }

    public class OperatorTripSettlementNonFiscalLayoutDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string BatchFolio { get; set; } = string.Empty;
        public int SettlementPeriodId { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string LayoutFormat { get; set; } = string.Empty;
        public int TotalRecords { get; set; }
        public decimal TotalDispersedAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string GeneratedBy { get; set; } = string.Empty;
        public DateTime GeneratedDateUtc { get; set; }
        public string? FileChecksumSha256 { get; set; }
        public string? BankAckReference { get; set; }
    }

    public class CalculateSettlementPreviewRequest
    {
        public int CompanyId { get; set; }
        public int OperatorId { get; set; }
        public int TractorId { get; set; }
        public bool IsB1CrossBorder { get; set; }
        public decimal LoadedKm { get; set; }
        public decimal EmptyKm { get; set; }
        public decimal BaseFreightAmount { get; set; }
        public decimal ActualFuelLiters { get; set; }
        public decimal StandardFuelLiters { get; set; }
        public decimal DieselPricePerLiter { get; set; } = 24.50m;
        public List<CreateSettlementExpenseItem> Expenses { get; set; } = new();
        public List<CreateSettlementDocumentHoldItem> DocumentHolds { get; set; } = new();
    }

    public class CalculateSettlementPreviewResult
    {
        public decimal GrossPayAmount { get; set; }
        public decimal SafetyBonusAmount { get; set; }
        public decimal CrossBorderBonusAmount { get; set; }
        public decimal TotalAdvancesDeduction { get; set; }
        public decimal TotalExpensesDeduction { get; set; }
        public decimal FuelDeductionAmount { get; set; }
        public decimal TotalRetainedDocumentAmount { get; set; }
        public decimal NetPayableAmount { get; set; }
        public bool HasPendingPodHold { get; set; }
        public bool FuelExceededTolerance { get; set; }
        public decimal FuelVariancePercent { get; set; }
    }

    public class CreateOperatorTripSettlementRequest
    {
        public int CompanyId { get; set; }
        public int SettlementPeriodId { get; set; }
        public int OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;
        public int TractorId { get; set; }
        public string TractorEconomicNumber { get; set; } = string.Empty;
        public string SettlementType { get; set; } = "ORDINARIA";
        public string Currency { get; set; } = "MXN";
        public decimal ExchangeRate { get; set; } = 1.0000m;
        public string? BankAccount { get; set; }
        public string? BankClabe { get; set; }
        public string? BankCode { get; set; }
        public string? Observations { get; set; }
        public List<CreateSettlementLineItem> Lines { get; set; } = new();
        public List<CreateSettlementExpenseItem> Expenses { get; set; } = new();
        public List<CreateSettlementDocumentHoldItem> DocumentHolds { get; set; } = new();
    }

    public class CreateSettlementLineItem
    {
        public int TripAssignmentOrderId { get; set; }
        public string TripFolio { get; set; } = string.Empty;
        public string WaybillNumber { get; set; } = string.Empty;
        public string OriginLocation { get; set; } = string.Empty;
        public string DestinationLocation { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public DateTime TripStartDateUtc { get; set; }
        public DateTime TripEndDateUtc { get; set; }
        public decimal LoadedKm { get; set; }
        public decimal EmptyKm { get; set; }
        public decimal BaseFreightAmount { get; set; }
        public bool IsB1CrossBorder { get; set; }
        public string? TrailerPlate { get; set; }
        public decimal ActualFuelLiters { get; set; }
        public decimal StandardFuelLiters { get; set; }
    }

    public class CreateSettlementExpenseItem
    {
        public string ConceptCode { get; set; } = string.Empty;
        public string ConceptName { get; set; } = string.Empty;
        public string ExpenseCategory { get; set; } = "ANTICIPO";
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "MXN";
        public bool HasProofVoucher { get; set; }
        public string? VoucherNumberOrUuid { get; set; }
        public string? VendorName { get; set; }
        public bool IsTaxDeductible { get; set; }
        public string? Comments { get; set; }
    }

    public class CreateSettlementDocumentHoldItem
    {
        public int TripAssignmentOrderId { get; set; }
        public string TripFolio { get; set; } = string.Empty;
        public string DocumentType { get; set; } = "POD_FIRMADO";
        public string DocumentDescription { get; set; } = string.Empty;
        public decimal RetentionAmount { get; set; }
        public string? ReasonOrNotes { get; set; }
    }

    public class AuthorizeOperatorTripSettlementRequest
    {
        public int SettlementId { get; set; }
        public string AuthorizingUser { get; set; } = string.Empty;
        public string? AuthorizationToken { get; set; }
        public string? Notes { get; set; }
    }

    public class MassSettlementProcessRequest
    {
        public int CompanyId { get; set; }
        public int SettlementPeriodId { get; set; }
        public List<int> AssignmentOrderIds { get; set; } = new();
        public string ProcessedBy { get; set; } = "SYSTEM";
        public string? Comments { get; set; }
    }

    public class MassSettlementProcessResult
    {
        public int ProcessedCount { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public decimal TotalDispersedAmount { get; set; }
        public List<string> GeneratedSettlementFolios { get; set; } = new();
        public List<string> Errors { get; set; } = new();
    }

    public class CreateSettlementPeriodRequest
    {
        public int CompanyId { get; set; }
        public int FiscalYear { get; set; }
        public int Month { get; set; }
        public int PeriodNumber { get; set; }
        public string PeriodType { get; set; } = "SEMANAL";
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDateUtc { get; set; }
        public DateTime EndDateUtc { get; set; }
        public DateTime CutoffDateUtc { get; set; }
    }

    public class AddSettlementCommentRequest
    {
        public int SettlementId { get; set; }
        public string CommentType { get; set; } = "AUDITORIA";
        public string CommentText { get; set; } = string.Empty;
        public string AuthorUserName { get; set; } = string.Empty;
        public string? AuthorRole { get; set; }
    }

    public class ReleaseDocumentHoldRequest
    {
        public int DocumentHoldId { get; set; }
        public string ReleasedBy { get; set; } = string.Empty;
        public string? ReceivedBy { get; set; }
        public string? Notes { get; set; }
    }

    public class GenerateNonFiscalLayoutRequest
    {
        public int CompanyId { get; set; }
        public int SettlementPeriodId { get; set; }
        public string BankName { get; set; } = "BBVA";
        public string LayoutFormat { get; set; } = "TXT_STANDARD";
        public string GeneratedBy { get; set; } = "SYSTEM";
    }
}
