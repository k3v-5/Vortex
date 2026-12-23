using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TruncateTripRouteWave12Request(
    int CompanyId,
    int TripLogId,
    string ReasonComment,
    string PerformedBy = "SYSTEM");

public record AssignOperatorToOrderWave12Request(
    int CompanyId,
    int AssignmentOrderId,
    int DriverEmployeeId,
    int UnitId,
    string? Trailer1Number = null,
    bool ValidateContainerSize = false,
    string? ContainerSizeCode = null,
    string PerformedBy = "SYSTEM");

public record YardDispatchOrCancelWave12Request(
    int CompanyId,
    int AssignmentOrderId,
    string YardAction,
    string YardCode,
    string ReasonComment = "",
    string PerformedBy = "SYSTEM");

public record RecordCpDeliveryDateWave12Request(
    int CompanyId,
    int FreightOrderId,
    DateTime? ActualDeliveryDateUtc,
    bool ClearDeliveryDate = false,
    string PerformedBy = "SYSTEM");

public record UpsertOrderCargoOrPickupWave12Request(
    int CompanyId,
    int FreightOrderId,
    int CartaPorteDocumentId,
    string SatProductServiceCode,
    string Description,
    decimal Quantity,
    decimal WeightInKg,
    string? StccOrCofepRisCode = null,
    string? CustomsFraction = null,
    string PerformedBy = "SYSTEM");
