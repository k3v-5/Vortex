using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record CustomerFreightOrderDto(
    int Id,
    int CompanyId,
    string Folio,
    string BookingReference,
    int CustomerId,
    string CustomerName,
    string CustomerPurchaseOrder,
    string CommercialAgreementCode,
    string CommercialAgreementName,
    FreightOrderStatus Status,
    FreightCargoType CargoType,
    DateTime OrderDateUtc,
    DateTime ScheduledLoadingDateUtc,
    DateTime EstimatedDeliveryDateUtc,
    DateTime? ActualDeliveryDateUtc,
    string OriginLocationName,
    string OriginAddress,
    string DestinationLocationName,
    string DestinationAddress,
    decimal TotalWeightKg,
    int TotalPieces,
    decimal EstimatedKm,
    bool IsFullTrip,
    string ContainerNumber,
    string ContainerType,
    decimal FreightRateAmount,
    decimal VatPercentage,
    decimal VatAmount,
    decimal VatRetentionPercentage,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    string Currency,
    int? AssignmentOrderId,
    string AssignmentOrderFolio,
    string AssignedTractorCode,
    string AssignedTrailerCode,
    string AssignedDriverFullName,
    string InvoiceUuid,
    string InvoiceFolio,
    DateTime? InvoiceDateUtc,
    int? OriginalClonedOrderId,
    string CloningToken,
    string Notes,
    string ConfirmationDigitalSealSha256,
    List<FreightOrderItemProductDto> Products,
    List<FreightOrderCommercialChargeDto> Charges,
    List<FreightOrderAttachmentDto> Attachments
);

public record FreightOrderItemProductDto(
    int Id,
    int FreightOrderId,
    string SatProductServiceCode,
    string Description,
    decimal Quantity,
    string UnitOfMeasure,
    string SatUnitCode,
    decimal WeightKg,
    decimal VolumeM3,
    FreightOrderPackagingType PackagingType,
    string SatPackagingCode,
    bool IsHazardousMaterial,
    string HazMatCode,
    string CustomsPedimentoNumber,
    decimal EstimatedValueMxn,
    string Notes
);

public record FreightOrderCommercialChargeDto(
    int Id,
    int FreightOrderId,
    string ConceptCode,
    string ConceptDescription,
    decimal Subtotal,
    decimal VatPercentage,
    decimal VatAmount,
    decimal VatRetentionPercentage,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    string Currency,
    bool BillableToCustomer,
    bool IsInvoiced,
    string InvoiceUuid
);

public record FreightOrderAttachmentDto(
    int Id,
    int FreightOrderId,
    string DocumentTypeName,
    string FileName,
    string FileExtension,
    long FileSizeBytes,
    string StorageUrl,
    string MimeType,
    string UploadedByUser,
    string HashSha256,
    DateTime CreatedAtUtc
);

public record FreightOrderCloningLogDto(
    int Id,
    int CompanyId,
    int SourceFreightOrderId,
    string SourceFolio,
    int TargetFreightOrderId,
    string TargetFolio,
    string ClonedByUser,
    DateTime ClonedAtUtc,
    DateTime TargetScheduledLoadingDateUtc,
    string Status,
    string Notes
);

public record CreateFreightOrderDto(
    int CompanyId,
    string? BookingReference,
    int CustomerId,
    string CustomerName,
    string? CustomerPurchaseOrder,
    string? CommercialAgreementCode,
    string? CommercialAgreementName,
    FreightCargoType CargoType,
    DateTime ScheduledLoadingDateUtc,
    DateTime EstimatedDeliveryDateUtc,
    string OriginLocationName,
    string? OriginAddress,
    string DestinationLocationName,
    string? DestinationAddress,
    decimal TotalWeightKg,
    int TotalPieces,
    decimal EstimatedKm,
    bool IsFullTrip,
    string? ContainerNumber,
    string? ContainerType,
    decimal FreightRateAmount,
    string? Currency,
    string? Notes
);

public record UpdateFreightOrderStatusDto(
    int Id,
    FreightOrderStatus NewStatus,
    string? Notes,
    string? OperatorOrSupervisorUser
);

public record AssignFreightOrderToDispatchDto(
    int Id,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string AssignedTractorCode,
    string? AssignedTrailerCode,
    string AssignedDriverFullName
);

public record MarkFreightOrderDeliveredDto(
    int Id,
    DateTime DeliveryDateUtc,
    string ReceivedByPerson,
    string? Notes
);

public record InvoiceFreightOrderDto(
    int Id,
    string InvoiceUuid,
    string InvoiceFolio,
    DateTime InvoiceDateUtc
);

public record AddFreightOrderProductDto(
    int FreightOrderId,
    string SatProductServiceCode,
    string Description,
    decimal Quantity,
    string UnitOfMeasure,
    string SatUnitCode,
    decimal WeightKg,
    decimal VolumeM3,
    FreightOrderPackagingType PackagingType,
    string SatPackagingCode,
    bool IsHazardousMaterial,
    string? HazMatCode,
    string? CustomsPedimentoNumber,
    decimal EstimatedValueMxn,
    string? Notes
);

public record AddFreightOrderChargeDto(
    int FreightOrderId,
    string ConceptCode,
    string ConceptDescription,
    decimal Subtotal,
    decimal VatPercentage,
    decimal VatRetentionPercentage,
    string? Currency,
    bool BillableToCustomer
);

public record AddFreightOrderAttachmentDto(
    int FreightOrderId,
    string DocumentTypeName,
    string FileName,
    string FileExtension,
    long FileSizeBytes,
    string StorageUrl,
    string MimeType,
    string UploadedByUser
);

public record CloneFreightOrderDto(
    int SourceFreightOrderId,
    DateTime TargetScheduledLoadingDateUtc,
    DateTime TargetEstimatedDeliveryDateUtc,
    string ClonedByUser,
    string? CustomerPurchaseOrder,
    string? Notes
);

public record FreightOrderSummaryDto(
    int TotalOrders,
    int DraftOrders,
    int PendingAssignmentOrders,
    int AssignedInDispatchOrders,
    int InTransitOrders,
    int DeliveredPendingInvoicingOrders,
    int InvoicedOrders,
    decimal TotalWeightInTransitKg,
    decimal TotalPendingInvoicingAmountMxn
);
