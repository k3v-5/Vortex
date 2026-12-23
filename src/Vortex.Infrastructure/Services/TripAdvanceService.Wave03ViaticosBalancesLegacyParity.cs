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

public partial class TripAdvanceService
{
    public async Task<Result<ViaticosBalancesSummaryReportWave03Dto>> QueryViaticosBalancesSummaryWave03Async(
        int companyId,
        string? operatorSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ViaticosBalancesSummaryReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var advancesQuery = _dbContext.TripAdvanceRequests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(operatorSearch))
            advancesQuery = advancesQuery.Where(a => a.OperatorName.Contains(operatorSearch.Trim()));

        var advances = await advancesQuery.ToListAsync(ct);
        var advanceIds = advances.Select(a => a.Id).ToList();

        var voucheredByAdvance = advanceIds.Count == 0
            ? new Dictionary<int, decimal>()
            : await _dbContext.TripExpenseVouchers
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(v => !v.IsDeleted && v.CompanyId == companyId && advanceIds.Contains(v.TripAdvanceRequestId))
                .GroupBy(v => v.TripAdvanceRequestId)
                .Select(g => new { g.Key, Total = g.Sum(x => x.TotalAmount) })
                .ToDictionaryAsync(x => x.Key, x => x.Total, ct);

        var items = advances
            .GroupBy(a => new { a.OperatorEmployeeId, a.OperatorName })
            .OrderBy(g => g.Key.OperatorName)
            .Select(g =>
            {
                var advTotal = g.Sum(x => x.TotalRequestedAmount);
                var vouTotal = g.Sum(x => voucheredByAdvance.TryGetValue(x.Id, out var vt) ? vt : 0m);
                return new ViaticosBalanceSummaryItemWave03Dto(
                    g.Key.OperatorEmployeeId,
                    g.Key.OperatorName,
                    g.Count(),
                    advTotal,
                    vouTotal,
                    advTotal - vouTotal);
            }).ToList();

        return Result<ViaticosBalancesSummaryReportWave03Dto>.Success(
            new ViaticosBalancesSummaryReportWave03Dto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalAdvancedAmount),
                items.Sum(i => i.TotalVoucheredAmount),
                items.Sum(i => i.PendingBalanceAmount),
                items));
    }

    public async Task<Result<ViaticosVouchersReviewReportWave03Dto>> QueryViaticosVouchersReviewWave03Async(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        bool? fiscalOnly = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ViaticosVouchersReviewReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var advances = await _dbContext.TripAdvanceRequests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId)
            .ToDictionaryAsync(a => a.Id, ct);

        var query = _dbContext.TripExpenseVouchers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(v => !v.IsDeleted && v.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(v => v.ExpenseDateUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(v => v.ExpenseDateUtc <= e);
        }

        if (fiscalOnly == true)
            query = query.Where(v => v.IsFiscalCfdi);

        var rows = await query.OrderByDescending(v => v.ExpenseDateUtc).ToListAsync(ct);

        var items = rows.Select(v =>
        {
            advances.TryGetValue(v.TripAdvanceRequestId, out var adv);
            return new ViaticoVoucherReviewItemWave03Dto(
                v.Id,
                v.TripAdvanceRequestId,
                adv?.AdvanceFolio ?? string.Empty,
                adv?.OperatorName ?? string.Empty,
                v.ExpenseCategory,
                v.IsFiscalCfdi,
                v.CfdiUuid,
                v.VendorRfc,
                v.ExpenseDateUtc,
                v.TotalAmount,
                v.IsDeductible);
        }).ToList();

        return Result<ViaticosVouchersReviewReportWave03Dto>.Success(
            new ViaticosVouchersReviewReportWave03Dto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalAmount),
                items.Where(i => i.IsDeductible).Sum(i => i.TotalAmount),
                items));
    }

    public async Task<Result<ConvertViaticosToAgreementWave03Response>> ConvertViaticosBalanceToAgreementWave03Async(
        int companyId,
        ConvertViaticosToAgreementWave03Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.OperatorEmployeeId <= 0 || request.Amount <= 0m)
            return Result<ConvertViaticosToAgreementWave03Response>.Failure("Datos inválidos para generar convenio.", "VALIDATION_ERROR");

        var now = DateTime.UtcNow;
        var installments = request.Installments <= 0 ? 4 : request.Installments;
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var loan = new EmployeeLoan
        {
            CompanyId = companyId,
            EmployeeId = request.OperatorEmployeeId,
            EmployeeNumber = $"OP-{request.OperatorEmployeeId}",
            EmployeeName = request.OperatorName,
            Folio = $"CONV-VIA-{now:HHmmssfff}",
            LoanType = "CONVENIO_VIATICOS",
            RequestDate = now,
            PrincipalAmount = request.Amount,
            InterestRate = 0m,
            TotalInstallments = installments,
            InstallmentAmount = Math.Round(request.Amount / installments, 2),
            TotalRepaid = 0m,
            RemainingBalance = request.Amount,
            Status = "AUTORIZADO",
            AuthorizedBy = user,
            AuthorizedAtUtc = now,
            CreatedBy = user,
            CreatedAtUtc = now
        };
        _dbContext.EmployeeLoans.Add(loan);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ConvertViaticosToAgreementWave03Response>.Success(
            new ConvertViaticosToAgreementWave03Response(loan.Id, loan.Folio, loan.PrincipalAmount, "El convenio fue creado correctamente"));
    }
}
