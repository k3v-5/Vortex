using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FuelDiesel.Dtos;

public record SelfConsumptionTankRowWave04Dto(
    int TankId,
    string TankCode,
    string TankName,
    string YardLocationName,
    string FuelType,
    decimal TotalCapacityLiters,
    decimal CurrentVolumeLiters,
    decimal SafetyMinimumLiters,
    string Status);

public record SelfConsumptionTanksBrowserWave04ResponseDto(
    int TotalCount,
    decimal TotalVolumeLiters,
    IReadOnlyList<SelfConsumptionTankRowWave04Dto> Items);

public record UreaWarehouseTransferWave04Request(
    int SourceTankId,
    int DestinationTankId,
    decimal Liters,
    DateTime? TransferDateUtc);

public record UreaWarehouseTransferResultWave04Dto(
    int TransferRecordId,
    string RequestFolio,
    decimal TransferredLiters,
    decimal SourceRemainingLiters,
    decimal DestinationNewLiters,
    string Message);

public record SelfConsumptionFuelTransferRowWave04Dto(
    int Id,
    string RequestFolio,
    int SourceWarehouseId,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    decimal RequestedLiters,
    decimal ConfirmedLiters,
    DateTime RequestDateUtc,
    DateTime? ConfirmedDateUtc,
    string Status);

public record CreateSelfConsumptionTransferWave04Request(
    int SourceWarehouseId,
    int DestinationWarehouseId,
    string DestinationWarehouseName,
    decimal RequestedLiters,
    DateTime? RequestDateUtc);

public record ConfirmSelfConsumptionTransferWave04Request(
    int TransferRequestId,
    decimal ConfirmedLiters);

public record DieselVoucherBitacoraRowWave04Dto(
    int Id,
    string Folio,
    int UnitId,
    string UnitCode,
    string DriverFullName,
    string? TripFolio,
    string StationName,
    string FuelType,
    decimal AuthorizedLiters,
    decimal EstimatedTotalAmount,
    string Status,
    DateTime CreatedAtUtc);

public record RouteFuelVoucherBrowserRowWave04Dto(
    int Id,
    string VoucherFolio,
    string TripAssignmentFolio,
    string EconomicNumber,
    string OperatorName,
    string StationName,
    decimal AuthorizedLiters,
    decimal ConfirmedLiters,
    decimal MaxAuthorizedAmount,
    decimal ConfirmedTotalAmount,
    string Status);
