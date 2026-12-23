namespace Vortex.Application.Features.Procurement.DTOs;

public record ProductSupplierQuotationLegacyDto(
    int Id,
    int CompanyId,
    int IdProveedor,
    int IdArticulo,
    decimal Precio,
    string Moneda,
    string Descripcion,
    string Fecha,
    string FechaVigencia,
    string Observaciones,
    string Estatus,
    string Message = ""
);

public record SaveProductSupplierQuotationLegacyRequest(
    int Id,
    int IdProveedor,
    int IdArticulo,
    decimal Precio,
    string? Moneda,
    string? Descripcion,
    string? Fecha,
    string? FechaVigencia,
    string? Observaciones,
    string? User = null,
    int? CompanyId = null
);
