using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SpecializedDispatch.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedDispatchService
{
    public async Task<Result<List<SpecialRouteDto>>> GetSpecialRoutesAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.SpecialRoutes
                .AsNoTracking()
                .Include(r => r.Segments)
                .Include(r => r.FuelBenchmarks)
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .OrderBy(r => r.RouteCode)
                .Select(r => new SpecialRouteDto(
                    r.Id,
                    r.RouteCode,
                    r.RouteName,
                    r.BaseOriginId,
                    r.BaseOriginName,
                    r.DestinationCity,
                    r.TotalKilometers,
                    r.EstimatedTollCost,
                    r.DefaultFuelEfficiencyBenchmark,
                    r.ExtraDieselApprovedLiters,
                    r.IsActive,
                    r.Notes,
                    r.CompanyId,
                    r.Segments.Select(s => new SpecialRouteSegmentDto(
                        s.Id,
                        s.SpecialRouteId,
                        s.SegmentOrder,
                        s.OriginName,
                        s.DestinationName,
                        s.DistanceKm,
                        s.TollBoothCount,
                        s.TollCost,
                        s.EstimatedHours
                    )).ToList(),
                    r.FuelBenchmarks.Select(f => new SpecialRouteFuelBenchmarkDto(
                        f.Id,
                        f.SpecialRouteId,
                        f.VehicleFamily,
                        f.StandardKmPerLiter,
                        f.ExtraDieselApprovedLiters,
                        f.Notes
                    )).ToList()
                ))
                .ToListAsync(ct);

            return Result<List<SpecialRouteDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar rutas especiales para empresa {CompanyId}", companyId);
            return Result<List<SpecialRouteDto>>.Failure($"Error al consultar rutas especiales: {ex.Message}");
        }
    }

    public async Task<Result<SpecialRouteDto>> GetSpecialRouteByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var r = await _dbContext.SpecialRoutes
                .AsNoTracking()
                .Include(x => x.Segments)
                .Include(x => x.FuelBenchmarks)
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (r == null)
            {
                return Result<SpecialRouteDto>.Failure("La ruta especial no existe.");
            }

            return Result<SpecialRouteDto>.Success(new SpecialRouteDto(
                r.Id,
                r.RouteCode,
                r.RouteName,
                r.BaseOriginId,
                r.BaseOriginName,
                r.DestinationCity,
                r.TotalKilometers,
                r.EstimatedTollCost,
                r.DefaultFuelEfficiencyBenchmark,
                r.ExtraDieselApprovedLiters,
                r.IsActive,
                r.Notes,
                r.CompanyId,
                r.Segments.OrderBy(s => s.SegmentOrder).Select(s => new SpecialRouteSegmentDto(
                    s.Id,
                    s.SpecialRouteId,
                    s.SegmentOrder,
                    s.OriginName,
                    s.DestinationName,
                    s.DistanceKm,
                    s.TollBoothCount,
                    s.TollCost,
                    s.EstimatedHours
                )).ToList(),
                r.FuelBenchmarks.Select(f => new SpecialRouteFuelBenchmarkDto(
                    f.Id,
                    f.SpecialRouteId,
                    f.VehicleFamily,
                    f.StandardKmPerLiter,
                    f.ExtraDieselApprovedLiters,
                    f.Notes
                )).ToList()
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar ruta especial {Id} para empresa {CompanyId}", id, companyId);
            return Result<SpecialRouteDto>.Failure($"Error al consultar ruta especial: {ex.Message}");
        }
    }

    public async Task<Result<SpecialRouteDto>> CreateSpecialRouteAsync(int companyId, string user, CreateSpecialRouteRequest req, CancellationToken ct = default)
    {
        try
        {
            var code = req.RouteCode.Trim().ToUpperInvariant();
            var exists = await _dbContext.SpecialRoutes
                .AnyAsync(r => r.CompanyId == companyId && r.RouteCode == code && !r.IsDeleted, ct);

            if (exists)
            {
                return Result<SpecialRouteDto>.Failure($"Ya existe una ruta especial con el código {code}.");
            }

            var policy = _policyProvider.GetPolicy<ISpecializedDispatchPolicy>(companyId);
            var extraLiters = policy.CalculateExtraDieselLiters(req.TotalKilometers, req.DefaultFuelEfficiencyBenchmark, req.RoadDifficultyFactor);

            var route = new SpecialRoute
            {
                RouteCode = code,
                RouteName = req.RouteName.Trim(),
                BaseOriginId = req.BaseOriginId,
                BaseOriginName = req.BaseOriginName.Trim(),
                DestinationCity = req.DestinationCity.Trim(),
                TotalKilometers = req.TotalKilometers,
                EstimatedTollCost = req.EstimatedTollCost,
                DefaultFuelEfficiencyBenchmark = req.DefaultFuelEfficiencyBenchmark,
                ExtraDieselApprovedLiters = extraLiters,
                IsActive = true,
                Notes = req.Notes?.Trim() ?? string.Empty,
                CompanyId = companyId,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            if (req.Segments != null && req.Segments.Any())
            {
                var order = 1;
                foreach (var s in req.Segments)
                {
                    route.Segments.Add(new SpecialRouteSegment
                    {
                        SegmentOrder = order++,
                        OriginName = s.OriginName.Trim(),
                        DestinationName = s.DestinationName.Trim(),
                        DistanceKm = s.DistanceKm,
                        TollBoothCount = s.TollBoothCount,
                        TollCost = s.TollCost,
                        EstimatedHours = s.EstimatedHours,
                        CreatedBy = user,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }

            if (req.FuelBenchmarks != null && req.FuelBenchmarks.Any())
            {
                foreach (var f in req.FuelBenchmarks)
                {
                    route.FuelBenchmarks.Add(new SpecialRouteFuelBenchmark
                    {
                        VehicleFamily = f.VehicleFamily.Trim(),
                        StandardKmPerLiter = f.StandardKmPerLiter,
                        ExtraDieselApprovedLiters = f.ExtraDieselApprovedLiters,
                        Notes = f.Notes?.Trim() ?? string.Empty,
                        CreatedBy = user,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }

            _dbContext.SpecialRoutes.Add(route);
            await _dbContext.SaveChangesAsync(ct);

            return Result<SpecialRouteDto>.Success(new SpecialRouteDto(
                route.Id,
                route.RouteCode,
                route.RouteName,
                route.BaseOriginId,
                route.BaseOriginName,
                route.DestinationCity,
                route.TotalKilometers,
                route.EstimatedTollCost,
                route.DefaultFuelEfficiencyBenchmark,
                route.ExtraDieselApprovedLiters,
                route.IsActive,
                route.Notes,
                route.CompanyId,
                route.Segments.Select(s => new SpecialRouteSegmentDto(
                    s.Id,
                    s.SpecialRouteId,
                    s.SegmentOrder,
                    s.OriginName,
                    s.DestinationName,
                    s.DistanceKm,
                    s.TollBoothCount,
                    s.TollCost,
                    s.EstimatedHours
                )).ToList(),
                route.FuelBenchmarks.Select(f => new SpecialRouteFuelBenchmarkDto(
                    f.Id,
                    f.SpecialRouteId,
                    f.VehicleFamily,
                    f.StandardKmPerLiter,
                    f.ExtraDieselApprovedLiters,
                    f.Notes
                )).ToList()
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear ruta especial {RouteCode} para empresa {CompanyId}", req.RouteCode, companyId);
            return Result<SpecialRouteDto>.Failure($"Error al crear ruta: {ex.Message}");
        }
    }

    public async Task<Result<List<MyScaniaTelemetrySnapshotDto>>> GetMyScaniaSnapshotsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.MyScaniaTelemetrySnapshots
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                .OrderByDescending(s => s.LastSignalUtc)
                .Select(s => new MyScaniaTelemetrySnapshotDto(
                    s.Id,
                    s.UnitEconomicNumber,
                    s.Vin,
                    s.OdometerKm,
                    s.FuelLevelPercentage,
                    s.EngineHours,
                    s.TotalFuelConsumedLiters,
                    s.ActiveDtcFaultsCount,
                    s.LastKnownCoordinates,
                    s.SyncStatus,
                    s.LastSignalUtc,
                    s.CompanyId
                ))
                .ToListAsync(ct);

            return Result<List<MyScaniaTelemetrySnapshotDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar telemetría MyScania para empresa {CompanyId}", companyId);
            return Result<List<MyScaniaTelemetrySnapshotDto>>.Failure($"Error al consultar telemetría: {ex.Message}");
        }
    }

    public async Task<Result<MyScaniaTelemetrySnapshotDto>> SyncMyScaniaTelemetryAsync(int companyId, string user, SyncMyScaniaTelemetryRequest req, CancellationToken ct = default)
    {
        try
        {
            var existing = await _dbContext.MyScaniaTelemetrySnapshots
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.UnitEconomicNumber == req.UnitEconomicNumber.Trim() && !s.IsDeleted, ct);

            var status = req.ActiveDtcFaultsCount > 0 ? "CON_FALLAS" : "SINCRONIZADO";

            if (existing != null)
            {
                existing.Vin = req.Vin.Trim();
                existing.OdometerKm = req.OdometerKm;
                existing.FuelLevelPercentage = req.FuelLevelPercentage;
                existing.EngineHours = req.EngineHours;
                existing.TotalFuelConsumedLiters = req.TotalFuelConsumedLiters;
                existing.ActiveDtcFaultsCount = req.ActiveDtcFaultsCount;
                existing.LastKnownCoordinates = req.LastKnownCoordinates?.Trim() ?? string.Empty;
                existing.SyncStatus = status;
                existing.LastSignalUtc = DateTime.UtcNow;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = user;
            }
            else
            {
                existing = new MyScaniaTelemetrySnapshot
                {
                    UnitEconomicNumber = req.UnitEconomicNumber.Trim(),
                    Vin = req.Vin.Trim(),
                    OdometerKm = req.OdometerKm,
                    FuelLevelPercentage = req.FuelLevelPercentage,
                    EngineHours = req.EngineHours,
                    TotalFuelConsumedLiters = req.TotalFuelConsumedLiters,
                    ActiveDtcFaultsCount = req.ActiveDtcFaultsCount,
                    LastKnownCoordinates = req.LastKnownCoordinates?.Trim() ?? string.Empty,
                    SyncStatus = status,
                    LastSignalUtc = DateTime.UtcNow,
                    CompanyId = companyId,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _dbContext.MyScaniaTelemetrySnapshots.Add(existing);
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<MyScaniaTelemetrySnapshotDto>.Success(new MyScaniaTelemetrySnapshotDto(
                existing.Id,
                existing.UnitEconomicNumber,
                existing.Vin,
                existing.OdometerKm,
                existing.FuelLevelPercentage,
                existing.EngineHours,
                existing.TotalFuelConsumedLiters,
                existing.ActiveDtcFaultsCount,
                existing.LastKnownCoordinates,
                existing.SyncStatus,
                existing.LastSignalUtc,
                existing.CompanyId
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al sincronizar telemetría MyScania para unidad {Unit}", req.UnitEconomicNumber);
            return Result<MyScaniaTelemetrySnapshotDto>.Failure($"Error al sincronizar telemetría: {ex.Message}");
        }
    }
}
