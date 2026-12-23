using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record CartaPorteCargoItemDto(
    int Id,
    int CartaPorteDocumentId,
    string SatProductServiceCode,
    string? StccCode,
    string Description,
    decimal Quantity,
    string SatUnitCode,
    string UnitMeasurementDescription,
    decimal WeightInKg,
    bool IsHazardousMaterial,
    string? HazardousMaterialKey,
    string? PackagingTypeKey,
    string? CustomsTariffFraction,
    string? ForeignTradeUuid,
    string Currency,
    decimal EstimatedCommercialValue,
    string? DimensionsDimensionsCm,
    string? LogisticsBatchNumber
);

public record CartaPorteLocationStopDto(
    int Id,
    int CartaPorteDocumentId,
    string LocationType,
    int SequenceOrder,
    string LocationIdSat,
    string SenderReceiverRfc,
    string SenderReceiverName,
    DateTime EstimatedDepartureArrivalUtc,
    decimal DistanceCoveredKm,
    string StreetAddress,
    string ExteriorNumber,
    string NeighborhoodColonia,
    string PostalCode,
    string MunicipalityCity,
    string StateCodeSat,
    string CountryCodeSat
);

public record CustomerCorporateAddendaDto(
    int Id,
    int CartaPorteDocumentId,
    int CompanyId,
    CorporateAddendaType AddendaType,
    string CustomerIdentifier,
    string VendorNumber,
    string PurchaseOrderNumber,
    string DeliveryRemisionNumber,
    string DistributionCenterCedis,
    string DestinationStoreCode,
    string RawAddendaXml,
    bool IsValidatedAgainstSchema,
    string ValidationMessage,
    DateTime CreatedAtUtc
);

public record CorporateAddendaLayoutConfigDto(
    int Id,
    int CompanyId,
    string CustomerRfc,
    string CustomerName,
    CorporateAddendaType AddendaType,
    string XmlSchemaNamespace,
    string DefaultVendorCode,
    bool RequiresPurchaseOrderValidation,
    bool RequiresCedisValidation,
    string CustomFieldsJsonMapping,
    bool IsActive
);

public record CartaPorteDocumentDto(
    int Id,
    int CompanyId,
    int? AssignmentOrderId,
    string Series,
    string Folio,
    CartaPorteCfdiType CfdiType,
    string VersionCpp,
    string IdCCP,
    DateTime IssuedAtUtc,
    DateTime? StampedAtUtc,
    string SatUuid,
    string PacProvider,
    string SatCertificateNumber,
    string DigitalSeal,
    string OriginalChain,
    bool IsInternationalTransport,
    string? CustomsPortCode,
    decimal TotalDistanceCoveredKm,
    decimal GrossWeightTotalKg,
    int TotalCargoItemsCount,
    string VehicleConfigurationCode,
    string VehicleLicensePlate,
    string TrailerLicensePlate,
    string DriverFullName,
    string DriverRfc,
    string DriverLicenseNumber,
    CartaPorteStatus Status,
    string? CancellationReasonCode,
    string? ReplacementUuid,
    DateTime? CancelledAtUtc,
    string? CancellationUser,
    string CustomerBusinessName,
    string CustomerRfc,
    decimal TotalFreightAmount,
    decimal TotalVatAmount,
    decimal TotalRetentionAmount,
    string Notes,
    IReadOnlyList<CartaPorteCargoItemDto> CargoItems,
    IReadOnlyList<CartaPorteLocationStopDto> LocationStops,
    CustomerCorporateAddendaDto? CorporateAddenda
);

public record ThirdPartyCartaPorteValidationDto(
    int Id,
    int CompanyId,
    int? ThirdPartyCarrierId,
    string ProviderRfc,
    string ProviderBusinessName,
    string SatUuid,
    string IdCCP,
    DateTime StampedDate,
    decimal SubtotalFreight,
    decimal VatTransferred16,
    decimal VatRetained4,
    decimal TotalAmount,
    bool HasValidCartaPorteComplement,
    bool IsRetention4PercentCompliant,
    string SatStatus,
    string ValidationSummary,
    bool IsApprovedForPayment,
    DateTime? ApprovedAtUtc,
    string? ApprovedBy
);

