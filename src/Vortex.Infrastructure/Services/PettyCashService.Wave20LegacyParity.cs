using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<string>> RequestPettyCashReplenishmentWave20Async(
        PettyCashReplenishmentWave20Request request,
        CancellationToken cancellationToken = default)
    {
        var fund = await _context.PettyCashFunds
            .FirstOrDefaultAsync(f => f.CompanyId == request.CompanyId && f.Id == request.FundId && !f.IsDeleted, cancellationToken);
        if (fund is null)
        {
            return Result<string>.Failure($"Caja chica {request.FundId} no encontrada.");
        }

        fund.PendingReplenishmentAmount += request.RequestedAmount;
        fund.Notes = string.IsNullOrWhiteSpace(request.Notes) ? fund.Notes : request.Notes.Trim();
        fund.UpdatedAtUtc = DateTime.UtcNow;
        fund.UpdatedBy = "system";

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Reposicion solicitada para caja {fund.FundCode} (${request.RequestedAmount:0.00}).");
    }
}
