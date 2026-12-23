using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Dtos;

public record SalesQuotationLegacyDto(
    int Id,
    int CompanyId,
    string Clave,
    string Nombre,
    string Estatus,
    string FechaAlta,
    string FechaVigencia,
    string IdUnidadDeNegocio,
    string Alias,
    int IdCliente,
    string Cliente,
    string Estado,
    string Municipio,
    int? IdOrigen,
    string Origen,
    int? IdDestino,
    string Destino,
    string Moneda,
    decimal Subtotal,
    decimal Iva,
    decimal IvaRet,
    decimal Total,
    decimal PorcentajeDescuento,
    decimal CantidadDescuento,
    string Notas,
    int? IdLeyenda,
    string Leyenda,
    string TerminoPago,
    string Servicio,
    string RepVentas,
    string DiasTransito,
    bool Autorizado,
    string? UsuarioAutoriza,
    DateTime? FechaAutorizacion,
    int? ConvertedAgreementId,
    string Message = ""
);

public record SaveSalesQuotationLegacyRequest(
    int Id,
    string? Clave,
    string? Nombre,
    string? FechaAlta,
    string? FechaVigencia,
    string? IdUnidadDeNegocio,
    int IdCliente,
    string? Cliente,
    string? Alias,
    string? Estado,
    string? Municipio,
    int? IdOrigen,
    string? Origen,
    int? IdDestino,
    string? Destino,
    string? Moneda,
    decimal Subtotal,
    decimal Iva,
    decimal IvaRet,
    decimal Total,
    decimal PorcentajeDescuento,
    decimal CantidadDescuento,
    string? Notas,
    int? IdLeyenda,
    string? Leyenda,
    string? TerminoPago,
    string? Servicio,
    string? RepVentas,
    string? DiasTransito,
    string? User = null,
    int? CompanyId = null
);

public record SalesQuotationAmountLegacyDto(
    int Id,
    int IdCotizacion,
    int? IdRuta,
    int IdConceptoCobro,
    int? IdConceptoAgrupador,
    decimal Subtotal,
    decimal Iva,
    decimal PorcentajeIva,
    decimal IvaRet,
    decimal PorcentajeIvaRet,
    string Moneda,
    decimal Total,
    string Categoria,
    string Message = ""
);

public record SaveSalesQuotationAmountLegacyRequest(
    int Id,
    int IdCotizacion,
    int? IdRuta,
    int IdConceptoCobro,
    int? IdConceptoAgrupador,
    decimal Subtotal,
    decimal Iva,
    decimal PorcentajeIva,
    decimal IvaRet,
    decimal PorcentajeIvaRet,
    string? Moneda,
    decimal Total,
    string? Categoria,
    string? User = null
);

public record SalesQuotationRouteLegacyDto(
    int Id,
    int IdCotizacion,
    int IdCliente,
    int? IdOrigen,
    string Origen,
    int? IdDestino,
    string Destino,
    decimal Subtotal,
    decimal Iva,
    decimal IvaRet,
    decimal CantidadDescuento,
    decimal PorcentajeDescuento,
    decimal Total,
    string Moneda,
    string Notas,
    string Message = ""
);

public record SaveSalesQuotationRouteLegacyRequest(
    int Id,
    int IdCotizacion,
    int IdCliente,
    int? IdOrigen,
    string? Origen,
    int? IdDestino,
    string? Destino,
    decimal Subtotal,
    decimal Iva,
    decimal IvaRet,
    decimal CantidadDescuento,
    decimal PorcentajeDescuento,
    decimal Total,
    string? Moneda,
    string? Notas,
    string? User = null
);

public record AuthorizeSalesQuotationLegacyRequest(
    int IdCotizacion,
    int? UserId = null,
    string? User = null,
    int? CompanyId = null
);

public record ConvertSalesQuotationToAgreementResultDto(
    int AgreementId,
    int QuotationId,
    string AgreementFolio,
    string Message = ""
);