public record CreateCartaPorteDocumentDto(
    int CompanyId,
    int? AssignmentOrderId,
    string Series,
    string Folio,
    CartaPorteCfdiType CfdiType,
    bool IsInternationalTransport,
    string? CustomsPortCode,
    decimal TotalDistanceCoveredKm,
    string VehicleConfigurationCode,
    string VehicleLicensePlate,
    string TrailerLicensePlate,
    string DriverFullName,
    string DriverRfc,
    string DriverLicenseNumber,
    string CustomerBusinessName,
    string CustomerRfc,
    decimal TotalFreightAmount,
    string Notes
);

public record AddCargoItemDto(
    int CartaPorteDocumentId,
    string SatProductServiceCode,
    string? StccCode,
    string Description,
    decimal Quantity,
    string SatUnitCode,
    string UnitMeasurementDescription,
    decimal WeightInKg,
    bool IsHazardousMaterial,
    string? HazardousMaterialKey,
    string? PackagingTypeKey,
    string? CustomsTariffFraction,
    string? ForeignTradeUuid,
    string Currency,
    decimal EstimatedCommercialValue,
    string? DimensionsDimensionsCm,
    string? LogisticsBatchNumber
);

public record AddLocationStopDto(
    int CartaPorteDocumentId,
    string LocationType,
    int SequenceOrder,
    string LocationIdSat,
    string SenderReceiverRfc,
    string SenderReceiverName,
    DateTime EstimatedDepartureArrivalUtc,
    decimal DistanceCoveredKm,
    string StreetAddress,
    string ExteriorNumber,
    string NeighborhoodColonia,
    string PostalCode,
    string MunicipalityCity,
    string StateCodeSat,
    string CountryCodeSat
);

public record AttachCorporateAddendaDto(
    int CartaPorteDocumentId,
    CorporateAddendaType AddendaType,
    string CustomerIdentifier,
    string VendorNumber,
    string PurchaseOrderNumber,
    string DeliveryRemisionNumber,
    string DistributionCenterCedis,
    string DestinationStoreCode,
    string? CustomXmlPayload
);

public record StampCartaPorteDto(
    int CartaPorteDocumentId,
    string PacProvider
);

public record CancelCartaPorteDto(
    int CartaPorteDocumentId,
    string CancellationReasonCode, 
    string? ReplacementUuid,
    string CancelledBy
);

public record ValidateThirdPartyCartaPorteDto(
    int CompanyId,
    int? ThirdPartyCarrierId,
    string ProviderRfc,
    string ProviderBusinessName,
    string SatUuid,
    string IdCCP,
    DateTime StampedDate,
    decimal SubtotalFreight,
    decimal VatTransferred16,
    decimal VatRetained4
);

public record ApproveThirdPartyCartaPorteDto(
    int ValidationId,
    string ApprovedBy
);

public record MassDownloadRequestDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    CartaPorteStatus? Status,
    CartaPorteCfdiType? CfdiType,
    string? CustomerRfc
);

public record MassDownloadPackageDto(
    string DownloadId,
    int TotalDocumentsFound,
    string ZipArchiveFileName,
    int XmlCount,
    int PdfCount,
    int AcusesSatCount,
    DateTime GeneratedAtUtc,
    string DownloadUrl
);

public record CartaPorteDashboardDto(
    int TotalCartaPorteIssued,
    int TotalCartaPorteStamped,
    int TotalCartaPorteCancelled,
    int TotalCartaPorteDrafts,
    decimal TotalFreightBilled,
    decimal TotalTonnageTransportedKg,
    int TotalHazMatShipments,
    int TotalAddendasInjected,
    int TotalThirdPartyValidated,
    decimal TotalThirdPartyApprovedAmount
);
