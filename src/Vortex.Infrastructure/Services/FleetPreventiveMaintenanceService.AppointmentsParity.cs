using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetPreventiveMaintenanceService
{
    private static readonly string[] AppointmentDateFormats =
    {
        "dd/MM/yyyy HH:mm",
        "dd/MM/yyyy",
        "yyyy-MM-dd HH:mm",
        "yyyy-MM-dd",
        "yyyy-MM-ddTHH:mm:ss"
    };

    public async Task<Result<LegacyWorkshopAppointmentResultDto>> GetWorkshopAppointmentByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var appt = await _dbContext.PreventiveWorkshopAppointments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && (a.CompanyId == companyId || companyId <= 0) && !a.IsDeleted, ct);

        if (appt == null)
            return Result<LegacyWorkshopAppointmentResultDto>.Failure("Alerta, no se puedo cargar información!.");

        return Result<LegacyWorkshopAppointmentResultDto>.Success(
            new LegacyWorkshopAppointmentResultDto(
                appt.Id,
                appt.CompanyId,
                appt.VehicleId,
                appt.EconomicNumber,
                appt.WorkshopFacilityName,
                appt.ScheduledStartUtc,
                appt.ScheduledStartUtc.ToString("HH:mm", CultureInfo.InvariantCulture),
                appt.AppointmentStatus,
                appt.Remarks ?? string.Empty,
                string.Empty));
    }

    public async Task<Result<LegacyWorkshopAppointmentResultDto>> UpdateWorkshopAppointmentScheduleAsync(
        int companyId,
        UpdateWorkshopAppointmentScheduleRequest request,
        string user,
        CancellationToken ct = default)
    {
        var appt = await _dbContext.PreventiveWorkshopAppointments
            .FirstOrDefaultAsync(a => a.Id == request.Id && (a.CompanyId == companyId || companyId <= 0) && !a.IsDeleted, ct);

        if (appt == null)
            return Result<LegacyWorkshopAppointmentResultDto>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        DateTime newStart;
        if (request.ScheduledDate.HasValue)
        {
            newStart = request.ScheduledDate.Value;
        }
        else
        {
            var combined = string.IsNullOrWhiteSpace(request.ScheduledTimeText)
                ? request.ScheduledDateText?.Trim()
                : $"{request.ScheduledDateText?.Trim()} {request.ScheduledTimeText.Trim()}";

            if (!DateTime.TryParseExact(combined, AppointmentDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out newStart))
                return Result<LegacyWorkshopAppointmentResultDto>.Failure(
                    "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        if (!string.IsNullOrWhiteSpace(request.ScheduledTimeText) &&
            TimeSpan.TryParse(request.ScheduledTimeText.Trim(), out var parsedTime) &&
            newStart.TimeOfDay == TimeSpan.Zero)
        {
            newStart = newStart.Date.Add(parsedTime);
        }

        var existingDuration = appt.ScheduledEndUtc > appt.ScheduledStartUtc
            ? appt.ScheduledEndUtc - appt.ScheduledStartUtc
            : TimeSpan.FromHours(2);

        appt.WorkshopFacilityName = request.WorkshopFacilityName.Trim();
        appt.ScheduledStartUtc = newStart;
        appt.ScheduledEndUtc = newStart.Add(existingDuration);
        appt.Remarks = (request.Remarks ?? string.Empty).Trim().ToUpperInvariant();
        appt.UpdatedAtUtc = DateTime.UtcNow;
        appt.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);

        var msg = $"El registro {appt.Id} fue actualizado!.";
        return Result<LegacyWorkshopAppointmentResultDto>.Success(
            new LegacyWorkshopAppointmentResultDto(
                appt.Id,
                appt.CompanyId,
                appt.VehicleId,
                appt.EconomicNumber,
                appt.WorkshopFacilityName,
                appt.ScheduledStartUtc,
                appt.ScheduledStartUtc.ToString("HH:mm", CultureInfo.InvariantCulture),
                appt.AppointmentStatus,
                appt.Remarks ?? string.Empty,
                msg));
    }
}
