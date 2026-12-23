using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TrailerInterchangeDamageCatalogOptionsDto(
    IReadOnlyList<string> Priorities,
    IReadOnlyList<string> Sections
);

public record TrailerInterchangeDamageCatalogItemDto(
    int Id,
    int CompanyId,
    string DamageName,
    string Priority,
    string Section,
    string Observations,
    string Status,
    string Message
);

public record SaveTrailerInterchangeDamageCatalogRequest(
    int Id,
    int CompanyId,
    string DamageName,
    string Priority,
    string Section,
    string? Observations,
    string? User
);
