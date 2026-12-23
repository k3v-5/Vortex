using System;

namespace Vortex.Application.Dtos;

public record SystemStartupMessageDto(
    int Id,
    int CompanyId,
    string Message,
    DateTime? ValidFromUtc,
    DateTime? ValidToUtc,
    string Priority,
    string Status
);

public record SaveSystemStartupMessageRequest(
    int? Id,
    string Message,
    DateTime? ValidFromUtc,
    DateTime? ValidToUtc,
    string? Priority
);

public record SystemNavigationMenuDto(
    int Id,
    int CompanyId,
    int? ParentModuleId,
    string Title,
    bool Display,
    string? Code,
    string? Reference,
    string? Description,
    int StatusId,
    int Order,
    string? Target,
    string? ManualDescription,
    string? ManualFile,
    string? DiagramFile,
    string? DiagramDescription,
    bool IsGenericReport,
    int? GenericReportId,
    string? GenericReport
);

public record SaveSystemNavigationMenuRequest(
    int? Id,
    int? ParentModuleId,
    string Title,
    bool Display,
    string? Code,
    string? Reference,
    string? Description,
    int StatusId,
    int Order,
    string? Target,
    string? ManualDescription,
    string? ManualFile,
    string? DiagramFile,
    string? DiagramDescription,
    bool IsGenericReport,
    int? GenericReportId,
    string? GenericReport
);

public record CafeteriaDiningMenuItemDto(
    int Id,
    int CompanyId,
    string Name,
    string? Description,
    decimal Price,
    string? PhotoPath,
    bool HasPhoto
);

public record SaveCafeteriaDiningMenuItemRequest(
    int? Id,
    string Name,
    string? Description,
    decimal Price,
    string? PhotoPath
);
