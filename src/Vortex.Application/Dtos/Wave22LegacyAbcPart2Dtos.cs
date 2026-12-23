using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record EmptyTripTollYieldCategoryWave22Request(
    int CompanyId,
    string CatalogKind,
    string Code,
    string Description,
    decimal? TargetRate = null);

public record GovernanceGenericLayoutCostCenterWave22Request(
    int CompanyId,
    string ModuleKind,
    string Code,
    string Title,
    string? LayoutSchemaKey = null);

public record SavingsWorkersRosterWave22ItemDto(
    int LoanId,
    string Folio,
    string EmployeeFullName,
    string Status);

public record PettyCashLayoutPrintWave22Request(
    int CompanyId,
    int FundId,
    IReadOnlyList<int> SelectedPolicyIds,
    string ActionType = "PRINT");

public record CourseGradesAndTrainingWave22Request(
    int CompanyId,
    int? EmployeeId,
    DateTime? StartDateUtc,
    IReadOnlyList<int> SelectedAttendanceIds,
    decimal? Score = null,
    string ActionKind = "GRADE");

public record FuelSelfConsumptionPreventiveTaskWave22Request(
    int CompanyId,
    string ModuleKind,
    string Code,
    decimal? Liters = null,
    int? WorkshopUnitId = null);

public record YardServiceAndDockCatalogWave22Request(
    int CompanyId,
    string CatalogKind,
    string ServiceCode,
    string ServiceName);

public record CgiAndTeamAdvanceCollectionWave22Request(
    int CompanyId,
    int BankAccountId,
    string CardOrTeamCode,
    decimal Amount);

public record TireDamageClassificationWave22Request(
    int CompanyId,
    string DamageCode,
    string DamageName);

public record CommercialClientRulesWave22Request(
    int CompanyId,
    int CustomerId,
    string CustomerName,
    bool ReplaceExisting = false);
