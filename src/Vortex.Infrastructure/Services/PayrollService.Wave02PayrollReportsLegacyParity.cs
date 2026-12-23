using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Payroll.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<AguinaldoProvisionsReportWave02Dto>> QueryAguinaldoProvisionsWave02Async(
        int companyId,
        int? fiscalYear = null,
        string? employeeSearch = null,
        string? rfc = null,
        string? department = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AguinaldoProvisionsReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var year = fiscalYear ?? DateTime.UtcNow.Year;
        var employees = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(e => e.Employment)
            .Where(e => !e.IsDeleted && e.CompanyId == companyId)
            .ToDictionaryAsync(e => e.Id, ct);

        var rows = await _dbContext.AnnualBonusCalculations
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId && a.FiscalYear == year)
            .OrderBy(a => a.EmployeeFullName)
            .ToListAsync(ct);

        var items = rows.Select(a =>
        {
            employees.TryGetValue(a.EmployeeId, out var emp);
            return new AguinaldoProvisionItemWave02Dto(
                a.Id,
                a.FiscalYear,
                a.EmployeeId,
                a.EmployeeNumber,
                a.EmployeeFullName,
                emp?.Employment?.Department,
                emp?.Rfc,
                a.DaysWorkedInYear,
                a.DailyBaseSalary,
                a.EntitledBonusDays,
                a.GrossBonusAmount,
                a.ExemptBonusAmount,
                a.TaxableBonusAmount,
                a.IsrWithholdingAmount,
                a.NetBonusAmountToPay,
                a.Status);
        }).Where(i =>
            (string.IsNullOrWhiteSpace(employeeSearch)
                || i.EmployeeFullName.Contains(employeeSearch.Trim(), StringComparison.OrdinalIgnoreCase)
                || i.EmployeeNumber.Contains(employeeSearch.Trim(), StringComparison.OrdinalIgnoreCase))
            && (string.IsNullOrWhiteSpace(rfc)
                || (!string.IsNullOrWhiteSpace(i.Rfc) && i.Rfc.Contains(rfc.Trim(), StringComparison.OrdinalIgnoreCase)))
            && (string.IsNullOrWhiteSpace(department)
                || (!string.IsNullOrWhiteSpace(i.Department) && i.Department.Contains(department.Trim(), StringComparison.OrdinalIgnoreCase)))
            && (string.IsNullOrWhiteSpace(status)
                || string.Equals(i.Status, status.Trim(), StringComparison.OrdinalIgnoreCase)))
            .ToList();

        return Result<AguinaldoProvisionsReportWave02Dto>.Success(
            new AguinaldoProvisionsReportWave02Dto(
                companyId,
                year,
                items.Count,
                items.Sum(i => i.GrossBonusAmount),
                items.Sum(i => i.ExemptBonusAmount),
                items.Sum(i => i.TaxableBonusAmount),
                items.Sum(i => i.IsrWithholdingAmount),
                items.Sum(i => i.NetBonusAmountToPay),
                items));
    }

    public async Task<Result<StampedPayrollReceiptsReportWave02Dto>> QueryStampedPayrollReceiptsWave02Async(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? folio = null,
        string? series = null,
        int? employeeId = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<StampedPayrollReceiptsReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollReceipts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(r => r.ReceiptDate >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(r => r.ReceiptDate <= e);
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(r => r.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(series))
        {
            var term = series.Trim();
            query = query.Where(r => r.Series.Contains(term));
        }

        if (employeeId is > 0)
            query = query.Where(r => r.EmployeeId == employeeId.Value);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(r => r.Status.ToUpper() == st);
        }

        var items = await query
            .OrderByDescending(r => r.ReceiptDate)
            .ThenByDescending(r => r.Id)
            .Select(r => new StampedPayrollReceiptItemWave02Dto(
                r.Id,
                r.PayrollPeriodId,
                r.EmployeeId,
                r.EmployeeNumber,
                r.EmployeeName,
                r.Department,
                r.Series,
                r.Folio,
                r.ReceiptDate,
                r.TotalPerceptions,
                r.TotalDeductions,
                r.NetPay,
                r.Status,
                r.AuthorizedAtUtc))
            .ToListAsync(ct);

        return Result<StampedPayrollReceiptsReportWave02Dto>.Success(
            new StampedPayrollReceiptsReportWave02Dto(companyId, items.Count, items.Sum(i => i.NetPay), items));
    }

    public async Task<Result<StampPayrollReceiptsWave02Response>> StampPayrollReceiptsWave02Async(
        int companyId,
        StampPayrollReceiptsWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.ReceiptIds is null || request.ReceiptIds.Count == 0)
            return Result<StampPayrollReceiptsWave02Response>.Failure("Debe seleccionar al menos un recibo de nómina.", "VALIDATION_ERROR");

        var receipts = await _dbContext.PayrollReceipts
            .IgnoreQueryFilters()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && request.ReceiptIds.Contains(r.Id))
            .ToListAsync(ct);

        if (receipts.Count == 0)
            return Result<StampPayrollReceiptsWave02Response>.Failure("No se encontraron recibos válidos para timbrar.", "NOT_FOUND");

        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;

        foreach (var r in receipts)
        {
            r.Status = "TIMBRADO";
            r.AuthorizedBy = user;
            r.AuthorizedAtUtc = now;
            r.UpdatedBy = user;
            r.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<StampPayrollReceiptsWave02Response>.Success(
            new StampPayrollReceiptsWave02Response(receipts.Count, "Recibo Generados."));
    }

    public async Task<Result<PayrollXmlStampingReportWave02Dto>> QueryPayrollXmlStampingReportWave02Async(
        int companyId,
        string? periodType = null,
        int? periodIdFrom = null,
        int? periodIdTo = null,
        string? employeeSearch = null,
        string? department = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollXmlStampingReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var periodsQuery = _dbContext.PayrollPeriods
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => !p.IsDeleted && p.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(periodType))
        {
            var pt = periodType.Trim().ToUpperInvariant();
            periodsQuery = periodsQuery.Where(p => p.PeriodType.ToUpper() == pt);
        }

        var periods = await periodsQuery.OrderByDescending(p => p.StartDate).ToDictionaryAsync(p => p.Id, ct);
        var defaultPeriod = periods.Values.OrderByDescending(p => p.StartDate).FirstOrDefault();

        var receiptQuery = _dbContext.PayrollReceipts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId);

        if (periodIdFrom is > 0)
            receiptQuery = receiptQuery.Where(r => r.PayrollPeriodId >= periodIdFrom.Value);

        if (periodIdTo is > 0)
            receiptQuery = receiptQuery.Where(r => r.PayrollPeriodId <= periodIdTo.Value);

        if (!string.IsNullOrWhiteSpace(department))
        {
            var dept = department.Trim();
            receiptQuery = receiptQuery.Where(r => r.Department.Contains(dept));
        }

        var raw = await receiptQuery.OrderByDescending(r => r.ReceiptDate).ToListAsync(ct);

        var items = raw
            .Where(r => periods.ContainsKey(r.PayrollPeriodId))
            .Where(r => string.IsNullOrWhiteSpace(employeeSearch)
                || r.EmployeeName.Contains(employeeSearch.Trim(), StringComparison.OrdinalIgnoreCase)
                || r.EmployeeNumber.Contains(employeeSearch.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(r =>
            {
                var p = periods[r.PayrollPeriodId];
                return new PayrollXmlStampingItemWave02Dto(
                    r.Id,
                    r.PayrollPeriodId,
                    p.Code,
                    p.PeriodType,
                    r.EmployeeId,
                    r.EmployeeNumber,
                    r.EmployeeName,
                    r.Department,
                    r.Series,
                    r.Folio,
                    r.ReceiptDate,
                    r.NetPay,
                    r.Status);
            }).ToList();

        return Result<PayrollXmlStampingReportWave02Dto>.Success(
            new PayrollXmlStampingReportWave02Dto(
                companyId,
                defaultPeriod?.Id,
                defaultPeriod?.Code,
                items.Count,
                items.Sum(i => i.NetPay),
                items));
    }

    public async Task<Result<WorkersMasterReportWave02Dto>> QueryWorkersMasterReportWave02Async(
        int companyId,
        string? employeeNumber = null,
        string? fullName = null,
        string? rfc = null,
        string? curp = null,
        string? nss = null,
        string? clabe = null,
        string? bankAccount = null,
        string? postalCode = null,
        string? department = null,
        string? position = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkersMasterReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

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

        if (!string.IsNullOrWhiteSpace(rfc))
            query = query.Where(e => e.Rfc.Contains(rfc.Trim()));

        if (!string.IsNullOrWhiteSpace(curp))
            query = query.Where(e => e.Curp.Contains(curp.Trim()));

        if (!string.IsNullOrWhiteSpace(postalCode))
            query = query.Where(e => e.AddressPostalCode.Contains(postalCode.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(e => e.Status == status.Trim());

        var rows = await query.OrderBy(e => e.FullName).ToListAsync(ct);

        var items = rows.Where(e =>
            (string.IsNullOrWhiteSpace(nss) || (e.SocialSecurity?.Nss ?? string.Empty).Contains(nss.Trim(), StringComparison.OrdinalIgnoreCase))
            && (string.IsNullOrWhiteSpace(clabe) || (e.Employment?.Clabe ?? string.Empty).Contains(clabe.Trim(), StringComparison.OrdinalIgnoreCase))
            && (string.IsNullOrWhiteSpace(bankAccount) || (e.Employment?.BankAccount ?? string.Empty).Contains(bankAccount.Trim(), StringComparison.OrdinalIgnoreCase))
            && (string.IsNullOrWhiteSpace(department) || (e.Employment?.Department ?? string.Empty).Contains(department.Trim(), StringComparison.OrdinalIgnoreCase))
            && (string.IsNullOrWhiteSpace(position) || (e.Employment?.Position ?? string.Empty).Contains(position.Trim(), StringComparison.OrdinalIgnoreCase)))
            .Select(e => new WorkerMasterReportItemWave02Dto(
                e.Id,
                e.EmployeeNumber,
                e.FullName,
                e.Rfc,
                e.Curp,
                e.SocialSecurity?.Nss,
                e.Employment?.Department,
                e.Employment?.Position,
                e.JobTitle,
                e.Employment?.Clabe,
                e.Employment?.BankAccount,
                e.AddressPostalCode,
                e.Employment?.DailySalary ?? 0m,
                e.Status))
            .ToList();

        return Result<WorkersMasterReportWave02Dto>.Success(new WorkersMasterReportWave02Dto(companyId, items.Count, items));
    }
}
