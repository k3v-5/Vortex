using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> UpdateAssignmentTripStatusWave11Async(
        int companyId, UpdateTripAssignmentStatusWave11Request request, string user = "system", CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.NewStatus))
            return Result<string>.Failure("Es necesario seleccionar los estatus", "STATUS_REQUIRED");

        if (request.RequiresAllLocalities && (request.SelectedLocalities == null || request.SelectedLocalities.Count == 0))
            return Result<string>.Failure("Es necesario seleccionar todas las localidades", "LOCALITIES_REQUIRED");

        var order = await _context.AssignmentOrders
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("El estatus no fue actualizado", "ORDER_NOT_FOUND");

        var targetStatus = request.IsIncident ? $"SINIESTRO:{request.NewStatus.Trim().ToUpperInvariant()}" : request.NewStatus.Trim().ToUpperInvariant();
        order.UpdateStatus(targetStatus, string.IsNullOrWhiteSpace(user) ? "system" : user);
        order.UpdatedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("El estatus ha sido actualizado");
    }
}
