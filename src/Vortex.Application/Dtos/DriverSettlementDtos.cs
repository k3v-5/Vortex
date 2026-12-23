using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record DriverTripSettlementDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int OperatorEmployeeId,
    string OperatorName,
    string OperatorRfc,
    string SettlementType,
    int FiscalPeriodYear,
    int FiscalPeriodWeekOrMonth,
    DateTime SettlementDateUtc,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    decimal InitialOdometerKm,
    decimal FinalOdometerKm,
    decimal TotalLoadedDistanceKm,
    decimal TotalEmptyDistanceKm,
    decimal TotalDistanceKm,
    decimal TotalFreightInvoicedAmount,
    decimal BaseSalaryAmount,
    decimal TotalPerceptionsAmount,
    decimal TotalDeductionsAmount,
    decimal NetPayableAmount,
    string Currency,
    decimal TotalDieselLitersReal,
    decimal TotalDieselLitersExpected,
    decimal AverageFuelEconomyKmPerLiter,
    decimal FuelBonusOrPenaltyAmount,
    string PaymentMethod,
    string BankAccountOrClabe,
    string BankReference,
    DateTime? DisbursedAtUtc,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? RejectionReason,
    string Notes,
    DateTime CreatedAtUtc,
    List<DriverSettlementPerceptionDto> Perceptions,
    List<DriverSettlementDeductionDto> Deductions,
    List<DriverRouteLegPaymentDto> RouteLegs,
    DriverSettlementFiscalStampDto? FiscalStamp
);

public record CreateDriverTripSettlementDto(
    int OperatorEmployeeId,
    string OperatorName,
    string OperatorRfc,
    string SettlementType, 
    int FiscalPeriodYear,
    int FiscalPeriodWeekOrMonth,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    decimal InitialOdometerKm,
    decimal FinalOdometerKm,
    string Currency,
    string PaymentMethod,
    string BankAccountOrClabe,
    string Notes
);

public record DriverSettlementPerceptionDto(
    int Id,
    int CompanyId,
    int DriverTripSettlementId,
    string PerceptionType,
    string Description,
    decimal Quantity,
    decimal UnitRate,
    decimal TotalAmount,
    string SatPerceptionCode,
    bool IsFiscalExempt
);

public record AddPerceptionDto(
    int DriverTripSettlementId,
    string PerceptionType,
    string Description,
    decimal Quantity,
    decimal UnitRate,
    string SatPerceptionCode,
    bool IsFiscalExempt
);

public record DriverSettlementDeductionDto(
    int Id,
    int CompanyId,
    int DriverTripSettlementId,
    string DeductionType,
    string Description,
    decimal Amount,
    string SatDeductionCode,
    bool IsFiscalDeduction,
    int? SourceEntityId,
    string? SourceReferenceFolio
);

public record AddDeductionDto(
    int DriverTripSettlementId,
    string DeductionType,
    string Description,
    decimal Amount,
    string SatDeductionCode,
    bool IsFiscalDeduction,
    int? SourceEntityId,
    string? SourceReferenceFolio
);

public record DriverRouteLegPaymentDto(
    int Id,
    int CompanyId,
    int DriverTripSettlementId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string RouteOrigin,
    string RouteDestination,
    decimal DistanceKm,
    bool IsLoadedLeg,
    decimal FreightBilledAmount,
    decimal RatePerKmOrPercent,
    decimal SubtotalLegEarnings
);

public record AddRouteLegPaymentDto(
    int DriverTripSettlementId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string RouteOrigin,
    string RouteDestination,
    decimal DistanceKm,
    bool IsLoadedLeg,
    decimal FreightBilledAmount
);

public record DriverSettlementFiscalStampDto(
    int Id,
    int CompanyId,
    int DriverTripSettlementId,
    string Uuid,
    string PacCertificateNumber,
    DateTime StampedAtUtc,
    string PacProviderName,
    string OriginalChainSat,
    string DigitalSealSat,
    string DigitalSealEmisor,
    string StampingStatus,
    string? CancellationAckUuid,
    DateTime? CancelledAtUtc
);

public record AuthorizeSettlementDto(
    bool IsApproved,
    string AuthorizedBy,
    string? RejectionReason
);

public record CalculateFuelEconomyDto(
    int DriverTripSettlementId,
    decimal TotalDieselLitersReal,
    decimal FuelPricePerLiter
);

public record DriverSettlementDashboardSummaryDto(
    int ActiveSettlementsCount,
    int PendingAuthorizationCount,
    int StampedSettlementsMonthCount,
    decimal TotalNetDisbursedMonthAmount,
    decimal AverageNetPayPerDriverAmount,
    decimal TotalFuelBonusesPaidMonthAmount,
    decimal TotalFuelPenaltiesDeductedMonthAmount
);
