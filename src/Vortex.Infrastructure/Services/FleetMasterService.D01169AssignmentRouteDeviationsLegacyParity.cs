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

public partial class FleetMasterService
{
    public async Task<Result<List<AssignmentRouteDeviationLegacyDto>>> QueryAssignmentRouteDeviationsLegacyAsync(
        int companyId,
        int? assignmentId = null,
        string? tripFolio = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<AssignmentRouteDeviationLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.AssignmentRouteDeviationLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (assignmentId.HasValue && assignmentId.Value > 0)
            query = query.Where(x => x.AssignmentId == assignmentId.Value);

        if (!string.IsNullOrWhiteSpace(tripFolio))
        {
            var folio = tripFolio.Trim().ToUpperInvariant();
            query = query.Where(x => x.TripFolio == folio);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.TripFolio.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.OriginalRouteName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.DeviatedRouteName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.DeviationReason.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var items = await query.OrderByDescending(x => x.DeviationDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<AssignmentRouteDeviationLegacyDto>>.Success(items.Select(MapDeviationDto).ToList());
    }

    public async Task<Result<AssignmentRouteDeviationLegacyDto>> SaveAssignmentRouteDeviationLegacyAsync(
        SaveAssignmentRouteDeviationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveAssignmentRouteDeviationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AssignmentRouteDeviationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.TripFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var totalFeet = request.Slot1ContainerFeet + request.Slot2ContainerFeet + request.Slot3ContainerFeet + request.Slot4ContainerFeet;
        var lockFlag = totalFeet == 80 ? "C" : "OPEN";

        var entity = await _context.AssignmentRouteDeviationLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AssignmentId == request.AssignmentId && x.TripFolio == folio, ct);

        if (entity == null)
        {
            entity = new AssignmentRouteDeviationLegacyRecord
            {
                CompanyId = request.CompanyId,
                AssignmentId = request.AssignmentId,
                TripFolio = folio,
                OriginalRouteName = request.OriginalRouteName.Trim(),
                DeviatedRouteName = request.DeviatedRouteName.Trim(),
                DeviationReason = request.DeviationReason.Trim(),
                AdditionalKilometers = request.AdditionalKilometers,
                ExtraTollsAmount = request.ExtraTollsAmount,
                Slot1ContainerFeet = request.Slot1ContainerFeet,
                Slot2ContainerFeet = request.Slot2ContainerFeet,
                Slot3ContainerFeet = request.Slot3ContainerFeet,
                Slot4ContainerFeet = request.Slot4ContainerFeet,
                ContainerCapacityLockFlag = lockFlag,
                IsBitacoraClosed = request.IsBitacoraClosed,
                AuthorizedBy = string.IsNullOrWhiteSpace(request.AuthorizedBy) ? actor : request.AuthorizedBy.Trim(),
                DeviationDateUtc = request.DeviationDateUtc ?? DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.AssignmentRouteDeviationLegacyRecords.Add(entity);
        }
        else
        {
            // Legacy stp_RevisaEstatusBitacora prevents route edits when bitacora is closed.
            if (entity.IsBitacoraClosed)
                return Result<AssignmentRouteDeviationLegacyDto>.Failure(
                    "La bitácora de la asignación se encuentra cerrada y bloquea modificaciones de ruta o capacidad.",
                    "BITACORA_LOCKED");

            entity.OriginalRouteName = request.OriginalRouteName.Trim();
            entity.DeviatedRouteName = request.DeviatedRouteName.Trim();
            entity.DeviationReason = request.DeviationReason.Trim();
            entity.AdditionalKilometers = request.AdditionalKilometers;
            entity.ExtraTollsAmount = request.ExtraTollsAmount;
            entity.Slot1ContainerFeet = request.Slot1ContainerFeet;
            entity.Slot2ContainerFeet = request.Slot2ContainerFeet;
            entity.Slot3ContainerFeet = request.Slot3ContainerFeet;
            entity.Slot4ContainerFeet = request.Slot4ContainerFeet;
            entity.ContainerCapacityLockFlag = lockFlag;
            entity.IsBitacoraClosed = request.IsBitacoraClosed;
            entity.AuthorizedBy = string.IsNullOrWhiteSpace(request.AuthorizedBy) ? actor : request.AuthorizedBy.Trim();
            entity.DeviationDateUtc = request.DeviationDateUtc ?? entity.DeviationDateUtc;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<AssignmentRouteDeviationLegacyDto>.Success(MapDeviationDto(entity));
    }

    private static AssignmentRouteDeviationLegacyDto MapDeviationDto(AssignmentRouteDeviationLegacyRecord e) =>
        new(
            e.Id,
            e.CompanyId,
            e.AssignmentId,
            e.TripFolio,
            e.OriginalRouteName,
            e.DeviatedRouteName,
            e.DeviationReason,
            e.AdditionalKilometers,
            e.ExtraTollsAmount,
            e.Slot1ContainerFeet,
            e.Slot2ContainerFeet,
            e.Slot3ContainerFeet,
            e.Slot4ContainerFeet,
            e.ContainerCapacityLockFlag,
            e.IsBitacoraClosed,
            e.AuthorizedBy,
            e.DeviationDateUtc);
}
