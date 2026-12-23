using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record DistributorPortalCredentialDto(
    int Id,
    int CompanyId,
    int DistributorId,
    string DistributorCode,
    string DistributorName,
    string PortalUsername,
    bool PortalAccessEnabled,
    string Status);

public record SaveDistributorPortalCredentialRequest(
    int CompanyId,
    int DistributorId,
    string PortalUsername,
    string? Password,
    bool PortalAccessEnabled,
    string? ActorUser = null);

public record VacationPeriodCatalogDto(
    int Id,
    int CompanyId,
    int StartYear,
    int EndYear,
    string PeriodLabel,
    string Status);

public record SaveVacationPeriodCatalogRequest(
    int Id,
    int CompanyId,
    int StartYear,
    int EndYear,
    string? ActorUser = null);

public record EmployeeVacationPeriodBalanceDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    int VacationPeriodId,
    string PeriodLabel,
    int SeniorityYears,
    int EntitledDays,
    int ProportionalDays,
    int VacationBonusDays,
    decimal VacationBonusAmount,
    decimal RemainingBalanceDays,
    string Status);

public record EmployeeVacationInfoDto(
    int EmployeeId,
    int CompanyId,
    string EmployeeNumber,
    string FullName,
    DateTime HireDateUtc,
    int SeniorityYears,
    int EntitledDays,
    int ProportionalDays,
    decimal VacationBonusAmount,
    decimal TotalRemainingDays,
    IReadOnlyList<EmployeeVacationPeriodBalanceDto> PeriodBalances);

public record SaveEmployeeVacationPeriodBalanceRequest(
    int CompanyId,
    int EmployeeId,
    int VacationPeriodId,
    int SeniorityYears,
    int EntitledDays,
    int ProportionalDays,
    int VacationBonusDays,
    decimal VacationBonusAmount,
    decimal RemainingBalanceDays,
    string? ActorUser = null);

public record SaveEmployeeVacationIncidentRequest(
    int CompanyId,
    int EmployeeId,
    int VacationPeriodId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime ReturnToWorkDateUtc,
    bool IncludeVacationBonusPayment,
    string? Notes,
    string? ActorUser = null);

public record EmployeeVacationDayItemDto(
    int Id,
    int VacationRequestId,
    DateTime VacationDateUtc,
    bool IsPaid,
    string? ChiefDeauthorizedBy,
    DateTime? ChiefDeauthorizedAtUtc,
    string Status);

public record EmployeeVacationIncidentReportDto(
    int VacationRequestId,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime ReturnToWorkDateUtc,
    int RequestedDays,
    decimal VacationBonusPaymentAmount,
    string Status,
    string? ApprovedBySupervisorName,
    DateTime? ApprovedBySupervisorDateUtc,
    IReadOnlyList<EmployeeVacationDayItemDto> Days);

public record DeauthorizeVacationIncidentRequest(
    int CompanyId,
    int VacationRequestId,
    string AuthorizationType,
    string? Reason,
    string? ActorUser = null);
