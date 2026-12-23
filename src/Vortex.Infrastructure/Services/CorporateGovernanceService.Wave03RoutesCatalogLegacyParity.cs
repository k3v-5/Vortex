using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<IReadOnlyList<MasterRouteBrowseItemWave03Dto>>> QueryMasterRoutesBrowseWave03Async(
        int companyId,
        string? routeSearch = null,
        bool? activeOnly = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MasterRouteBrowseItemWave03Dto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.MasterRoutes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId);

        if (activeOnly == true)
            query = query.Where(r => r.IsActive);

        if (!string.IsNullOrWhiteSpace(routeSearch))
        {
            var term = routeSearch.Trim();
            query = query.Where(r => r.RouteCode.Contains(term) || r.RouteName.Contains(term) || r.OriginLocationName.Contains(term) || r.DestinationLocationName.Contains(term));
        }

        var items = await query
            .OrderBy(r => r.RouteName)
            .Select(r => new MasterRouteBrowseItemWave03Dto(
                r.Id,
                r.RouteCode,
                r.RouteName,
                r.OriginLocationName,
                r.DestinationLocationName,
                r.TotalDistanceKm,
                r.EstimatedDurationMinutes,
                r.EstimatedTollCostSingle,
                r.EstimatedTollCostFull,
                r.RouteType.ToString(),
                r.IsCriticalRoute,
                r.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MasterRouteBrowseItemWave03Dto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<ClientRouteBrowseItemWave03Dto>>> QueryClientRoutesBrowseWave03Async(
        int companyId,
        string? customerSearch = null,
        bool? activeOnly = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ClientRouteBrowseItemWave03Dto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var routes = await _dbContext.MasterRoutes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId)
            .ToDictionaryAsync(r => r.Id, r => r.RouteName, ct);

        var query = _dbContext.ClientCommercialRoutes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId);

        if (activeOnly == true)
            query = query.Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(customerSearch))
        {
            var term = customerSearch.Trim();
            query = query.Where(c => c.CustomerName.Contains(term) || c.AgreementFolio.Contains(term));
        }

        var rows = await query.OrderBy(c => c.CustomerName).ToListAsync(ct);
        var items = rows.Select(c => new ClientRouteBrowseItemWave03Dto(
            c.Id,
            c.MasterRouteId,
            routes.TryGetValue(c.MasterRouteId, out var rName) ? rName : string.Empty,
            c.CustomerId,
            c.CustomerName,
            c.AgreementFolio,
            c.BillingType.ToString(),
            c.RatePerKm,
            c.RatePerTrip,
            c.IsActive)).ToList();

        return Result<IReadOnlyList<ClientRouteBrowseItemWave03Dto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<RouteCheckpointBrowseItemWave03Dto>>> QueryRouteCheckpointsBrowseWave03Async(
        int companyId,
        int? routeId = null,
        string? checkpointSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<RouteCheckpointBrowseItemWave03Dto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.RouteCheckpoints
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId);

        if (routeId is > 0)
            query = query.Where(c => c.RouteId == routeId.Value);

        if (!string.IsNullOrWhiteSpace(checkpointSearch))
        {
            var term = checkpointSearch.Trim();
            query = query.Where(c => c.Name.Contains(term) || c.CheckpointCode.Contains(term));
        }

        var items = await query
            .OrderBy(c => c.RouteId)
            .ThenBy(c => c.SequenceOrder)
            .Select(c => new RouteCheckpointBrowseItemWave03Dto(
                c.Id,
                c.RouteId,
                c.CheckpointCode,
                c.Name,
                c.CheckpointType,
                c.SequenceOrder,
                c.IsMandatoryStop,
                c.MaxAllowedStayMinutes,
                c.HasArmedSecurityGuard))
            .ToListAsync(ct);

        return Result<IReadOnlyList<RouteCheckpointBrowseItemWave03Dto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<RouteTransitTimeBrowseItemWave03Dto>>> QueryRouteTransitTimesBrowseWave03Async(
        int companyId,
        int? routeId = null,
        string? vehicleConfig = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<RouteTransitTimeBrowseItemWave03Dto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.RouteTransitTimeMatrices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(m => !m.IsDeleted && m.CompanyId == companyId);

        if (routeId is > 0)
            query = query.Where(m => m.RouteId == routeId.Value);

        if (!string.IsNullOrWhiteSpace(vehicleConfig))
            query = query.Where(m => m.VehicleConfigurationType.Contains(vehicleConfig.Trim()));

        var items = await query
            .OrderBy(m => m.RouteId)
            .ThenBy(m => m.VehicleConfigurationType)
            .Select(m => new RouteTransitTimeBrowseItemWave03Dto(
                m.Id,
                m.RouteId,
                m.VehicleConfigurationType,
                m.CargoType,
                m.MinTransitHours,
                m.MaxTransitHours,
                m.MaxSpeedHighwayKmH,
                m.NightDrivingAllowed,
                m.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<RouteTransitTimeBrowseItemWave03Dto>>.Success(items);
    }
}
