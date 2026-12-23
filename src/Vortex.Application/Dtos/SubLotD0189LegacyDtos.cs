using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcPerfiles.aspx (L416) ─────────────────────────────────────────────────

public record SecurityProfileModulePermissionLegacyDto(
    int Id,
    int ModuleNodeId,
    int? ParentModuleNodeId,
    string ModuleName,
    bool CanAccess,
    bool CanModify,
    bool CanDelete);

public record SecurityProfileLegacyDto(
    int Id,
    int CompanyId,
    string ProfileCode,
    string ProfileName,
    string? Description,
    string SecurityLevel,
    int MinPasswordLength,
    int RequireUppercaseCount,
    int RequireLowercaseCount,
    int RequireNumericCount,
    int RequireSpecialCount,
    int PasswordExpiryDays,
    int AssignedUsersCount,
    bool IsActive,
    IReadOnlyList<SecurityProfileModulePermissionLegacyDto> Permissions,
    string? LegacyMessage = null);

public record SaveSecurityProfilePermissionItemRequest(
    int ModuleNodeId,
    int? ParentModuleNodeId,
    string ModuleName,
    bool CanAccess,
    bool CanModify,
    bool CanDelete);

public record SaveSecurityProfileLegacyRequest(
    int Id,
    int CompanyId,
    string ProfileCode,
    string ProfileName,
    string? Description,
    string SecurityLevel,
    int MinPasswordLength,
    int RequireUppercaseCount,
    int RequireLowercaseCount,
    int RequireNumericCount,
    int RequireSpecialCount,
    int PasswordExpiryDays,
    bool PropagateToAssignedUsers,
    IReadOnlyList<SaveSecurityProfilePermissionItemRequest> Permissions,
    string User = "SYSTEM");

public record AssignProfileBranchPermissionsLegacyRequest(
    int CompanyId,
    int ProfileId,
    int RootModuleNodeId,
    int? ParentModuleNodeId,
    bool CanAccess,
    bool CanModify,
    bool CanDelete,
    IReadOnlyList<SaveSecurityProfilePermissionItemRequest> BranchNodes,
    string User = "SYSTEM");

// ─── abcPeriodoCajaAhorro.aspx (L417) ───────────────────────────────────────

public record SavingsPeriodLegacyDto(
    int Id,
    int CompanyId,
    string CycleCode,
    string CycleName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime SettlementDateUtc,
    decimal MaxMonthlySavingsAmount,
    decimal AnnualLoanInterestRatePercentage,
    string Status,
    string? PresidentUserId,
    string? TreasurerUserId,
    string? CommissionerUserId,
    string? Notes,
    bool IsEditable,
    string? LegacyMessage = null);

public record SaveSavingsPeriodLegacyRequest(
    int Id,
    int CompanyId,
    string? CycleCode,
    string? CycleName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime SettlementDateUtc,
    decimal MaxMonthlySavingsAmount,
    decimal AnnualLoanInterestRatePercentage,
    string PresidentUserId,
    string TreasurerUserId,
    string CommissionerUserId,
    string? Notes = null,
    string User = "SYSTEM");

public record UpdateSavingsPeriodStatusLegacyRequest(
    int PeriodId,
    int CompanyId,
    string TargetStatus,
    string User = "SYSTEM");

// ─── abcPeriodoNominaAmarradores.aspx (L418) & abcPeriodoNominaEscuelita.aspx (L419) ───

public record SpecializedPayrollPeriodLegacyDto(
    int Id,
    int CompanyId,
    string PeriodFolio,
    string PeriodName,
    int PeriodNumber,
    int FiscalYear,
    DateTime StartDate,
    DateTime EndDate,
    string Status,
    string? LegacyMessage = null);

public record SaveSpecializedPayrollPeriodLegacyRequest(
    int Id,
    int CompanyId,
    string PeriodName,
    int PeriodNumber,
    int FiscalYear,
    DateTime StartDate,
    DateTime EndDate,
    string Status,
    string User = "SYSTEM");

// ─── abcperiodoscontables.aspx (L420) & abcPeriodosDeContabilidad.aspx (L421) ───

public record AccountingPeriodControlLegacyDto(
    int Id,
    int CompanyId,
    int PeriodNumber,
    int FiscalYear,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string Status,
    bool ReleaseForAccounting,
    bool RecalculateRequested,
    DateTime? RecalculatedAtUtc,
    string? RecalculatedBy,
    DateTime? OpenedAtUtc,
    string? OpenedBy,
    DateTime? ClosedAtUtc,
    string? ClosedBy,
    bool AllowJournalVouchers,
    bool AllowExpenseVouchers,
    bool AllowIncomeVouchers,
    bool AllowClosingVouchers,
    bool IsExtraordinaryPeriod,
    string? LegacyMessage = null);

public record SaveAccountingPeriodControlLegacyRequest(
    int Id,
    int CompanyId,
    int PeriodNumber,
    int FiscalYear,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    bool ReleaseForAccounting,
    bool RecalculateRequested,
    string TargetStatus,
    DateTime? OpenedAtUtc,
    DateTime? ClosedAtUtc,
    bool AllowJournalVouchers,
    bool AllowExpenseVouchers,
    bool AllowIncomeVouchers,
    bool AllowClosingVouchers,
    bool IsExtraordinaryPeriod,
    string User = "SYSTEM");
