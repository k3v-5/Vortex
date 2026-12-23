using System;

namespace Vortex.Application.Dtos;

// ==========================================
// abcDistribuidores.aspx Legacy DTOs
// ==========================================
public record SaveAuthorizedDealerLegacyRequest(
    int CompanyId,
    int? Id,
    string DealerCode,
    string LegalBusinessName,
    string TradeName,
    string RFC,
    string BrandOem,
    string StateProvince,
    string City,
    string FullAddress,
    string? EmergencyPhone247 = null,
    string? WarrantyEmail = null,
    string? ServiceManagerName = null,
    int CreditDays = 30,
    decimal CreditLimitMxn = 0,
    string? User = "SYSTEM"
);

// ==========================================
// abcDocumentacionModulosVortex.aspx Legacy DTOs
// ==========================================
public record SaveTechnicalModuleDocLegacyRequest(
    int CompanyId,
    int? Id,
    string Referencia,
    string Tipo,
    string? NombreArchivo = null,
    string? RutaArchivo = null,
    string? ContenidoTexto = null,
    int Orden = 1,
    string? TokenFile = null,
    string? User = "SYSTEM"
);

public record TechnicalModuleDocumentationDto(
    int Id,
    int CompanyId,
    string Referencia,
    string Tipo,
    string NombreArchivo,
    string RutaArchivo,
    string ContenidoTexto,
    int Orden,
    string TokenFile,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// abcDocumentosCliente.aspx Legacy DTOs
// ==========================================
public record SaveCustomerDocumentLegacyRequest(
    int CompanyId,
    int? Id,
    string Codigo,
    string Descripcion,
    bool PPE,
    bool GenerateDamage,
    int Orden = 0,
    string? User = "SYSTEM"
);

public record CustomerDocumentLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Descripcion,
    bool PPE,
    bool GenerateDamage,
    int Orden,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// abcDocumentosISO.aspx Legacy DTOs
// ==========================================
public record SaveIsoDocumentLegacyRequest(
    int CompanyId,
    int? Id,
    string DocumentCode,
    string Title,
    string HierarchyLevel,
    int DocumentTypeId,
    string DocumentTypeName,
    int ResponsibleDepartmentId,
    string DepartmentName,
    string? ResponsibleAuthor = null,
    string? ResponsibleReviewer = null,
    string? ResponsibleApprover = null,
    int RevisionNumber = 1,
    DateTime? EffectiveDate = null,
    int? ArchiveLocationId = null,
    string? User = "SYSTEM"
);

// ==========================================
// abcDocumentosISOArchivarEn.aspx Legacy DTOs
// ==========================================
public record SaveIsoArchiveLocationLegacyRequest(
    int CompanyId,
    int? Id,
    string Nombre,
    string Descripcion,
    string? User = "SYSTEM"
);

public record IsoDocumentArchiveLocationDto(
    int Id,
    int CompanyId,
    string LocationCode,
    string LocationName,
    string Description,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);
