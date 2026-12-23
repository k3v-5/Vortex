using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.PhysicalInspection;

public record UnitControlInspectionItemInput(
    int RefaccionId,
    string ItemName,
    bool Buena,
    bool Mala,
    string? Observaciones
);

public record UnitControlTireCheckInput(
    int UnitId,
    int UnitRole,
    int Posicion,
    int Profundidad,
    int? IdDanio,
    string? DamageDescription,
    int? IdTipoRin,
    string? RimTypeName
);

public record SaveUnitControlInspectionLegacyRequest(
    int IdInspeccion,
    int IdFormatoInspeccion,
    int IdUnidad,
    string NoEconomico,
    string? Placa,
    int IdOperador,
    string NombreOperador,
    int IdSupervisor,
    string NombreInspector,
    int? IdRemolque,
    string? NoRemolque,
    DateTime Fecha,
    double Odometro,
    List<UnitControlInspectionItemInput>? Details,
    List<UnitControlTireCheckInput>? TractorTires,
    List<UnitControlTireCheckInput>? TrailerTires,
    string? User = null,
    int? CompanyId = null
);

public record UnitControlInspectionItemDto(
    int Id,
    int RefaccionId,
    string ItemName,
    bool Buena,
    bool Mala,
    string Observaciones
);

public record UnitControlTireCheckDto(
    int Id,
    int UnitId,
    int UnitRole,
    int Posicion,
    int Profundidad,
    int? IdDanio,
    string DamageDescription,
    int? IdTipoRin,
    string RimTypeName
);

public record UnitControlInspectionLegacyDto(
    int IdInspeccion,
    int CompanyId,
    int IdFormatoInspeccion,
    string InspectionFolio,
    int IdUnidad,
    string NoEconomico,
    int IdOperador,
    string NombreOperador,
    int IdSupervisor,
    string NombreInspector,
    int? IdRemolque,
    string? NoRemolque,
    DateTime Fecha,
    double Odometro,
    string OverallResult,
    string Message,
    List<UnitControlInspectionItemDto> Details,
    List<UnitControlTireCheckDto> TractorTires,
    List<UnitControlTireCheckDto> TrailerTires
);

public record UnitControlTireCatalogItemDto(
    int Id,
    string Code,
    string Name,
    string CatalogType
);

public record UnitControlTireCatalogsDto(
    List<UnitControlTireCatalogItemDto> TireDamages,
    List<UnitControlTireCatalogItemDto> RimTypes
);
