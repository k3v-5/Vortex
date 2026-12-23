using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.BillingCartaPorte.Dtos;

public record CfdiCartaPorteDocumentDto(
    int Id,
    int CompanyId,
    string Folio,
    string Series,
    string CcpVersion,
    string DocumentType,
    int? RelatedTripOrderId,
    string TripReferenceFolio,
    string EconomicNumber,
    string VehiclePlates,
    string OperatorName,
    string OperatorTaxId,
    string ClientName,
    string ClientTaxId,
    decimal TotalDistanceKm,
    decimal TotalGrossWeightKg,
    decimal SubtotalAmount,
    decimal TaxIvaAmount,
    decimal TaxRetainedAmount,
    decimal TotalAmount,
    string StampingStatus,
    string? SatFiscalUuid,
    DateTime? StampedAtUtc,
    string? DigitalStampSat,
    string? DigitalStampEmisor,
    string? OriginalString,
    string? QrCodeUrl,
    string? PacProviderName,
    string? Notes,
    DateTime CreatedAtUtc,
    List<CartaPorteLocationDto> Locations,
    List<CartaPorteMerchandiseDto> Merchandises,
    CartaPorteFederalTransportDto? FederalTransport,
    CartaPorteInsuranceDto? Insurance
);

public record CartaPorteLocationDto(
    int Id,
    int CartaPorteDocumentId,
    string LocationType,
    int SequenceOrder,
    string LocationCodeIdSat,
    string TaxIdRfc,
    string NameOrBusinessName,
    DateTime EstimatedDateTimeUtc,
    decimal DistanceTraveledKm,
    string Street,
    string ExteriorNumber,
    string? InteriorNumber,
    string ColonyName,
    string MunicipalityName,
    string StateCode,
    string CountryCode,
    string PostalCode
);

public record CartaPorteMerchandiseDto(
    int Id,
    int CartaPorteDocumentId,
    string SatProductCode,
    string Description,
    decimal Quantity,
    string SatUnitCode,
    decimal WeightInKg,
    decimal DeclaredValueAmount,
    string CurrencyCode,
    bool IsHazardousMaterial,
    string? HazardousMaterialCode,
    string? PackagingCode,
    string? TariffFractionCode,
    string? ForeignTradeUuid
);

public record CartaPorteFederalTransportDto(
    int Id,
    int CartaPorteDocumentId,
    string SctPermitType,
    string SctPermitNumber,
    string VehicleConfigurationSat,
    string LicensePlates,
    int ModelYear,
    decimal GrossVehicleWeightTons,
    string? Trailer1SubtypeSat,
    string? Trailer1Plates,
    string? Trailer2SubtypeSat,
    string? Trailer2Plates
);

public record CartaPorteTransportFigureDto(
    int Id,
    int CompanyId,
    int CartaPorteDocumentId,
    string FigureTypeSat,
    string TaxIdRfc,
    string FullName,
    string? DriverLicenseNumber,
    string? CountryCode,
    string? StateCode,
    string? PostalCode
);

public record CartaPorteInsuranceDto(
    int Id,
    int CartaPorteDocumentId,
    string CivilLiabilityInsurer,
    string CivilLiabilityPolicyNumber,
    string? EnvironmentalInsurer,
    string? EnvironmentalPolicyNumber,
    string? CargoInsurer,
    string? CargoPolicyNumber,
    decimal InsuranceCoverageAmount
);

public record CfdiCartaPorteCancellationLogDto(
    int Id,
    int CompanyId,
    int CartaPorteDocumentId,
    string Folio,
    string SatFiscalUuid,
    string CancellationReasonCode,
    string? SubstitutionSatUuid,
    string RequestedByUserName,
    string JustificationComments,
    string SatCancellationStatus,
    string? SatAcknowledgmentXml,
    DateTime CancelledAtUtc
);

