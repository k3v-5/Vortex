using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class ImssFiscalConfrontaService
{
    public async Task<Result<InfonavitConfrontaReportResultLegacyDto>> QueryInfonavitConfrontaReportLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        int? monthNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<InfonavitConfrontaReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var confrontaQuery = _context.PayrollSuaInfonavitConfrontas
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && (!string.IsNullOrEmpty(x.InfonavitCreditNumber) || x.InfonavitEbaAmount != 0m));

        if (fiscalYear is > 0)
            confrontaQuery = confrontaQuery.Where(x => x.FiscalYear == fiscalYear.Value);
        if (monthNumber is > 0)
            confrontaQuery = confrontaQuery.Where(x => x.MonthNumber == monthNumber.Value);

        var suaInfonavit = await confrontaQuery
            .OrderByDescending(x => x.FiscalYear)
            .ThenByDescending(x => x.MonthNumber)
            .ThenBy(x => x.EmployeeName)
            .ToListAsync(ct);

        var discrepancies = await _context.ImssConfrontaDiscrepancies
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.DiscrepancyType.Contains("INFONAVIT"))
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        var imssGrid = suaInfonavit.Select(x => new InfonavitConfrontaGridRowLegacyDto(
            x.Id,
            "IMSS_SUA_CONFRONTA",
            x.FiscalYear,
            x.MonthNumber,
            x.EmployeeId,
            x.EmployeeNumber,
            x.EmployeeName,
            x.Nss,
            x.InfonavitCreditNumber ?? string.Empty,
            x.InternalPayrollAmount,
            x.InfonavitEbaAmount,
            x.NetDifferenceAmount,
            x.DifferenceType.ToString(),
            x.IsResolved,
            x.ExplanationNotes)).ToList();

        var discRows = discrepancies.Select(d => new InfonavitConfrontaGridRowLegacyDto(
            d.Id,
            "INFONAVIT_DISCREPANCY",
            fiscalYear ?? d.CreatedAtUtc.Year,
            monthNumber ?? d.CreatedAtUtc.Month,
            0,
            d.EmployeeNumber,
            d.EmployeeFullName,
            d.SocialSecurityNumber,
            d.DiscrepancyFolio,
            d.ErpValue,
            d.ImssValue,
            d.VarianceAmount,
            d.DiscrepancyType,
            d.Status == "RESOLVED",
            d.ResolutionNotes)).ToList();

        var excelRows = imssGrid.Concat(discRows).ToList();
        return Result<InfonavitConfrontaReportResultLegacyDto>.Success(
            new InfonavitConfrontaReportResultLegacyDto(
                companyId,
                imssGrid.Count,
                excelRows.Count,
                excelRows.Sum(r => Math.Abs(r.NetDifferenceAmount)),
                imssGrid,
                excelRows));
    }

    public async Task<Result<EmployeeConfrontaReportResultLegacyDto>> QueryEmployeeConfrontaReportLegacyAsync(
        int companyId,
        int? batchId = null,
        string? employeeSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<EmployeeConfrontaReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var discQuery = _context.ImssConfrontaDiscrepancies
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        var suaQuery = _context.PayrollSuaInfonavitConfrontas
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (batchId is > 0)
            discQuery = discQuery.Where(x => x.BatchId == batchId.Value);

        if (!string.IsNullOrWhiteSpace(employeeSearch))
        {
            var term = employeeSearch.Trim();
            discQuery = discQuery.Where(x =>
                x.EmployeeFullName.Contains(term) ||
                x.EmployeeNumber.Contains(term) ||
                x.SocialSecurityNumber.Contains(term));
            suaQuery = suaQuery.Where(x =>
                x.EmployeeName.Contains(term) ||
                x.EmployeeNumber.Contains(term) ||
                x.Nss.Contains(term));
        }

        var discrepancies = await discQuery.OrderByDescending(x => x.Id).ToListAsync(ct);
        var suaList = await suaQuery.OrderByDescending(x => x.Id).ToListAsync(ct);

        var imssRows = discrepancies.Select(d => new EmployeeConfrontaRowLegacyDto(
            d.Id,
            "IMSS",
            d.DiscrepancyFolio,
            d.EmployeeNumber,
            d.EmployeeFullName,
            d.SocialSecurityNumber,
            d.Curp,
            d.DiscrepancyType,
            d.ErpValue,
            d.ImssValue,
            d.VarianceAmount,
            d.Severity,
            d.Status)).ToList();

        var suaRows = suaList.Select(s => new EmployeeConfrontaRowLegacyDto(
            s.Id,
            "SUA",
            $"SUA-{s.FiscalYear}-{s.MonthNumber:D2}",
            s.EmployeeNumber,
            s.EmployeeName,
            s.Nss,
            string.Empty,
            s.DifferenceType.ToString(),
            s.InternalPayrollAmount,
            s.SuaEmittedAmount,
            s.NetDifferenceAmount,
            s.NetDifferenceAmount != 0m ? "HIGH" : "LOW",
            s.IsResolved ? "RESOLVED" : "OPEN")).ToList();

        var excelRows = imssRows.Concat(suaRows).ToList();

        return Result<EmployeeConfrontaReportResultLegacyDto>.Success(
            new EmployeeConfrontaReportResultLegacyDto(
                companyId,
                imssRows.Count,
                suaRows.Count,
                excelRows.Count,
                imssRows.Sum(r => Math.Abs(r.VarianceAmount)),
                suaRows.Sum(r => Math.Abs(r.VarianceAmount)),
                imssRows,
                suaRows,
                excelRows));
    }

    public async Task<Result<MovementConfrontaReportResultLegacyDto>> QueryMovementConfrontaReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? movementType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MovementConfrontaReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        DateTime? normStart = startDateUtc.HasValue
            ? DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc)
            : null;
        DateTime? normEnd = endDateUtc.HasValue
            ? DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc)
            : null;

        var movQuery = _context.ImssAffiliationMovements
            .AsNoTracking()
            .Where(m => !m.IsDeleted && m.CompanyId == companyId);

        if (normStart.HasValue)
            movQuery = movQuery.Where(m => m.MovementDate >= normStart.Value);
        if (normEnd.HasValue)
            movQuery = movQuery.Where(m => m.MovementDate <= normEnd.Value);
        if (!string.IsNullOrWhiteSpace(movementType))
        {
            var mt = movementType.Trim().ToUpperInvariant();
            movQuery = movQuery.Where(m => m.MovementType.ToUpper() == mt);
        }

        var movements = await movQuery
            .OrderByDescending(m => m.MovementDate)
            .ThenByDescending(m => m.Id)
            .ToListAsync(ct);

        var discQuery = _context.ImssConfrontaDiscrepancies
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId);

        if (normStart.HasValue)
            discQuery = discQuery.Where(d => d.CreatedAtUtc >= normStart.Value);
        if (normEnd.HasValue)
            discQuery = discQuery.Where(d => d.CreatedAtUtc <= normEnd.Value);

        var discrepancies = await discQuery.ToListAsync(ct);
        var discByEmpCode = discrepancies
            .GroupBy(d => d.EmployeeNumber)
            .ToDictionary(g => g.Key, g => g.First());

        var imssRows = movements.Select(m =>
        {
            discByEmpCode.TryGetValue(m.EmployeeCode, out var disc);
            return new MovementConfrontaRowLegacyDto(
                m.Id,
                m.EmployeeId,
                m.EmployeeCode,
                m.EmployeeFullName,
                m.Nss,
                m.MovementType,
                m.MovementDate,
                m.DailyIntegratedSalary,
                m.EmployerRegistration,
                m.IdseBatchFolio,
                m.Status,
                "IMSS",
                disc?.VarianceAmount ?? 0m,
                disc?.ResolutionNotes ?? m.Notes ?? string.Empty);
        }).ToList();

        var suaRows = discrepancies.Select(d => new MovementConfrontaRowLegacyDto(
            d.Id,
            0,
            d.EmployeeNumber,
            d.EmployeeFullName,
            d.SocialSecurityNumber,
            d.DiscrepancyType,
            d.CreatedAtUtc,
            d.ImssValue,
            string.Empty,
            d.DiscrepancyFolio,
            d.Status,
            "SUA",
            d.VarianceAmount,
            d.ResolutionNotes)).ToList();

        var excelRows = imssRows.Concat(suaRows).ToList();

        return Result<MovementConfrontaReportResultLegacyDto>.Success(
            new MovementConfrontaReportResultLegacyDto(
                companyId,
                normStart,
                normEnd,
                imssRows.Count,
                suaRows.Count,
                excelRows.Count,
                imssRows,
                suaRows,
                excelRows));
    }
}
