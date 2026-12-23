using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> ReopenTripOrEditDatesWave18Async(
        ReopenTripOrEditDatesWave18Request request,
        CancellationToken cancellationToken = default)
    {
        if (request.IsInvoiced)
        {
            return Result<string>.Failure("El viaje ha sido facturado, por lo que no es posible reabrirlo");
        }

        var hasClosedPeriod = await _context.AccountingPeriods
            .AsNoTracking()
            .AnyAsync(p => p.CompanyId == request.CompanyId
                && request.NewStartDateUtc >= p.StartDateUtc
                && request.NewStartDateUtc <= p.EndDateUtc
                && p.Status != "ABIERTO", cancellationToken);

        if (hasClosedPeriod)
        {
            return Result<string>.Failure("La fecha que se selecciono tiene el periodo cerrado. Favor de revisar.");
        }

        var trip = await _context.TripLogs
            .FirstOrDefaultAsync(t => t.Id == request.TripLogId && t.CompanyId == request.CompanyId, cancellationToken);
        if (trip is null)
        {
            return Result<string>.Failure($"Viaje {request.TripLogId} no encontrado.");
        }

        trip.ScheduledDepartureUtc = request.NewStartDateUtc;
        if (request.NewEndDateUtc.HasValue)
        {
            trip.ScheduledArrivalUtc = request.NewEndDateUtc.Value;
        }
        if (!string.IsNullOrWhiteSpace(request.NewOperatorName))
        {
            trip.DriverFullName = request.NewOperatorName.Trim();
        }
        trip.CurrentStatus = OperationalTripStatus.PROGRAMADO;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("El viaje ha sido abierto exitosamente");
    }
}
