using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopExternalServicesService
{
    public async Task<Result<IEnumerable<ShopBayAppointmentCalendarDto>>> GetAppointmentsAsync(string? status, int? workshopId, CancellationToken ct = default)
    {
        try
        {
            var cid = CurrentCompanyId;
            var query = _context.ShopBayAppointmentCalendars
                .Where(a => a.CompanyId == cid && !a.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(a => a.Status == status);

            if (workshopId.HasValue && workshopId.Value > 0)
                query = query.Where(a => a.WorkshopId == workshopId.Value);

            var list = await query
                .OrderBy(a => a.ScheduledDateUtc)
                .Select(a => MapAppointmentToDto(a))
                .ToListAsync(ct);

            return Result<IEnumerable<ShopBayAppointmentCalendarDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar citas de taller");
            return Result<IEnumerable<ShopBayAppointmentCalendarDto>>.Failure($"Error al consultar citas: {ex.Message}");
        }
    }

    public async Task<Result<ShopBayAppointmentCalendarDto>> CreateAppointmentAsync(CreateShopBayAppointmentDto dto, CancellationToken ct = default)
    {
        var val = await _createApptValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<ShopBayAppointmentCalendarDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var policyVerdict = Policy.ValidateAppointmentScheduling(dto.ScheduledDateUtc, dto.ReasonCategory);
        if (policyVerdict.StartsWith("ERROR"))
            return Result<ShopBayAppointmentCalendarDto>.Failure(policyVerdict);

        try
        {
            var cid = CurrentCompanyId;
            var currentYear = DateTime.UtcNow.Year;
            var sequence = await _context.ShopBayAppointmentCalendars
                .Where(a => a.CompanyId == cid && a.CreatedAtUtc.Year == currentYear)
                .CountAsync(ct) + 1;

            var folio = $"CITA-{currentYear}-{sequence:D5}";

            var entity = new ShopBayAppointmentCalendar
            {
                CompanyId = cid,
                AppointmentFolio = folio,
                UnitTractorId = dto.UnitTractorId,
                TractorEconomicNumber = dto.TractorEconomicNumber,
                TractorPlate = dto.TractorPlate,
                WorkshopId = dto.WorkshopId,
                WorkshopName = dto.WorkshopName,
                ScheduledDateUtc = dto.ScheduledDateUtc,
                EstimatedDurationHours = dto.EstimatedDurationHours,
                ReasonCategory = dto.ReasonCategory,
                OperationalComments = dto.OperationalComments,
                IsConfirmed = false,
                Status = "PROGRAMADA",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DISPATCHER"
            };

            _context.ShopBayAppointmentCalendars.Add(entity);
            await _context.SaveChangesAsync(ct);

            return Result<ShopBayAppointmentCalendarDto>.Success(MapAppointmentToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al programar cita de taller");
            return Result<ShopBayAppointmentCalendarDto>.Failure($"Fallo al guardar cita: {ex.Message}");
        }
    }

    public async Task<Result<ShopBayAppointmentCalendarDto>> ConfirmAppointmentAsync(ConfirmShopBayAppointmentDto dto, CancellationToken ct = default)
    {
        var val = await _confirmApptValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<ShopBayAppointmentCalendarDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var appt = await _context.ShopBayAppointmentCalendars
                .FirstOrDefaultAsync(a => a.Id == dto.AppointmentId && a.CompanyId == CurrentCompanyId && !a.IsDeleted, ct);

            if (appt == null)
                return Result<ShopBayAppointmentCalendarDto>.Failure($"No se encontró la cita con ID {dto.AppointmentId}.");

            appt.IsConfirmed = true;
            appt.ConfirmedByUsername = dto.ConfirmedByUsername;
            appt.ConfirmedAtUtc = DateTime.UtcNow;
            appt.Status = "CONFIRMADA";
            appt.OperationalComments += $" [Confirmado: {dto.ConfirmationNotes}]";
            appt.UpdatedAtUtc = DateTime.UtcNow;
            appt.UpdatedBy = dto.ConfirmedByUsername;

            await _context.SaveChangesAsync(ct);
            return Result<ShopBayAppointmentCalendarDto>.Success(MapAppointmentToDto(appt));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al confirmar cita {Id}", dto.AppointmentId);
            return Result<ShopBayAppointmentCalendarDto>.Failure($"Error al confirmar cita: {ex.Message}");
        }
    }

    public async Task<Result<ShopBayAppointmentCalendarDto>> ReceiveUnitAtShopBayAsync(ReceiveUnitAtShopBayDto dto, CancellationToken ct = default)
    {
        var val = await _receiveUnitValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<ShopBayAppointmentCalendarDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var appt = await _context.ShopBayAppointmentCalendars
                .FirstOrDefaultAsync(a => a.Id == dto.AppointmentId && a.CompanyId == CurrentCompanyId && !a.IsDeleted, ct);

            if (appt == null)
                return Result<ShopBayAppointmentCalendarDto>.Failure($"No se encontró la cita con ID {dto.AppointmentId}.");

            appt.IsReceived = true;
            appt.ReceivedAtUtc = DateTime.UtcNow;
            appt.AssociatedWorkOrderId = dto.AssociatedWorkOrderId;
            appt.Status = "EN_PROCESO";
            appt.UpdatedAtUtc = DateTime.UtcNow;
            appt.UpdatedBy = dto.ReceivedByMechanicUsername;

            await _context.SaveChangesAsync(ct);
            return Result<ShopBayAppointmentCalendarDto>.Success(MapAppointmentToDto(appt));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al recibir unidad en bahía para cita {Id}", dto.AppointmentId);
            return Result<ShopBayAppointmentCalendarDto>.Failure($"Error al recibir unidad: {ex.Message}");
        }
    }
}
