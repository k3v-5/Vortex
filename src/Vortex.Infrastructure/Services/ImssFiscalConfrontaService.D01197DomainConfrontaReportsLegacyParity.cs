using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ImssFiscalConfrontaService
{
    public async Task<Result<EmployeeConfrontaReportResultLegacyDto>> QueryDomainConfrontaReportLegacyAsync(
        int companyId,
        string domainCategory,
        string? employeeSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<EmployeeConfrontaReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var category = string.IsNullOrWhiteSpace(domainCategory)
            ? "NOMBRES"
            : domainCategory.Trim().ToUpperInvariant();

        var discQuery = _context.ImssConfrontaDiscrepancies
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId);

        var suaQuery = _context.PayrollSuaInfonavitConfrontas
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(employeeSearch))
        {
            var term = employeeSearch.Trim();
            discQuery = discQuery.Where(d =>
                d.EmployeeFullName.Contains(term) ||
                d.EmployeeNumber.Contains(term) ||
                d.SocialSecurityNumber.Contains(term));
            suaQuery = suaQuery.Where(s =>
                s.EmployeeName.Contains(term) ||
                s.EmployeeNumber.Contains(term) ||
                s.Nss.Contains(term));
        }

        var discrepancies = await discQuery.OrderByDescending(d => d.Id).ToListAsync(ct);
        var suaList = await suaQuery.OrderByDescending(s => s.Id).ToListAsync(ct);

        Func<string, bool> discPredicate = category switch
        {
            "NOMBRES" => t => t.Contains("NAME", StringComparison.OrdinalIgnoreCase) || t.Contains("NOMBRE", StringComparison.OrdinalIgnoreCase),
            "NSS" => t => t.Contains("NSS", StringComparison.OrdinalIgnoreCase) || t.Contains("SSN", StringComparison.OrdinalIgnoreCase),
            "SALARIOS" => t => t.Contains("SBC", StringComparison.OrdinalIgnoreCase) || t.Contains("SALAR", StringComparison.OrdinalIgnoreCase),
            "VALOR_DESCUENTO" => t => t.Contains("DESCUENTO", StringComparison.OrdinalIgnoreCase) || t.Contains("DISCOUNT", StringComparison.OrdinalIgnoreCase) || t.Contains("VALOR", StringComparison.OrdinalIgnoreCase) || t.Contains("INFONAVIT", StringComparison.OrdinalIgnoreCase),
            _ => _ => true
        };

        var filteredDisc = discrepancies.Where(d => discPredicate(d.DiscrepancyType)).ToList();

        var filteredSua = category switch
        {
            "SALARIOS" => suaList.Where(s => s.DifferenceType == ConfrontaDifferenceType.DiferenciaSbc || s.NetDifferenceAmount != 0m).ToList(),
            "VALOR_DESCUENTO" => suaList.Where(s => s.DifferenceType == ConfrontaDifferenceType.DiferenciaAmortizacionInfonavit || s.InfonavitEbaAmount != s.InternalPayrollAmount).ToList(),
            _ => suaList
        };

        var imssRows = filteredDisc.Select(d => new EmployeeConfrontaRowLegacyDto(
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

        var suaRows = filteredSua.Select(s => new EmployeeConfrontaRowLegacyDto(
            s.Id,
            "SUA",
            $"{category}-{s.FiscalYear}-{s.MonthNumber:D2}",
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

    public async Task<Result<FonacotConfrontaReportResultLegacyDto>> QueryFonacotConfrontaReportLegacyAsync(
        int companyId,
        string? employeeSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FonacotConfrontaReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var creditsQuery = _context.FonacotRetentionCredits
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId);

        var discQuery = _context.ImssConfrontaDiscrepancies
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && d.DiscrepancyType.Contains("FONACOT"));

        if (!string.IsNullOrWhiteSpace(employeeSearch))
        {
            var term = employeeSearch.Trim();
            creditsQuery = creditsQuery.Where(c =>
                c.EmployeeName.Contains(term) ||
                c.EmployeeNumber.Contains(term) ||
                c.CreditNumber.Contains(term));
            discQuery = discQuery.Where(d =>
                d.EmployeeFullName.Contains(term) ||
                d.EmployeeNumber.Contains(term));
        }

        var credits = await creditsQuery.OrderBy(c => c.EmployeeName).ToListAsync(ct);
        var discrepancies = await discQuery.OrderByDescending(d => d.Id).ToListAsync(ct);

        var creditRows = credits.Select(c => new FonacotConfrontaItemLegacyDto(
            c.Id,
            "FONACOT_CREDITS",
            c.CreditNumber,
            c.EmployeeNumber,
            c.EmployeeName,
            c.Rfc,
            c.MonthlyRetentionAmount,
            c.TotalRetainedSoFar,
            c.OutstandingBalance,
            c.Status.ToString(),
            c.ConfrontaDiscrepancyNotes ?? string.Empty)).ToList();

        var discRows = discrepancies.Select(d => new FonacotConfrontaItemLegacyDto(
            d.Id,
            "FONACOT_DISCREPANCY",
            d.DiscrepancyFolio,
            d.EmployeeNumber,
            d.EmployeeFullName,
            d.Curp,
            d.ErpValue,
            d.ImssValue,
            d.VarianceAmount,
            d.Status,
            d.ResolutionNotes)).ToList();

        var excelRows = creditRows.Concat(discRows).ToList();

        return Result<FonacotConfrontaReportResultLegacyDto>.Success(
            new FonacotConfrontaReportResultLegacyDto(
                companyId,
                creditRows.Count,
                excelRows.Count,
                credits.Sum(c => c.OutstandingBalance),
                discrepancies.Sum(d => Math.Abs(d.VarianceAmount)),
                creditRows,
                excelRows));
    }
}
