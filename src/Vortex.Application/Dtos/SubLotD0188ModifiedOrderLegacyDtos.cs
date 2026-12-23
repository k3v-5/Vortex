using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcPedidoModificado.aspx (L415) ───
public record ModifiedShippingOrderDetailLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    int CustomerId,
    string CustomerName,
    int? CommercialAgreementId,
    string AgreementFolio,
    string OriginLocationName,
    string DestinationLocationName,
    int? RouteId,
    string RouteDescription,
    DateTime ScheduledLoadingDate,
    DateTime ScheduledDeliveryDate,
    decimal TotalWeightKg,
    decimal TotalVolumeM3,
    decimal TotalDeclaredValue,
    string Currency,
    string CargoClassification,
    bool IsFullLoad,
    int PalletCount,
    int BoxCount,
    string BookingReference,
    string ContainerNumber,
    string SealNumbers,
    string ClientInternalFolio,
    string PurchaseOrderNumber,
    string SpecialTransportConditions,
    decimal FreightRateAmount,
    decimal ManeuversAmount,
    decimal OtherChargesAmount,
    decimal FreightRateUsd,
    decimal ManeuversUsd,
    decimal OtherChargesUsd,
    bool RequiresUsaCommercialInvoice,
    string? UsaCommercialInvoiceFolio,
    string Status,
    bool IsLockedInAssignments,
    string BusinessUnitCode,
    string TripType,
    string ContainerSizeCode,
    string WeightUnitCode,
    string MeasureUnitCode,
    string OriginFacilityCode,
    string DestinationFacilityCode,
    string TransportMode,
    bool RequiresAppointment,
    string ModificationNotes,
    IReadOnlyList<ModifiedOrderCargoProductLegacyDto> CargoProducts,
    IReadOnlyList<ModifiedOrderRequiredEquipmentLegacyDto> RequiredEquipments,
    IReadOnlyList<ModifiedOrderAttachmentLegacyDto> Attachments
);

public record SaveModifiedShippingOrderLegacyRequest(
    int? Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    int? CommercialAgreementId,
    string? AgreementFolio,
    string OriginLocationName,
    string DestinationLocationName,
    int? RouteId,
    string? RouteDescription,
    DateTime ScheduledLoadingDate,
    DateTime ScheduledDeliveryDate,
    decimal TotalWeightKg,
    decimal TotalVolumeM3,
    decimal TotalDeclaredValue,
    string? Currency,
    string? CargoClassification,
    bool IsFullLoad,
    int PalletCount,
    int BoxCount,
    string? BookingReference,
    string? ContainerNumber,
    string? SealNumbers,
    string? ClientInternalFolio,
    string? PurchaseOrderNumber,
    string? SpecialTransportConditions,
    decimal FreightRateAmount,
    decimal ManeuversAmount,
    decimal OtherChargesAmount,
    decimal FreightRateUsd,
    decimal ManeuversUsd,
    decimal OtherChargesUsd,
    bool RequiresUsaCommercialInvoice,
    string? UsaCommercialInvoiceFolio,
    string? BusinessUnitCode,
    string? TripType,
    string? ContainerSizeCode,
    string? WeightUnitCode,
    string? MeasureUnitCode,
    string? OriginFacilityCode,
    string? DestinationFacilityCode,
    string? TransportMode,
    bool RequiresAppointment,
    string? ModificationNotes,
    string? User = null
);

public record ModifiedOrderCargoProductLegacyDto(
    int Id,
    int ShippingOrderId,
    string ProductName,
    decimal Quantity,
    string UnitOfMeasure,
    decimal WeightKg,
    decimal DeclaredValue,
    string SatProductServiceCode,
    string SatUnitCode,
    bool IsHazardousMaterial,
    string? HazardousMaterialCode
);

public record AddModifiedOrderCargoProductLegacyRequest(
    int ShippingOrderId,
    string ProductName,
    decimal Quantity,
    string UnitOfMeasure,
    decimal WeightKg,
    decimal DeclaredValue,
    string SatProductServiceCode,
    string? SatPackagingCode = null,
    string? SatUnitCode = null,
    bool IsHazardousMaterial = false,
    string? HazardousMaterialCode = null
);

public record ModifiedOrderRequiredEquipmentLegacyDto(
    int Id,
    int ShippingOrderId,
    string EquipmentTypeCode,
    string EquipmentDescription,
    int Quantity,
    bool RequiresTemperatureControl,
    decimal? TemperatureMinCelsius,
    decimal? TemperatureMaxCelsius,
    string Notes
);

public record SaveModifiedOrderRequiredEquipmentLegacyRequest(
    int? Id,
    int ShippingOrderId,
    string EquipmentTypeCode,
    string EquipmentDescription,
    int Quantity,
    bool RequiresTemperatureControl,
    decimal? TemperatureMinCelsius,
    decimal? TemperatureMaxCelsius,
    string? Notes = null
);

public record ModifiedOrderAttachmentLegacyDto(
    int Id,
    int ShippingOrderId,
    string DocumentCategory,
    string OriginalFileName,
    string StoragePath,
    string? Description,
    DateTime CreatedAtUtc
);

public record AddModifiedOrderAttachmentLegacyRequest(
    int ShippingOrderId,
    string DocumentCategory,
    string OriginalFileName,
    string StoragePath,
    long FileSizeBytes = 0,
    string? ContentType = null,
    string? Description = null
);
