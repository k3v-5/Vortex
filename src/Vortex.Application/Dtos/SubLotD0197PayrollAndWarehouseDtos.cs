using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record WorkRiskClassCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    decimal DefaultPrimeFactor,
    bool IsActive);

public sealed record MinimumWageV2LegacyDto(
    int Id,
    int CompanyId,
    DateTime EffectiveDate,
    decimal DailyAmount,
    decimal DailyUmaAmount,
    decimal DailyUmiAmount,
    decimal ProfessionalDailySalaryAmount,
    int? WorkRiskClassId,
    string WorkRiskClassName,
    bool IsActive,
    DateTime CreatedAtUtc,
    string CreatedBy);

public sealed record SaveMinimumWageV2LegacyRequest(
    int Id,
    DateTime EffectiveDate,
    decimal DailyAmount,
    decimal DailyUmaAmount,
    decimal DailyUmiAmount,
    decimal ProfessionalDailySalaryAmount,
    int? WorkRiskClassId);

public sealed record MinimumWageV2SaveResultDto(
    int Id,
    string Message,
    MinimumWageV2LegacyDto Record);

public sealed record WarehouseExpressIssueLegacyDto(
    int Id,
    int CompanyId,
    int WarehouseId,
    string WarehouseName,
    int PartItemId,
    string PartNumber,
    string PartDescription,
    int? StockMovementId,
    int? RequisitionId,
    string Folio,
    string DestinationType,
    int? DestinationEntityId,
    string DestinationName,
    decimal Quantity,
    decimal UnitCost,
    decimal TotalAmount,
    string SerialNumber,
    bool GeneratesRequisition,
    bool IsConfirmed,
    decimal? ExchangeRateDofApplied,
    int? RecipientId,
    string? RecipientName,
    DateTime? ConfirmedAtUtc,
    string Status,
    string Notes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public sealed record IssueExpressPartLegacyRequest(
    int WarehouseId,
    int PartItemId,
    decimal Quantity,
    string DestinationType,
    int? DestinationEntityId,
    string? DestinationName,
    string? SerialNumbersCsv,
    string? StagingToken,
    string? Notes);

public sealed record WarehouseExpressIssueResultDto(
    bool RequiresSerialSelection,
    string? StagingToken,
    string Message,
    WarehouseExpressIssueLegacyDto? Issue);

public sealed record ConfirmExpressIssuesLegacyRequest(
    int? WarehouseId,
    string AuthorizationCode,
    int RecipientId,
    string RecipientName,
    IReadOnlyList<int>? IssueIds);

public sealed record ConfirmExpressIssuesResultDto(
    string Message,
    int ConfirmedCount,
    decimal? AppliedDofExchangeRate,
    IReadOnlyList<WarehouseExpressIssueLegacyDto> ConfirmedIssues);

public sealed record RegisterExpressAuthCodeLegacyRequest(
    string? TargetUserName,
    string AuthorizationCode,
    string? Description);

public sealed record PayrollWeekTypeOptionLegacyDto(
    int Id,
    string Code,
    string Name);

public sealed record PayrollWeekLegacyDto(
    int Id,
    int CompanyId,
    int WeekNumber,
    int FiscalYear,
    int CalendarMonth,
    DateTime PeriodStartDate,
    DateTime PeriodEndDate,
    int WeekTypeId,
    string WeekTypeName,
    bool IsClosedForPayroll,
    string Notes,
    string Status,
    DateTime CreatedAtUtc);

public sealed record SavePayrollWeekLegacyRequest(
    int Id,
    int WeekNumber,
    int FiscalYear,
    int? CalendarMonth,
    DateTime PeriodStartDate,
    DateTime PeriodEndDate,
    int WeekTypeId,
    string? WeekTypeName,
    bool IsClosedForPayroll = false,
    string? Notes = null);
