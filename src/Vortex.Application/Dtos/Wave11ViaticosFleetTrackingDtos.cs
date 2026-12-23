using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ApplyViaticosTaxWave11Request(
    int CompanyId,
    int? ExpenseVoucherId,
    decimal SubtotalAmount,
    decimal VatRate = 0.16m,
    decimal IepsAmount = 0m,
    bool IsDelete = false,
    string PerformedBy = "SYSTEM");

public record SelectUsedTireForRetreadWave11Request(
    int CompanyId,
    int TireAssetId,
    int RetreadSupplierId,
    string RetreadSupplierName,
    decimal TargetTreadDepthMm = 18m,
    string PerformedBy = "SYSTEM");

public record UpdateUnitModemGpsWave11Request(
    int CompanyId,
    int UnitId,
    string GpsProvider,
    string GpsDeviceId,
    decimal? Latitude = null,
    decimal? Longitude = null,
    string PerformedBy = "SYSTEM");

public record UpdateTripAssignmentStatusWave11Request(
    int CompanyId,
    int AssignmentOrderId,
    string? NewStatus,
    bool RequiresAllLocalities = false,
    IReadOnlyList<string>? SelectedLocalities = null,
    string? ReasonComment = null,
    bool IsIncident = false,
    string PerformedBy = "SYSTEM");
