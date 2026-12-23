using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ==========================================
// 1. abcDocumentosViaje.aspx Legacy DTOs
// ==========================================
public record SaveTripDocumentCatalogLegacyRequest(
    int CompanyId,
    int? Id,
    string Codigo,
    string Descripcion,
    string? User = "SYSTEM"
);

public record TripDocumentCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Descripcion,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 2. abcDollyRemolque.aspx Legacy DTOs
// ==========================================
public record SaveTrailerDollyLegacyRequest(
    int CompanyId,
    int? Id,
    string NoEconomico,
    string Marca,
    int NoSerie,
    string AnioModelo,
    string Color,
    string Tipo,
    string NoEjes,
    string Rodado1,
    string Rodado2,
    int NoLLantas,
    string Placas,
    string NoFactura,
    decimal ValorFactura,
    string PedimentoImportacion,
    string SuspensionEje1,
    string SuspensionEje2,
    int Subtipo,
    string? User = "SYSTEM"
);

public record TrailerDollyLegacyDto(
    int Id,
    int CompanyId,
    string NoEconomico,
    string Marca,
    int NoSerie,
    string AnioModelo,
    string Color,
    string Tipo,
    string NoEjes,
    string Rodado1,
    string Rodado2,
    int NoLLantas,
    string Placas,
    string NoFactura,
    decimal ValorFactura,
    string PedimentoImportacion,
    string SuspensionEje1,
    string SuspensionEje2,
    int Subtipo,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 3. abcdotacionuniformes.aspx Legacy DTOs
// ==========================================
public record SaveUniformIssuanceLegacyRequest(
    int CompanyId,
    int? Id,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime IssuanceDate,
    string IssuanceType,
    string DeliveryYard,
    string Status,
    int TotalPieces,
    decimal TotalValue,
    string EmployeeSignatureAcuse,
    string DeliveredByUserId,
    string? Remarks,
    string? User = "SYSTEM"
);

public record UniformIssuanceLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime IssuanceDate,
    string IssuanceType,
    string DeliveryYard,
    string Status,
    int TotalPieces,
    decimal TotalValue,
    string EmployeeSignatureAcuse,
    string DeliveredByUserId,
    string? Remarks,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 4. abcEgresosFlujoEfectivo.aspx Legacy DTOs
// ==========================================
public record SaveCashFlowExpenseCategoryLegacyRequest(
    int CompanyId,
    int? Id,
    string Nombre,
    string? User = "SYSTEM"
);

public record CashFlowExpenseCategoryLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Estatus,
    DateTime CreatedAtUtc,
    string CreatedBy
);

// ==========================================
// 5. abcempresas.aspx Legacy DTOs
// ==========================================
public record SaveEnterpriseCompanyLegacyRequest(
    int? Id,
    string Codigo,
    string RazonSocial,
    string NombreComercial,
    string Rfc,
    string? User = "SYSTEM"
);

public record EnterpriseCompanyLegacyDto(
    int Id,
    string Codigo,
    string RazonSocial,
    string NombreComercial,
    string Rfc,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);
