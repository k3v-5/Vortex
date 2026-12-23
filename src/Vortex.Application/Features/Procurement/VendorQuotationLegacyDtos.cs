using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Procurement;

public record VendorQuotationLegacyDetailDto(
    int Id,
    int? IdRequisicionDetalle,
    int? IdAlmacen,
    int? IdArticulo,
    string CodigoArticulo,
    string Descripcion,
    decimal Cantidad,
    decimal PrecioUnitario,
    int? IdUnidadDeMedida,
    decimal Total,
    string Observacion
);

public record VendorQuotationLegacyDto(
    int Id,
    int CompanyId,
    int FolioCotizacionProveedor,
    string Folio,
    int IdRequisicion,
    int IdProveedor,
    string NombreProveedor,
    string Fecha,
    string Observaciones,
    string Estatus,
    decimal Subtotal,
    decimal Impuestos,
    decimal Total,
    IReadOnlyList<VendorQuotationLegacyDetailDto> Detalle,
    string Message = ""
);

public record SaveVendorQuotationDetailLegacyRequest(
    int Id,
    int? IdRequisicionDetalle,
    int? IdAlmacen,
    int? IdArticulo,
    string? CodigoArticulo,
    string? Descripcion,
    decimal Cantidad,
    decimal PrecioUnitario,
    int? IdUnidadDeMedida,
    string? Observacion
);

public record SaveVendorQuotationLegacyRequest(
    int Id,
    int FolioCotizacionProveedor,
    int IdRequisicion,
    int IdProveedor,
    string? NombreProveedor,
    string? Fecha,
    string? Observaciones,
    string? Currency,
    List<SaveVendorQuotationDetailLegacyRequest>? Detalle = null,
    string? User = null,
    int? CompanyId = null
);
