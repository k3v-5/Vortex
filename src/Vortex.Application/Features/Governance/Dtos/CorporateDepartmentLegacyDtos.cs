using System;

namespace Vortex.Application.Features.Governance.Dtos;

public record SaveCorporateDepartmentLegacyRequest(
    int? Id,
    int CompanyId,
    string Name,
    int Order,
    string? Description = null,
    string? Status = "ACTIVO",
    string? User = null
);

public record CorporateDepartmentLegacyDto(
    int Id,
    int CompanyId,
    string Name,
    string Description,
    int Order,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);
