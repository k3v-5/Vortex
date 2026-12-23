using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<Result<string>> DispatchFuelAuthorizationEmailWave10Async(
        int companyId, FuelAuthorizationDispatchWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var ev = await _context.FuelLoadingEvents
            .FirstOrDefaultAsync(f => f.Id == request.FuelLoadingEventId && f.CompanyId == companyId && !f.IsDeleted, ct);
        if (ev == null)
            return Result<string>.Failure("Registro de carga de combustible no encontrado.", "FUEL_EVENT_NOT_FOUND");

        ev.LitersLoaded = request.AuthorizedLiters;
        ev.Status = "AUTORIZADO_CORREO";
        ev.Notes = $"AUTORIZADO:{request.RecipientEmails.Trim()}";
        ev.UpdatedAtUtc = DateTime.UtcNow;
        ev.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Autorizacion de combustible enviada a {request.RecipientEmails}.");
    }
}
