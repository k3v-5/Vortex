using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<TripSettlementDetailWave09Dto>> EditOrDeleteTripAdvanceExpenseWave09Async(
        int companyId, EditTripAdvanceExpenseWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var exp = await _dbContext.TripExpenseVouchers
            .FirstOrDefaultAsync(e => e.Id == request.ExpenseId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (exp == null)
            return Result<TripSettlementDetailWave09Dto>.Failure("Gasto de viatico no encontrado.", "EXPENSE_NOT_FOUND");

        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            exp.IsDeleted = true;
            exp.DeletedAtUtc = now;
            exp.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        }
        else
        {
            exp.SubtotalAmount = request.SubtotalAmount;
            exp.VatAmount = request.VatAmount;
            exp.TotalAmount = request.SubtotalAmount + request.VatAmount;
            exp.UpdatedAtUtc = now;
            exp.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripSettlementDetailWave09Dto>.Success(new TripSettlementDetailWave09Dto(
            exp.Id, exp.TripAdvanceRequestId, exp.ExpenseCategory, exp.SubtotalAmount, exp.VatAmount, exp.TotalAmount));
    }

    public async Task<Result<IReadOnlyList<TripSettlementDetailWave09Dto>>> GetTripSettlementDetailsWave09Async(
        int companyId, int tripAdvanceRequestId, CancellationToken ct = default)
    {
        var list = await _dbContext.TripExpenseVouchers
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && e.TripAdvanceRequestId == tripAdvanceRequestId && !e.IsDeleted)
            .OrderBy(e => e.ExpenseDateUtc)
            .Select(e => new TripSettlementDetailWave09Dto(
                e.Id, e.TripAdvanceRequestId, e.ExpenseCategory, e.SubtotalAmount, e.VatAmount, e.TotalAmount))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripSettlementDetailWave09Dto>>.Success(list);
    }
}
