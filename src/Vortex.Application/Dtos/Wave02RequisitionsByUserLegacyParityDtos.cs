using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record RequisitionByUserItemWave02Dto(
    long DispatchId,
    string DispatchFolio,
    string RequestedByEmployeeName,
    string DispatchedByEmployeeName,
    string VehicleEconomicNumber,
    DateTime DispatchDateUtc,
    string Status,
    decimal TotalCostValue,
    int ItemCount,
    string ItemsSummary);

public sealed record RequisitionsByUserReportWave02Dto(
    int CompanyId,
    string Mode,
    int TotalCount,
    decimal TotalCostValue,
    IReadOnlyList<RequisitionByUserItemWave02Dto> Items);
