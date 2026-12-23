namespace Vortex.Application.Dtos;

// 1. abcLeyendasCotizacion.aspx
public sealed record QuoteLegendLegacyDto(
    int Id,
    string ClauseCode,
    string LegendText,
    bool IsDefault,
    bool IsActive,
    string? Message = null);

public sealed record SaveQuoteLegendLegacyRequest(
    int? Id,
    int? CompanyId,
    string LegendText,
    bool IsDefault,
    string? User);

// 2. abclineacaja.aspx
public sealed record TrailerLineLegacyDto(
    int Id,
    int CompanyId,
    string LineCode,
    string LineName,
    string ScacCode,
    string Country,
    bool IsActive,
    string? Message = null);

public sealed record SaveTrailerLineLegacyRequest(
    int? Id,
    int? CompanyId,
    string LineCode,
    string LineName,
    string? ScacCode,
    string? Country,
    string? User);

// 3. abcLineasDeNegocio.aspx
public sealed record BusinessLineOwnerLegacyOptionDto(
    int OwnerId,
    string OwnerName,
    string Rfc);

public sealed record BusinessLineLegacyDto(
    int Id,
    int CompanyId,
    int OwnerId,
    string OwnerName,
    string LineCode,
    string LineName,
    string SubLineCode,
    string SubLineName,
    string CostCenterCode,
    bool IsActive,
    string? Message = null);

public sealed record SaveBusinessLineLegacyRequest(
    int? Id,
    int? CompanyId,
    int OwnerId,
    string LineName,
    string? LineCode,
    string? CostCenterCode,
    string? User);

// 5. abcLiquidacionAmarradores.aspx
public sealed record LasherSettlementConceptLegacyDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    string RelatedAccountCode,
    string RelatedAccountName,
    string CfdiReportCode,
    bool IsPerception,
    bool IsDeduction,
    bool IsExternalExpense,
    bool IsActive,
    string? Message = null);

public sealed record SaveLasherSettlementConceptLegacyRequest(
    int? Id,
    int? CompanyId,
    string ConceptName,
    bool IsPerception,
    bool IsDeduction,
    string? CfdiReportCode,
    string? RelatedAccountCode,
    string? RelatedAccountName,
    int? RelatedAccountId,
    bool? IsExternalExpense,
    string? User);
