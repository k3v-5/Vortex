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
    public async Task<Result<IReadOnlyList<FleetTeamShiftLogDto>>> GetShiftLogsAsync(int? teamId = null, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);
            var query = _dbContext.FleetTeamShiftLogs
                .AsNoTracking()
                .Where(s => s.CompanyId == cid && !s.IsDeleted);

            if (teamId.HasValue && teamId.Value > 0)
                query = query.Where(s => s.TeamId == teamId.Value);

            var list = await query
                .OrderByDescending(s => s.ShiftStartUtc)
                .Take(50)
                .Select(s => new FleetTeamShiftLogDto(
                    s.Id,
                    s.CompanyId,
                    s.TeamId,
                    s.TripId,
                    s.ActiveOperatorId,
                    s.ActiveOperatorName,
                    s.ShiftStartUtc,
                    s.ShiftEndUtc,
                    s.DrivingHours,
                    s.OdometerStart,
                    s.OdometerEnd,
                    s.StartLocation,
                    s.EndLocation,
                    s.Notes
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<FleetTeamShiftLogDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar bitácora de relevos de turno");
            return Result<IReadOnlyList<FleetTeamShiftLogDto>>.Failure($"Error al consultar bitácora de relevos: {ex.Message}");
        }
    }

    public async Task<Result<FleetTeamShiftLogDto>> CreateShiftLogAsync(RegisterShiftLogRequest request, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var validation = await _shiftValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Result<FleetTeamShiftLogDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

            var cid = ResolveCompanyId(companyId);
            var policy = _policyProvider.GetPolicy<IFleetTeamAndCrewPolicy>(cid);

            if (!policy.ValidateShiftHours(request.DrivingHours, out var shiftError))
                return Result<FleetTeamShiftLogDto>.Failure(shiftError);

            var entity = new FleetTeamShiftLog
            {
                CompanyId = cid,
                TeamId = request.TeamId,
                TripId = request.TripId,
                ActiveOperatorId = request.ActiveOperatorId,
                ActiveOperatorName = request.ActiveOperatorName.Trim(),
                ShiftStartUtc = request.ShiftStartUtc,
                ShiftEndUtc = request.ShiftEndUtc,
                DrivingHours = request.DrivingHours,
                OdometerStart = request.OdometerStart,
                OdometerEnd = request.OdometerEnd,
                StartLocation = request.StartLocation?.Trim() ?? string.Empty,
                EndLocation = request.EndLocation?.Trim() ?? string.Empty,
                Notes = request.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _dbContext.FleetTeamShiftLogs.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new FleetTeamShiftLogDto(
                entity.Id,
                entity.CompanyId,
                entity.TeamId,
                entity.TripId,
                entity.ActiveOperatorId,
                entity.ActiveOperatorName,
                entity.ShiftStartUtc,
                entity.ShiftEndUtc,
                entity.DrivingHours,
                entity.OdometerStart,
                entity.OdometerEnd,
                entity.StartLocation,
                entity.EndLocation,
                entity.Notes
            );

            return Result<FleetTeamShiftLogDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar relevo de turno para tripulación {TeamId}", request.TeamId);
            return Result<FleetTeamShiftLogDto>.Failure($"Error al registrar relevo de turno: {ex.Message}");
        }
    }

    public async Task<Result<bool>> ModifyAssignedUnitOrOperatorAsync(ModifyAssignedUnitOrOperatorRequest request, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var validation = await _modifyValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Result<bool>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

            var cid = ResolveCompanyId(companyId);

            if (request.TeamId.HasValue && request.TeamId.Value > 0)
            {
                var team = await _dbContext.FleetTeamCrews
                    .FirstOrDefaultAsync(t => t.Id == request.TeamId.Value && t.CompanyId == cid && !t.IsDeleted, ct);

                if (team != null)
                {
                    if (request.NewUnitId.HasValue && request.NewUnitId.Value > 0)
                    {
                        team.TractorUnitId = request.NewUnitId.Value;
                        if (!string.IsNullOrWhiteSpace(request.NewUnitEconomicNumber))
                            team.TractorUnitEconomicNumber = request.NewUnitEconomicNumber.Trim();
                    }

                    if (request.NewPrimaryOperatorId.HasValue && request.NewPrimaryOperatorId.Value > 0)
                    {
                        team.PrimaryOperatorId = request.NewPrimaryOperatorId.Value;
                        if (!string.IsNullOrWhiteSpace(request.NewPrimaryOperatorName))
                            team.PrimaryOperatorName = request.NewPrimaryOperatorName.Trim();
                    }

                    if (request.NewSecondaryOperatorId.HasValue)
                    {
                        team.SecondaryOperatorId = request.NewSecondaryOperatorId.Value;
                        team.SecondaryOperatorName = request.NewSecondaryOperatorName?.Trim() ?? string.Empty;
                    }

                    if (request.NewTrailer1Id.HasValue)
                    {
                        team.Trailer1Id = request.NewTrailer1Id.Value;
                        team.Trailer1EconomicNumber = request.NewTrailer1EconomicNumber?.Trim() ?? string.Empty;
                    }

                    if (request.NewTrailer2Id.HasValue)
                    {
                        team.Trailer2Id = request.NewTrailer2Id.Value;
                        team.Trailer2EconomicNumber = request.NewTrailer2EconomicNumber?.Trim() ?? string.Empty;
                    }

                    team.Comments = $"{team.Comments} | Reasignado: {request.Reason}".TrimStart(' ', '|');
                    team.UpdatedAtUtc = DateTime.UtcNow;
                    team.UpdatedBy = "SYSTEM";
                }
            }

            if (request.NewUnitId.HasValue && request.NewUnitId.Value > 0)
            {
                var transition = new FleetUnitStatusTransition
                {
                    CompanyId = cid,
                    UnitId = request.NewUnitId.Value,
                    UnitEconomicNumber = request.NewUnitEconomicNumber ?? $"UNIDAD-{request.NewUnitId.Value}",
                    PreviousStatus = "Disponible",
                    NewStatus = "Asignada",
                    Reason = $"Reasignación operativa: {request.Reason}",
                    Notes = request.Notes ?? string.Empty,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };

                _dbContext.FleetUnitStatusTransitions.Add(transition);
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al modificar unidad u operador asignado");
            return Result<bool>.Failure($"Error al reasignar: {ex.Message}");
        }
    }
}
