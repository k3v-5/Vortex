using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<GeofenceAlertRowDto>>> ListGeofenceAlertsLegacyAsync(
        int companyId,
        string? severity = null,
        string? alertType = null,
        bool? isAcknowledged = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<GeofenceAlertRowDto>>.Failure("Empresa requerida.");

        var query = _context.TelemetryAlertEvents
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(severity) && !string.Equals(severity.Trim(), "TODAS", StringComparison.OrdinalIgnoreCase))
        {
            string cleanSev = severity.Trim().ToUpperInvariant();
            query = query.Where(a => a.Severity.ToUpper() == cleanSev);
        }

        if (!string.IsNullOrWhiteSpace(alertType) && !string.Equals(alertType.Trim(), "TODAS", StringComparison.OrdinalIgnoreCase))
        {
            string cleanType = alertType.Trim().ToUpperInvariant();
            query = query.Where(a => a.AlertType.ToUpper() == cleanType);
        }

        if (isAcknowledged.HasValue)
            query = query.Where(a => a.IsAcknowledged == isAcknowledged.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string s = search.Trim();
            query = query.Where(a =>
                a.UnitEconomicNumber.Contains(s) ||
                a.Message.Contains(s) ||
                (a.GeofenceName != null && a.GeofenceName.Contains(s)));
        }

        var rawList = await query
            .OrderByDescending(a => a.TimestampUtc)
            .ToListAsync(ct);

        var rows = rawList.Select(MapGeofenceAlertDto).ToList();
        return Result<IReadOnlyList<GeofenceAlertRowDto>>.Success(rows);
    }

    public async Task<Result<GeofenceAlertRowDto>> AcknowledgeGeofenceAlertLegacyAsync(
        int companyId,
        int alertId,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GeofenceAlertRowDto>.Failure("Empresa requerida.");

        var alert = await _context.TelemetryAlertEvents
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == alertId && !a.IsDeleted, ct);
        if (alert is null)
            return Result<GeofenceAlertRowDto>.Failure("Alerta de geocerca no encontrada.", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var now = DateTime.UtcNow;

        alert.IsAcknowledged = true;
        alert.AcknowledgedBy = cleanActor;
        alert.AcknowledgedAtUtc = now;
        alert.UpdatedBy = cleanActor;
        alert.UpdatedAtUtc = now;

        await _context.SaveChangesAsync(ct);
        return Result<GeofenceAlertRowDto>.Success(MapGeofenceAlertDto(alert));
    }

    private static GeofenceAlertRowDto MapGeofenceAlertDto(TelemetryAlertEvent a) => new(
        a.Id,
        a.CompanyId,
        a.UnitId,
        a.UnitEconomicNumber,
        a.AlertType,
        a.Severity,
        a.GeofenceName,
        a.TimestampUtc,
        Math.Round(Convert.ToDecimal(a.SpeedKmH), 2),
        a.Message,
        a.IsAcknowledged,
        a.AcknowledgedBy,
        a.AcknowledgedAtUtc);
}
