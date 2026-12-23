namespace Vortex.Application.Dtos;

public record CargoTypeLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Nombre,
    string SatClaveProdServDefault,
    bool IsActive,
    string Message);

public record SaveCargoTypeLegacyRequest(
    int? Id,
    int CompanyId,
    string Nombre,
    string? Code = null,
    string? SatClaveProdServDefault = null,
    string? User = null);

public record TripClosureTypeLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Nombre,
    string Description,
    bool RequiresSupervisorApproval,
    bool DeductsOperatingBonus,
    bool IsActive,
    string Message);

public record SaveTripClosureTypeLegacyRequest(
    int? Id,
    int CompanyId,
    string Nombre,
    string? Code = null,
    string? Description = null,
    bool RequiresSupervisorApproval = false,
    bool DeductsOperatingBonus = false,
    string? User = null);

public record ComputerEquipmentTypeLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Descripcion,
    bool IsActive,
    string Message);

public record SaveComputerEquipmentTypeLegacyRequest(
    int? Id,
    int CompanyId,
    string Descripcion,
    string? Code = null,
    string? User = null);

public record TrafficIncidentTypeLegacyDto(
    int Id,
    int CompanyId,
    string TypeCode,
    string Nombre,
    string Descripcion,
    string Category,
    string DefaultSeverityLevel,
    string Message);

public record SaveTrafficIncidentTypeLegacyRequest(
    int? Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    string? TypeCode = null,
    string? Category = null,
    string? DefaultSeverityLevel = null,
    string? User = null);

public record OperationsIncidentTypeLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string Descripcion,
    string Status,
    string Message);

public record SaveOperationsIncidentTypeLegacyRequest(
    int? Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string Descripcion,
    string? Status = null,
    string? User = null);

public record TireUsageTypeLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Description,
    string Status,
    string Message);

public record SaveTireUsageTypeLegacyRequest(
    int? Id,
    int CompanyId,
    string Nombre,
    string? Description = null,
    string? User = null);
