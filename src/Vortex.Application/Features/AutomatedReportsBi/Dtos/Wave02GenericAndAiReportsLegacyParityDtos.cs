using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.AutomatedReportsBi.Dtos;

public sealed record GenericReportFilterSpecWave02Dto(
    string Name,
    string FilterType);

public sealed record GenericReportRunnerConfigWave02Dto(
    int ReportId,
    string Name,
    string ReportTitle,
    string ProcedureName,
    string ChartProcedureName,
    bool ClientReleased,
    bool IsAsync,
    IReadOnlyList<GenericReportFilterSpecWave02Dto> Filters);

public sealed record ExecuteGenericReportChartWave02Request(
    int ReportId,
    bool ChartRequested = false,
    Dictionary<string, string>? FilterValues = null,
    string? PerformedBy = null);

public sealed record ExecuteGenericReportChartWave02Response(
    int ReportId,
    string ReportTitle,
    int ResultCount,
    bool ChartGenerated,
    int ExecutionLogId,
    IReadOnlyList<Dictionary<string, object?>> Rows);

public sealed record ExecuteAiReportQueryWave02Request(
    string Prompt,
    string? DomainScope = "ORDERS",
    string? PerformedBy = null);

public sealed record ExecuteAiReportQueryWave02Response(
    int CompanyId,
    string DomainScope,
    int RowCount,
    string Commentary,
    int ExecutionLogId,
    IReadOnlyList<Dictionary<string, object?>> Rows);
