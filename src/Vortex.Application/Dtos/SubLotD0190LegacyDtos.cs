using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record LegacyUserPermissionLookupDto(
    int UserId,
    string Username,
    string FullName,
    string Email,
    bool IsActive
);

public record LegacyUserPermissionSummaryDto(
    int UserId,
    string Username,
    string FullName,
    string Email,
    string ProfilesSummary,
    int CompanyId,
    bool IsActive
);

public record LegacyUserMenuPermissionRowDto(
    int MenuNodeId,
    string Code,
    string GrandparentTitle,
    string ParentTitle,
    string OptionTitle,
    string? ScreenKey,
    bool IsActive,
    bool CanAccess,
    bool CanUpdate,
    bool CanDelete
);

public record LegacyUserPermissionSearchRequest(
    int CompanyId,
    int TargetUserId,
    string? GrandparentFilter = null,
    string? ParentFilter = null,
    string? OptionFilter = null
);

public record SaveLegacyUserPermissionsRequest(
    int CompanyId,
    int TargetUserId,
    IReadOnlyList<int>? AccessGrantIds = null,
    IReadOnlyList<int>? AccessRevokeIds = null,
    IReadOnlyList<int>? UpdateGrantIds = null,
    IReadOnlyList<int>? UpdateRevokeIds = null,
    IReadOnlyList<int>? DeleteGrantIds = null,
    IReadOnlyList<int>? DeleteRevokeIds = null,
    string User = "SYSTEM"
);

public record CloneLegacyUserPermissionsRequest(
    int CompanyId,
    int TargetUserId,
    int SourceUserId,
    string User = "SYSTEM"
);

public record ScreenPonderationClassificationDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string? Description,
    int SortOrder,
    bool IsActive
);

public record SaveScreenPonderationClassificationRequest(
    int CompanyId,
    string Code,
    string Name,
    string? Description = null,
    int SortOrder = 1,
    string User = "SYSTEM"
);

public record SearchScreenPonderationsLegacyRequest(
    int CompanyId,
    string? GrandparentFilter = null,
    string? ParentFilter = null,
    string? OptionFilter = null,
    int PageIndex = 1,
    int PageSize = 100
);

public record ScreenPonderationLegacyRowDto(
    int Id,
    int CompanyId,
    int SystemModuleId,
    string ScreenReference,
    string MenuGrandparentName,
    string MenuParentName,
    string MenuOptionName,
    int PonderationPoints,
    string ClassificationCsv,
    string FunctionalArea,
    string ResponsiblePerson,
    DateTime? LastRevisionDateUtc
);

public record SaveScreenPonderationRowLegacyRequest(
    int CompanyId,
    int SystemModuleId,
    int PonderationPoints,
    string ClassificationCsv,
    string? ScreenReference = null,
    string? MenuGrandparentName = null,
    string? MenuParentName = null,
    string? MenuOptionName = null,
    string FunctionalArea = "TRAFICO",
    string ResponsiblePerson = "",
    string User = "SYSTEM"
);

public record ScreenPonderationBatchItemDto(
    int SystemModuleId,
    int PonderationPoints,
    string ClassificationCsv
);

public record SaveScreenPonderationsBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<ScreenPonderationBatchItemDto> Items,
    string User = "SYSTEM"
);

public record SaveScreenPonderationsMassiveLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> ModuleIds,
    int PonderationPoints,
    string ClassificationCsv,
    string User = "SYSTEM"
);

public record SaveScreenPonderationsBatchResultDto(
    int ProcessedCount,
    int SkippedCount,
    string Message
);

public record GpsUnitPositionDetailLegacyDto(
    int FixId,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    string PlateNumber,
    string DeviceId,
    string ProviderName,
    DateTime FixTimestampUtc,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    double HeadingDegrees,
    double AltitudeMeters,
    string LocationDescription,
    bool IsIgnitionOn,
    bool IsMoving,
    bool PanicButtonPressed,
    bool EngineCutOffActive,
    double? OdometerKm,
    double? FuelLevelPercent,
    double? FuelLevelLiters,
    int? EngineRpm,
    double? CoolantTemperatureCelsius,
    double? BatteryVoltage,
    double? EngineHours
);

public record SaveGpsUnitPositionLegacyRequest(
    int CompanyId,
    int UnitId,
    string DeviceId,
    string ProviderName,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    double HeadingDegrees,
    double AltitudeMeters,
    string LocationDescription,
    bool IsIgnitionOn,
    bool PanicButtonPressed,
    bool EngineCutOffActive,
    double OdometerKm,
    double FuelLevelPercent,
    double FuelLevelLiters,
    int EngineRpm,
    double CoolantTemperatureCelsius,
    double BatteryVoltage,
    double EngineHours,
    DateTime? FixTimestampUtc = null,
    string User = "SYSTEM"
);
