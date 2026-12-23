using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<string>> ManageMaintenanceIncidentWave13Async(
        int companyId, ManageWorkshopIncidentWave13Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.CloseIncident)
        {
            if (!request.IncidentId.HasValue || request.IncidentId.Value <= 0)
                return Result<string>.Failure("IncidentId es requerido para cerrar la incidencia.", "INCIDENT_ID_REQUIRED");

            var existing = await _dbContext.WorkshopMaintenanceIncidents
                .FirstOrDefaultAsync(x => x.Id == request.IncidentId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<string>.Failure("Incidencia de mantenimiento no encontrada.", "INCIDENT_NOT_FOUND");

            existing.Status = "CERRADA";
            existing.ResolutionNotes = request.ResolutionNotes?.Trim() ?? "Atendida";
            existing.ResolvedAtUtc = DateTime.UtcNow;
            existing.ResolvedBy = user;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"Incidencia {existing.IncidentFolio} cerrada correctamente.");
        }

        var incident = new WorkshopMaintenanceIncident
        {
            CompanyId = companyId,
            IncidentFolio = $"INC-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            UnitId = request.UnitId,
            UnitEconomicNumber = request.UnitEconomicNumber.Trim(),
            SystemCategory = request.SystemCategory.Trim(),
            IncidentDescription = request.IncidentDescription.Trim(),
            Status = "ABIERTA",
            IncidentDateUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.WorkshopMaintenanceIncidents.Add(incident);
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Incidencia {incident.IncidentFolio} registrada.");
    }

    public async Task<Result<string>> AuthorizeOrUpdateAppointmentTripWave13Async(
        int companyId, AuthorizeWorkshopTripWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var appointment = await _dbContext.WorkshopAppointments
            .FirstOrDefaultAsync(x => x.Id == request.AppointmentId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (appointment == null)
            return Result<string>.Failure("Cita de taller no encontrada.", "APPOINTMENT_NOT_FOUND");

        appointment.Status = request.Authorize ? WorkshopAppointmentStatus.Confirmada : WorkshopAppointmentStatus.Cancelada;
        appointment.Notes = string.IsNullOrWhiteSpace(request.Notes) ? appointment.Notes : request.Notes.Trim();
        appointment.UpdatedAtUtc = DateTime.UtcNow;
        appointment.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Cita {appointment.AppointmentFolio} actualizada a {appointment.Status}.");
    }
}
