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
    public async Task<Result<PayrollSettlementIntegrationReportResultLegacyDto>> QueryPayrollSettlementIntegrationReportLegacyAsync(
        int companyId,
        int? periodFrom = null,
        int? periodTo = null,
        string? periodType = null,
        int? settlementId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollSettlementIntegrationReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var periods = await _context.PayrollPeriods
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => !p.IsDeleted && p.CompanyId == companyId)
            .ToListAsync(ct);

        var settlementsQuery = _context.DriverPayrollSettlements
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId);

        if (periodFrom is > 0)
            settlementsQuery = settlementsQuery.Where(s => s.PeriodNumber >= periodFrom.Value);

        if (periodTo is > 0)
            settlementsQuery = settlementsQuery.Where(s => s.PeriodNumber <= periodTo.Value);

        if (settlementId is > 0)
            settlementsQuery = settlementsQuery.Where(s => s.Id == settlementId.Value);

        var settlements = await settlementsQuery
            .OrderByDescending(s => s.SettlementDateUtc)
            .ToListAsync(ct);

        var periodMap = periods
            .GroupBy(p => p.PeriodNumber)
            .ToDictionary(g => g.Key, g => g.First());

        var items = new List<PayrollSettlementIntegrationItemLegacyDto>();
        foreach (var s in settlements)
        {
            periodMap.TryGetValue(s.PeriodNumber, out var matchedPeriod);
            var matchedType = matchedPeriod?.PeriodType ?? "SEMANAL";
            if (!string.IsNullOrWhiteSpace(periodType) && !string.Equals(matchedType, periodType.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;

            items.Add(new PayrollSettlementIntegrationItemLegacyDto(
                s.Id,
                s.SettlementFolio,
                s.PeriodNumber,
                matchedPeriod?.Code ?? $"P-{s.PeriodNumber}",
                matchedType,
                s.DriverEmployeeId,
                s.DriverFullName,
                s.SettlementDateUtc,
                s.TotalPerceptions,
                s.TotalDeductions,
                s.NetPayableAmount,
                s.Status.ToString()));
        }

        return Result<PayrollSettlementIntegrationReportResultLegacyDto>.Success(
            new PayrollSettlementIntegrationReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalPerceptions),
                items.Sum(i => i.TotalDeductions),
                items.Sum(i => i.NetPayableAmount),
                items));
    }

    public async Task<Result<OperatorsByTaxTypeReportResultLegacyDto>> QueryOperatorsByTaxTypeReportLegacyAsync(
        int companyId,
        string? deductionOrTaxFilter = null,
        string? driverSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperatorsByTaxTypeReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.DriverPayrollSettlements
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(driverSearch))
        {
            var term = driverSearch.Trim();
            query = query.Where(s => s.DriverFullName.Contains(term) || s.DriverRfc.Contains(term));
        }

        var normFilter = deductionOrTaxFilter?.Trim().ToUpperInvariant() ?? "ALL";
        if (normFilter == "FISCAL")
            query = query.Where(s => s.NetFiscalAmount > 0m || s.TaxWithholdings > 0m);
        else if (normFilter == "NO_FISCAL")
            query = query.Where(s => s.NetNonFiscalAmount > 0m);
        else if (normFilter == "RETENCION")
            query = query.Where(s => s.TaxWithholdings > 0m);

        var items = await query
            .OrderByDescending(s => s.SettlementDateUtc)
            .Select(s => new OperatorByTaxTypeItemLegacyDto(
                s.Id,
                s.SettlementFolio,
                s.DriverEmployeeId,
                s.DriverFullName,
                s.DriverRfc,
                s.SettlementDateUtc,
                s.TotalPerceptions,
                s.TaxWithholdings,
                s.NetFiscalAmount,
                s.NetNonFiscalAmount,
                s.NetPayableAmount,
                s.Status.ToString()))
            .ToListAsync(ct);

        return Result<OperatorsByTaxTypeReportResultLegacyDto>.Success(
            new OperatorsByTaxTypeReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.TaxWithholdings),
                items.Sum(i => i.NetFiscalAmount),
                items.Sum(i => i.NetNonFiscalAmount),
                items));
    }

    public async Task<Result<ReceiptsOriginReportResultLegacyDto>> QueryReceiptsOriginReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? operatorId = null,
        string? calculationToken = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReceiptsOriginReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var recQuery = _context.PayrollReceipts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.ReceiptDate >= start && r.ReceiptDate <= end);

        var liqQuery = _context.DriverPayrollSettlements
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId && s.SettlementDateUtc >= start && s.SettlementDateUtc <= end);

        if (operatorId is > 0)
        {
            recQuery = recQuery.Where(r => r.EmployeeId == operatorId.Value);
            liqQuery = liqQuery.Where(s => s.DriverEmployeeId == operatorId.Value);
        }

        if (!string.IsNullOrWhiteSpace(calculationToken))
        {
            var tok = calculationToken.Trim();
            recQuery = recQuery.Where(r => (r.PaymentReference != null && r.PaymentReference.Contains(tok)) || r.Folio.Contains(tok));
            liqQuery = liqQuery.Where(s => (s.BankLayoutToken != null && s.BankLayoutToken.Contains(tok)) || s.SettlementFolio.Contains(tok));
        }

        var recItems = await recQuery
            .Select(r => new ReceiptOriginItemLegacyDto(
                r.Id,
                "NOMINA",
                r.Folio,
                r.EmployeeId,
                r.EmployeeName,
                r.ReceiptDate,
                r.PaymentReference ?? r.Folio,
                r.NetPay,
                r.Status))
            .ToListAsync(ct);

        var liqItems = await liqQuery
            .Select(s => new ReceiptOriginItemLegacyDto(
                s.Id,
                "LIQUIDACION",
                s.SettlementFolio,
                s.DriverEmployeeId,
                s.DriverFullName,
                s.SettlementDateUtc,
                s.BankLayoutToken ?? s.SettlementFolio,
                s.NetPayableAmount,
                s.Status.ToString()))
            .ToListAsync(ct);

        var combined = recItems.Concat(liqItems)
            .OrderByDescending(i => i.DocumentDateUtc)
            .ThenByDescending(i => i.RecordId)
            .ToList();

        return Result<ReceiptsOriginReportResultLegacyDto>.Success(
            new ReceiptsOriginReportResultLegacyDto(
                companyId,
                start,
                end,
                combined.Count,
                combined.Sum(i => i.NetAmount),
                combined));
    }
}
