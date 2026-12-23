using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SaveFuelDieselPriceLegacyRequest(
    int? Id,
    string Tipo,
    decimal CostoInterior,
    decimal CostoFrontera,
    DateTime Fecha,
    int? IdProveedor,
    string? Proveedor,
    int CompanyId,
    string? User
);

public record FuelDieselPriceLegacyDto(
    int Id,
    int CompanyId,
    string Tipo,
    decimal CostoInterior,
    decimal CostoFrontera,
    DateTime Fecha,
    int? IdProveedor,
    string Proveedor,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record SaveMeasurementDeviceLegacyRequest(
    int? Id,
    string Nombre,
    string Descripcion,
    string UnidadMedida,
    int CompanyId,
    string? User
);

public record MeasurementDeviceLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    string UnidadMedida,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record SaveEcmTelematicsDownloadLegacyRequest(
    int? Id,
    int UnitId,
    int DriverId,
    int? SecondDriverId,
    DateTime EcmDateTime,
    decimal TotalPercentage,
    decimal Tolerance,
    decimal ConsumptionLitersLow,
    decimal LitersToChargeLow,
    decimal TotalLow,
    decimal DieselTracking,
    decimal DieselPump,
    decimal LitersToChargeContra,
    decimal TotalContra,
    decimal KmsTracking,
    decimal DieselLiters,
    decimal FuelEfficiency,
    decimal DieselPrice,
    bool WithoutPreviousReset,
    int TotalKms,
    decimal UreaLiters,
    decimal UreaEfficiency,
    int UserBaseId,
    decimal FormulatedBonus,
    int CompanyId,
    string? User
);

public record EcmTelematicsDownloadLegacyDto(
    int Id,
    int CompanyId,
    int UnitId,
    int DriverId,
    int? SecondDriverId,
    DateTime EcmDateTime,
    decimal TotalPercentage,
    decimal Tolerance,
    decimal ConsumptionLitersLow,
    decimal LitersToChargeLow,
    decimal TotalLow,
    decimal DieselTracking,
    decimal DieselPump,
    decimal LitersToChargeContra,
    decimal TotalContra,
    decimal KmsTracking,
    decimal DieselLiters,
    decimal FuelEfficiency,
    decimal DieselPrice,
    bool WithoutPreviousReset,
    int TotalKms,
    decimal UreaLiters,
    decimal UreaEfficiency,
    int UserBaseId,
    decimal FormulatedBonus,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record LinkEcmDieselChargeLegacyRequest(
    int DieselChargeId,
    int EcmDownloadId,
    int UnitId,
    int CompanyId,
    string? User
);

public record EcmDieselChargeLegacyItemDto(
    int Id,
    int DieselChargeId,
    int EcmDownloadId,
    int UnitId,
    decimal LitersCharged,
    decimal UnitPrice,
    decimal TotalAmount,
    DateTime DispatchedAtUtc,
    string Status
);
