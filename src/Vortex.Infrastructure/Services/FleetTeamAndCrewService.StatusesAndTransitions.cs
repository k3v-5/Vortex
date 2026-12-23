using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FleetTeamAndCrewService
{
    public async Task<Result<IReadOnlyList<FleetUnitOperationalStatusDto>>> GetOperationalStatusesAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);
            var list = await _dbContext.FleetUnitOperationalStatuses
                .AsNoTracking()
                .Where(s => s.CompanyId == cid && !s.IsDeleted)
                .OrderBy(s => s.Name)
                .Select(s => new FleetUnitOperationalStatusDto(
                    s.Id,
                    s.CompanyId,
                    s.StatusCode,
                    s.Name,
                    s.Description,
                    s.ColorHex,
                    s.RequiresReason,
                    s.AllowsDispatch,
                    s.IsActive
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<FleetUnitOperationalStatusDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar estatus operativos de flota");
            return Result<IReadOnlyList<FleetUnitOperationalStatusDto>>.Failure($"Error al consultar estatus: {ex.Message}");
        }
    }

    public async Task<Result<FleetUnitOperationalStatusDto>> GetOperationalStatusByIdAsync(int id, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);
            var entity = await _dbContext.FleetUnitOperationalStatuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == cid && !s.IsDeleted, ct);

            if (entity == null)
                return Result<FleetUnitOperationalStatusDto>.Failure($"No se encontró el estatus con ID {id}.");

            return Result<FleetUnitOperationalStatusDto>.Success(new FleetUnitOperationalStatusDto(
                entity.Id,
                entity.CompanyId,
                entity.StatusCode,
                entity.Name,
                entity.Description,
                entity.ColorHex,
                entity.RequiresReason,
                entity.AllowsDispatch,
                entity.IsActive
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar estatus {Id}", id);
            return Result<FleetUnitOperationalStatusDto>.Failure($"Error al consultar estatus: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteOperationalStatusAsync(int id, int? companyId = null, string? user = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);
            var entity = await _dbContext.FleetUnitOperationalStatuses
                .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == cid && !s.IsDeleted, ct);

            if (entity == null)
                return Result<bool>.Failure($"No se encontró el estatus con ID {id}.");

            var assignedToUnits = await _dbContext.Units
                .AnyAsync(u => u.CompanyId == cid && !u.IsDeleted && (u.Status == entity.StatusCode || u.Status == entity.Name), ct);

            if (assignedToUnits)
                return Result<bool>.Failure("No es posible eliminar el estatus de unidad porque se encuentra asignado a unidades activas.");

            entity.IsDeleted = true;
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = user ?? "SYSTEM";

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar estatus operativo {Id}", id);
            return Result<bool>.Failure($"Error al eliminar estatus: {ex.Message}");
        }
    }

    public async Task<Result<FleetUnitOperationalStatusDto>> CreateOrUpdateStatusAsync(CreateOrUpdateUnitStatusRequest request, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var validation = await _statusValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Result<FleetUnitOperationalStatusDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

            var cid = ResolveCompanyId(companyId);

            FleetUnitOperationalStatus? entity;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.FleetUnitOperationalStatuses
                    .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == cid && !x.IsDeleted, ct);

                if (entity == null)
                    return Result<FleetUnitOperationalStatusDto>.Failure($"No se encontró el estatus con ID {request.Id.Value}.");

                string normDesc = string.IsNullOrWhiteSpace(request.Description)
                    ? request.Name.Trim().ToUpperInvariant()
                    : request.Description.Trim().ToUpperInvariant();
                entity.StatusCode = request.StatusCode.Trim().ToUpperInvariant();
                entity.Name = request.Name.Trim();
                entity.Description = normDesc;
                entity.ColorHex = string.IsNullOrWhiteSpace(request.ColorHex) ? "#10B981" : request.ColorHex.Trim();
                entity.RequiresReason = request.RequiresReason;
                entity.AllowsDispatch = request.AllowsDispatch;
                entity.IsActive = request.IsActive;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = "SYSTEM";
            }
            else
            {
                entity = new FleetUnitOperationalStatus
                {
                    CompanyId = cid,
                    StatusCode = request.StatusCode.Trim().ToUpperInvariant(),
                    Name = request.Name.Trim(),
                    Description = string.IsNullOrWhiteSpace(request.Description)
                        ? request.Name.Trim().ToUpperInvariant()
                        : request.Description.Trim().ToUpperInvariant(),
                    ColorHex = string.IsNullOrWhiteSpace(request.ColorHex) ? "#10B981" : request.ColorHex.Trim(),
                    RequiresReason = request.RequiresReason,
                    AllowsDispatch = request.AllowsDispatch,
                    IsActive = request.IsActive,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };

                _dbContext.FleetUnitOperationalStatuses.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new FleetUnitOperationalStatusDto(
                entity.Id,
                entity.CompanyId,
                entity.StatusCode,
                entity.Name,
                entity.Description,
                entity.ColorHex,
                entity.RequiresReason,
                entity.AllowsDispatch,
                entity.IsActive
            );

            return Result<FleetUnitOperationalStatusDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar estatus operativo {StatusCode}", request.StatusCode);
            return Result<FleetUnitOperationalStatusDto>.Failure($"Error al guardar estatus: {ex.Message}");
        }
    }

    public async Task<Result<FleetUnitStatusTransitionDto>> CreateStatusTransitionAsync(RecordUnitStatusTransitionRequest request, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var validation = await _transitionValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Result<FleetUnitStatusTransitionDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

            var cid = ResolveCompanyId(companyId);
            var policy = _policyProvider.GetPolicy<IFleetTeamAndCrewPolicy>(cid);

            var lastTransition = await _dbContext.FleetUnitStatusTransitions
                .AsNoTracking()
                .Where(t => t.CompanyId == cid && t.UnitId == request.UnitId && !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAtUtc)
                .FirstOrDefaultAsync(ct);

            var prevStatus = lastTransition?.NewStatus ?? "Disponible";

            if (!policy.ValidateStatusTransition(prevStatus, request.NewStatus, request.Reason, out var transitionError))
                return Result<FleetUnitStatusTransitionDto>.Failure(transitionError);

            var transition = new FleetUnitStatusTransition
            {
                CompanyId = cid,
                UnitId = request.UnitId,
                UnitEconomicNumber = request.UnitEconomicNumber.Trim(),
                PreviousStatus = prevStatus,
                NewStatus = request.NewStatus.Trim(),
                Reason = request.Reason.Trim(),
                Location = request.Location?.Trim() ?? string.Empty,
                Notes = request.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _dbContext.FleetUnitStatusTransitions.Add(transition);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new FleetUnitStatusTransitionDto(
                transition.Id,
                transition.CompanyId,
                transition.UnitId,
                transition.UnitEconomicNumber,
                transition.PreviousStatus,
                transition.NewStatus,
                transition.Reason,
                transition.Location,
                transition.Notes,
                transition.CreatedAtUtc,
                transition.CreatedBy
            );

            return Result<FleetUnitStatusTransitionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar transición de estatus para unidad {UnitEco}", request.UnitEconomicNumber);
            return Result<FleetUnitStatusTransitionDto>.Failure($"Error al registrar transición: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<FleetUnitStatusTransitionDto>>> GetStatusTransitionsAsync(int? unitId = null, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);
            var query = _dbContext.FleetUnitStatusTransitions
                .AsNoTracking()
                .Where(t => t.CompanyId == cid && !t.IsDeleted);

            if (unitId.HasValue && unitId.Value > 0)
                query = query.Where(t => t.UnitId == unitId.Value);

            var list = await query
                .OrderByDescending(t => t.CreatedAtUtc)
                .Take(50)
                .Select(t => new FleetUnitStatusTransitionDto(
                    t.Id,
                    t.CompanyId,
                    t.UnitId,
                    t.UnitEconomicNumber,
                    t.PreviousStatus,
                    t.NewStatus,
                    t.Reason,
                    t.Location,
                    t.Notes,
                    t.CreatedAtUtc,
                    t.CreatedBy
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<FleetUnitStatusTransitionDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar historial de transiciones de estatus");
            return Result<IReadOnlyList<FleetUnitStatusTransitionDto>>.Failure($"Error al consultar historial: {ex.Message}");
        }
    }
}
