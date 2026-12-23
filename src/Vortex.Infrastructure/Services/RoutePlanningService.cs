using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class RoutePlanningService : IRoutePlanningService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<RoutePlanningService> _logger;
    private readonly IMapsRoutingIntegrationClient? _mapsClient;

    public RoutePlanningService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<RoutePlanningService> logger,
        IMapsRoutingIntegrationClient? mapsClient = null)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
        _mapsClient = mapsClient;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;

    public async Task<Result<List<MasterRouteDto>>> GetAllRoutesAsync(CancellationToken ct = default)
    {
        try
        {
            var routes = await _context.MasterRoutes
                .AsNoTracking()
                .OrderBy(r => r.RouteCode)
                .ToListAsync(ct);

            var dtos = routes.Select(MapToDto).ToList();
            return Result<List<MasterRouteDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar catálogo de rutas maestras.");
            return Result<List<MasterRouteDto>>.Failure("Error al consultar catálogo de rutas maestras: " + ex.Message);
        }
    }

    public async Task<Result<MasterRouteDto>> GetRouteByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var route = await _context.MasterRoutes
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id, ct);

            if (route == null)
            {
                return Result<MasterRouteDto>.Failure($"No se encontró la ruta con ID {id}.");
            }

            return Result<MasterRouteDto>.Success(MapToDto(route));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar ruta con ID {Id}.", id);
            return Result<MasterRouteDto>.Failure("Error al consultar ruta: " + ex.Message);
        }
    }

    public async Task<Result<MasterRouteDto>> CreateRouteAsync(CreateMasterRouteCommand command, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(command.RouteCode) || string.IsNullOrWhiteSpace(command.RouteName))
            {
                return Result<MasterRouteDto>.Failure("El código y nombre de la ruta son obligatorios.");
            }

            var policy = _policyProvider.GetPolicy<IRoutePlanningPolicy>(CurrentCompanyId);

            var codeExists = await _context.MasterRoutes
                .AnyAsync(r => r.RouteCode == command.RouteCode, ct);

            if (codeExists)
            {
                return Result<MasterRouteDto>.Failure($"Ya existe una ruta registrada con el código '{command.RouteCode}'.");
            }

            var entity = new MasterRoute
            {
                CompanyId = CurrentCompanyId,
                RouteCode = command.RouteCode.Trim(),
                RouteName = command.RouteName.Trim(),
                OriginLocationId = command.OriginLocationId,
                OriginLocationName = command.OriginLocationName.Trim(),
                DestinationLocationId = command.DestinationLocationId,
                DestinationLocationName = command.DestinationLocationName.Trim(),
                TotalDistanceKm = command.TotalDistanceKm,
                EstimatedDurationMinutes = command.EstimatedDurationMinutes,
                TollBoothsCount = command.TollBoothsCount,
                EstimatedTollCostSingle = command.EstimatedTollCostSingle,
                EstimatedTollCostFull = command.EstimatedTollCostFull,
                RouteType = command.RouteType,
                IsCriticalRoute = command.IsCriticalRoute,
                IsActive = true,
                Comments = command.Comments ?? string.Empty,
                CreatedBy = "System",
                CreatedAtUtc = DateTime.UtcNow
            };

            entity.AuditSignatureSha256 = ComputeRouteSignature(entity);

            _context.MasterRoutes.Add(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Ruta maestra {Code} creada exitosamente para empresa {CompanyId}.", entity.RouteCode, CurrentCompanyId);
            return Result<MasterRouteDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear ruta maestra.");
            return Result<MasterRouteDto>.Failure("Error al crear ruta maestra: " + ex.Message);
        }
    }

    public async Task<Result<MasterRouteDto>> UpdateRouteAsync(UpdateMasterRouteCommand command, CancellationToken ct = default)
    {
        try
        {
            var entity = await _context.MasterRoutes
                .FirstOrDefaultAsync(r => r.Id == command.Id, ct);

            if (entity == null)
            {
                return Result<MasterRouteDto>.Failure($"No se encontró la ruta con ID {command.Id}.");
            }

            entity.RouteName = command.RouteName.Trim();
            entity.OriginLocationId = command.OriginLocationId;
            entity.OriginLocationName = command.OriginLocationName.Trim();
            entity.DestinationLocationId = command.DestinationLocationId;
            entity.DestinationLocationName = command.DestinationLocationName.Trim();
            entity.TotalDistanceKm = command.TotalDistanceKm;
            entity.EstimatedDurationMinutes = command.EstimatedDurationMinutes;
            entity.TollBoothsCount = command.TollBoothsCount;
            entity.EstimatedTollCostSingle = command.EstimatedTollCostSingle;
            entity.EstimatedTollCostFull = command.EstimatedTollCostFull;
            entity.RouteType = command.RouteType;
            entity.IsCriticalRoute = command.IsCriticalRoute;
            entity.IsActive = command.IsActive;
            entity.Comments = command.Comments ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "System";

            entity.AuditSignatureSha256 = ComputeRouteSignature(entity);

            await _context.SaveChangesAsync(ct);
            return Result<MasterRouteDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar ruta maestra {Id}.", command.Id);
            return Result<MasterRouteDto>.Failure("Error al actualizar ruta: " + ex.Message);
        }
    }

    public async Task<Result<MasterRouteDto>> ApproveRouteAsync(ApproveRouteCommand command, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IRoutePlanningPolicy>(CurrentCompanyId);

            var entity = await _context.MasterRoutes
                .FirstOrDefaultAsync(r => r.Id == command.RouteId, ct);

            if (entity == null)
            {
                return Result<MasterRouteDto>.Failure($"No se encontró la ruta con ID {command.RouteId}.");
            }

            entity.ApprovedByUser = command.ApprovedByUser.Trim();
            entity.ApprovalDateUtc = DateTime.UtcNow;
            entity.Comments = string.IsNullOrWhiteSpace(command.Comments)
                ? entity.Comments
                : $"{entity.Comments} | Aprobación: {command.Comments}";

            if (!policy.ValidateRouteForApproval(entity, out var error))
            {
                return Result<MasterRouteDto>.Failure(error);
            }

            entity.AuditSignatureSha256 = ComputeRouteSignature(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Ruta {Code} aprobada formalmente por {User}.", entity.RouteCode, command.ApprovedByUser);
            return Result<MasterRouteDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al aprobar ruta {Id}.", command.RouteId);
            return Result<MasterRouteDto>.Failure("Error al aprobar ruta: " + ex.Message);
        }
    }

    private static MasterRouteDto MapToDto(MasterRoute r) => new(
        r.Id,
        r.CompanyId,
        r.RouteCode,
        r.RouteName,
        r.OriginLocationId,
        r.OriginLocationName,
        r.DestinationLocationId,
        r.DestinationLocationName,
        r.TotalDistanceKm,
        r.EstimatedDurationMinutes,
        r.TollBoothsCount,
        r.EstimatedTollCostSingle,
        r.EstimatedTollCostFull,
        r.RouteType,
        r.IsCriticalRoute,
        r.IsActive,
        r.ApprovedByUser,
        r.ApprovalDateUtc,
        r.Comments,
        r.AuditSignatureSha256
    );

    private static string ComputeRouteSignature(MasterRoute r)
    {
        var raw = $"{r.CompanyId}|{r.RouteCode}|{r.OriginLocationName}|{r.DestinationLocationName}|{r.TotalDistanceKm}|{r.IsCriticalRoute}";
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);
    }
}
