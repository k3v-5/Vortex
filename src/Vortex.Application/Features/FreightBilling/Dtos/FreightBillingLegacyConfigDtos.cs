using System.Collections.Generic;

namespace Vortex.Application.Features.FreightBilling.Dtos;

public record InvoiceDynamicConceptLegacyDto(
    int Id,
    int IdConfiguracionFactura,
    int IdConcepto,
    string Descripcion,
    int Resultado,
    string Message
);

public record CustomerInvoiceConfigLegacyDto(
    int Id,
    int CompanyId,
    int IdCliente,
    string Cliente,
    string CveMetodoPago,
    string CveFormaPago,
    string CveUsoCfdi,
    string Moneda,
    string ObjetoImp,
    string CondicionesPago,
    bool OmitirCondicionesPagoXml,
    int? IdConceptoComprobanteFiscal,
    string Observaciones,
    List<InvoiceDynamicConceptLegacyDto> ConceptosDinamicos,
    string Message
);

public record SaveCustomerInvoiceConfigLegacyRequest(
    int Id,
    int CompanyId,
    int IdCliente,
    string? Cliente,
    string? CveMetodoPago,
    string? CveFormaPago,
    string? CveUsoCfdi,
    string? Moneda,
    bool UseObjetoImp,
    string? ObjetoImp,
    string? CondicionesPago,
    bool OmitirCondicionesPagoXml,
    int? IdConceptoComprobanteFiscal,
    string? Observaciones,
    string? User
);

public record SaveInvoiceDynamicConceptLegacyRequest(
    int CompanyId,
    int IdConfiguracionFactura,
    int IdConcepto,
    string? Descripcion,
    string? User
);
