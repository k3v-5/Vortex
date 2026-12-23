using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record MasterRouteBrowseItemWave03Dto(
    int RouteId,
    string RouteCode,
    string RouteName,
    string OriginLocationName,
    string DestinationLocationName,
    decimal TotalDistanceKm,
    int EstimatedDurationMinutes,
    decimal EstimatedTollCostSingle,
    decimal EstimatedTollCostFull,
    string RouteType,
    bool IsCriticalRoute,
    bool IsActive);

public sealed record ClientRouteBrowseItemWave03Dto(
    int ClientRouteId,
    int MasterRouteId,
    string RouteName,
    int CustomerId,
    string CustomerName,
    string AgreementFolio,
    string BillingType,
    decimal RatePerKm,
    decimal RatePerTrip,
    bool IsActive);

public sealed record RouteCheckpointBrowseItemWave03Dto(
    int CheckpointId,
    int RouteId,
    string CheckpointCode,
    string Name,
    string CheckpointType,
    int SequenceOrder,
    bool IsMandatoryStop,
    int MaxAllowedStayMinutes,
    bool HasArmedSecurityGuard);

public sealed record RouteTransitTimeBrowseItemWave03Dto(
    int MatrixId,
    int RouteId,
    string VehicleConfigurationType,
    string CargoType,
    decimal MinTransitHours,
    decimal MaxTransitHours,
    decimal MaxSpeedHighwayKmH,
    bool NightDrivingAllowed,
    bool IsActive);
