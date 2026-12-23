using System;

namespace Vortex.Application.Dtos;

// ==========================================
// abcDocumentosISODisposicionalTermino.aspx Legacy DTOs
// ==========================================
public record SaveIsoFinalDispositionLegacyRequest(
    int CompanyId,
    int? Id,
    string Nombre,
    string Descripcion,
    string? User = "SYSTEM"
);

public record IsoFinalDispositionLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// abcDocumentosISOJerarquia.aspx Legacy DTOs
// ==========================================
public record SaveIsoHierarchyLegacyRequest(
    int CompanyId,
    int? Id,
    string Codigo,
    string Nombre,
    string Descripcion,
    string? User = "SYSTEM"
);

public record IsoHierarchyLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string Descripcion,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// abcDocumentosISORegistroSinControl.aspx Legacy DTOs
// ==========================================
public record SaveIsoUncontrolledCopyCatalogLegacyRequest(
    int CompanyId,
    int? Id,
    string Nombre,
    string Descripcion,
    string? User = "SYSTEM"
);

public record IsoUncontrolledCopyCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// abcDocumentosISOTiempoRetencion.aspx Legacy DTOs
// ==========================================
public record SaveIsoRetentionTimeLegacyRequest(
    int CompanyId,
    int? Id,
    string Codigo,
    string Nombre,
    string Descripcion,
    string? User = "SYSTEM"
);

public record IsoRetentionTimeLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string Descripcion,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// abcDocumentosISOTipoDocumento.aspx Legacy DTOs
// ==========================================
public record SaveIsoDocumentTypeLegacyRequest(
    int CompanyId,
    int? Id,
    string Codigo,
    string Nombre,
    string Descripcion,
    string? User = "SYSTEM"
);

public record IsoDocumentTypeLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string Descripcion,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);
