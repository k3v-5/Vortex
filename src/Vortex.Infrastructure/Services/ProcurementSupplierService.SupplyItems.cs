using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    public async Task<Result<List<OperationalSupplyItemDto>>> GetSupplyItemsAsync(int companyId, string? category = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.OperationalSupplyItems
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && !s.IsDeleted);

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(s => s.Category == category);
            }

            var items = await query
                .OrderBy(s => s.Name)
                .Select(s => new OperationalSupplyItemDto(
                    s.Id,
                    s.CompanyId,
                    s.ItemCode,
                    s.Name,
                    s.Category,
                    s.UnitOfMeasure,
                    s.AverageCost,
                    s.LastPurchasePrice,
                    s.MinStock,
                    s.MaxStock,
                    s.CurrentStock,
                    s.HasWarrantyCoverage,
                    s.WarrantyDays,
                    s.Status))
                .ToListAsync(ct);

            return Result<List<OperationalSupplyItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar catálogo de insumos para empresa {CompanyId}", companyId);
            return Result<List<OperationalSupplyItemDto>>.Failure($"Error al consultar insumos: {ex.Message}");
        }
    }

    public async Task<Result<OperationalSupplyItemDto>> CreateOrUpdateSupplyItemAsync(CreateOrUpdateSupplyItemRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            OperationalSupplyItem item;

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                item = await _dbContext.OperationalSupplyItems
                    .FirstOrDefaultAsync(s => s.Id == request.Id.Value && s.CompanyId == companyId && !s.IsDeleted, ct)
                    ?? throw new KeyNotFoundException($"No se encontró el insumo con ID {request.Id.Value}.");

                item.ItemCode = request.ItemCode;
                item.Name = request.Name;
                item.Category = request.Category;
                item.UnitOfMeasure = request.UnitOfMeasure;
                item.AverageCost = request.AverageCost;
                item.LastPurchasePrice = request.LastPurchasePrice;
                item.MinStock = request.MinStock;
                item.MaxStock = request.MaxStock;
                item.CurrentStock = request.CurrentStock;
                item.HasWarrantyCoverage = request.HasWarrantyCoverage;
                item.WarrantyDays = request.WarrantyDays;
                item.Status = request.Status;
                item.UpdatedAtUtc = DateTime.UtcNow;
                item.UpdatedBy = user;
            }
            else
            {
                item = new OperationalSupplyItem
                {
                    CompanyId = companyId,
                    ItemCode = request.ItemCode,
                    Name = request.Name,
                    Category = request.Category,
                    UnitOfMeasure = request.UnitOfMeasure,
                    AverageCost = request.AverageCost,
                    LastPurchasePrice = request.LastPurchasePrice,
                    MinStock = request.MinStock,
                    MaxStock = request.MaxStock,
                    CurrentStock = request.CurrentStock,
                    HasWarrantyCoverage = request.HasWarrantyCoverage,
                    WarrantyDays = request.WarrantyDays,
                    Status = request.Status,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };

                _dbContext.OperationalSupplyItems.Add(item);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new OperationalSupplyItemDto(
                item.Id,
                item.CompanyId,
                item.ItemCode,
                item.Name,
                item.Category,
                item.UnitOfMeasure,
                item.AverageCost,
                item.LastPurchasePrice,
                item.MinStock,
                item.MaxStock,
                item.CurrentStock,
                item.HasWarrantyCoverage,
                item.WarrantyDays,
                item.Status
            );

            return Result<OperationalSupplyItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar insumo operativo {ItemCode}", request.ItemCode);
            return Result<OperationalSupplyItemDto>.Failure($"Error al registrar insumo: {ex.Message}");
        }
    }
}
