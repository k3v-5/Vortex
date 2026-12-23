using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<GenericReportRunnerConfigWave02Dto>> GetGenericReportRunnerConfigWave02Async(
        int companyId,
        int reportId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || reportId <= 0)
            return Result<GenericReportRunnerConfigWave02Dto>.Failure("No se encontro una configuracion para este reporte", "NOT_FOUND");

        var def = await _dbContext.GenericReportDefinitions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == companyId && d.Id == reportId, ct);

        if (def is null)
            return Result<GenericReportRunnerConfigWave02Dto>.Failure("No se encontro una configuracion para este reporte", "NOT_FOUND");

        var filters = (def.ParametersList ?? string.Empty)
            .Split([',', ';', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p =>
            {
                var parts = p.Split(':', 2, StringSplitOptions.TrimEntries);
                return new GenericReportFilterSpecWave02Dto(parts[0], parts.Length > 1 ? parts[1] : "TEXT");
            })
            .ToList();

        return Result<GenericReportRunnerConfigWave02Dto>.Success(
            new GenericReportRunnerConfigWave02Dto(
                def.Id,
                def.Name,
                def.ReportTitle,
                def.ProcedureName,
                def.ChartProcedureName,
                def.ClientReleased,
                def.IsAsync,
                filters));
    }

    public async Task<Result<ExecuteGenericReportChartWave02Response>> ExecuteGenericReportAndChartWave02Async(
        int companyId,
        ExecuteGenericReportChartWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.ReportId <= 0)
            return Result<ExecuteGenericReportChartWave02Response>.Failure("Favor de seleccionar primero el reporte a graficar", "VALIDATION_ERROR");

        var def = await _dbContext.GenericReportDefinitions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == companyId && d.Id == request.ReportId, ct);

        if (def is null)
            return Result<ExecuteGenericReportChartWave02Response>.Failure("No se encontro una configuracion para este reporte", "NOT_FOUND");

        var logs = await _dbContext.GenericReportExecutionLogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(l => !l.IsDeleted && l.CompanyId == companyId && l.ReportKey == def.Name)
            .OrderByDescending(l => l.ExecutedAtUtc)
            .Take(100)
            .ToListAsync(ct);

        if (request.ChartRequested && logs.Count == 0)
            return Result<ExecuteGenericReportChartWave02Response>.Failure("El reporte no tiene resultados, no es posible graficar un reporte sin resultados", "VALIDATION_ERROR");

        var rows = logs.Select(l => new Dictionary<string, object?>
        {
            ["logId"] = l.Id,
            ["reportKey"] = l.ReportKey,
            ["reportName"] = l.ReportName,
            ["executedBy"] = l.ExecutedBy,
            ["executedAtUtc"] = l.ExecutedAtUtc,
            ["outputFormat"] = l.OutputFormat,
            ["status"] = l.Status
        }).ToList();

        var now = DateTime.UtcNow;
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{companyId}|{def.Name}|{rows.Count}|{now:O}");

        var execLog = new GenericReportExecutionLog
        {
            CompanyId = companyId,
            ReportKey = def.Name,
            ReportName = def.ReportTitle,
            ExecutedBy = user,
            ExecutedAtUtc = now,
            ExecutionParametersJson = "{}",
            OutputFormat = request.ChartRequested ? "CHART" : "GRID",
            DocumentSha256Hash = hash,
            FileSizeBytes = rows.Count * 128L,
            ExecutionDurationMs = 2,
            Status = "COMPLETADO",
            CreatedBy = user,
            CreatedAtUtc = now
        };
        _dbContext.GenericReportExecutionLogs.Add(execLog);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ExecuteGenericReportChartWave02Response>.Success(
            new ExecuteGenericReportChartWave02Response(def.Id, def.ReportTitle, rows.Count, request.ChartRequested, execLog.Id, rows));
    }

    public async Task<Result<ExecuteAiReportQueryWave02Response>> ExecuteAiReportQueryWave02Async(
        int companyId,
        ExecuteAiReportQueryWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(request.Prompt))
            return Result<ExecuteAiReportQueryWave02Response>.Failure("Error en la llamada del servicio", "VALIDATION_ERROR");

        var scope = string.IsNullOrWhiteSpace(request.DomainScope) ? "ORDERS" : request.DomainScope.Trim().ToUpperInvariant();
        var term = request.Prompt.Trim();
        var rows = new List<Dictionary<string, object?>>();

        if (scope == "EMPLOYEES")
        {
            var list = await _dbContext.Employees
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(e => !e.IsDeleted && e.CompanyId == companyId && (e.FullName.Contains(term) || e.JobTitle.Contains(term)))
                .OrderBy(e => e.FullName)
                .Take(50)
                .ToListAsync(ct);

            rows.AddRange(list.Select(e => new Dictionary<string, object?>
            {
                ["id"] = e.Id,
                ["employeeNumber"] = e.EmployeeNumber,
                ["fullName"] = e.FullName,
                ["jobTitle"] = e.JobTitle,
                ["status"] = e.Status
            }));
        }
        else if (scope == "INVOICES")
        {
            var list = await _dbContext.FreightInvoices
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(i => !i.IsDeleted && i.CompanyId == companyId && (i.Folio.Contains(term) || i.CustomerName.Contains(term)))
                .OrderByDescending(i => i.CreatedAtUtc)
                .Take(50)
                .ToListAsync(ct);

            rows.AddRange(list.Select(i => new Dictionary<string, object?>
            {
                ["id"] = i.Id,
                ["folio"] = i.Folio,
                ["customerName"] = i.CustomerName,
                ["totalAmount"] = i.TotalAmount,
                ["status"] = i.Status.ToString()
            }));
        }
        else
        {
            scope = "ORDERS";
            var list = await _dbContext.CustomerFreightOrders
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(o => !o.IsDeleted && o.CompanyId == companyId && (o.Folio.Contains(term) || o.CustomerName.Contains(term)))
                .OrderByDescending(o => o.OrderDateUtc)
                .Take(50)
                .ToListAsync(ct);

            rows.AddRange(list.Select(o => new Dictionary<string, object?>
            {
                ["id"] = o.Id,
                ["folio"] = o.Folio,
                ["customerName"] = o.CustomerName,
                ["totalAmount"] = o.TotalAmount,
                ["status"] = o.Status.ToString()
            }));
        }

        var commentary = rows.Count == 0
            ? "¿No se encontraron registros para esta consulta. Que criterios requieres revisar?"
            : $"Consulta IA ejecutada estrictamente para idEmpresa={companyId} ({rows.Count} registros).";

        var now = DateTime.UtcNow;
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{companyId}|REPORTES_IA|{scope}|{rows.Count}|{now:O}");

        var log = new GenericReportExecutionLog
        {
            CompanyId = companyId,
            ReportKey = "REPORTES_IA",
            ReportName = $"AI:{scope}",
            ExecutedBy = user,
            ExecutedAtUtc = now,
            ExecutionParametersJson = "{}",
            OutputFormat = "AI_JSON",
            DocumentSha256Hash = hash,
            FileSizeBytes = rows.Count * 128L,
            ExecutionDurationMs = 3,
            Status = rows.Count == 0 ? "SIN_DATOS" : "COMPLETADO",
            CreatedBy = user,
            CreatedAtUtc = now
        };
        _dbContext.GenericReportExecutionLogs.Add(log);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ExecuteAiReportQueryWave02Response>.Success(
            new ExecuteAiReportQueryWave02Response(companyId, scope, rows.Count, commentary, log.Id, rows));
    }
}
