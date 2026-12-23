using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record InternationalDispatchSummaryDto(
    int TotalActiveCrossings,
    int PendingCustomsInspectionCount,
    int CompletedTodayCount,
    int DryRunsCount,
    int PendingVouchersCount,
    decimal TotalVouchersAmountMonth,
    int PendingReconciliationsCount
);

public record TransferCustomsCrossingDto(
    int Id,
    int CompanyId,
    string Folio,
    int? AssignmentOrderId,
    int? CustomerId,
    string CustomerName,
    bool IsCompanyOwnedVehicle,
    int? TractorUnitId,
    string TractorUnitCode,
    int? Trailer1Id,
    string Trailer1Code,
    int? Trailer2Id,
    string Trailer2Code,
    int? TransferDriverId,
    string TransferDriverFullName,
    string DriverGafeteUnico,
    string DriverFastCardId,
    int? ThirdPartyCarrierId,
    string ThirdPartyCarrierName,
    TransferCrossingType CrossingType,
    string CrossingTypeName,
    string CustomsBridgeName,
    string CustomsPortCode,
    string OriginLocation,
    string DestinationLocation,
    string DodaQrBarcode,
    string MexicanCustomsPedimentoNumber,
    string UsCustomsEntryNumber,
    string SecuritySealNumber,
    decimal CrossingCost,
    string Currency,
    DateTime ScheduledCrossingDateUtc,
    DateTime? ActualDepartureUtc,
    DateTime? ActualBridgeCrossingUtc,
    DateTime? ActualDeliveryUtc,
    TransferCrossingStatus Status,
    string StatusName,
    bool IsDryRunMovement,
    string? DryRunReason,
    SatCustomsInspectionResult SatInspectionResult,
    string SatInspectionResultName,
    CbpInspectionStatus CbpInspectionStatus,
    string CbpInspectionStatusName,
    string? Notes,
    string? DigitalSignatureHash,
    DateTime CreatedAtUtc,
    List<TransferCustomsCrossingCheckpointDto> Checkpoints
);

public record CreateTransferCrossingDto(
    int CompanyId,
    int? AssignmentOrderId,
    int? CustomerId,
    string? CustomerName,
    bool IsCompanyOwnedVehicle,
    int? TractorUnitId,
    string? TractorUnitCode,
    int? Trailer1Id,
    string? Trailer1Code,
    int? Trailer2Id,
    string? Trailer2Code,
    int? TransferDriverId,
    string? TransferDriverFullName,
    string? DriverGafeteUnico,
    string? DriverFastCardId,
    int? ThirdPartyCarrierId,
    string? ThirdPartyCarrierName,
    TransferCrossingType CrossingType,
    string CustomsBridgeName,
    string? CustomsPortCode,
    string? OriginLocation,
    string? DestinationLocation,
    string? DodaQrBarcode,
    string? MexicanCustomsPedimentoNumber,
    string? UsCustomsEntryNumber,
    string? SecuritySealNumber,
    decimal CrossingCost,
    string Currency,
    DateTime ScheduledCrossingDateUtc,
    string? Notes
);

public record UpdateTransferCrossingStatusDto(
    int Id,
    TransferCrossingStatus NewStatus,
    SatCustomsInspectionResult SatResult,
    CbpInspectionStatus CbpStatus,
    bool IsDryRun,
    string? DryRunReason,
    string? CheckpointStage,
    string? LocationName,
    int BridgeWaitTimeMinutes,
    string? Observations,
    string ReportedByUser
);

public record TransferCustomsCrossingCheckpointDto(
    int Id,
    int CompanyId,
    int TransferCrossingId,
    string CheckpointStage,
    DateTime TimestampUtc,
    string LocationName,
    decimal? Latitude,
    decimal? Longitude,
    int BridgeWaitTimeMinutes,
    SatCustomsInspectionResult SatResult,
    string SatResultName,
    CbpInspectionStatus CbpResult,
    string CbpResultName,
    string Observations,
    string ReportedByUser,
    DateTime CreatedAtUtc
);

