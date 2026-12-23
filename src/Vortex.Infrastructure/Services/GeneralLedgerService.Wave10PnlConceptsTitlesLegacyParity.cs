using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<IReadOnlyList<PnlConceptDetailWave10Dto>>> GetPnlConceptDetailsWave10Async(
        int companyId, string? parentAccountPrefix = null, CancellationToken ct = default)
    {
        var q = _dbContext.GeneralLedgerAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.IsActive);

        if (!string.IsNullOrWhiteSpace(parentAccountPrefix))
            q = q.Where(a => a.AccountCode.StartsWith(parentAccountPrefix));

        var list = await q
            .OrderBy(a => a.AccountCode)
            .Take(100)
            .Select(a => new PnlConceptDetailWave10Dto(a.Id, a.AccountCode, a.AccountName, a.SatGroupCode, a.SatGroupDescription))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PnlConceptDetailWave10Dto>>.Success(list);
    }

    public async Task<Result<string>> BindPnlStatementTitleWave10Async(
        int companyId, BindPnlTitleWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var acct = await _dbContext.GeneralLedgerAccounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (acct == null)
            return Result<string>.Failure("Cuenta contable no encontrada.", "ACCOUNT_NOT_FOUND");

        acct.SatGroupDescription = request.StatementTitleGroup.Trim();
        acct.UpdatedAtUtc = DateTime.UtcNow;
        acct.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Titulo '{acct.SatGroupDescription}' relacionado a cuenta {acct.AccountCode}.");
    }
}
