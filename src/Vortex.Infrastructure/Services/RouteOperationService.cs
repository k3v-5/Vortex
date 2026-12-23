using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class RouteOperationService : IRouteOperationService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<RouteOperationService> _logger;

    private readonly IValidator<CreateOperationalRouteRequest> _createRouteValidator;
    private readonly IValidator<CreateRouteSubSegmentRequest> _createSubSegmentValidator;
    private readonly IValidator<CreateRouteCheckpointRequest> _createCheckpointValidator;
    private readonly IValidator<CreateRouteGeofenceRequest> _createGeofenceValidator;
    private readonly IValidator<CreateRouteTransitTimeMatrixRequest> _createTransitTimeValidator;
    private readonly IValidator<CreateRouteSafetyRestrictionRequest> _createRestrictionValidator;
    private readonly IValidator<VerifyRouteComplianceRequest> _verifyComplianceValidator;

    public RouteOperationService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<RouteOperationService> logger,
        IValidator<CreateOperationalRouteRequest> createRouteValidator,
        IValidator<CreateRouteSubSegmentRequest> createSubSegmentValidator,
        IValidator<CreateRouteCheckpointRequest> createCheckpointValidator,
        IValidator<CreateRouteGeofenceRequest> createGeofenceValidator,
        IValidator<CreateRouteTransitTimeMatrixRequest> createTransitTimeValidator,
        IValidator<CreateRouteSafetyRestrictionRequest> createRestrictionValidator,
        IValidator<VerifyRouteComplianceRequest> verifyComplianceValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
        _createRouteValidator = createRouteValidator;
        _createSubSegmentValidator = createSubSegmentValidator;
        _createCheckpointValidator = createCheckpointValidator;
        _createGeofenceValidator = createGeofenceValidator;
        _createTransitTimeValidator = createTransitTimeValidator;
        _createRestrictionValidator = createRestrictionValidator;
        _verifyComplianceValidator = verifyComplianceValidator;
    }

    public async Task<Result<OperationalRouteDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var route = await _context.OperationalRoutes
                .AsNoTracking()
                .Include(r => r.SubSegments)
                .Include(r => r.Checkpoints)
                .Include(r => r.Geofences)
                .Include(r => r.TransitTimeMatrices)
                .Include(r => r.SafetyRestrictions)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (route == null)
            {
                return Result<OperationalRouteDto>.Failure($"Ruta operativa con ID {id} no encontrada en la empresa activa.");
            }

            return Result<OperationalRouteDto>.Success(MapToDto(route));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar ruta operativa ID {Id}", id);
            return Result<OperationalRouteDto>.Failure($"Error interno al consultar ruta: {ex.Message}");
        }
    }

    public async Task<PagedResult<OperationalRouteDto>> GetAllPagedAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm = null,
        bool? isSecurityCorridor = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.OperationalRoutes
                .AsNoTracking()
                .Include(r => r.SubSegments)
                .Include(r => r.Checkpoints)
                .Include(r => r.Geofences)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(r => r.RouteCode.ToLower().Contains(term) ||
                                         r.Name.ToLower().Contains(term) ||
                                         r.OriginLocationName.ToLower().Contains(term) ||
                                         r.DestinationLocationName.ToLower().Contains(term));
            }

            if (isSecurityCorridor.HasValue)
            {
                query = query.Where(r => r.IsSecurityCorridor == isSecurityCorridor.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var safePageIndex = Math.Max(1, pageNumber);
            var safePageSize = pageSize is > 0 and <= 200 ? pageSize : 20;

            var items = await query
                .OrderBy(r => r.RouteCode)
                .Skip((safePageIndex - 1) * safePageSize)
                .Take(safePageSize)
                .Select(r => MapToDto(r))
                .ToListAsync(cancellationToken);

            return PagedResult<OperationalRouteDto>.Create(items, totalCount, safePageIndex, safePageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al paginar rutas operativas");
            return PagedResult<OperationalRouteDto>.Empty();
        }
    }

    public async Task<Result<OperationalRouteDto>> CreateAsync(CreateOperationalRouteRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var validation = await _createRouteValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<OperationalRouteDto>.Failure($"Validación fallida: {errors}");
            }

            var companyId = _tenantContext.CurrentCompanyId;
            var policy = _policyProvider.GetPolicy<IRouteOperationPolicy>(companyId);

            var existing = await _context.OperationalRoutes
                .AnyAsync(r => r.RouteCode == request.RouteCode && r.CompanyId == companyId, cancellationToken);

            if (existing)
            {
                return Result<OperationalRouteDto>.Failure($"Ya existe una ruta con el código '{request.RouteCode}' en esta empresa.");
            }

            var entity = new OperationalRoute
            {
                RouteCode = request.RouteCode.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                Description = request.Description.Trim(),
                OriginLocationId = request.OriginLocationId,
                OriginLocationName = request.OriginLocationName.Trim(),
                DestinationLocationId = request.DestinationLocationId,
                DestinationLocationName = request.DestinationLocationName.Trim(),
                DistanceKm = request.DistanceKm,
                EstimatedTransitHours = request.EstimatedTransitHours,
                StandardTollCost = request.StandardTollCost,
                FullTollCost = request.FullTollCost,
                RouteType = request.RouteType,
                SctAuthorizedRouteCode = request.SctAuthorizedRouteCode.Trim(),
                IsSecurityCorridor = request.IsSecurityCorridor,
                HasDangerousMaterialsRestriction = request.HasDangerousMaterialsRestriction,
                Status = "Active",
                CompanyId = companyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "OPERATOR"
            };

            var policyValidation = policy.ValidateRouteCreation(entity);
            if (!policyValidation.IsValid)
            {
                return Result<OperationalRouteDto>.Failure($"Regla de negocio ({policy.PolicyName}): {policyValidation.Message}");
            }

            entity.DigitalSealSha256 = policy.GenerateDigitalSeal(entity);

            _context.OperationalRoutes.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Ruta operativa creada con éxito. ID: {Id}, Código: {Code}", entity.Id, entity.RouteCode);
            return Result<OperationalRouteDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear ruta operativa");
            return Result<OperationalRouteDto>.Failure($"Error al crear ruta operativa: {ex.Message}");
        }
    }

    public async Task<Result<OperationalRouteDto>> UpdateAsync(int id, UpdateOperationalRouteRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _context.OperationalRoutes
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (entity == null)
            {
                return Result<OperationalRouteDto>.Failure($"Ruta operativa con ID {id} no encontrada.");
            }

            entity.Name = request.Name.Trim();
            entity.Description = request.Description.Trim();
            entity.DistanceKm = request.DistanceKm;
            entity.EstimatedTransitHours = request.EstimatedTransitHours;
            entity.StandardTollCost = request.StandardTollCost;
            entity.FullTollCost = request.FullTollCost;
            entity.RouteType = request.RouteType;
            entity.SctAuthorizedRouteCode = request.SctAuthorizedRouteCode.Trim();
            entity.IsSecurityCorridor = request.IsSecurityCorridor;
            entity.HasDangerousMaterialsRestriction = request.HasDangerousMaterialsRestriction;
            entity.Status = request.Status;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "OPERATOR";

            var policy = _policyProvider.GetPolicy<IRouteOperationPolicy>(entity.CompanyId);
            var policyValidation = policy.ValidateRouteCreation(entity);
            if (!policyValidation.IsValid)
            {
                return Result<OperationalRouteDto>.Failure($"Regla de negocio ({policy.PolicyName}): {policyValidation.Message}");
            }

            entity.DigitalSealSha256 = policy.GenerateDigitalSeal(entity);

            await _context.SaveChangesAsync(cancellationToken);
            return Result<OperationalRouteDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar ruta operativa ID {Id}", id);
            return Result<OperationalRouteDto>.Failure($"Error al actualizar ruta operativa: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _context.OperationalRoutes
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (entity == null)
            {
                return Result<bool>.Failure($"Ruta operativa con ID {id} no encontrada.");
            }

            entity.IsDeleted = true;
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = "OPERATOR";

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar lógicamente ruta operativa ID {Id}", id);
            return Result<bool>.Failure($"Error al eliminar ruta: {ex.Message}");
        }
    }

    public async Task<Result<OperationalRouteDto>> CertifyRouteAsync(int id, string certifiedBy, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _context.OperationalRoutes
                .Include(r => r.SubSegments)
                .Include(r => r.Checkpoints)
                .Include(r => r.Geofences)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (entity == null)
            {
                return Result<OperationalRouteDto>.Failure($"Ruta operativa con ID {id} no encontrada.");
            }

            entity.ApprovedBy = certifiedBy;
            entity.ApprovedAtUtc = DateTime.UtcNow;

            var policy = _policyProvider.GetPolicy<IRouteOperationPolicy>(entity.CompanyId);
            entity.DigitalSealSha256 = policy.GenerateDigitalSeal(entity);

            await _context.SaveChangesAsync(cancellationToken);
            return Result<OperationalRouteDto>.Success(MapToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al certificar ruta operativa ID {Id}", id);
            return Result<OperationalRouteDto>.Failure($"Error al certificar ruta: {ex.Message}");
        }
    }
}
