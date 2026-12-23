using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record PasswordRecoveryOrRegisterWave19Request(
    int CompanyId,
    string UserNameOrEmail,
    bool IsRegistration,
    bool HasActiveMailbox = true);

public record DocumentScaleIsoWave19Request(
    int CompanyId,
    string RecordKind,
    string ReferenceFolio,
    decimal? WeightKg = null,
    bool ClearConfirmationDate = false);

public record ClientStampingRequirementWave19Request(
    int CompanyId,
    int CustomerId,
    string? BeneficiarySubType,
    string? AddendaCode = null,
    bool ReplaceExisting = false);

public record BillingForecastAndBalanceWave19Dto(
    int ActiveInvoicesCount,
    decimal TotalOutstandingBalance,
    int StampedCartaPorteCount);

public record WarehousePreventiveDieselReportWave19Dto(
    int StockItemsCount,
    int PreventiveWorkOrdersCount,
    int DieselVouchersCount);

public record ReviewPettyCashOrTravelVouchersWave19Request(
    int CompanyId,
    string ModuleKind,
    bool Approve,
    IReadOnlyList<int> SelectedRecordIds,
    string? Comments = null);

public record YardExitWave19Request(
    int CompanyId,
    int YardLocationId,
    string UnitEconomicNumber,
    string DriverFullName,
    string ActionType,
    int? ExistingAccessId = null);

public record YardReportSummaryWave19Dto(
    int YardLocationId,
    int AccessRecordsCount,
    int ExitsCount);

public record VacationOrWorkerStampingWave19Request(
    int CompanyId,
    int EmployeeId,
    string ActionKind,
    int? VacationRequestId = null,
    decimal? NewIntegratedDailySalary = null);

public record MassLiquidationReportItemWave19Dto(
    int SettlementId,
    string Folio,
    string DriverFullName,
    decimal TotalDistanceKm);

public record ErrorTicketReportItemWave19Dto(
    int TicketId,
    string TicketFolio,
    string Title,
    string Status);

public record BitacoraTrackingStatusWave19Request(
    int CompanyId,
    int TripLogId,
    string StageAction,
    string? LocationName = null);
