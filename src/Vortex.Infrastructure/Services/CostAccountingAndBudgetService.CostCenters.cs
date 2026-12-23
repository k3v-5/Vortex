using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CostAccountingAndBudgetService
{
    public async Task<Result<PagedResult<CostCenterDto>>> GetCostCentersAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CostCenters
                .Where(c => c.CompanyId == companyId && !c.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(c => c.Status == status);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(c => c.Code)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CostCenterDto(
                    c.Id,
                    c.CompanyId,
                    c.Code,
                    c.Name,
                    c.Description,
                    c.BusinessUnitId,
                    c.BusinessUnitName,
                    c.Address,
                    c.CostType,
                    c.Status,
                    c.IsActive,
                    c.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<CostCenterDto>>.Success(new PagedResult<CostCenterDto>(items, totalCount, pageNumber, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar centros de costo para CompanyId {CompanyId}", companyId);
            return Result<PagedResult<CostCenterDto>>.Failure("No fue posible consultar los centros de costo.");
        }
    }

    public async Task<Result<CostCenterDto>> GetCostCenterByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var c = await _dbContext.CostCenters
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (c == null)
            {
                return Result<CostCenterDto>.Failure($"No se encontró el centro de costos con ID {id}.");
            }

            return Result<CostCenterDto>.Success(new CostCenterDto(
                c.Id,
                c.CompanyId,
                c.Code,
                c.Name,
                c.Description,
                c.BusinessUnitId,
                c.BusinessUnitName,
                c.Address,
                c.CostType,
                c.Status,
                c.IsActive,
                c.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar centro de costo {Id} para CompanyId {CompanyId}", id, companyId);
            return Result<CostCenterDto>.Failure("Error al consultar el centro de costos especificado.");
        }
    }

    public async Task<Result<CostCenterDto>> CreateCostCenterAsync(CreateCostCenterRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var exists = await _dbContext.CostCenters
                .AnyAsync(c => c.CompanyId == request.CompanyId && c.Code == request.Code && !c.IsDeleted, cancellationToken);

            if (exists)
            {
                return Result<CostCenterDto>.Failure($"Ya existe un centro de costos con la clave '{request.Code}' en esta empresa.");
            }

            var entity = new CostCenter
            {
                CompanyId = request.CompanyId,
                Code = request.Code.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                Description = request.Description ?? string.Empty,
                BusinessUnitId = request.BusinessUnitId,
                BusinessUnitName = request.BusinessUnitName ?? string.Empty,
                Address = request.Address ?? string.Empty,
                CostType = string.IsNullOrWhiteSpace(request.CostType) ? "Operativo" : request.CostType.Trim(),
                Status = "Activo",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.CostCenters.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Centro de costos creado: {Code} ({Name}) por {User}", entity.Code, entity.Name, userName);

            return Result<CostCenterDto>.Success(new CostCenterDto(
                entity.Id,
                entity.CompanyId,
                entity.Code,
                entity.Name,
                entity.Description,
                entity.BusinessUnitId,
                entity.BusinessUnitName,
                entity.Address,
                entity.CostType,
                entity.Status,
                entity.IsActive,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear centro de costo {Code}", request.Code);
            return Result<CostCenterDto>.Failure("Error interno al registrar el centro de costo.");
        }
    }

    public async Task<Result<CostCenterDto>> UpdateCostCenterAsync(UpdateCostCenterRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.CostCenters
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<CostCenterDto>.Failure($"No se localizó el centro de costo con ID {request.Id}.");
            }

            entity.Name = request.Name.Trim();
            entity.Description = request.Description ?? string.Empty;
            entity.BusinessUnitId = request.BusinessUnitId;
            entity.BusinessUnitName = request.BusinessUnitName ?? string.Empty;
            entity.Address = request.Address ?? string.Empty;
            entity.CostType = request.CostType.Trim();
            entity.Status = request.Status.Trim();
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = userName;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CostCenterDto>.Success(new CostCenterDto(
                entity.Id,
                entity.CompanyId,
                entity.Code,
                entity.Name,
                entity.Description,
                entity.BusinessUnitId,
                entity.BusinessUnitName,
                entity.Address,
                entity.CostType,
                entity.Status,
                entity.IsActive,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar centro de costo {Id}", request.Id);
            return Result<CostCenterDto>.Failure("No se pudo actualizar el centro de costo.");
        }
    }
}
