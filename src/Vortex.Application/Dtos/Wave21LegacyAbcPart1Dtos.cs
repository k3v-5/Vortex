using System;

namespace Vortex.Application.Dtos;

public record CommercialBillingGroupOrRuleWave21Request(
    int CompanyId,
    string ActionType,
    int? RecordId,
    string Code,
    string Name,
    decimal? FactorRate = null);

public record WorkshopAccessoriesFixedAssetStoreWave21Request(
    int CompanyId,
    string CatalogKind,
    string ItemCode,
    string Description,
    decimal QuantityOrValue = 1m);

public record GovernanceActionsLayoutBaseWave21Request(
    int CompanyId,
    string ModuleKind,
    string Code,
    string Title,
    string? LayoutPayload = null);

public record FleetOdometerUnitStatusTeamWave21Request(
    int CompanyId,
    int TripLogId,
    string ActionType,
    int? SelectedRecordId = null,
    int? OdometerKm = null,
    string? UnitCode = null);

public record TireAssignmentInspectionWave21Request(
    int CompanyId,
    int UnitId,
    string TireSerialCode,
    int AxlePosition,
    string ConditionCode);

public record SavingsFundWorkerContributionWave21Request(
    int CompanyId,
    int WorkerId,
    string WorkerName,
    decimal ContributionAmount,
    string PeriodFolio);

public record PayrollBonusMooringUnionWave21Request(
    int CompanyId,
    int EmployeeId,
    string MovementKind,
    string ConceptCode,
    decimal Amount,
    bool SuspendSupport = false);

public record TreasuryAdvancesPaymentsBalanceWave21Request(
    int CompanyId,
    int BankAccountId,
    string OperationKind,
    decimal Amount,
    string ReferenceFolio,
    bool IsCreditNote = false);

public record InvoiceBeneficiaryStampingWave21Request(
    int CompanyId,
    int BeneficiaryId,
    string BeneficiaryName,
    string? AddendaCode,
    bool ReplaceExisting = false);
