namespace Vortex.Application.Features.TireLifecycle.Dtos;

public record TireDamageClassificationDropdownItemDto(
    int Id,
    string DamageCode,
    string Name
);

public record TireDamageCatalogLegacyItemDto(
    int Id,
    int CompanyId,
    int? DamageClassificationId,
    string? DamageClassificationName,
    int? TreadPatternTypeId,
    string Name,
    string Description,
    string Status,
    string Message
);

public record SaveTireDamageCatalogLegacyRequest(
    int Id,
    int CompanyId,
    int? DamageClassificationId,
    int? TreadPatternTypeId,
    string Name,
    string? Description,
    string? User
);