public record AddTransferCheckpointDto(
    int TransferCrossingId,
    string CheckpointStage,
    string LocationName,
    decimal? Latitude,
    decimal? Longitude,
    int BridgeWaitTimeMinutes,
    SatCustomsInspectionResult SatResult,
    CbpInspectionStatus CbpResult,
    string Observations,
    string ReportedByUser
);

public record BridgeCrossingTariffDto(
    int Id,
    int CompanyId,
    int? ThirdPartyCarrierId,
    string ThirdPartyCarrierName,
    string CustomsBridgeName,
    ManeuverServiceType ServiceType,
    string ServiceTypeName,
    decimal BaseAmount,
    decimal VatPercentage,
    decimal VatAmount,
    decimal VatRetentionPercentage,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    string Currency,
    bool BillableToCustomer,
    bool IsActive,
    string? Notes
);

public record CreateBridgeCrossingTariffDto(
    int CompanyId,
    int? ThirdPartyCarrierId,
    string ThirdPartyCarrierName,
    string CustomsBridgeName,
    ManeuverServiceType ServiceType,
    decimal BaseAmount,
    decimal VatPercentage,
    decimal VatRetentionPercentage,
    string Currency,
    bool BillableToCustomer,
    string? Notes
);

public record CustomsManeuverVoucherDto(
    int Id,
    int CompanyId,
    string Folio,
    int? ProviderId,
    string ProviderName,
    int? AssignmentOrderId,
    int? TransferCrossingId,
    int? TractorUnitId,
    string TractorUnitCode,
    int? OperatorId,
    string OperatorFullName,
    ManeuverServiceType ServiceType,
    string ServiceTypeName,
    DateTime IssueDateUtc,
    decimal Subtotal,
    decimal VatPercentage,
    decimal VatAmount,
    decimal VatRetentionPercentage,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    string Currency,
    ManeuverVoucherStatus Status,
    string StatusName,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? CancellationReason,
    string? CancelledBy,
    DateTime? CancelledAtUtc,
    string QrCodePayload,
    string? DigitalSignatureHash,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateCustomsManeuverVoucherDto(
    int CompanyId,
    int? ProviderId,
    string ProviderName,
    int? AssignmentOrderId,
    int? TransferCrossingId,
    int? TractorUnitId,
    string TractorUnitCode,
    int? OperatorId,
    string OperatorFullName,
    ManeuverServiceType ServiceType,
    DateTime IssueDateUtc,
    decimal Subtotal,
    decimal VatPercentage,
    decimal VatRetentionPercentage,
    string Currency,
    string? Notes,
    string IssuedByUser
);

public record AuthorizeManeuverVoucherDto(
    int VoucherId,
    string AuthorizedBy
);

public record CancelManeuverVoucherDto(
    int VoucherId,
    string Reason,
    string CancelledBy
);

public record ManeuverVoucherReconciliationDto(
    int Id,
    int CompanyId,
    string Folio,
    int ProviderId,
    string ProviderName,
    string ProviderRfc,
    string InvoiceUuid,
    string InvoiceFolio,
    DateTime InvoiceDateUtc,
    decimal InvoiceTotalAmount,
    int ManeuverVoucherId,
    string ManeuverVoucherFolio,
    decimal VoucherTotalAmount,
    decimal DiscrepancyAmount,
    VoucherReconciliationStatus Status,
    string StatusName,
    DateTime ReconciliationDateUtc,
    string ReconciledBy,
    string? CxPPaymentReference,
    string? Notes,
    string? DigitalSignatureHash,
    DateTime CreatedAtUtc
);

public record CreateManeuverVoucherReconciliationDto(
    int CompanyId,
    int ProviderId,
    string ProviderName,
    string ProviderRfc,
    string InvoiceUuid,
    string InvoiceFolio,
    DateTime InvoiceDateUtc,
    decimal InvoiceTotalAmount,
    int ManeuverVoucherId,
    string ReconciledBy,
    string? CxPPaymentReference,
    string? Notes
);
