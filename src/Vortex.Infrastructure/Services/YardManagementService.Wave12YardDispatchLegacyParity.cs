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
    public Task<Result<string>> DispatchOrCancelYardAssignmentWave12Async(
        int companyId, YardDispatchOrCancelWave12Request request, string user = "system", CancellationToken ct = default)
        => DispatchOrCancelYardCoreWave12Async(_context, companyId, request, user, ct);

    internal static async Task<Result<string>> DispatchOrCancelYardCoreWave12Async(
        VortexDbContext db, int companyId, YardDispatchOrCancelWave12Request request, string user, CancellationToken ct)
    {
        var order = await db.AssignmentOrders
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Asignacion de patio no encontrada.", "ORDER_NOT_FOUND");

        var act = request.YardAction.Trim().ToUpperInvariant();
        var nextStatus = act == "CANCELAR" ? "CANCELADA_PATIO" : $"DESPACHADA_PATIO:{request.YardCode.Trim()}";
        order.UpdateStatus(nextStatus, string.IsNullOrWhiteSpace(user) ? "system" : user);
        order.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        return Result<string>.Success($"Patio {request.YardCode}: {order.Folio} -> {order.Status}.");
    }
}
