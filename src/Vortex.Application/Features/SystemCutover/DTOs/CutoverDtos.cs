namespace Vortex.Application.Features.SystemCutover.DTOs;

public record DomainModuleStatusDto(
    string DomainKey,
    string DomainName,
    int Phase,
    string Status, 
    int MigratedScreensCount,
    string PrimaryEntity,
    string DecomposedGodTable,
    string MultiTenantPolicy);

public record GodTableSummaryDto(
    string LegacyTable,
    int ColumnCount,
    string ModernEntity,
    IReadOnlyList<string> Satellites,
    string Status);

public record CutoverStatusDto(
    int Id,
    string Status, 
    bool IsCutoverComplete,
    bool IsYarpDecommissioned,
    bool IsLegacyMonolithShutdown,
    DateTime? CutoverExecutedAtUtc,
    string? ExecutedBy,
    string? Notes,
    int TotalScreensMigrated,
    int TotalGodTablesDecomposed,
    int TotalColumnsNormalized,
    string ActiveArchitecture,
    IReadOnlyList<DomainModuleStatusDto> Modules,
    IReadOnlyList<GodTableSummaryDto> GodTables);

public record ExecuteCutoverRequest(
    string ExecutedBy,
    string Notes,
    bool ConfirmDecommissioning = true);

public record RollbackCutoverRequest(
    string ExecutedBy,
    string Reason);
