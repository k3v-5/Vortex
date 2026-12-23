using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FluentValidation;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Application.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeUniformService : IEmployeeUniformService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<EmployeeUniformService> _logger;
    private readonly IValidator<CreateUniformPpeItemRequest> _createItemValidator;
    private readonly IValidator<UpdateUniformPpeItemRequest> _updateItemValidator;
    private readonly IValidator<SaveEmployeeUniformProfileRequest> _saveProfileValidator;
    private readonly IValidator<CreateUniformIssuanceOrderRequest> _createOrderValidator;
    private readonly IValidator<CreateUniformReturnRecordRequest> _createReturnValidator;

    public EmployeeUniformService(
        VortexDbContext context,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<EmployeeUniformService> logger,
        IValidator<CreateUniformPpeItemRequest> createItemValidator,
        IValidator<UpdateUniformPpeItemRequest> updateItemValidator,
        IValidator<SaveEmployeeUniformProfileRequest> saveProfileValidator,
        IValidator<CreateUniformIssuanceOrderRequest> createOrderValidator,
        IValidator<CreateUniformReturnRecordRequest> createReturnValidator)
    {
        _context = context;
        _tenantPolicyProvider = tenantPolicyProvider;
        _logger = logger;
        _createItemValidator = createItemValidator;
        _updateItemValidator = updateItemValidator;
        _saveProfileValidator = saveProfileValidator;
        _createOrderValidator = createOrderValidator;
        _createReturnValidator = createReturnValidator;
    }

    #region Catálogo Maestro de Prendas y EPP

    public async Task<Result<IReadOnlyList<UniformPpeItemDto>>> GetCatalogItemsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _context.UniformPpeItems
                .Where(x => x.CompanyId == companyId)
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Name)
                .ToListAsync(cancellationToken);

            var dtos = items.Select(MapToItemDto).ToList();
            return Result<IReadOnlyList<UniformPpeItemDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el catálogo de uniformes y EPP para CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<UniformPpeItemDto>>.Failure("No fue posible consultar el catálogo de uniformes.");
        }
    }

    public async Task<Result<UniformPpeItemDto>> GetCatalogItemByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _context.UniformPpeItems
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, cancellationToken);

            if (item == null)
                return Result<UniformPpeItemDto>.Failure($"No se encontró la prenda o EPP con ID {id}.");

            return Result<UniformPpeItemDto>.Success(MapToItemDto(item));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar la prenda {Id} para CompanyId {CompanyId}", id, companyId);
            return Result<UniformPpeItemDto>.Failure("Error al consultar el artículo del catálogo.");
        }
    }

    public async Task<Result<UniformPpeItemDto>> CreateCatalogItemAsync(CreateUniformPpeItemRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createItemValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<UniformPpeItemDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            bool codeExists = await _context.UniformPpeItems
                .AnyAsync(x => x.CompanyId == request.CompanyId && x.ItemCode == request.ItemCode, cancellationToken);

            if (codeExists)
                return Result<UniformPpeItemDto>.Failure($"Ya existe una prenda o EPP con el código '{request.ItemCode}'.");

            var entity = new UniformPpeItemCatalog
            {
                ItemCode = request.ItemCode.Trim(),
                Name = request.Name.Trim(),
                Category = request.Category,
                StandardNorm = request.StandardNorm.Trim(),
                UnitCost = request.UnitCost,
                ReplacementCycleMonths = request.ReplacementCycleMonths,
                IsMandatoryReturnOnSeparation = request.IsMandatoryReturnOnSeparation,
                StockQuantity = request.StockQuantity,
                ReorderPoint = request.ReorderPoint,
                YardLocation = request.YardLocation.Trim(),
                IsActive = true,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _context.UniformPpeItems.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Prenda {Code} ({Name}) creada exitosamente en catálogo para CompanyId {CompanyId}",
                entity.ItemCode, entity.Name, entity.CompanyId);

            return Result<UniformPpeItemDto>.Success(MapToItemDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear la prenda en catálogo para CompanyId {CompanyId}", request.CompanyId);
            return Result<UniformPpeItemDto>.Failure("Error al registrar el artículo en el catálogo.");
        }
    }

    public async Task<Result<UniformPpeItemDto>> UpdateCatalogItemAsync(UpdateUniformPpeItemRequest request, int companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _updateItemValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<UniformPpeItemDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var entity = await _context.UniformPpeItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId, cancellationToken);

            if (entity == null)
                return Result<UniformPpeItemDto>.Failure($"No se encontró la prenda con ID {request.Id}.");

            entity.Name = request.Name.Trim();
            entity.Category = request.Category;
            entity.StandardNorm = request.StandardNorm.Trim();
            entity.UnitCost = request.UnitCost;
            entity.ReplacementCycleMonths = request.ReplacementCycleMonths;
            entity.IsMandatoryReturnOnSeparation = request.IsMandatoryReturnOnSeparation;
            entity.StockQuantity = request.StockQuantity;
            entity.ReorderPoint = request.ReorderPoint;
            entity.YardLocation = request.YardLocation.Trim();
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "SYSTEM";

            await _context.SaveChangesAsync(cancellationToken);
            return Result<UniformPpeItemDto>.Success(MapToItemDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la prenda {Id} para CompanyId {CompanyId}", request.Id, companyId);
            return Result<UniformPpeItemDto>.Failure("Error al actualizar el artículo en el catálogo.");
        }
    }

    public async Task<Result<bool>> DeleteCatalogItemAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _context.UniformPpeItems
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, cancellationToken);

            if (entity == null)
                return Result<bool>.Failure($"No se encontró la prenda con ID {id}.");

            entity.IsDeleted = true;
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = "SYSTEM";

            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar prenda con ID {Id}", id);
            return Result<bool>.Failure("Error al eliminar la prenda del catálogo.");
        }
    }

    #endregion
}
