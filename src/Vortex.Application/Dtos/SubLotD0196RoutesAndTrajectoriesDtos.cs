using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── abcRurtasEspeciales.aspx (L458) ───

public sealed record SpecialRouteBaseOptionLegacyDto(int Id, string Code, string Name);

public sealed record SpecialRouteLegacyDto(
    int Id,
    int CompanyId,
    int BaseId,
    string BaseName,
    string RouteCode,
    string RouteName,
    bool Predeterminada,
    int LocalidadOrigenId,
    string LocalidadOrigen,
    int LocalidadDestinoId,
    string LocalidadDestino,
    decimal Kilometros,
    decimal GastoNormal,
    decimal GastoFull,
    bool RetornoDefault,
    decimal KilometrosDieselExtra,
    string Nota,
    bool IsActive);

public sealed record SaveSpecialRouteLegacyRequest(
    int Id,
    int CompanyId,
    int BaseId,
    bool Predeterminada,
    int LocalidadOrigenId,
    string LocalidadOrigen,
    int LocalidadDestinoId,
    string LocalidadDestino,
    decimal Kilometros,
    decimal GastoNormal,
    decimal GastoFull,
    bool RetornoDefault,
    decimal KilometrosDieselExtra,
    string? Nota,
    string? User);

public sealed record SpecialRouteSaveLegacyResultDto(int Id, string Message, SpecialRouteLegacyDto Data);

public sealed record AddSpecialRouteSegmentLegacyRequest(
    int RouteId,
    int CompanyId,
    int SegmentId,
    string SegmentName,
    string? Tipo,
    decimal DistanceKm,
    int TollBoothCount,
    decimal Axles2Cost,
    decimal Axles3Cost,
    decimal Axles5Cost,
    decimal Axles6Cost,
    decimal Axles7Cost,
    decimal CashTollCost,
    decimal AgreementTollCost,
    string? User);

public sealed record SpecialRouteSegmentLinkLegacyDto(
    int Id,
    int SpecialRouteId,
    int SegmentId,
    string SegmentName,
    string Tipo,
    decimal DistanceKm,
    int TollBoothCount,
    decimal Axles2Cost,
    decimal Axles3Cost,
    decimal Axles5Cost,
    decimal Axles6Cost,
    decimal Axles7Cost,
    decimal CashTollCost,
    decimal AgreementTollCost);

public sealed record SpecialRouteSegmentsDetailSummaryDto(
    int RouteId,
    decimal TotalKilometros,
    int TotalCasetas,
    decimal TotalEjes2,
    decimal TotalEjes3,
    decimal TotalEjes5,
    decimal TotalEjes6,
    decimal TotalEjes7,
    decimal TotalEfectivo,
    decimal TotalConvenio,
    IReadOnlyList<SpecialRouteSegmentLinkLegacyDto> Segments);

public sealed record SpecialRouteExtraDieselFamilyLegacyDto(
    string VehicleFamily,
    decimal StandardKmPerLiter,
    decimal ExtraDieselKm,
    decimal ExtraDieselApprovedLiters);

// ─── abcRutas.aspx (L459) & abcrutas_v2.aspx (L460) ───

public sealed record MasterRouteLegacyDto(
    int Id,
    int CompanyId,
    int BaseId,
    string BaseName,
    string RouteCode,
    string RouteName,
    bool Predeterminada,
    string ApprovedByUser,
    DateTime? ApprovalDateUtc,
    bool CanApprove,
    bool CanUnapprove,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal Kilometros,
    decimal GastoNormal,
    decimal GastoFull,
    bool RetornoDefault,
    string Nota,
    string RouteVersion,
    bool IsActive);

public sealed record SaveMasterRouteLegacyRequest(
    int Id,
    int CompanyId,
    int BaseId,
    bool Predeterminada,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal Kilometros,
    decimal GastoNormal,
    decimal GastoFull,
    bool RetornoDefault,
    string? Nota,
    string? RouteVersion,
    string? User);

public sealed record MasterRouteSaveLegacyResultDto(int Id, string Message, MasterRouteLegacyDto Data);

public sealed record AddMasterRouteSegmentLegacyRequest(
    int RouteId,
    int CompanyId,
    int SegmentId,
    string SegmentName,
    string? Tipo,
    int SequenceOrder,
    decimal DistanceKm,
    int TollBoothCount,
    decimal TollCostSingle,
    decimal TollCostFull,
    string? User);

public sealed record MasterRouteSegmentDetailLegacyDto(
    int Id,
    int MasterRouteId,
    int SegmentId,
    string SegmentName,
    string Tipo,
    int SequenceOrder,
    decimal DistanceKm,
    int TollBoothCount,
    decimal TollCostSingle,
    decimal TollCostFull);

public sealed record MasterRouteSegmentsDetailSummaryDto(
    int RouteId,
    decimal TotalKilometros,
    int TotalCasetas,
    decimal TotalTollSingle,
    decimal TotalTollFull,
    IReadOnlyList<MasterRouteSegmentDetailLegacyDto> Segments);

public sealed record AuthorizeMasterRouteLegacyRequest(int CompanyId, int Autorizado, string? User);

public sealed record AuthorizeMasterRouteLegacyResultDto(
    int RouteId,
    bool IsApproved,
    string ApprovedByUser,
    DateTime? ApprovalDateUtc,
    string Message,
    MasterRouteLegacyDto Route);

// ─── abcRutaTramos.aspx (L462) ───

public sealed record SegmentTrajectoryFullInfoLegacyDto(
    int SegmentId,
    int CompanyId,
    string SegmentCode,
    string SegmentName,
    decimal DistanceKm,
    string EncodedPolyline,
    string WayPoints,
    bool UsaApiActualizacionCasetas);

public sealed record SaveSegmentTrajectoryLegacyRequest(
    int CompanyId,
    string EncodedPolyline,
    string? WayPoints,
    string? TrajectoryName,
    double? OriginLat,
    double? OriginLon,
    double? DestLat,
    double? DestLon,
    string? User);
