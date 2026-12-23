using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeToolEquipmentService
{
    #region Artículos y Equipos

    public async Task<PagedResult<ToolEquipmentItemDto>> GetItemsPagedAsync(int companyId, int? categoryId, ToolItemStatus? status, string? searchTerm, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.ToolEquipmentItems
                .Include(i => i.Category)
                .Where(i => i.CompanyId == companyId && !i.IsDeleted);

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(i => i.CategoryId == categoryId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(i => i.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(i => i.ItemCode.ToLower().Contains(term)
                    || i.Name.ToLower().Contains(term)
                    || (i.SerialNumber != null && i.SerialNumber.ToLower().Contains(term))
                    || (i.Brand != null && i.Brand.ToLower().Contains(term))
                    || (i.ImeiNumber != null && i.ImeiNumber.ToLower().Contains(term)));
            }

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderBy(i => i.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new ToolEquipmentItemDto(
                    i.Id,
                    i.CompanyId,
                    i.CategoryId,
                    i.Category != null ? i.Category.Name : string.Empty,
                    i.Category != null ? i.Category.CategoryType : ToolEquipmentCategoryType.HerramientasTallerMecanico,
                    i.ItemCode,
                    i.Name,
                    i.SerialNumber,
                    i.Brand,
                    i.Model,
                    i.Description,
                    i.ImeiNumber,
                    i.SimCardNumber,
                    i.PhoneNumber,
                    i.MacAddress,
                    i.CommercialValue,
                    i.ReplacementCost,
                    i.Status,
                    i.Status.ToString(),
                    i.CurrentCondition,
                    i.CurrentCondition.ToString(),
                    i.WarehouseId,
                    i.WarehouseLocation,
                    i.PurchaseDate,
                    i.WarrantyExpirationDate
                ))
                .ToListAsync(ct);

            return new PagedResult<ToolEquipmentItemDto>(items, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al paginar artículos y herramientas para empresa {CompanyId}", companyId);
            return PagedResult<ToolEquipmentItemDto>.Empty(pageNumber, pageSize);
        }
    }

    public async Task<Result<ToolEquipmentItemDto>> GetItemByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var i = await _dbContext.ToolEquipmentItems
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (i == null)
            {
                return Result<ToolEquipmentItemDto>.Failure("Artículo o herramienta no encontrada.");
            }

            var dto = new ToolEquipmentItemDto(
                i.Id,
                i.CompanyId,
                i.CategoryId,
                i.Category?.Name ?? string.Empty,
                i.Category?.CategoryType ?? ToolEquipmentCategoryType.HerramientasTallerMecanico,
                i.ItemCode,
                i.Name,
                i.SerialNumber,
                i.Brand,
                i.Model,
                i.Description,
                i.ImeiNumber,
                i.SimCardNumber,
                i.PhoneNumber,
                i.MacAddress,
                i.CommercialValue,
                i.ReplacementCost,
                i.Status,
                i.Status.ToString(),
                i.CurrentCondition,
                i.CurrentCondition.ToString(),
                i.WarehouseId,
                i.WarehouseLocation,
                i.PurchaseDate,
                i.WarrantyExpirationDate
            );

            return Result<ToolEquipmentItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar artículo {ItemId}", id);
            return Result<ToolEquipmentItemDto>.Failure($"Error al consultar artículo: {ex.Message}");
        }
    }

    public async Task<Result<ToolEquipmentItemDto>> CreateItemAsync(CreateToolEquipmentItemRequest request, string currentUser, CancellationToken ct = default)
    {
        try
        {
            var exists = await _dbContext.ToolEquipmentItems
                .AnyAsync(i => i.CompanyId == request.CompanyId && i.ItemCode == request.ItemCode && !i.IsDeleted, ct);

            if (exists)
            {
                return Result<ToolEquipmentItemDto>.Failure($"Ya existe un artículo registrado con el código '{request.ItemCode}'.");
            }

            var category = await _dbContext.ToolEquipmentCategories
                .FirstOrDefaultAsync(c => c.Id == request.CategoryId && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);

            if (category == null)
            {
                return Result<ToolEquipmentItemDto>.Failure("La categoría especificada no existe.");
            }

            var item = new ToolEquipmentItem
            {
                CompanyId = request.CompanyId,
                CategoryId = request.CategoryId,
                ItemCode = request.ItemCode.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                SerialNumber = request.SerialNumber?.Trim(),
                Brand = request.Brand?.Trim(),
                Model = request.Model?.Trim(),
                Description = request.Description?.Trim(),
                ImeiNumber = request.ImeiNumber?.Trim(),
                SimCardNumber = request.SimCardNumber?.Trim(),
                PhoneNumber = request.PhoneNumber?.Trim(),
                MacAddress = request.MacAddress?.Trim(),
                CommercialValue = request.CommercialValue,
                ReplacementCost = request.ReplacementCost > 0 ? request.ReplacementCost : request.CommercialValue,
                Status = request.Status,
                CurrentCondition = request.CurrentCondition,
                WarehouseId = request.WarehouseId,
                WarehouseLocation = request.WarehouseLocation?.Trim(),
                PurchaseDate = request.PurchaseDate,
                WarrantyExpirationDate = request.WarrantyExpirationDate,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser ?? "SYSTEM"
            };

            _dbContext.ToolEquipmentItems.Add(item);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new ToolEquipmentItemDto(
                item.Id,
                item.CompanyId,
                item.CategoryId,
                category.Name,
                category.CategoryType,
                item.ItemCode,
                item.Name,
                item.SerialNumber,
                item.Brand,
                item.Model,
                item.Description,
                item.ImeiNumber,
                item.SimCardNumber,
                item.PhoneNumber,
                item.MacAddress,
                item.CommercialValue,
                item.ReplacementCost,
                item.Status,
                item.Status.ToString(),
                item.CurrentCondition,
                item.CurrentCondition.ToString(),
                item.WarehouseId,
                item.WarehouseLocation,
                item.PurchaseDate,
                item.WarrantyExpirationDate
            );

            return Result<ToolEquipmentItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear artículo o herramienta");
            return Result<ToolEquipmentItemDto>.Failure($"Error al crear artículo: {ex.Message}");
        }
    }

    public async Task<Result<ToolEquipmentItemDto>> UpdateItemAsync(UpdateToolEquipmentItemRequest request, string currentUser, CancellationToken ct = default)
    {
        try
        {
            var item = await _dbContext.ToolEquipmentItems
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.Id == request.Id && i.CompanyId == request.CompanyId && !i.IsDeleted, ct);

            if (item == null)
            {
                return Result<ToolEquipmentItemDto>.Failure("Artículo no encontrado.");
            }

            item.CategoryId = request.CategoryId;
            item.Name = request.Name.Trim();
            item.SerialNumber = request.SerialNumber?.Trim();
            item.Brand = request.Brand?.Trim();
            item.Model = request.Model?.Trim();
            item.Description = request.Description?.Trim();
            item.ImeiNumber = request.ImeiNumber?.Trim();
            item.SimCardNumber = request.SimCardNumber?.Trim();
            item.PhoneNumber = request.PhoneNumber?.Trim();
            item.MacAddress = request.MacAddress?.Trim();
            item.CommercialValue = request.CommercialValue;
            item.ReplacementCost = request.ReplacementCost;
            item.Status = request.Status;
            item.CurrentCondition = request.CurrentCondition;
            item.WarehouseId = request.WarehouseId;
            item.WarehouseLocation = request.WarehouseLocation?.Trim();
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = currentUser ?? "SYSTEM";

            await _dbContext.SaveChangesAsync(ct);

            var category = await _dbContext.ToolEquipmentCategories.FindAsync(new object[] { item.CategoryId }, ct);

            var dto = new ToolEquipmentItemDto(
                item.Id,
                item.CompanyId,
                item.CategoryId,
                category?.Name ?? string.Empty,
                category?.CategoryType ?? ToolEquipmentCategoryType.HerramientasTallerMecanico,
                item.ItemCode,
                item.Name,
                item.SerialNumber,
                item.Brand,
                item.Model,
                item.Description,
                item.ImeiNumber,
                item.SimCardNumber,
                item.PhoneNumber,
                item.MacAddress,
                item.CommercialValue,
                item.ReplacementCost,
                item.Status,
                item.Status.ToString(),
                item.CurrentCondition,
                item.CurrentCondition.ToString(),
                item.WarehouseId,
                item.WarehouseLocation,
                item.PurchaseDate,
                item.WarrantyExpirationDate
            );

            return Result<ToolEquipmentItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar artículo {ItemId}", request.Id);
            return Result<ToolEquipmentItemDto>.Failure($"Error al actualizar artículo: {ex.Message}");
        }
    }

    #endregion
}
