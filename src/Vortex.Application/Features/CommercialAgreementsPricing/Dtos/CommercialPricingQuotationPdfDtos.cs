namespace Vortex.Application.Features.CommercialAgreementsPricing.Dtos;

public record QuotationPdfTermsLegacyDto(
    int Id,
    int CompanyId,
    string TerminosYCondiciones,
    string Message
);

public record SaveQuotationPdfTermsLegacyRequest(
    string? TerminosYCondiciones,
    string? User
);

public record QuotationPdfTrailerCostLegacyDto(
    int Id,
    int CompanyId,
    string AccesorialesAplicables,
    string Descripcion,
    decimal TresToneladasYMedia,
    decimal Rabon,
    decimal Plataforma,
    string Message
);

public record SaveQuotationPdfTrailerCostLegacyRequest(
    int Id,
    string? AccesorialesAplicables,
    string? Descripcion,
    decimal TresToneladasYMedia,
    decimal Rabon,
    decimal Plataforma,
    string? User
);
