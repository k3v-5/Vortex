using System;

namespace Vortex.Application.Features.CommercialChannels.Dtos;

public record CommercialSalesChannelDto(
    int Id,
    int CompanyId,
    string ChannelCode,
    string ChannelName,
    string Description,
    decimal DefaultCommissionRatePercent,
    bool RequiresManagerApproval,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateCommercialSalesChannelRequest(
    string ChannelCode,
    string ChannelName,
    string Description,
    decimal DefaultCommissionRatePercent,
    bool RequiresManagerApproval
);

public record CommercialReturnReasonDto(
    int Id,
    int CompanyId,
    string ReturnTypeCode,
    string ReturnTypeName,
    string Category,
    bool GeneratesCreditNote,
    bool RequiresClaimInspection,
    string Status
);

public record CreateCommercialReturnReasonRequest(
    string ReturnTypeCode,
    string ReturnTypeName,
    string Category,
    bool GeneratesCreditNote,
    bool RequiresClaimInspection
);

public record AccountExecutiveRelationshipDto(
    int Id,
    int CompanyId,
    string ExecutiveCode,
    string ExecutiveName,
    string ExecutiveEmail,
    int ClientId,
    string ClientBusinessName,
    decimal CommissionSplitPercent,
    DateTime AssignmentDateUtc,
    string Status
);

public record AssignAccountExecutiveRequest(
    string ExecutiveCode,
    string ExecutiveName,
    string ExecutiveEmail,
    int ClientId,
    string ClientBusinessName,
    decimal CommissionSplitPercent
);

public record ExternalCommissionAgentRecordDto(
    int Id,
    int CompanyId,
    string AgentCode,
    string AgentFullName,
    string TaxIdRfc,
    string BankClabe,
    decimal TotalSalesAttributedMxn,
    decimal CommissionAccruedMxn,
    decimal CommissionPaidMxn,
    decimal BalanceOutstandingMxn,
    string Status
);

public record RegisterCommissionAgentRequest(
    string AgentCode,
    string AgentFullName,
    string TaxIdRfc,
    string BankClabe
);

public record OperationalRemittanceAuditDto(
    int Id,
    int CompanyId,
    string RemittanceFolio,
    string OriginTerminalName,
    string DestinationTerminalName,
    decimal TotalAmountMxn,
    string CourierTrackingReference,
    string AuthorizedByUserId,
    DateTime DispatchedAtUtc,
    DateTime? ReceivedAtUtc,
    string Status
);

public record CreateRemittanceRequest(
    string RemittanceFolio,
    string OriginTerminalName,
    string DestinationTerminalName,
    decimal TotalAmountMxn,
    string CourierTrackingReference
);

public record FleetFuelElectronicCardDto(
    int Id,
    int CompanyId,
    string CardNumberMasked,
    string CardProviderName,
    string AssignedTractorPlates,
    string AssignedEconomicNumber,
    decimal MonthlySpendingLimitMxn,
    decimal CurrentMonthSpentMxn,
    decimal AvailableBalanceMxn,
    DateTime ExpirationDateUtc,
    string Status
);

public record AssignFuelCardRequest(
    string CardNumberMasked,
    string CardProviderName,
    string AssignedTractorPlates,
    string AssignedEconomicNumber,
    decimal MonthlySpendingLimitMxn,
    DateTime ExpirationDateUtc
);

public record WeeklyKilometerLogDto(
    int Id,
    int CompanyId,
    string TractorEconomicNumber,
    int CalendarWeekNumber,
    int CalendarYear,
    decimal StartOdometerKm,
    decimal EndOdometerKm,
    decimal TotalTraveledKm,
    decimal LitersConsumedDiesel,
    decimal FuelEfficiencyKmPerLiter,
    string RouteCorridor,
    string Status
);

public record LogWeeklyKilometersRequest(
    string TractorEconomicNumber,
    int CalendarWeekNumber,
    int CalendarYear,
    decimal StartOdometerKm,
    decimal EndOdometerKm,
    decimal LitersConsumedDiesel,
    string RouteCorridor
);

public record OperatorDailySalesSummaryDto(
    int Id,
    int CompanyId,
    int OperatorId,
    string OperatorFullName,
    DateTime OperationalDateUtc,
    int CompletedTripsCount,
    decimal FreightBilledAmountMxn,
    decimal AccessorialsAmountMxn,
    decimal TotalDailyRevenueMxn,
    decimal DriverEarnedCommissionMxn,
    string Status
);

public record BusinessUnitPerformanceSummaryDto(
    int Id,
    int CompanyId,
    string BusinessUnitCode,
    string BusinessUnitName,
    int FiscalMonth,
    int FiscalYear,
    decimal GrossRevenuesMxn,
    decimal OperatingCostsMxn,
    decimal OperatingMarginMxn,
    decimal ProfitMarginPercent,
    int ActiveFleetCount,
    string Status
);

public record TraineeOperatorPayrollPeriodDto(
    int Id,
    int CompanyId,
    string PeriodCode,
    string TrainingProgramType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int EnrolledTraineesCount,
    decimal TotalDisbursedPayrollMxn,
    decimal AverageGraduationGrade,
    string Status
);

public record CreateTraineePayrollPeriodRequest(
    string PeriodCode,
    string TrainingProgramType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int EnrolledTraineesCount,
    decimal TotalDisbursedPayrollMxn,
    decimal AverageGraduationGrade
);

public record CommercialChannelsKpiSummaryDto(
    int ActiveSalesChannelsCount,
    int ActiveAccountExecutivesCount,
    decimal TotalAccruedAgentCommissionsMxn,
    decimal InTransitRemittancesAmountMxn,
    int ActiveFuelCardsCount,
    decimal AverageFleetFuelEfficiencyKmPerLiter,
    int TraineesInAcademyCount
);
