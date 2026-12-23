using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record WarehouseOutboundItemWave03Dto(
    long DispatchId,
    string DispatchFolio,
    string DispatchType,
    string VehicleEconomicNumber,
    string RequestedByEmployeeName,
    string DispatchedByEmployeeName,
    DateTime DispatchDateUtc,
    string Status,
    decimal TotalCostValue,
    int ItemCount);

public sealed record WarehouseOutboundReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalCostValue,
    IReadOnlyList<WarehouseOutboundItemWave03Dto> Items);

public sealed record WarehouseOutboundMasterGroupWave03Dto(
    string GroupKey,
    int DispatchCount,
    int TotalItems,
    decimal TotalCostValue);

public sealed record WarehouseOutboundMasterReportWave03Dto(
    int CompanyId,
    string GroupBy,
    int GroupCount,
    decimal GrandTotalCost,
    IReadOnlyList<WarehouseOutboundMasterGroupWave03Dto> Groups);
