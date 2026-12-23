using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<int>> CreateIncomeOrExpenseMovementWave17Async(
        int companyId, TreasuryIncomeExpenseWave17Request request, string user = "system", CancellationToken ct = default)
    {
        var mov = new BankMovement(
            0,
            companyId,
            request.BankAccountId,
            $"MOV-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            request.IsIncome ? "INGRESO" : "EGRESO",
            "TESORERIA_MANUAL",
            request.Amount,
            request.Concept.Trim(),
            request.ReferenceNumber.Trim(),
            user,
            null);
        _context.BankMovements.Add(mov);
        await _context.SaveChangesAsync(ct);

        return Result<int>.Success(mov.Id);
    }
}
