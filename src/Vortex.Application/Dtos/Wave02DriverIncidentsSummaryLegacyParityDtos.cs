using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record DriverIncidentsSummaryItemWave02Dto(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string IncidentTypeCode,
    string IncidentTypeName,
    int IncidentCount,
    int TotalDays,
    int ApprovedCount,
    int RegisteredCount);

public sealed record DriverIncidentsSummaryReportWave02Dto(
    int CompanyId,
    int GroupCount,
    int TotalIncidents,
    int TotalDays,
    IReadOnlyList<DriverIncidentsSummaryItemWave02Dto> Items);
