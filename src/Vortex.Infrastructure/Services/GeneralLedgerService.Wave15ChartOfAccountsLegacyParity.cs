using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<int>> ManageChartAccountWave15Async(
        int companyId, ChartAccountManageWave15Request request, string user = "system", CancellationToken ct = default)
    {
        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "DELETE" && request.AccountId.HasValue)
        {
            var existing = await _dbContext.AccountingAccounts
                .FirstOrDefaultAsync(x => x.Id == request.AccountId.Value && x.CompanyId == companyId && x.Status != "INACTIVA", ct);
            if (existing == null)
                return Result<int>.Failure("Cuenta contable no encontrada.", "ACCOUNT_NOT_FOUND");

            existing.Status = "INACTIVA";
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(existing.Id);
        }

        var acct = new AccountingAccount
        {
            CompanyId = companyId,
            AccountNumber = request.AccountNumber.Trim(),
            AccountName = request.AccountName.Trim(),
            Nature = request.Nature.Trim().ToUpperInvariant().StartsWith("A") ? "Acreedora" : "Deudora",
            IsAffectable = request.IsAffectable,
            Status = "Activa",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.AccountingAccounts.Add(acct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success(acct.Id);
    }
}
