using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record OrderNewChargeAuthItemDto(
    int ChargeId,
    int FreightOrderId,
    string OrderFolio,
    string ConceptCode,
    string ConceptDescription,
    decimal Subtotal,
    decimal VatPercentage,
    decimal VatAmount,
    decimal TotalAmount,
    string Currency,
    bool BillableToCustomer,
    bool IsInvoiced);

public record OrderNewChargeAuthGridResponseDto(
    int TotalCount,
    decimal TotalAmountSum,
    IReadOnlyList<OrderNewChargeAuthItemDto> Items);

public record SubmitOrderNewChargeAuthWave04Request(
    int FreightOrderId,
    string ConceptCode,
    string ConceptDescription,
    decimal Subtotal,
    decimal VatPercentage,
    string Currency = "MXN",
    bool BillableToCustomer = true,
    string? Notes = null);

public record OrderNewChargeAuthResultDto(
    int ChargeId,
    int FreightOrderId,
    decimal Subtotal,
    decimal VatAmount,
    decimal TotalAmount,
    string Message);

public record UploadLoadPlanRowWave04Item(
    string AgreementCode,
    int ClientId,
    string ClientName,
    string OriginName,
    string DestinationName,
    string TrailerCode,
    string UnitCode,
    DateTime LoadAppointmentUtc,
    DateTime UnloadAppointmentUtc,
    string BookingRef,
    string PurchaseOrderRef);

public record UploadLoadPlanWave04Request(
    IReadOnlyList<UploadLoadPlanRowWave04Item> Rows);

public record LoadPlanUploadResultWave04Dto(
    string BatchToken,
    int InsertedCount,
    IReadOnlyList<string> MissingAgreements,
    IReadOnlyList<string> MissingOrigins,
    IReadOnlyList<string> MissingDestinations,
    string Message);

public record RouteSegmentCatalogRowWave04Dto(
    int Id,
    int BitacoraId,
    string TripReference,
    int SegmentOrder,
    string SegmentName,
    string MovementType,
    decimal Kms,
    bool IsCriticalRoute,
    int? FoundRouteId,
    decimal LoadedDriverPayKms,
    decimal EmptyDriverPayKms);

public record RouteSegmentsBrowserWave04ResponseDto(
    int TotalCount,
    decimal TotalKms,
    IReadOnlyList<RouteSegmentCatalogRowWave04Dto> Items);

public record AssignmentRouteSegmentWave04Dto(
    int Id,
    int SegmentOrder,
    string SegmentName,
    string MovementType,
    decimal Kms,
    bool IsCriticalRoute,
    decimal LoadedDriverPayKms,
    decimal EmptyDriverPayKms);

public record AssignmentRouteTollWave04Dto(
    int Id,
    string SegmentName,
    string TollBoothName,
    decimal Amount,
    bool HasAgreement);

public record AssignmentRouteOverviewWave04Dto(
    int BitacoraId,
    string? OrderFolio,
    decimal FreightRateAmount,
    decimal TotalAmount,
    IReadOnlyList<AssignmentRouteSegmentWave04Dto> Segments,
    IReadOnlyList<AssignmentRouteTollWave04Dto> Tolls);

public record AddAssignmentRouteSegmentWave04Request(
    int BitacoraId,
    string TripReference,
    int SegmentOrder,
    string SegmentName,
    string MovementType,
    decimal Kms,
    bool IsCriticalRoute,
    decimal LoadedDriverPayKms,
    decimal EmptyDriverPayKms);

public record UpdateAssignmentTariffWave04Request(
    int FreightOrderId,
    decimal FreightRateAmount);

public record AssignmentRouteActionResultWave04Dto(
    bool Success,
    string Message,
    int AffectedId);
