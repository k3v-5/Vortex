using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record CartaPorte31ComprobanteDto(
    int Id,
    int CompanyId,
    string Folio,
    string Serie,
    string Version,
    Guid IdCCP,
    string TipoComprobante,
    int? AssignmentOrderId,
    string AssignmentOrderFolio,
    int CustomerId,
    string CustomerRfc,
    string CustomerLegalName,
    string OriginLocationCode,
    string OriginLocationName,
    string DestinationLocationCode,
    string DestinationLocationName,
    decimal TotalDistanceKm,
    decimal TotalWeightKg,
    decimal TotalGrossVehicleWeightKg,
    bool IsInternationalTransport,
    string? CustomsRegimeSat,
    bool HasReverseLogistics,
    int TractorUnitId,
    string TractorUnitCode,
    string TractorLicensePlate,
    string SctPermitNumber,
    string SctPermitType,
    string VehicleConfigurationSat,
    int? Trailer1Id,
    string? Trailer1Code,
    string? Trailer1LicensePlate,
    string? Trailer1SubtypeSat,
    int? Trailer2Id,
    string? Trailer2Code,
    string? Trailer2LicensePlate,
    string? Trailer2SubtypeSat,
    int DriverEmployeeId,
    string DriverFullName,
    string DriverRfc,
    string DriverFederalLicense,
    string CivilLiabilityInsurer,
    string CivilLiabilityPolicyNumber,
    string? EnvironmentalInsurer,
    string? EnvironmentalPolicyNumber,
    string? CargoInsurer,
    string? CargoPolicyNumber,
    decimal Subtotal,
    decimal VatPercentage,
    decimal VatAmount,
    decimal VatRetentionPercentage,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    string Currency,
    CartaPorte31Status Status,
    string? PacUuid,
    string? PacCertificateNumber,
    DateTime? PacStampedAtUtc,
    string? SatDigitalSeal,
    string? QrCodeData,
    string? PacErrorMessage,
    int StampingAttempts,
    string? CancellationReasonSat,
    string? CancellationReplacementUuid,
    DateTime? CancelledAtUtc,
    string? CancelledByUser,
    string? CancellationAcknowledgementSha256,
    string? Notes,
    DateTime CreatedAtUtc,
    List<CartaPorteLocationDetailDto> Locations,
    List<CartaPorteHighwayStretchDto> HighwayStretches,
    List<CartaPorteGoodItemDto> Goods
);

public record CartaPorteLocationDetailDto(
    int Id,
    int CartaPorteComprobanteId,
    CartaPorteLocationType LocationType,
    int SequenceNumber,
    string LocationIdSat,
    string LocationName,
    string RfcRemitenteDestinatario,
    string NombreRemitenteDestinatario,
    DateTime ScheduledDateUtc,
    string PostalCode,
    string State,
    string City,
    string? Municipality,
    string? Colony,
    string StreetAddress,
    decimal DistanceKmFromPrevious,
    decimal? Latitude,
    decimal? Longitude
);

public record CartaPorteHighwayStretchDto(
    int Id,
    int CartaPorteComprobanteId,
    int StretchOrder,
    string OriginLocationName,
    string DestinationLocationName,
    decimal DistanceKm,
    bool IsFederalJurisdiction,
    string? HighwayCode,
    int EstimatedTravelTimeMinutes,
    bool IsHazardousMaterialRoute,
    bool IsCriticalSecurityRoute,
    bool HasTollBooths,
    int TollsCount,
    decimal ExpectedTollCostMxn
);

public record CartaPorteGoodItemDto(
    int Id,
    int CartaPorteComprobanteId,
    string SatProductServiceCode,
    string Description,
    decimal Quantity,
    string SatUnitCode,
    string UnitOfMeasure,
    decimal WeightKg,
    decimal VolumeM3,
    string PackagingTypeSat,
    bool IsHazardousMaterial,
    string? HazMatCode,
    string? HazMatPackagingGroup,
    decimal EstimatedValueMxn,
    string? CustomsPedimentoNumber,
    string? SectorCofepris,
    string OriginLocationIdSat,
    string DestinationLocationIdSat
);

public record CartaPorteCancellationLogDto(
    int Id,
    int CompanyId,
    int CartaPorteComprobanteId,
    string Folio,
    string Uuid,
    string CancellationReasonCode,
    string? ReplacementUuid,
    string RequestedByUser,
    DateTime RequestedAtUtc,
    string SatAcknowledgementHash,
    string Status,
    string? Notes
);

