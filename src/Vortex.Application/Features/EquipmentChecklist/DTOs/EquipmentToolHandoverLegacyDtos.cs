using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.EquipmentChecklist.DTOs;

public record EquipmentToolHandoverDetailItemDto(
    int Id,
    int ToolItemId,
    string ToolName,
    int SectionNumber,
    bool Buena,
    bool Mala,
    string Observaciones
);

public record EquipmentToolHandoverTireItemDto(
    int Id,
    int UnitId,
    int UnitRole,
    int Posicion,
    string Marca,
    string Economico,
    string Original,
    string Renovada,
    string Vida
);

public record EquipmentToolHandoverAttachmentDto(
    int Id,
    int InspectionItemId,
    string TipoArchivo,
    string NombreArchivo,
    long FileSizeBytes,
    string ContentHashSha256,
    DateTime CreatedAtUtc
);

public record EquipmentToolHandoverLegacyDto(
    int IdEntrega,
    int CompanyId,
    int InspectionFormatId,
    int IdUnidad,
    string NoEconomico,
    string PlacaDelantera,
    int? IdRemolque1,
    string? NoRemolque1,
    int? IdRemolque2,
    string? NoRemolque2,
    int IdOperador,
    string NombreOperador,
    int TipoOperador,
    int IdBase,
    string BaseNombre,
    int IdAdministrador,
    string NombreAdministrativo,
    DateTime FechaEntrega,
    decimal Odometro,
    decimal Combustible,
    string ObservacionesExterior,
    string ObservacionesInterior,
    string ObservacionesMotorHerramienta,
    string Status,
    List<EquipmentToolHandoverDetailItemDto> Details,
    List<EquipmentToolHandoverTireItemDto> Tires,
    List<EquipmentToolHandoverAttachmentDto> Attachments
);

public record SaveEquipmentToolHandoverDetailInput(
    int IdHerramienta,
    string ToolName,
    int SectionNumber,
    bool Buena,
    bool Mala,
    string? Observaciones
);

public record SaveEquipmentToolHandoverTireInput(
    int IdUnidad,
    int UnitRole,
    int Posicion,
    string? Marca,
    string? Economico,
    string? Original,
    string? Renovada,
    string? Vida
);

public record SaveEquipmentToolHandoverLegacyRequest(
    int IdEntrega,
    int IdUnidad,
    string NoEconomico,
    string? PlacaDelantera,
    int? IdRemolque1,
    string? NoRemolque1,
    int? IdRemolque2,
    string? NoRemolque2,
    int IdOperador,
    string NombreOperador,
    int TipoOperador,
    int IdBase,
    string? BaseNombre,
    int IdAdministrador,
    string? NombreAdministrativo,
    DateTime FechaEntrega,
    decimal Odometro,
    decimal Combustible,
    string? ObservacionesExterior,
    string? ObservacionesInterior,
    string? ObservacionesMotorHerramienta,
    List<SaveEquipmentToolHandoverDetailInput>? Details,
    List<SaveEquipmentToolHandoverTireInput>? TractorTires,
    List<SaveEquipmentToolHandoverTireInput>? Trailer1Tires,
    List<SaveEquipmentToolHandoverTireInput>? Trailer2Tires,
    string? User = null,
    int? CompanyId = null
);

public record UploadEquipmentHandoverAttachmentLegacyRequest(
    int IdEntrega,
    int IdInspeccion,
    string NombreArchivo,
    string TipoArchivo,
    string Base64Content,
    string? User = null,
    int? CompanyId = null
);
