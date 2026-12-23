using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<string>> RegisterCgiCardOrTeamAdvanceWave22Async(
        CgiAndTeamAdvanceCollectionWave22Request request,
        CancellationToken cancellationToken = default)
    {
        var acct = await _context.BankAccounts
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.Id == request.BankAccountId && !b.IsDeleted, cancellationToken);
        if (acct is null)
        {
            return Result<string>.Failure($"Cuenta bancaria {request.BankAccountId} no encontrada.");
        }

        _context.BankMovements.Add(new BankMovement(
            0,
            request.CompanyId,
            request.BankAccountId,
            $"CGI22-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
            "INGRESO",
            "CGI_TEAM",
            request.Amount,
            $"Cobro {request.CardOrTeamCode.Trim()}",
            request.CardOrTeamCode.Trim()));

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Registro {request.CardOrTeamCode.Trim()} procesado en cuenta {acct.Alias}.");
    }
}
