using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public Task<Result<string>> SettleYardMovementWave17Async(
        int companyId, YardMovementSettleWave17Request request, string user = "system", CancellationToken ct = default)
        => SettleYardMovementCoreWave17Async(_context, companyId, request, user, ct);

    internal static async Task<Result<string>> SettleYardMovementCoreWave17Async(
        VortexDbContext db, int companyId, YardMovementSettleWave17Request request, string user, CancellationToken ct)
    {
        var exec = await db.YardServiceExecutions
            .FirstOrDefaultAsync(x => x.Id == request.YardServiceExecutionId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (exec == null)
            return Result<string>.Failure("Movimiento de patio a liquidar no encontrado.", "YARD_MOVEMENT_NOT_FOUND");

        exec.Status = "LIQUIDADO";
        exec.Notes = $"Recibo {request.ReceiptFolio.Trim()}".Trim();
        exec.UpdatedAtUtc = DateTime.UtcNow;
        exec.UpdatedBy = user;
        await db.SaveChangesAsync(ct);

        return Result<string>.Success($"Movimiento de patio {exec.Id} liquidado con recibo {request.ReceiptFolio.Trim()}.");
    }
}
