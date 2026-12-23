using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L980, L981, L982: BrwPosicionDeActivos_1, _2 & V2
public record AvlAssetPositionExtendedLegacyDto(
    int Id,
    int CompanyId,
    int MobileAssetId,
    string AssetName,
    string AssetType,
    int BaseId,
    string BaseName,
    string ProviderName,
    string EcmGpsConnection,
    string ShowMode,
    bool IgnitionOn,
    decimal SpeedKmH,
    string LocationDescription,
    decimal Latitude,
    decimal Longitude,
    string RowColor,
    string BitacoraFolio,
    string DriverName,
    string Trailer1Code,
    string RouteSummary,
    string ClientName);

public record AvlAssetPositionExtendedQueryResultLegacyDto(
    IReadOnlyList<string> AvailableAssetTypes,
    IReadOnlyList<string> AvailableBases,
    IReadOnlyList<AvlAssetPositionExtendedLegacyDto> Rows);

public record SaveAvlAssetPositionExtendedLegacyRequest(
    int? Id,
    int CompanyId,
    int MobileAssetId,
    string AssetName,
    string AssetType,
    int BaseId,
    string? BaseName,
    string? ProviderName,
    string? EcmGpsConnection,
    string? ShowMode,
    bool IgnitionOn,
    decimal SpeedKmH,
    string? LocationDescription,
    decimal Latitude,
    decimal Longitude,
    string? RowColor,
    string? BitacoraFolio,
    string? DriverName,
    string? Trailer1Code,
    string? RouteSummary,
    string? ClientName,
    string? PerformedBy);

// L983 & L984: brwposiciones.aspx & brwposicionessatelite.aspx
public record FleetGpsLivePositionLegacyDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    string DeviceId,
    string ProviderName,
    DateTime FixTimestampUtc,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    string LocationDescription,
    bool IsIgnitionOn,
    bool IsMoving,
    bool PanicButtonPressed);

public record FleetEngineTelemetryHistoryLegacyDto(
    int PositionFixId,
    string UnitEconomicNumber,
    DateTime FixTimestampUtc,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    double HeadingDegrees,
    double OdometerKm,
    double FuelLevelPercent,
    double BatteryVoltage,
    int EngineRpm);

public record SaveFleetGpsTelemetryPingLegacyRequest(
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    string DeviceId,
    string ProviderName,
    double Latitude,
    double Longitude,
    double SpeedKmH,
    double HeadingDegrees,
    string LocationDescription,
    bool IsIgnitionOn,
    bool PanicButtonPressed,
    double OdometerKm,
    double FuelLevelPercent,
    int EngineRpm,
    double BatteryVoltage,
    DateTime? FixTimestampUtc,
    string? PerformedBy);

// L985: brwPrefacturasPendientesListado.aspx
public record PendingPreInvoiceListItemLegacyDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string OriginCity,
    string DestinationCity,
    string Serie,
    string Folio,
    DateTime IssueDateUtc,
    decimal TotalAmount,
    string Status,
    string ModifiedBy,
    bool ShowDeleteButton);
