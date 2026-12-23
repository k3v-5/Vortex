using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L474: abcSolicitudAlmacen.aspx
public record WarehouseSupplyRequestDetailLegacyDto(
    int Id,
    int CompanyId,
    int SupplyRequestId,
    int? PartItemId,
    string PartNumber,
    string PartDescription,
    int? WarehouseId,
    int? PurchaseOrderId,
    int? UnitOfMeasureId,
    int? KitId,
    decimal Quantity,
    decimal DispatchedQuantity,
    string PersonalDescription,
    string Comments,
    string Observations,
    string DetailStatus,
    string RecoveryStatus,
    DateTime? AuthorizedAtUtc,
    string? AuthorizedBy);

public record WarehouseSupplyRequestLegacyDto(
    int Id,
    int CompanyId,
    int? WarehouseRequisitionId,
    int? MaintenanceOrderDetailId,
    int RequesterId,
    string DestinationType,
    int DestinationId,
    string DestinationName,
    DateTime RequestDateUtc,
    DateTime RequiredDateUtc,
    string Currency,
    int? EmployeeId,
    int? AppointmentConfirmationId,
    string RequestStatus,
    string Observations,
    DateTime CreatedAtUtc,
    IReadOnlyList<WarehouseSupplyRequestDetailLegacyDto> Details);

public record SaveWarehouseSupplyRequestLegacyRequest(
    int Id,
    int CompanyId,
    int? WarehouseRequisitionId,
    int? MaintenanceOrderDetailId,
    int RequesterId,
    string? DestinationType,
    int DestinationId,
    string? DestinationName,
    DateTime? RequestDateUtc,
    DateTime? RequiredDateUtc,
    string Currency,
    int? EmployeeId,
    int? AppointmentConfirmationId,
    string? Observations,
    string? User);

public record SaveWarehouseSupplyRequestLegacyResultDto(
    int Id,
    string Message,
    WarehouseSupplyRequestLegacyDto Request);

public record AddWarehouseSupplyRequestDetailLegacyRequest(
    int CompanyId,
    int SupplyRequestId,
    int? PartItemId,
    bool IsWithoutArticle,
    int? WarehouseId,
    int? UnitOfMeasureId,
    int? KitId,
    decimal Quantity,
    string? PersonalDescription,
    string? Comments,
    string? Observations,
    string? User);

public record AddWarehouseSupplyRequestDetailLegacyResultDto(
    int DetailId,
    string Message,
    WarehouseSupplyRequestDetailLegacyDto Detail);

public record CancelWarehouseSupplyRequestDetailRequest(
    int CompanyId,
    string? CancellationComments,
    string? User);

// L475: abcsolicitudbaja.aspx
public record EmployeeSeparationRequestLegacyDto(
    int Id,
    int CompanyId,
    int? EmployeeTerminationRequestId,
    int RequesterEmployeeId,
    string RequesterEmployeeName,
    int TargetEmployeeId,
    string TargetEmployeeName,
    string Observations,
    string RequestStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    DateTime CreatedAtUtc);

public record SaveEmployeeSeparationRequestLegacyRequest(
    int Id,
    int CompanyId,
    int? EmployeeTerminationRequestId,
    int RequesterEmployeeId,
    string? RequesterEmployeeName,
    int TargetEmployeeId,
    string? TargetEmployeeName,
    string Observations,
    string? User);

public record SaveEmployeeSeparationRequestLegacyResultDto(
    int Id,
    string Message,
    EmployeeSeparationRequestLegacyDto Request);
