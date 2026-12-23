using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// Sub-lot D-01.167 DTOs (PARITY_MATRIX L884-L889)
// =================================================================================================

// L884: brwListadoModulos.aspx
public record SystemModuleCatalogLegacyDto(
    int Id,
    int CompanyId,
    int MenuId,
    string MainModule,
    string SubModule,
    string OptionName,
    string ComponentName,
    string AspxPath,
    decimal WeightScore,
    string AssignedRolesSummary,
    bool IsActive,
    string ModuleEditRoute,
    string RoleAssignmentRoute);

public record SystemModuleCatalogSummaryLegacyDto(
    int TotalModules,
    int ActiveModules,
    decimal AverageWeightScore,
    List<SystemModuleCatalogLegacyDto> Items);

public record UpsertSystemModuleCatalogLegacyRequest(
    int CompanyId,
    int MenuId,
    string MainModule,
    string SubModule,
    string OptionName,
    string ComponentName,
    string AspxPath,
    decimal WeightScore,
    string AssignedRolesSummary,
    bool IsActive,
    string User);

// L885: brwlistasnegrassat_art69b.aspx
public record SatArt69BBlacklistEntryLegacyDto(
    int Id,
    int CompanyId,
    string TaxpayerRfc,
    string TaxpayerName,
    string SatSituation,
    string RiskTier,
    string PresumptionOfficialGazette,
    DateTime? PresumptionDofDateUtc,
    string DefinitiveOfficialGazette,
    DateTime? DefinitiveDofDateUtc,
    bool IsBlockedForPayments,
    DateTime LastValidatedUtc,
    string Notes);

public record SatArt69BBlacklistSummaryLegacyDto(
    int TotalEntries,
    int DefinitiveCount,
    int PresumedCount,
    int ClearedCount,
    int BlockedCount,
    List<SatArt69BBlacklistEntryLegacyDto> Items);

public record UpsertSatArt69BBlacklistEntryLegacyRequest(
    int CompanyId,
    string TaxpayerRfc,
    string TaxpayerName,
    string SatSituation,
    string PresumptionOfficialGazette,
    DateTime? PresumptionDofDateUtc,
    string DefinitiveOfficialGazette,
    DateTime? DefinitiveDofDateUtc,
    string Notes,
    string User);

public record SatArt69BRfcVerificationLegacyDto(
    string TaxpayerRfc,
    bool FoundInBlacklist,
    bool IsBlockedForPayments,
    string SatSituation,
    string RiskTier);

// L886: brwllantas.aspx
public record TireTreadInventoryLegacyDto(
    int Id,
    int CompanyId,
    string TireCode,
    string SerialNumber,
    string Brand,
    string Model,
    string Size,
    string TireType,
    string CurrentUnitNumber,
    string AxlePosition,
    decimal CurrentTreadDepthMm,
    decimal MinimumAllowedMm,
    int RetreadCount,
    string ConditionStatus);

public record TireTreadInventorySummaryLegacyDto(
    int TotalTires,
    int OptimalCount,
    int PreventiveCount,
    int CriticalCount,
    decimal AverageTreadDepthMm,
    List<TireTreadInventoryLegacyDto> Items);

public record UpsertTireTreadInventoryLegacyRequest(
    int CompanyId,
    string TireCode,
    string SerialNumber,
    string Brand,
    string Model,
    string Size,
    string TireType,
    string CurrentUnitNumber,
    string AxlePosition,
    decimal CurrentTreadDepthMm,
    decimal MinimumAllowedMm,
    int RetreadCount,
    string User);

// L887: brwLogChecadas.aspx
public record BiometricAttendancePunchLegacyDto(
    int Id,
    int CompanyId,
    int DeviceId,
    int SentinelId,
    int DeviceUserId,
    string DeviceName,
    string EmployeeNumber,
    string EmployeeFullName,
    string CheckType,
    string VerificationMethod,
    bool IsManualOverride,
    DateTime CheckTimestampUtc);

public record UpsertBiometricAttendancePunchLegacyRequest(
    int CompanyId,
    int DeviceId,
    int SentinelId,
    int DeviceUserId,
    string DeviceName,
    string EmployeeNumber,
    string EmployeeFullName,
    string CheckType,
    string VerificationMethod,
    bool IsManualOverride,
    DateTime CheckTimestampUtc,
    string User);

// L888: brwLogPaginasVisitadas.aspx
public record SystemPageAccessAuditLegacyDto(
    int Id,
    int CompanyId,
    int AccessReportType,
    string ReportCategoryLabel,
    string ScreenAspxName,
    string MenuOptionName,
    string Username,
    string UserIpAddress,
    int TicketId,
    int TicketClientId,
    string TicketReferenceRoute,
    DateTime AccessTimestampUtc,
    int DurationMs);

public record RecordSystemPageAccessAuditLegacyRequest(
    int CompanyId,
    int AccessReportType,
    string ScreenAspxName,
    string MenuOptionName,
    string Username,
    string UserIpAddress,
    int TicketId,
    int TicketClientId,
    DateTime AccessTimestampUtc,
    int DurationMs);

// L889: brwmantenimientoremolques.aspx
public record TrailerMaintenanceOrderBrowserDto(
    int Id,
    int CompanyId,
    string Folio,
    string TrailerNumber,
    string TrailerType,
    string MaintenanceType,
    string Priority,
    string WorkshopName,
    string MechanicName,
    string Status,
    decimal TotalCost,
    DateTime ScheduledDateUtc);

public record TrailerMaintenanceOrderBrowserSummaryDto(
    int TotalOrders,
    int OpenOrders,
    decimal TotalEstimatedCost,
    List<TrailerMaintenanceOrderBrowserDto> Items);

public record UpsertTrailerMaintenanceOrderBrowserRequest(
    int CompanyId,
    string Folio,
    string TrailerNumber,
    string TrailerType,
    string MaintenanceType,
    string Priority,
    string WorkshopName,
    string MechanicName,
    string Status,
    decimal TotalCost,
    DateTime ScheduledDateUtc,
    string User);
