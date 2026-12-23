using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeService
{
    public async Task<Result<LasherRayaReportResultLegacyDto>> QueryLasherRayaReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? payrollPeriodId = null,
        string? department = null,
        string? employeeSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LasherRayaReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = from r in _context.PayrollReceipts.IgnoreQueryFilters().AsNoTracking()
                    join p in _context.PayrollPeriods.IgnoreQueryFilters().AsNoTracking() on r.PayrollPeriodId equals p.Id
                    where !r.IsDeleted && !p.IsDeleted && r.CompanyId == companyId
                    select new { r, p };

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.r.ReceiptDate >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(x => x.r.ReceiptDate <= e);
        }

        if (payrollPeriodId is > 0)
            query = query.Where(x => x.r.PayrollPeriodId == payrollPeriodId.Value);

        if (!string.IsNullOrWhiteSpace(department))
        {
            var term = department.Trim();
            query = query.Where(x => x.r.Department.Contains(term) || x.r.JobTitle.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(employeeSearch))
        {
            var term = employeeSearch.Trim();
            query = query.Where(x => x.r.EmployeeName.Contains(term) || x.r.EmployeeNumber.Contains(term));
        }

        var items = await query
            .OrderByDescending(x => x.r.ReceiptDate)
            .ThenByDescending(x => x.r.Id)
            .Select(x => new LasherRayaReportItemLegacyDto(
                x.r.Id,
                x.r.PayrollPeriodId,
                x.p.Code,
                x.p.PeriodType,
                x.r.EmployeeId,
                x.r.EmployeeNumber,
                x.r.EmployeeName,
                x.r.JobTitle,
                x.r.Department,
                x.r.ReceiptDate,
                x.r.DaysWorked,
                x.r.TotalPerceptions,
                x.r.TotalDeductions,
                x.r.NetPay,
                x.r.Status))
            .ToListAsync(ct);

        return Result<LasherRayaReportResultLegacyDto>.Success(
            new LasherRayaReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalPerceptions),
                items.Sum(i => i.TotalDeductions),
                items.Sum(i => i.NetPay),
                items));
    }

    public async Task<Result<PayrollConceptsReportResultLegacyDto>> QueryPayrollConceptsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? employeeId = null,
        string? conceptCode = null,
        string? itemType = null,
        bool? fiscalOnly = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollConceptsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = from it in _context.PayrollReceiptItems.IgnoreQueryFilters().AsNoTracking()
                    join r in _context.PayrollReceipts.IgnoreQueryFilters().AsNoTracking() on it.PayrollReceiptId equals r.Id
                    where !it.IsDeleted && !r.IsDeleted && it.CompanyId == companyId && r.ReceiptDate >= start && r.ReceiptDate <= end
                    select new { it, r };

        if (employeeId is > 0)
            query = query.Where(x => x.r.EmployeeId == employeeId.Value);

        if (!string.IsNullOrWhiteSpace(conceptCode))
        {
            var term = conceptCode.Trim();
            query = query.Where(x => x.it.ConceptCode.Contains(term) || x.it.Description.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(itemType))
        {
            var t = itemType.Trim().ToUpperInvariant();
            query = query.Where(x => x.it.ItemType.ToUpper() == t);
        }

        if (fiscalOnly == true)
            query = query.Where(x => x.it.TaxedAmount > 0m);

        var items = await query
            .OrderByDescending(x => x.r.ReceiptDate)
            .ThenByDescending(x => x.it.Id)
            .Select(x => new PayrollConceptsReportItemLegacyDto(
                x.it.Id,
                x.r.Id,
                x.r.Folio,
                x.r.EmployeeId,
                x.r.EmployeeNumber,
                x.r.EmployeeName,
                x.r.ReceiptDate,
                x.it.ItemType,
                x.it.ConceptCode,
                x.it.SatCode,
                x.it.Description,
                x.it.Amount,
                x.it.TaxedAmount,
                x.it.ExemptAmount))
            .ToListAsync(ct);

        return Result<PayrollConceptsReportResultLegacyDto>.Success(
            new PayrollConceptsReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.Amount),
                items.Sum(i => i.TaxedAmount),
                items.Sum(i => i.ExemptAmount),
                items));
    }

    public async Task<Result<PayrollScheduledDeductionsReportResultLegacyDto>> QueryPayrollScheduledDeductionsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? employeeId = null,
        string? employeeName = null,
        string? conceptOrLoanType = null,
        string? status = null,
        string? payrollNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollScheduledDeductionsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var loanQuery = _context.EmployeeLoans
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(l => !l.IsDeleted && l.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            loanQuery = loanQuery.Where(l => l.RequestDate >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            loanQuery = loanQuery.Where(l => l.RequestDate <= e);
        }

        if (employeeId is > 0)
            loanQuery = loanQuery.Where(l => l.EmployeeId == employeeId.Value);

        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var term = employeeName.Trim();
            loanQuery = loanQuery.Where(l => l.EmployeeName.Contains(term) || l.EmployeeNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(conceptOrLoanType))
        {
            var term = conceptOrLoanType.Trim();
            loanQuery = loanQuery.Where(l => l.LoanType.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            loanQuery = loanQuery.Where(l => l.Status.ToUpper() == st);
        }

        if (!string.IsNullOrWhiteSpace(payrollNumber))
        {
            var term = payrollNumber.Trim();
            loanQuery = loanQuery.Where(l => l.Folio.Contains(term));
        }

        var items = await loanQuery
            .OrderByDescending(l => l.RequestDate)
            .Select(l => new PayrollScheduledDeductionItemLegacyDto(
                l.Id,
                "LOAN_DEDUCTION",
                l.Folio,
                l.EmployeeId,
                l.EmployeeNumber,
                l.EmployeeName,
                l.LoanType,
                l.RequestDate,
                l.PrincipalAmount,
                l.InstallmentAmount,
                l.TotalRepaid,
                l.RemainingBalance,
                l.Status))
            .ToListAsync(ct);

        return Result<PayrollScheduledDeductionsReportResultLegacyDto>.Success(
            new PayrollScheduledDeductionsReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.PrincipalOrTotalAmount),
                items.Sum(i => i.TotalRepaidAmount),
                items.Sum(i => i.RemainingBalanceAmount),
                items));
    }
}