public record CreateCartaPorteComprobanteDto(
    int CompanyId,
    string TipoComprobante,
    int? AssignmentOrderId,
    string? AssignmentOrderFolio,
    int CustomerId,
    string CustomerRfc,
    string CustomerLegalName,
    string OriginLocationCode,
    string OriginLocationName,
    string DestinationLocationCode,
    string DestinationLocationName,
    decimal TotalDistanceKm,
    decimal TotalWeightKg,
    decimal TotalGrossVehicleWeightKg,
    bool IsInternationalTransport,
    string? CustomsRegimeSat,
    bool HasReverseLogistics,
    int TractorUnitId,
    string TractorUnitCode,
    string TractorLicensePlate,
    string SctPermitNumber,
    string SctPermitType,
    string VehicleConfigurationSat,
    int? Trailer1Id,
    string? Trailer1Code,
    string? Trailer1LicensePlate,
    string? Trailer1SubtypeSat,
    int? Trailer2Id,
    string? Trailer2Code,
    string? Trailer2LicensePlate,
    string? Trailer2SubtypeSat,
    int DriverEmployeeId,
    string DriverFullName,
    string DriverRfc,
    string DriverFederalLicense,
    string CivilLiabilityInsurer,
    string CivilLiabilityPolicyNumber,
    string? EnvironmentalInsurer,
    string? EnvironmentalPolicyNumber,
    string? CargoInsurer,
    string? CargoPolicyNumber,
    decimal Subtotal,
    string? Currency,
    string? Notes,
    string CreatedByUser
);

public record UpdateCartaPorteStatusDto(
    int Id,
    CartaPorte31Status NewStatus,
    string? Notes,
    string UpdatedByUser
);

public record AddCartaPorteLocationDto(
    int CartaPorteComprobanteId,
    CartaPorteLocationType LocationType,
    int SequenceNumber,
    string LocationIdSat,
    string LocationName,
    string RfcRemitenteDestinatario,
    string NombreRemitenteDestinatario,
    DateTime ScheduledDateUtc,
    string PostalCode,
    string State,
    string City,
    string? Municipality,
    string? Colony,
    string StreetAddress,
    decimal DistanceKmFromPrevious,
    decimal? Latitude,
    decimal? Longitude
);

public record AddCartaPorteStretchDto(
    int CartaPorteComprobanteId,
    int StretchOrder,
    string OriginLocationName,
    string DestinationLocationName,
    decimal DistanceKm,
    bool IsFederalJurisdiction,
    string? HighwayCode,
    int EstimatedTravelTimeMinutes,
    bool IsHazardousMaterialRoute,
    bool IsCriticalSecurityRoute,
    bool HasTollBooths,
    int TollsCount,
    decimal ExpectedTollCostMxn
);

public record AddCartaPorteGoodItemDto(
    int CartaPorteComprobanteId,
    string SatProductServiceCode,
    string Description,
    decimal Quantity,
    string SatUnitCode,
    string UnitOfMeasure,
    decimal WeightKg,
    decimal VolumeM3,
    string PackagingTypeSat,
    bool IsHazardousMaterial,
    string? HazMatCode,
    string? HazMatPackagingGroup,
    decimal EstimatedValueMxn,
    string? CustomsPedimentoNumber,
    string? SectorCofepris,
    string OriginLocationIdSat,
    string DestinationLocationIdSat
);

public record StampCartaPorte31Dto(
    int Id,
    string PacUsernameOrApiKey,
    string StampedByUser
);

public record CancelCartaPorte31Dto(
    int Id,
    string CancellationReasonCode, 
    string? ReplacementUuid,
    string CancelledByUser,
    string? Notes
);

public record ReorderCartaPorteStretchesDto(
    int CartaPorteComprobanteId,
    List<int> StretchIdsInOrder
);

public record CartaPorteSummaryDto(
    int TotalComprobantes,
    int BorradorCount,
    int ValidadoListoTimbrarCount,
    int TimbradoSatCount,
    int ErrorTimbradoCount,
    int CanceladoCount,
    decimal TotalDistanciaRecorridaKm,
    decimal TotalMontoFacturadoMxn
);