public record CartaPorteInstructionLetterDto(
    int Id,
    int CompanyId,
    string InstructionFolio,
    int? RelatedCartaPorteId,
    string ClientName,
    string CommodityType,
    string HandlingInstructions,
    string TemperatureRangeRequirements,
    string AuthorizedRouteCorridor,
    bool RequiresArmedEscort,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record TransitDamageRecordDto(
    int Id,
    int CompanyId,
    string DamageFolio,
    int? RelatedCartaPorteId,
    string EconomicNumber,
    string VehicleVin,
    string ClientName,
    string RouteCorridor,
    string DamageOriginCategory,
    string DamageCodeVw,
    string DamageDescription,
    string SeverityLevel,
    decimal EstimatedRepairCost,
    string ClaimStatus,
    string? InsuranceClaimNumber,
    string ReportedByOperator,
    string Comments,
    DateTime IncidentDateUtc
);

public record TransitDamageCatalogCodeDto(
    int Id,
    string DamageCode,
    string DamageAreaName,
    string DamageTypeName,
    string StandardSeverity,
    decimal StandardRepairHours,
    bool IsActive
);

public record CreateCfdiCartaPorteRequest(
    int CompanyId,
    string Series,
    string Folio,
    string CcpVersion,
    string DocumentType,
    int? RelatedTripOrderId,
    string TripReferenceFolio,
    string EconomicNumber,
    string VehiclePlates,
    string OperatorName,
    string OperatorTaxId,
    string ClientName,
    string ClientTaxId,
    decimal TotalDistanceKm,
    decimal TotalGrossWeightKg,
    decimal SubtotalAmount,
    decimal TaxIvaAmount,
    decimal TaxRetainedAmount,
    decimal TotalAmount,
    string? Notes,
    List<CreateCartaPorteLocationRequest>? Locations,
    List<CreateCartaPorteMerchandiseRequest>? Merchandises,
    CreateCartaPorteFederalTransportRequest? FederalTransport,
    CreateCartaPorteInsuranceRequest? Insurance
);

public record CreateCartaPorteLocationRequest(
    string LocationType,
    int SequenceOrder,
    string LocationCodeIdSat,
    string TaxIdRfc,
    string NameOrBusinessName,
    DateTime EstimatedDateTimeUtc,
    decimal DistanceTraveledKm,
    string Street,
    string ExteriorNumber,
    string? InteriorNumber,
    string ColonyName,
    string MunicipalityName,
    string StateCode,
    string CountryCode,
    string PostalCode
);

public record CreateCartaPorteMerchandiseRequest(
    string SatProductCode,
    string Description,
    decimal Quantity,
    string SatUnitCode,
    decimal WeightInKg,
    decimal DeclaredValueAmount,
    string CurrencyCode,
    bool IsHazardousMaterial,
    string? HazardousMaterialCode,
    string? PackagingCode,
    string? TariffFractionCode,
    string? ForeignTradeUuid
);

public record CreateCartaPorteFederalTransportRequest(
    string SctPermitType,
    string SctPermitNumber,
    string VehicleConfigurationSat,
    string LicensePlates,
    int ModelYear,
    decimal GrossVehicleWeightTons,
    string? Trailer1SubtypeSat,
    string? Trailer1Plates,
    string? Trailer2SubtypeSat,
    string? Trailer2Plates
);

public record CreateCartaPorteInsuranceRequest(
    string CivilLiabilityInsurer,
    string CivilLiabilityPolicyNumber,
    string? EnvironmentalInsurer,
    string? EnvironmentalPolicyNumber,
    string? CargoInsurer,
    string? CargoPolicyNumber,
    decimal InsuranceCoverageAmount
);

public record CancelCartaPorteFiscalRequest(
    int CompanyId,
    int CartaPorteId,
    string CancellationReasonCode,
    string? SubstitutionSatUuid,
    string RequestedByUserName,
    string JustificationComments
);

public record CreateInstructionLetterRequest(
    int CompanyId,
    string InstructionFolio,
    int? RelatedCartaPorteId,
    string ClientName,
    string CommodityType,
    string HandlingInstructions,
    string TemperatureRangeRequirements,
    string AuthorizedRouteCorridor,
    bool RequiresArmedEscort
);

public record CreateTransitDamageRecordRequest(
    int CompanyId,
    string DamageFolio,
    int? RelatedCartaPorteId,
    string EconomicNumber,
    string VehicleVin,
    string ClientName,
    string RouteCorridor,
    string DamageOriginCategory,
    string DamageCodeVw,
    string DamageDescription,
    string SeverityLevel,
    decimal EstimatedRepairCost,
    string ClaimStatus,
    string? InsuranceClaimNumber,
    string ReportedByOperator,
    string Comments
);

public record CartaPortePrintPayload(
    int DocumentId,
    string Folio,
    string SatUuid,
    string QrCodeBase64,
    string OriginalString,
    string SealSat,
    string SealEmisor,
    string PrintableHtml
);
