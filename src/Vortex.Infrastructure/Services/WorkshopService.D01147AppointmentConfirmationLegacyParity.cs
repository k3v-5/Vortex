using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<List<WorkshopAppointmentConfirmationLegacyDto>>> ListWorkshopAppointmentConfirmationsLegacyAsync(
        int companyId,
        string? unitNumber = null,
        string? workshopName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<WorkshopAppointmentConfirmationLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.WorkshopAppointmentConfirmationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitNumber))
        {
            var term = unitNumber.Trim();
            query = query.Where(x => x.UnitNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(workshopName))
        {
            var term = workshopName.Trim();
            query = query.Where(x => x.WorkshopName.Contains(term));
        }

        if (startDateUtc.HasValue)
            query = query.Where(x => x.ScheduledDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.ScheduledDateUtc <= endDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var norm = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == norm);
        }

        var rows = await query.OrderByDescending(x => x.ScheduledDateUtc).ThenBy(x => x.AppointmentFolio).ToListAsync(ct);
        return Result<List<WorkshopAppointmentConfirmationLegacyDto>>.Success(rows.Select(MapWorkshopAppointmentConfirmationDto).ToList());
    }

    public async Task<Result<WorkshopAppointmentConfirmationLegacyDto>> UpsertWorkshopAppointmentConfirmationLegacyAsync(
        UpsertWorkshopAppointmentConfirmationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertWorkshopAppointmentConfirmationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WorkshopAppointmentConfirmationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var folio = request.AppointmentFolio.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.WorkshopAppointmentConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AppointmentFolio == folio, ct);

        if (entity == null)
        {
            entity = new WorkshopAppointmentConfirmationRecord
            {
                CompanyId = request.CompanyId,
                AppointmentFolio = folio,
                UnitNumber = request.UnitNumber.Trim().ToUpperInvariant(),
                WorkshopName = request.WorkshopName.Trim(),
                ScheduledDateUtc = request.ScheduledDateUtc,
                Status = "PENDIENTE",
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.WorkshopAppointmentConfirmationRecords.Add(entity);
        }
        else
        {
            entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
            entity.WorkshopName = request.WorkshopName.Trim();
            entity.ScheduledDateUtc = request.ScheduledDateUtc;
            entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkshopAppointmentConfirmationLegacyDto>.Success(MapWorkshopAppointmentConfirmationDto(entity));
    }

    public async Task<Result<List<WorkshopAppointmentConfirmationLegacyDto>>> ProcessWorkshopAppointmentConfirmationsLegacyAsync(
        ProcessWorkshopAppointmentConfirmationsLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ProcessWorkshopAppointmentConfirmationsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<WorkshopAppointmentConfirmationLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var distinctIds = request.AppointmentIds.Where(id => id > 0).Distinct().ToList();
        if (distinctIds.Count == 0)
            return Result<List<WorkshopAppointmentConfirmationLegacyDto>>.Failure("Seleccione al menos una cita para confirmar", "VALIDATION_ERROR");

        var entities = await _dbContext.WorkshopAppointmentConfirmationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (entities.Count == 0)
            return Result<List<WorkshopAppointmentConfirmationLegacyDto>>.Failure("No se encontraron citas válidas para procesar.", "NOT_FOUND");

        var action = request.Action.Trim().ToUpperInvariant();
        var nextStatus = action == "CONFIRMAR" ? "CONFIRMADA" : "RECHAZADA";
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        foreach (var entity in entities)
        {
            entity.Status = nextStatus;
            entity.ConfirmedOrRejectedBy = actor;
            entity.ConfirmedOrRejectedAtUtc = nowUtc;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<List<WorkshopAppointmentConfirmationLegacyDto>>.Success(entities.Select(MapWorkshopAppointmentConfirmationDto).ToList());
    }

    private static WorkshopAppointmentConfirmationLegacyDto MapWorkshopAppointmentConfirmationDto(WorkshopAppointmentConfirmationRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.AppointmentFolio,
            x.UnitNumber,
            x.WorkshopName,
            x.ScheduledDateUtc,
            x.Status,
            x.ConfirmedOrRejectedBy,
            x.ConfirmedOrRejectedAtUtc,
            x.Notes);
}
