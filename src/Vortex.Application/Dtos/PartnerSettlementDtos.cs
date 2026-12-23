using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record SpecializedPartnerSettlementDto(
    int Id,
    int CompanyId,
    string Folio,
    int PartnerId,
    string PartnerName,
    string PartnerRfc,
    int TractorId,
    string TractorEconomicNumber,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    decimal TotalFreightRevenue,
    decimal FuelDeductionsAmount,
    decimal TollDeductionsAmount,
    decimal MaintenanceDeductionsAmount,
    decimal OtherExpensesAmount,
    decimal ManagementFeePercentage,
    decimal ManagementFeeAmount,
    decimal NetPayableAmount,
    string SettlementStatus,
    bool IsAuthorized,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? RejectionReason,
    string? DeauthorizedBy,
    DateTime? DeauthorizedAtUtc,
    string? DeauthorizationReason,
    string AuditDigestSha256,
    string VoucherToken,
    int? TreasuryLayoutBatchId,
    string? BankDisbursementFolio,
    DateTime CreatedAtUtc,
    string CreatedBy,
    List<SpecializedPartnerTripItemDto>? TripDetails = null,
    List<SpecializedPartnerExpenseItemDto>? DeductibleExpenses = null
);

public record SpecializedPartnerTripItemDto(
    int Id,
    int CompanyId,
    int SpecializedPartnerSettlementId,
    int TripAssignmentId,
    string WaybillNumber,
    string RouteName,
    DateTime TripCompletedDateUtc,
    decimal TotalDistanceKm,
    decimal FreightAmount,
    decimal FuelExpenseAmount,
    decimal TollExpenseAmount,
    decimal OperatorWageAmount,
    decimal NetContributionAmount,
    bool IsExcludedFromSettlement,
    string? ExclusionReason,
    string? ExcludedBy,
    DateTime? ExcludedAtUtc
);

public record SpecializedPartnerExpenseItemDto(
    int Id,
    int CompanyId,
    int SpecializedPartnerSettlementId,
    string ExpenseConceptCode,
    string ConceptDescription,
    decimal ExpenseAmount,
    string DeductionType,
    string? ReceiptFolio,
    string? InvoiceUuid,
    bool IsAuthorized,
    string? Notes
);

public record AllyCarrierSettlementDto(
    int Id,
    int CompanyId,
    string Folio,
    int AllyCarrierId,
    string CarrierName,
    string CarrierRfc,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    int TotalTripsCompleted,
    decimal TotalAgreedFreight,
    decimal RetentionTaxPercentage,
    decimal RetentionTaxAmount,
    decimal AdvanceDeductionsAmount,
    decimal ManeuverExpensesAmount,
    decimal NetDisbursementAmount,
    string SettlementStatus,
    bool IsAuthorized,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? ApprovalToken,
    bool BankBatchDispersed
);

public record YardMovementSettlementDto(
    int Id,
    int CompanyId,
    string Folio,
    int YardFacilityId,
    string YardFacilityName,
    DateTime MovementDateUtc,
    string TractorCode,
    string TrailerCode,
    string MovementTypeCode,
    int ShunterOperatorId,
    string ShunterOperatorName,
    decimal RatePerMovement,
    int MovementsCount,
    decimal TotalAmountPayable,
    string ReceiptNumber,
    string SettlementStatus
);

public record TieDownCrewSettlementDto(
    int Id,
    int CompanyId,
    string Folio,
    int CrewLeaderId,
    string CrewLeaderName,
    DateTime ServiceDateUtc,
    string TractorCode,
    string TrailerCode,
    string WaybillNumber,
    string TieDownType,
    decimal RateAmount,
    string ReceiptNumber,
    string SettlementStatus
);

public record PartnerSettlementAuditLogDto(
    int Id,
    int CompanyId,
    int SpecializedPartnerSettlementId,
    string Folio,
    string ActionType,
    string PerformedBy,
    DateTime EventTimestampUtc,
    string Comments,
    string IntegrityHash,
    string DigitalSeal
);

public record PartnerSettlementSummaryKpisDto(
    int TotalSettlementsCount,
    int PendingApprovalCount,
    int AuthorizedCount,
    decimal TotalFreightRevenueMxn,
    decimal TotalDeductionsMxn,
    decimal TotalNetDisbursedMxn,
    int AllySettlementsCount,
    decimal TotalAllyDisbursementMxn,
    int YardMovementsCount,
    decimal TotalYardMovementsAmountMxn,
    int TieDownServicesCount,
    decimal TotalTieDownAmountMxn
);

public record CreateSpecializedPartnerSettlementRequest(
    int CompanyId,
    int PartnerId,
    string PartnerName,
    string PartnerRfc,
    int TractorId,
    string TractorEconomicNumber,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    decimal TotalFreightRevenue,
    decimal FuelDeductionsAmount,
    decimal TollDeductionsAmount,
    decimal MaintenanceDeductionsAmount,
    decimal OtherExpensesAmount,
    List<CreatePartnerTripItemRequest>? Trips = null,
    List<CreatePartnerExpenseItemRequest>? Expenses = null
);

