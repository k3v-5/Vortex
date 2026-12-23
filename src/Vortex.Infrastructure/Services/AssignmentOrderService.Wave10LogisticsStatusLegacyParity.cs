using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> UpdateLogisticsTrackingAndStatusWave10Async(
        int companyId, UpdateLogisticsTrackingWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var obs = new TripLogObservation
        {
            CompanyId = companyId,
            TripLogId = request.TripLogId,
            Category = string.IsNullOrWhiteSpace(request.Category) ? "LOGISTICA" : request.Category.Trim(),
            Title = request.FinishRoute ? "FINALIZA_VIAJE" : "SEGUIMIENTO",
            Comments = request.Comments.Trim(),
            RecordedAtUtc = now,
            RecordedBy = string.IsNullOrWhiteSpace(user) ? "system" : user,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };
        _context.TripLogObservations.Add(obs);

        if (request.FinishRoute)
        {
            var trip = await _context.TripLogs
                .FirstOrDefaultAsync(t => t.Id == request.TripLogId && t.CompanyId == companyId && !t.IsDeleted, ct);
            if (trip != null)
            {
                trip.IsRouteFinished = true;
                trip.RouteFinishedAtUtc = now;
                trip.RouteFinishedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            }
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Seguimiento logistico actualizado correctamente.");
    }
}
