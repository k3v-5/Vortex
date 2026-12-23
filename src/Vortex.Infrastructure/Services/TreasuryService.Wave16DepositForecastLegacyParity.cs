using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<int>> ReconcileDepositOrForecastWave16Async(
        int companyId, ReconcileBankDepositWave16Request request, string user = "system", CancellationToken ct = default)
    {
        var refNo = request.ReferenceNumber.Trim();
        var duplicate = await _context.BankMovements
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.BankAccountId == request.BankAccountId && x.ReferenceNumber == refNo, ct);
        if (duplicate)
            return Result<int>.Failure($"Referencias repetidas {refNo}", "DUPLICATE_DEPOSIT_REFERENCE");

        var mov = new BankMovement(
            0,
            companyId,
            request.BankAccountId,
            $"DEP-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            "DEPOSITO",
            "TESORERIA",
            request.Amount,
            request.Concept.Trim(),
            refNo,
            user,
            null);
        _context.BankMovements.Add(mov);
        await _context.SaveChangesAsync(ct);

        return Result<int>.Success(mov.Id);
    }
}
