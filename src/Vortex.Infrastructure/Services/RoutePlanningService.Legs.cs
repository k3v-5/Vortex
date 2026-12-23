using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class RoutePlanningService
{
    public async Task<Result<List<RouteLegDto>>> GetAllLegsAsync(CancellationToken ct = default)
    {
        try
        {
            var legs = await _context.RouteLegs
                .AsNoTracking()
                .OrderBy(l => l.LegCode)
                .ToListAsync(ct);

            var dtos = legs.Select(MapToLegDto).ToList();
            return Result<List<RouteLegDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar tramos carreteros.");
            return Result<List<RouteLegDto>>.Failure("Error al consultar tramos: " + ex.Message);
        }
    }

    public async Task<Result<RouteLegDto>> GetLegByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var leg = await _context.RouteLegs
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id, ct);

            if (leg == null)
            {
                return Result<RouteLegDto>.Failure($"No se encontró el tramo con ID {id}.");
            }

            return Result<RouteLegDto>.Success(MapToLegDto(leg));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar tramo {Id}.", id);
            return Result<RouteLegDto>.Failure("Error al consultar tramo: " + ex.Message);
        }
    }

    public async Task<Result<RouteLegDto>> CreateLegAsync(CreateRouteLegCommand command, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(command.LegCode) || string.IsNullOrWhiteSpace(command.LegName))
            {
                return Result<RouteLegDto>.Failure("El código y nombre del tramo son obligatorios.");
            }

            var exists = await _context.RouteLegs
                .AnyAsync(l => l.LegCode == command.LegCode, ct);

            if (exists)
            {
                return Result<RouteLegDto>.Failure($"Ya existe un tramo registrado con el código '{command.LegCode}'.");
            }

            var entity = new RouteLeg
            {
                CompanyId = CurrentCompanyId,
                LegCode = command.LegCode.Trim(),
                LegName = command.LegName.Trim(),
                OriginLocationId = command.OriginLocationId,
                OriginLocationName = command.OriginLocationName.Trim(),
                DestinationLocationId = command.DestinationLocationId,
                DestinationLocationName = command.DestinationLocationName.Trim(),
                DistanceKm = command.DistanceKm,
                StandardTimeMinutes = command.StandardTimeMinutes,
                FullTimeMinutes = command.FullTimeMinutes,
                SingleFuelEfficiencyKmpl = command.SingleFuelEfficiencyKmpl,
                FullFuelEfficiencyKmpl = command.FullFuelEfficiencyKmpl,
                IsCriticalLeg = command.IsCriticalLeg,
                IsAuthorized = true,
                RoadType = command.RoadType ?? "Cuota",
                MaxSpeedLimitKmH = command.MaxSpeedLimitKmH,
                Comments = command.Comments ?? string.Empty,
                CreatedBy = "System",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.RouteLegs.Add(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Tramo {Code} registrado con éxito.", entity.LegCode);
            return Result<RouteLegDto>.Success(MapToLegDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar tramo de ruta.");
            return Result<RouteLegDto>.Failure("Error al registrar tramo: " + ex.Message);
        }
    }

    public async Task<Result<RouteLegDto>> UpdateLegAsync(UpdateRouteLegCommand command, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.RouteLegs
                .FirstOrDefaultAsync(l => l.Id == command.Id, ct);

            if (entity == null)
            {
                return Result<RouteLegDto>.Failure($"No se encontró el tramo con ID {command.Id}.");
            }

            entity.LegName = command.LegName.Trim();
            entity.OriginLocationId = command.OriginLocationId;
            entity.OriginLocationName = command.OriginLocationName.Trim();
            entity.DestinationLocationId = command.DestinationLocationId;
            entity.DestinationLocationName = command.DestinationLocationName.Trim();
            entity.DistanceKm = command.DistanceKm;
            entity.StandardTimeMinutes = command.StandardTimeMinutes;
            entity.FullTimeMinutes = command.FullTimeMinutes;
            entity.SingleFuelEfficiencyKmpl = command.SingleFuelEfficiencyKmpl;
            entity.FullFuelEfficiencyKmpl = command.FullFuelEfficiencyKmpl;
            entity.IsCriticalLeg = command.IsCriticalLeg;
            entity.IsAuthorized = command.IsAuthorized;
            entity.RoadType = command.RoadType ?? "Cuota";
            entity.MaxSpeedLimitKmH = command.MaxSpeedLimitKmH;
            entity.Comments = command.Comments ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "System";

            await _context.SaveChangesAsync(ct);
            return Result<RouteLegDto>.Success(MapToLegDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar tramo {Id}.", command.Id);
            return Result<RouteLegDto>.Failure("Error al actualizar tramo: " + ex.Message);
        }
    }

    public async Task<Result<List<RouteLegSequenceDto>>> GetRouteLegsSequenceAsync(int masterRouteId, CancellationToken ct = default)
    {
        try
        {
            var sequences = await _context.RouteLegSequences
                .AsNoTracking()
                .Where(s => s.MasterRouteId == masterRouteId)
                .OrderBy(s => s.SequenceOrder)
                .ToListAsync(ct);

            var legIds = sequences.Select(s => s.RouteLegId).Distinct().ToList();
            var legs = await _context.RouteLegs
                .AsNoTracking()
                .Where(l => legIds.Contains(l.Id))
                .ToDictionaryAsync(l => l.Id, ct);

            var dtos = sequences.Select(s => new RouteLegSequenceDto(
                s.Id,
                s.CompanyId,
                s.MasterRouteId,
                s.RouteLegId,
                legs.TryGetValue(s.RouteLegId, out var leg) ? leg.LegCode : string.Empty,
                legs.TryGetValue(s.RouteLegId, out var l2) ? l2.LegName : string.Empty,
                s.SequenceOrder,
                s.CumulativeDistanceKm,
                s.EstimatedLegDurationMinutes,
                s.IsMandatoryLeg
            )).ToList();

            return Result<List<RouteLegSequenceDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar secuencia de tramos para ruta {RouteId}.", masterRouteId);
            return Result<List<RouteLegSequenceDto>>.Failure("Error al consultar secuencia de tramos: " + ex.Message);
        }
    }

    public async Task<Result<List<RouteLegSequenceDto>>> ConfigureRouteLegsSequenceAsync(ConfigureRouteLegsSequenceCommand command, CancellationToken ct = default)
    {
        try
        {
            var route = await _context.MasterRoutes
                .FirstOrDefaultAsync(r => r.Id == command.MasterRouteId, ct);

            if (route == null)
            {
                return Result<List<RouteLegSequenceDto>>.Failure($"No se encontró la ruta maestra con ID {command.MasterRouteId}.");
            }

            var existing = await _context.RouteLegSequences
                .Where(s => s.MasterRouteId == command.MasterRouteId)
                .ToListAsync(ct);

            _context.RouteLegSequences.RemoveRange(existing);

            var newSequences = new List<RouteLegSequence>();
            decimal runningKm = 0;

            foreach (var item in command.Legs.OrderBy(x => x.SequenceOrder))
            {
                runningKm += item.CumulativeDistanceKm;
                var seq = new RouteLegSequence
                {
                    CompanyId = CurrentCompanyId,
                    MasterRouteId = command.MasterRouteId,
                    RouteLegId = item.RouteLegId,
                    SequenceOrder = item.SequenceOrder,
                    CumulativeDistanceKm = runningKm,
                    EstimatedLegDurationMinutes = item.EstimatedLegDurationMinutes,
                    IsMandatoryLeg = item.IsMandatoryLeg,
                    CreatedBy = "System",
                    CreatedAtUtc = DateTime.UtcNow
                };
                newSequences.Add(seq);
            }

            _context.RouteLegSequences.AddRange(newSequences);
            await _context.SaveChangesAsync(ct);

            return await GetRouteLegsSequenceAsync(command.MasterRouteId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al configurar secuencia de tramos para ruta {RouteId}.", command.MasterRouteId);
            return Result<List<RouteLegSequenceDto>>.Failure("Error al configurar secuencia de tramos: " + ex.Message);
        }
    }

    private static RouteLegDto MapToLegDto(RouteLeg l) => new(
        l.Id,
        l.CompanyId,
        l.LegCode,
        l.LegName,
        l.OriginLocationId,
        l.OriginLocationName,
        l.DestinationLocationId,
        l.DestinationLocationName,
        l.DistanceKm,
        l.StandardTimeMinutes,
        l.FullTimeMinutes,
        l.SingleFuelEfficiencyKmpl,
        l.FullFuelEfficiencyKmpl,
        l.IsCriticalLeg,
        l.IsAuthorized,
        l.RoadType,
        l.MaxSpeedLimitKmH,
        l.Comments
    );
}
