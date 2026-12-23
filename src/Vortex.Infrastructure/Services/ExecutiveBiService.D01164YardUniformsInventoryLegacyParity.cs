using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<YardUniformInventorySummaryLegacyDto>> QueryYardUniformInventoryLegacyAsync(
        int companyId,
        string? category = null,
        string? search = null,
        bool? onlyLowStock = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<YardUniformInventorySummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.YardUniformInventoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "TODAS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Category == category.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.ItemCode.Contains(term) ||
                x.Name.Contains(term) ||
                x.YardLocation.Contains(term));
        }

        if (onlyLowStock == true)
            query = query.Where(x => x.StockQuantity <= x.ReorderPoint);

        var rows = await query.OrderBy(x => x.ItemCode).ToListAsync(ct);
        var items = rows.Select(MapYardUniformDto).ToList();

        return Result<YardUniformInventorySummaryLegacyDto>.Success(new YardUniformInventorySummaryLegacyDto(
            items.Count,
            items.Count(i => i.NeedsReorder),
            items.Sum(i => i.TotalValuation),
            items));
    }

    public async Task<Result<YardUniformInventoryLegacyDto>> UpsertYardUniformInventoryLegacyAsync(
        UpsertYardUniformInventoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertYardUniformInventoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<YardUniformInventoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        YardUniformInventoryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.YardUniformInventoryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<YardUniformInventoryLegacyDto>.Failure($"Uniforme de patio #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new YardUniformInventoryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.YardUniformInventoryRecords.Add(entity);
        }

        entity.ItemCode = request.ItemCode.Trim().ToUpperInvariant();
        entity.Name = request.Name.Trim();
        entity.Category = request.Category.Trim().ToUpperInvariant();
        entity.StandardNorm = request.StandardNorm.Trim();
        entity.YardLocation = request.YardLocation.Trim();
        entity.StockQuantity = request.StockQuantity;
        entity.ReorderPoint = request.ReorderPoint;
        entity.UnitCost = request.UnitCost;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<YardUniformInventoryLegacyDto>.Success(MapYardUniformDto(entity));
    }

    private static YardUniformInventoryLegacyDto MapYardUniformDto(YardUniformInventoryRecord x) => new(
        x.Id,
        x.CompanyId,
        x.ItemCode,
        x.Name,
        x.Category,
        x.StandardNorm,
        x.YardLocation,
        x.StockQuantity,
        x.ReorderPoint,
        x.StockQuantity <= x.ReorderPoint,
        x.UnitCost,
        Math.Round(x.StockQuantity * x.UnitCost, 4));
}