public record CreatePartnerTripItemRequest(
    int TripAssignmentId,
    string WaybillNumber,
    string RouteName,
    DateTime TripCompletedDateUtc,
    decimal TotalDistanceKm,
    decimal FreightAmount,
    decimal FuelExpenseAmount,
    decimal TollExpenseAmount,
    decimal OperatorWageAmount
);

public record CreatePartnerExpenseItemRequest(
    string ExpenseConceptCode,
    string ConceptDescription,
    decimal ExpenseAmount,
    string DeductionType,
    string? ReceiptFolio,
    string? InvoiceUuid,
    string? Notes
);

public record AuthorizeSpecializedPartnerSettlementRequest(
    int SettlementId,
    bool Approve,
    string PerformedBy,
    string? RejectionReason = null
);

public record DeauthorizePartnerSettlementRequest(
    int SettlementId,
    string PerformedBy,
    string DeauthorizationReason
);

public record ExcludeTripFromSettlementRequest(
    int TripItemId,
    string ExcludedBy,
    string ExclusionReason
);

public record AddPartnerExpenseItemRequest(
    int SettlementId,
    string ExpenseConceptCode,
    string ConceptDescription,
    decimal ExpenseAmount,
    string DeductionType,
    string? ReceiptFolio,
    string? InvoiceUuid,
    string? Notes
);

public record CreateAllyCarrierSettlementRequest(
    int CompanyId,
    int AllyCarrierId,
    string CarrierName,
    string CarrierRfc,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    int TotalTripsCompleted,
    decimal TotalAgreedFreight,
    decimal AdvanceDeductionsAmount,
    decimal ManeuverExpensesAmount
);

public record CreateYardMovementSettlementRequest(
    int CompanyId,
    int YardFacilityId,
    string YardFacilityName,
    DateTime MovementDateUtc,
    string TractorCode,
    string TrailerCode,
    string MovementTypeCode,
    int ShunterOperatorId,
    string ShunterOperatorName,
    decimal RatePerMovement,
    int MovementsCount,
    string ReceiptNumber
);

public record CreateTieDownCrewSettlementRequest(
    int CompanyId,
    int CrewLeaderId,
    string CrewLeaderName,
    DateTime ServiceDateUtc,
    string TractorCode,
    string TrailerCode,
    string WaybillNumber,
    string TieDownType,
    decimal RateAmount,
    string ReceiptNumber
);

public record GeneratePartnerTreasuryLayoutRequest(
    int CompanyId,
    List<int> SettlementIds,
    string BankCode, 
    string PerformedBy
);

public record GeneratePartnerTreasuryLayoutResult(
    int BatchId,
    string BatchFolio,
    int TotalRecords,
    decimal TotalAmountMxn,
    string LayoutContentBase64,
    string FileName,
    string DigitalSignatureSha256
);

public class CreateSpecializedPartnerSettlementRequestValidator : AbstractValidator<CreateSpecializedPartnerSettlementRequest>
{
    public CreateSpecializedPartnerSettlementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PartnerId).GreaterThan(0);
        RuleFor(x => x.PartnerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PartnerRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.TractorEconomicNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TotalFreightRevenue).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PeriodEndUtc).GreaterThanOrEqualTo(x => x.PeriodStartUtc);
    }
}

public class AuthorizeSpecializedPartnerSettlementRequestValidator : AbstractValidator<AuthorizeSpecializedPartnerSettlementRequest>
{
    public AuthorizeSpecializedPartnerSettlementRequestValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0);
        RuleFor(x => x.PerformedBy).NotEmpty().MaximumLength(100);
    }
}

public class DeauthorizePartnerSettlementRequestValidator : AbstractValidator<DeauthorizePartnerSettlementRequest>
{
    public DeauthorizePartnerSettlementRequestValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0);
        RuleFor(x => x.PerformedBy).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DeauthorizationReason).NotEmpty().MaximumLength(500);
    }
}

public class CreateAllyCarrierSettlementRequestValidator : AbstractValidator<CreateAllyCarrierSettlementRequest>
{
    public CreateAllyCarrierSettlementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AllyCarrierId).GreaterThan(0);
        RuleFor(x => x.CarrierName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CarrierRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.TotalAgreedFreight).GreaterThan(0);
        RuleFor(x => x.PeriodEndUtc).GreaterThanOrEqualTo(x => x.PeriodStartUtc);
    }
}

public class CreateYardMovementSettlementRequestValidator : AbstractValidator<CreateYardMovementSettlementRequest>
{
    public CreateYardMovementSettlementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.YardFacilityName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TractorCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.MovementTypeCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ShunterOperatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.RatePerMovement).GreaterThan(0);
        RuleFor(x => x.MovementsCount).GreaterThan(0);
    }
}

public class CreateTieDownCrewSettlementRequestValidator : AbstractValidator<CreateTieDownCrewSettlementRequest>
{
    public CreateTieDownCrewSettlementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CrewLeaderName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TractorCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.WaybillNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.RateAmount).GreaterThan(0);
    }
}
