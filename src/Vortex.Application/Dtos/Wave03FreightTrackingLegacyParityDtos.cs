using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record OrderTrackingItemWave03Dto(
    int OrderId,
    string Folio,
    string CustomerName,
    string OriginLocationName,
    string DestinationLocationName,
    DateTime OrderDateUtc,
    DateTime ScheduledLoadingDateUtc,
    DateTime EstimatedDeliveryDateUtc,
    string AssignmentOrderFolio,
    decimal TotalAmount,
    string Status);

public sealed record OrdersTrackingReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<OrderTrackingItemWave03Dto> Items);

public sealed record TripTrackingV2ItemWave03Dto(
    int OrderId,
    string Folio,
    string CustomerName,
    string OriginLocationName,
    string DestinationLocationName,
    string ContainerNumber,
    string ContainerType,
    string Notes,
    string AssignmentOrderFolio,
    string AssignedTractorCode,
    string AssignedDriverFullName,
    string Status);

public sealed record TripTrackingV2ReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<TripTrackingV2ItemWave03Dto> Items);

public sealed record UpdateTripTrackingLogisticsWave03Request(
    string? ContainerNumber = null,
    string? ContainerType = null,
    string? SealsOrYardNotes = null,
    string? Status = null,
    string? PerformedBy = null);

public sealed record UpdateTripTrackingLogisticsWave03Response(
    int OrderId,
    string Folio,
    string ContainerNumber,
    string Message);
