using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Payroll.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<WorkersCoverReportWave03Dto>> QueryWorkersCoverReportWave03Async(
        int companyId,
        string? employeeNumber = null,
        string? fullName = null,
        string? department = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkersCoverReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(e => e.Employment)
            .Include(e => e.SocialSecurity)
            .Where(e => !e.IsDeleted && e.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(employeeNumber))
            query = query.Where(e => e.EmployeeNumber.Contains(employeeNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(fullName))
            query = query.Where(e => e.FullName.Contains(fullName.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(e => e.Status == status.Trim());

        var rows = await query.OrderBy(e => e.FullName).ToListAsync(ct);

        var items = rows
            .Where(e => string.IsNullOrWhiteSpace(department)
                || (e.Employment?.Department ?? string.Empty).Contains(department.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(e => new WorkerCoverItemWave03Dto(
                e.Id,
                e.EmployeeNumber,
                e.FullName,
                e.Rfc,
                e.Curp,
                e.SocialSecurity?.Nss,
                e.Employment?.Department,
                e.Employment?.Position,
                e.Employment?.DailySalary ?? 0m,
                e.SocialSecurity?.Sdi ?? 0m,
                e.Status))
            .ToList();

        return Result<WorkersCoverReportWave03Dto>.Success(new WorkersCoverReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<ExportWorkersCoverWave03Response>> ExportWorkersCoverWave03Async(
        int companyId,
        ExportWorkersCoverWave03Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.EmployeeIds is null || request.EmployeeIds.Count == 0)
            return Result<ExportWorkersCoverWave03Response>.Failure("No se selecciono ningun trabajador.", "VALIDATION_ERROR");

        var count = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync(e => !e.IsDeleted && e.CompanyId == companyId && request.EmployeeIds.Contains(e.Id), ct);

        if (count == 0)
            return Result<ExportWorkersCoverWave03Response>.Failure("No se selecciono ningun trabajador.", "VALIDATION_ERROR");

        var token = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{companyId}|COVER|{string.Join(",", request.EmployeeIds)}").Substring(0, 20);
        return Result<ExportWorkersCoverWave03Response>.Success(new ExportWorkersCoverWave03Response(count, token));
    }

    public async Task<Result<WorkersKardexReportWave03Dto>> QueryWorkersKardexReportWave03Async(
        int companyId,
        string? employeeSearch = null,
        string? department = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkersKardexReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var employees = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(e => e.Employment)
            .Where(e => !e.IsDeleted && e.CompanyId == companyId)
            .OrderBy(e => e.FullName)
            .ToListAsync(ct);

        var incidentsByEmp = await _dbContext.EmployeeWorkIncidents
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId)
            .GroupBy(i => i.EmployeeId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, ct);

        var receiptsByEmp = await _dbContext.PayrollReceipts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId)
            .GroupBy(r => r.EmployeeId)
            .Select(g => new { g.Key, Count = g.Count(), Net = g.Sum(x => x.NetPay) })
            .ToDictionaryAsync(x => x.Key, ct);

        var items = employees
            .Where(e =>
                (string.IsNullOrWhiteSpace(employeeSearch)
                    || e.FullName.Contains(employeeSearch.Trim(), StringComparison.OrdinalIgnoreCase)
                    || e.EmployeeNumber.Contains(employeeSearch.Trim(), StringComparison.OrdinalIgnoreCase))
                && (string.IsNullOrWhiteSpace(department)
                    || (e.Employment?.Department ?? string.Empty).Contains(department.Trim(), StringComparison.OrdinalIgnoreCase)))
            .Select(e =>
            {
                incidentsByEmp.TryGetValue(e.Id, out var incCount);
                receiptsByEmp.TryGetValue(e.Id, out var recStats);
                return new WorkerKardexItemWave03Dto(
                    e.Id,
                    e.EmployeeNumber,
                    e.FullName,
                    e.Employment?.Department ?? string.Empty,
                    e.JobTitle,
                    incCount,
                    recStats?.Count ?? 0,
                    recStats?.Net ?? 0m,
                    e.Status);
            })
            .ToList();

        return Result<WorkersKardexReportWave03Dto>.Success(new WorkersKardexReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<RetroactiveReportWave03Dto>> QueryRetroactiveReportWave03Async(
        int companyId,
        int? fiscalYear = null,
        string? department = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RetroactiveReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var year = fiscalYear ?? DateTime.UtcNow.Year;
        var receipts = await _dbContext.PayrollReceipts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.ReceiptDate.Year == year)
            .ToListAsync(ct);

        var assets = await _dbContext.FixedAssets
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId)
            .ToListAsync(ct);

        var assetsCount = assets.Count;
        var assetsValue = assets.Sum(a => a.CurrentBookValue);

        var groups = receipts
            .Where(r => string.IsNullOrWhiteSpace(department) || r.Department.Contains(department.Trim(), StringComparison.OrdinalIgnoreCase))
            .GroupBy(r => string.IsNullOrWhiteSpace(r.Department) ? "GENERAL" : r.Department)
            .OrderBy(g => g.Key)
            .Select(g => new RetroactiveItemWave03Dto(
                year,
                g.Key,
                g.Count(),
                g.Sum(x => x.TotalPerceptions),
                g.Sum(x => x.NetPay),
                assetsCount,
                assetsValue))
            .ToList();

        return Result<RetroactiveReportWave03Dto>.Success(
            new RetroactiveReportWave03Dto(companyId, year, groups.Sum(g => g.TotalNetPay), groups));
    }

    public async Task<Result<SeveranceFollowupReportWave03Dto>> QuerySeveranceFollowupWave03Async(
        int companyId,
        string? workerSearch = null,
        bool? onlyPending = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SeveranceFollowupReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.AssignedToolLoanRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(workerSearch))
        {
            var term = workerSearch.Trim();
            query = query.Where(t => t.WorkerName.Contains(term) || t.ToolName.Contains(term) || t.BitacoraFolio.Contains(term));
        }

        if (onlyPending == true)
            query = query.Where(t => t.PendingReturnQty > 0m);

        var items = await query
            .OrderByDescending(t => t.LoanDateUtc)
            .Select(t => new SeveranceToolFollowupItemWave03Dto(
                t.Id,
                t.WorkerId,
                t.WorkerName,
                t.ToolName,
                t.BitacoraFolio,
                t.LoanDateUtc,
                t.AssignedQty,
                t.PendingReturnQty))
            .ToListAsync(ct);

        return Result<SeveranceFollowupReportWave03Dto>.Success(
            new SeveranceFollowupReportWave03Dto(companyId, items.Count, items.Sum(i => i.PendingReturnQty), items));
    }

    public async Task<Result<ReturnSeveranceToolWave03Response>> ReturnSeveranceToolWave03Async(
        int companyId,
        ReturnSeveranceToolWave03Request request,
        CancellationToken ct = default)
    {
        var rec = await _dbContext.AssignedToolLoanRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == request.ToolLoanRecordId, ct);

        if (rec is null)
            return Result<ReturnSeveranceToolWave03Response>.Failure("No se pudo registrar la herramienta", "NOT_FOUND");

        if (request.ReturnQuantity <= 0m || request.ReturnQuantity > rec.PendingReturnQty)
            return Result<ReturnSeveranceToolWave03Response>.Failure("Cantidad a ingresar en el almacén no es correcta", "VALIDATION_ERROR");

        rec.PendingReturnQty -= request.ReturnQuantity;
        rec.LastMovementType = 2;
        rec.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        rec.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<ReturnSeveranceToolWave03Response>.Success(
            new ReturnSeveranceToolWave03Response(rec.Id, rec.PendingReturnQty, "El registro de la herramienta actualizo correctamente"));
    }
}
