using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Payroll.Dtos;

public sealed record WorkerCoverItemWave03Dto(
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string Rfc,
    string Curp,
    string? Nss,
    string? Department,
    string? Position,
    decimal DailySalary,
    decimal IntegratedDailySalary,
    string Status);

public sealed record WorkersCoverReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<WorkerCoverItemWave03Dto> Items);

public sealed record ExportWorkersCoverWave03Request(
    List<int> EmployeeIds,
    string? PerformedBy = null);

public sealed record ExportWorkersCoverWave03Response(
    int SelectedCount,
    string ExportToken);

public sealed record WorkerKardexItemWave03Dto(
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string Department,
    string JobTitle,
    int IncidentCount,
    int ReceiptCount,
    decimal TotalNetPaid,
    string Status);

public sealed record WorkersKardexReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<WorkerKardexItemWave03Dto> Items);

public sealed record RetroactiveItemWave03Dto(
    int FiscalYear,
    string Department,
    int ReceiptCount,
    decimal TotalPerceptions,
    decimal TotalNetPay,
    int FixedAssetsCount,
    decimal TotalAssetsBookValue);

public sealed record RetroactiveReportWave03Dto(
    int CompanyId,
    int FiscalYear,
    decimal TotalRetroactiveNetPay,
    IReadOnlyList<RetroactiveItemWave03Dto> Items);

public sealed record SeveranceToolFollowupItemWave03Dto(
    int ToolLoanRecordId,
    int EmployeeId,
    string WorkerName,
    string ToolName,
    string BitacoraFolio,
    DateTime LoanDateUtc,
    decimal AssignedQty,
    decimal PendingReturnQty);

public sealed record SeveranceFollowupReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalPendingQty,
    IReadOnlyList<SeveranceToolFollowupItemWave03Dto> Items);

public sealed record ReturnSeveranceToolWave03Request(
    int ToolLoanRecordId,
    decimal ReturnQuantity,
    string? PerformedBy = null);

public sealed record ReturnSeveranceToolWave03Response(
    int ToolLoanRecordId,
    decimal RemainingPendingQty,
    string Message);
