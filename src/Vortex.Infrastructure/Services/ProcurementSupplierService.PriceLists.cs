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
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    public async Task<Result<List<SupplierPriceListDto>>> GetPriceListsAsync(int companyId, int? supplierId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SupplierPriceLists
                .AsNoTracking()
                .Include(p => p.Items)
                .Where(p => p.CompanyId == companyId && !p.IsDeleted);

            if (supplierId.HasValue && supplierId.Value > 0)
            {
                query = query.Where(p => p.SupplierId == supplierId.Value);
            }

            var lists = await query
                .OrderByDescending(p => p.StartDate)
                .Select(p => new SupplierPriceListDto(
                    p.Id,
                    p.CompanyId,
                    p.ListCode,
                    p.SupplierId,
                    p.SupplierName,
                    p.SupplierRfc,
                    p.StartDate,
                    p.EndDate,
                    p.Currency,
                    p.DefaultDiscountPercent,
                    p.Status,
                    p.Notes,
                    p.Items.Count(i => !i.IsDeleted)))
                .ToListAsync(ct);

            return Result<List<SupplierPriceListDto>>.Success(lists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar listas de precios para empresa {CompanyId}", companyId);
            return Result<List<SupplierPriceListDto>>.Failure($"Error al consultar listas de precios: {ex.Message}");
        }
    }

    public async Task<Result<SupplierPriceListDto>> CreateOrUpdatePriceListAsync(CreateOrUpdateSupplierPriceListRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            SupplierPriceList entity;

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.SupplierPriceLists
                    .Include(p => p.Items)
                    .FirstOrDefaultAsync(p => p.Id == request.Id.Value && p.CompanyId == companyId && !p.IsDeleted, ct)
                    ?? throw new KeyNotFoundException($"No se encontró la lista de precios con ID {request.Id.Value}.");

                entity.ListCode = request.ListCode;
                entity.SupplierId = request.SupplierId;
                entity.SupplierName = request.SupplierName;
                entity.SupplierRfc = request.SupplierRfc;
                entity.StartDate = request.StartDate;
                entity.EndDate = request.EndDate;
                entity.Currency = request.Currency;
                entity.DefaultDiscountPercent = request.DefaultDiscountPercent;
                entity.Status = request.Status;
                entity.Notes = request.Notes;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                entity = new SupplierPriceList
                {
                    CompanyId = companyId,
                    ListCode = request.ListCode,
                    SupplierId = request.SupplierId,
                    SupplierName = request.SupplierName,
                    SupplierRfc = request.SupplierRfc,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    Currency = request.Currency,
                    DefaultDiscountPercent = request.DefaultDiscountPercent,
                    Status = request.Status,
                    Notes = request.Notes,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };

                _dbContext.SupplierPriceLists.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SupplierPriceListDto(
                entity.Id,
                entity.CompanyId,
                entity.ListCode,
                entity.SupplierId,
                entity.SupplierName,
                entity.SupplierRfc,
                entity.StartDate,
                entity.EndDate,
                entity.Currency,
                entity.DefaultDiscountPercent,
                entity.Status,
                entity.Notes,
                entity.Items?.Count(i => !i.IsDeleted) ?? 0
            );

            return Result<SupplierPriceListDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar lista de precios {ListCode}", request.ListCode);
            return Result<SupplierPriceListDto>.Failure($"Error al guardar lista de precios: {ex.Message}");
        }
    }

    public async Task<Result<List<SupplierPriceListItemDto>>> GetPriceListItemsAsync(int companyId, int priceListId, CancellationToken ct = default)
    {
        try
        {
            var items = await _dbContext.SupplierPriceListItems
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId && i.PriceListId == priceListId && !i.IsDeleted)
                .OrderBy(i => i.SupplyItemName)
                .Select(i => new SupplierPriceListItemDto(
                    i.Id,
                    i.CompanyId,
                    i.PriceListId,
                    i.SupplyItemId,
                    i.SupplyItemCode,
                    i.SupplyItemName,
                    i.ManufacturerPartNumber,
                    i.BaseListPrice,
                    i.DiscountPercent,
                    i.AgreedNetPrice,
                    i.Status))
                .ToListAsync(ct);

            return Result<List<SupplierPriceListItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar partidas de lista de precios {PriceListId}", priceListId);
            return Result<List<SupplierPriceListItemDto>>.Failure($"Error al consultar partidas: {ex.Message}");
        }
    }

    public async Task<Result<SupplierPriceListItemDto>> UpdatePriceListItemAsync(CreateOrUpdatePriceListItemRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISupplierProcurementPolicy>(companyId);
            if (!policy.ValidatePriceListDiscount(request.BaseListPrice, request.DiscountPercent, out var netAgreedPrice, out var policyError))
            {
                return Result<SupplierPriceListItemDto>.Failure(policyError);
            }

            SupplierPriceListItem item;

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                item = await _dbContext.SupplierPriceListItems
                    .FirstOrDefaultAsync(i => i.Id == request.Id.Value && i.CompanyId == companyId && !i.IsDeleted, ct)
                    ?? throw new KeyNotFoundException($"No se encontró la partida con ID {request.Id.Value}.");

                item.SupplyItemId = request.SupplyItemId;
                item.SupplyItemCode = request.SupplyItemCode;
                item.SupplyItemName = request.SupplyItemName;
                item.ManufacturerPartNumber = request.ManufacturerPartNumber;
                item.BaseListPrice = request.BaseListPrice;
                item.DiscountPercent = request.DiscountPercent;
                item.AgreedNetPrice = netAgreedPrice;
                item.Status = request.Status;
                item.UpdatedAtUtc = DateTime.UtcNow;
                item.UpdatedBy = user;
            }
            else
            {
                item = new SupplierPriceListItem
                {
                    CompanyId = companyId,
                    PriceListId = request.PriceListId,
                    SupplyItemId = request.SupplyItemId,
                    SupplyItemCode = request.SupplyItemCode,
                    SupplyItemName = request.SupplyItemName,
                    ManufacturerPartNumber = request.ManufacturerPartNumber,
                    BaseListPrice = request.BaseListPrice,
                    DiscountPercent = request.DiscountPercent,
                    AgreedNetPrice = netAgreedPrice,
                    Status = request.Status,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };

                _dbContext.SupplierPriceListItems.Add(item);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SupplierPriceListItemDto(
                item.Id,
                item.CompanyId,
                item.PriceListId,
                item.SupplyItemId,
                item.SupplyItemCode,
                item.SupplyItemName,
                item.ManufacturerPartNumber,
                item.BaseListPrice,
                item.DiscountPercent,
                item.AgreedNetPrice,
                item.Status
            );

            return Result<SupplierPriceListItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar partida de lista de precios");
            return Result<SupplierPriceListItemDto>.Failure($"Error al registrar partida: {ex.Message}");
        }
    }
}
