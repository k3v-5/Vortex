using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record PricingMailConfigItemLegacyDto(
    int Id,
    int CompanyId,
    string EmailAddress,
    string Username,
    string MaskedCredential,
    bool HasCredential,
    string ServerHost,
    string ServerPort,
    string MailType,
    bool UseTls,
    string BodyText,
    string HtmlSignature,
    bool DeleteMails,
    int StatusReg);

public record PricingMailDualConfigLegacyDto(
    PricingMailConfigItemLegacyDto? Inbound,
    PricingMailConfigItemLegacyDto? Outbound,
    IReadOnlyList<PricingMailConfigItemLegacyDto> Items,
    string Message);

public record SavePricingMailConfigLegacyRequest(
    int Id,
    int CompanyId,
    string EmailAddress,
    string Username,
    string CredentialSecret,
    string ServerHost,
    string ServerPort,
    string MailType,
    bool UseTls,
    string BodyText,
    string HtmlSignature,
    bool DeleteMails,
    string User);

public record PricingNoteCatalogLegacyDto(
    int Id,
    int CompanyId,
    string NoteText,
    int StatusReg,
    string CreatedBy,
    DateTime CreatedAtUtc);

public record SavePricingNoteLegacyRequest(
    int Id,
    int CompanyId,
    string NoteText,
    string User);

public record PricingLookupOptionLegacyDto(
    int Id,
    string Code,
    string Name);

public record PricingSystemParameterCatalogsLegacyDto(
    IReadOnlyList<PricingLookupOptionLegacyDto> MeasurementUnits,
    IReadOnlyList<PricingLookupOptionLegacyDto> ParameterTypes,
    IReadOnlyList<PricingLookupOptionLegacyDto> ParameterSubTypes);

public record PricingSystemParameterExtendedLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    int MeasurementUnitId,
    int FinalMeasurementUnitId,
    int ParameterTypeId,
    int ParameterSubTypeId,
    bool IsRequired,
    decimal SumLoadFactor,
    decimal SumUnloadFactor,
    decimal DivideRouteKmsFactor,
    decimal DivideRouteHrsFactor,
    bool IsDefaultConfig,
    bool IsEditable,
    bool HideInQuotation,
    int? TrailerMode,
    string CalculationRule,
    int StatusReg);

public record SavePricingSystemParameterExtendedRequest(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    int MeasurementUnitId,
    int FinalMeasurementUnitId,
    int ParameterTypeId,
    int ParameterSubTypeId,
    bool IsRequired,
    decimal SumLoadFactor,
    decimal SumUnloadFactor,
    decimal DivideRouteKmsFactor,
    decimal DivideRouteHrsFactor,
    bool HideInQuotation,
    int? TrailerMode,
    string CalculationRule,
    string User);

public record PricingAuthHierarchyUserOptionLegacyDto(
    int UserId,
    string Username,
    string FullName);

public record PricingAuthHierarchyPermissionLegacyDto(
    int Id,
    int CompanyId,
    int UserId,
    string Username,
    string FullName,
    decimal AllowedValue,
    string Observations,
    int StatusReg);

public record SavePricingAuthPermissionLegacyRequest(
    int Id,
    int CompanyId,
    int UserId,
    decimal AllowedValue,
    string Observations,
    string User);

public record PricingSeriesTypeOptionLegacyDto(
    string SeriesType,
    string SubType,
    string ValueDefault);

public record PricingSeriesCatalogLegacyDto(
    int Id,
    int CompanyId,
    string SeriesType,
    string SubType,
    string SeriesName,
    int InitialValue,
    string Status,
    string DocumentType,
    bool OmitInCollectionReports,
    bool WithoutFiscalStamp,
    bool HideInPdf,
    bool ExcludeFromCfdi,
    int NoFiscalVoucherPolicy,
    int RelateSeries,
    string RelatedSeriesCsv,
    string Message);

public record SavePricingSeriesCatalogLegacyRequest(
    int Id,
    int CompanyId,
    string SeriesType,
    string SubType,
    string SeriesName,
    int InitialValue,
    string DocumentType,
    bool OmitInCollectionReports,
    bool WithoutFiscalStamp,
    bool HideInPdf,
    bool ExcludeFromCfdi,
    int NoFiscalVoucherPolicy,
    int RelateSeries,
    string RelatedSeriesCsv,
    string User);

public record PricingCatalogTypeAnswerLegacyDto(
    int Id,
    int PricingCatalogTypeId,
    string AnswerText,
    int StatusReg);

public record PricingCatalogTypeLegacyDto(
    int Id,
    int CompanyId,
    string Name,
    bool IsDropDown,
    bool IsCheckList,
    bool IsEditable,
    int StatusReg,
    IReadOnlyList<PricingCatalogTypeAnswerLegacyDto> Answers,
    string Message);

public record SavePricingCatalogAnswerItemRequest(
    int Id,
    string AnswerText);

public record SavePricingCatalogTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Name,
    bool IsDropDown,
    bool IsCheckList,
    IReadOnlyList<SavePricingCatalogAnswerItemRequest> Answers,
    string User);
