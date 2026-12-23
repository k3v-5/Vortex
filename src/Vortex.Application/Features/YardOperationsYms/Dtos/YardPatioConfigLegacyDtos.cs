using System.Collections.Generic;

namespace Vortex.Application.Features.YardOperationsYms.Dtos;

public record YardPatioBlockLegacyDto(
    int Id,
    int NoBloque,
    string Nombre
);

public record YardPatioStallLegacyDto(
    int Id,
    int ZoneBlockId,
    int NoBloque,
    int NoFila,
    int NoCajon,
    string Nombre,
    string? OccupiedVin
);

public record YardPatioLayoutConfigLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    int Secciones,
    int Filas,
    int Columnas,
    int StatusCode,
    string Message,
    List<YardPatioBlockLegacyDto> Bloques,
    List<YardPatioStallLegacyDto> Cajones
);

public record SavePatioLayoutConfigLegacyRequest(
    int Id,
    int? CompanyId,
    string Nombre,
    int Secciones,
    int Filas,
    int Columnas,
    string? User
);

public record RenamePatioBlockLegacyRequest(
    int PatioId,
    int BlockId,
    int NoBloque,
    int? CompanyId,
    string NombreOriginal,
    string NombreNuevo,
    string? User
);

public record RenamePatioStallLegacyRequest(
    int PatioId,
    int StallId,
    int NoCajon,
    int? CompanyId,
    string NombreOriginal,
    string NombreNuevo,
    string? User
);
