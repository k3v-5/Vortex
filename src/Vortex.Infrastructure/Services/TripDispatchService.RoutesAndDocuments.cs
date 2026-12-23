using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripDispatchService
{
    public async Task<Result<List<DispatchDocumentRequirementDto>>> GetDocumentRequirementsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.DispatchDocumentRequirements
                .Where(r => r.CompanyId == companyId && !r.IsDeleted && r.IsActive)
                .OrderBy(r => r.DocumentType)
                .Select(r => MapRequirementToDto(r))
                .ToListAsync(ct);

            return Result<List<DispatchDocumentRequirementDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener requerimientos documentales para empresa {CompanyId}", companyId);
            return Result<List<DispatchDocumentRequirementDto>>.Failure($"Error en requerimientos: {ex.Message}");
        }
    }

    public async Task<Result<DispatchDocumentRequirementDto>> UpdateDocumentRequirementAsync(SaveDispatchDocumentRequirementDto dto, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.DispatchDocumentRequirements
                .FirstOrDefaultAsync(r => r.CompanyId == dto.CompanyId && r.DocumentType == dto.DocumentType && !r.IsDeleted, ct);

            if (entity == null)
            {
                entity = new DispatchDocumentRequirement
                {
                    CompanyId = dto.CompanyId,
                    DocumentType = dto.DocumentType,
                    DocumentName = dto.DocumentName,
                    Description = dto.Description,
                    IsMandatory = dto.IsMandatory,
                    AppliesToHazmatOnly = dto.AppliesToHazmatOnly,
                    AppliesToCrossBorderOnly = dto.AppliesToCrossBorderOnly,
                    FileExtensionAllowed = dto.FileExtensionAllowed,
                    IsActive = dto.IsActive,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = _tenantContext?.CurrentUser ?? "ADMIN_DESPACHO"
                };
                _dbContext.DispatchDocumentRequirements.Add(entity);
            }
            else
            {
                entity.DocumentName = dto.DocumentName;
                entity.Description = dto.Description;
                entity.IsMandatory = dto.IsMandatory;
                entity.AppliesToHazmatOnly = dto.AppliesToHazmatOnly;
                entity.AppliesToCrossBorderOnly = dto.AppliesToCrossBorderOnly;
                entity.FileExtensionAllowed = dto.FileExtensionAllowed;
                entity.IsActive = dto.IsActive;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = _tenantContext?.CurrentUser ?? "ADMIN_DESPACHO";
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<DispatchDocumentRequirementDto>.Success(MapRequirementToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar requerimiento documental");
            return Result<DispatchDocumentRequirementDto>.Failure($"Error al guardar requerimiento: {ex.Message}");
        }
    }

    public async Task<Result<List<TripRouteStretchLogDto>>> GetRouteStretchesAsync(int dispatchId, CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.TripRouteStretchLogs
                .Where(s => s.DispatchAuthorizationId == dispatchId && !s.IsDeleted)
                .OrderBy(s => s.StretchOrder)
                .Select(s => MapStretchToDto(s))
                .ToListAsync(ct);

            return Result<List<TripRouteStretchLogDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tramos de ruta para despacho {DispatchId}", dispatchId);
            return Result<List<TripRouteStretchLogDto>>.Failure($"Error al obtener tramos: {ex.Message}");
        }
    }

    public async Task<Result<TripRouteStretchLogDto>> CreateRouteStretchAsync(AddTripRouteStretchDto dto, CancellationToken ct = default)
    {
        try
        {
            var dispatch = await _dbContext.TripDispatchAuthorizations
                .FirstOrDefaultAsync(d => d.Id == dto.DispatchAuthorizationId && !d.IsDeleted, ct);

            if (dispatch == null)
                return Result<TripRouteStretchLogDto>.Failure("Despacho asociado no encontrado.");

            var entity = new TripRouteStretchLog
            {
                CompanyId = dispatch.CompanyId,
                DispatchAuthorizationId = dto.DispatchAuthorizationId,
                DispatchFolio = dispatch.DispatchFolio,
                StretchOrder = dto.StretchOrder,
                OriginLocationName = dto.OriginLocationName,
                DestinationLocationName = dto.DestinationLocationName,
                DistanceKm = dto.DistanceKm,
                EstimatedHours = dto.EstimatedHours,
                IsTollHighway = dto.IsTollHighway,
                IsCriticalRiskRoute = dto.IsCriticalRiskRoute,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = _tenantContext?.CurrentUser ?? "TRAFICO_RUTAS"
            };

            _dbContext.TripRouteStretchLogs.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<TripRouteStretchLogDto>.Success(MapStretchToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar tramo de ruta");
            return Result<TripRouteStretchLogDto>.Failure($"Error al agregar tramo: {ex.Message}");
        }
    }

    public async Task<Result<TripRouteStretchLogDto>> CreateCheckpointArrivalAsync(RecordCheckpointArrivalDto dto, CancellationToken ct = default)
    {
        try
        {
            var stretch = await _dbContext.TripRouteStretchLogs
                .FirstOrDefaultAsync(s => s.Id == dto.StretchLogId && !s.IsDeleted, ct);

            if (stretch == null)
                return Result<TripRouteStretchLogDto>.Failure("Tramo de ruta no encontrado.");

            stretch.CheckpointArrivalUtc = dto.ArrivalTimeUtc;
            stretch.CheckpointComments = dto.CheckpointComments;
            stretch.UpdatedAtUtc = DateTime.UtcNow;
            stretch.UpdatedBy = dto.ReportedByUser;

            await _dbContext.SaveChangesAsync(ct);
            return Result<TripRouteStretchLogDto>.Success(MapStretchToDto(stretch));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar arribo a checkpoint {StretchLogId}", dto.StretchLogId);
            return Result<TripRouteStretchLogDto>.Failure($"Error en checkpoint: {ex.Message}");
        }
    }

    private static DispatchDocumentRequirementDto MapRequirementToDto(DispatchDocumentRequirement r) =>
        new(
            Id: r.Id,
            CompanyId: r.CompanyId,
            DocumentType: r.DocumentType,
            DocumentName: r.DocumentName,
            Description: r.Description,
            IsMandatory: r.IsMandatory,
            AppliesToHazmatOnly: r.AppliesToHazmatOnly,
            AppliesToCrossBorderOnly: r.AppliesToCrossBorderOnly,
            FileExtensionAllowed: r.FileExtensionAllowed,
            IsActive: r.IsActive,
            CreatedAtUtc: r.CreatedAtUtc
        );

    private static TripRouteStretchLogDto MapStretchToDto(TripRouteStretchLog s) =>
        new(
            Id: s.Id,
            CompanyId: s.CompanyId,
            DispatchAuthorizationId: s.DispatchAuthorizationId,
            DispatchFolio: s.DispatchFolio,
            StretchOrder: s.StretchOrder,
            OriginLocationName: s.OriginLocationName,
            DestinationLocationName: s.DestinationLocationName,
            DistanceKm: s.DistanceKm,
            EstimatedHours: s.EstimatedHours,
            IsTollHighway: s.IsTollHighway,
            IsCriticalRiskRoute: s.IsCriticalRiskRoute,
            CheckpointArrivalUtc: s.CheckpointArrivalUtc,
            CheckpointComments: s.CheckpointComments,
            CreatedAtUtc: s.CreatedAtUtc
        );
}
