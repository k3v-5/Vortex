using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<RecoveredWorkshopMaterialDto>> RegisterRecoveredMaterialLegacyAsync(
        int companyId,
        RegisterRecoveredMaterialRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.WarehouseId <= 0)
        {
            return Result<RecoveredWorkshopMaterialDto>.Failure("El almacén es obligatorio.");
        }

        if (request.ArticleId <= 0)
        {
            return Result<RecoveredWorkshopMaterialDto>.Failure("El artículo es obligatorio.");
        }

        var newRecord = new RecoveredWorkshopMaterialRecord
        {
            CompanyId = companyId,
            WarehouseId = request.WarehouseId,
            WarehouseName = $"ALMACEN-{request.WarehouseId}",
            ArticleId = request.ArticleId,
            ArticleName = $"ARTICULO-{request.ArticleId}",
            CurrentStock = request.CurrentStock,
            Quantity = request.Quantity,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.RecoveredWorkshopMaterialRecords.AddAsync(newRecord, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<RecoveredWorkshopMaterialDto>.Success(new RecoveredWorkshopMaterialDto(
            newRecord.Id,
            newRecord.CompanyId,
            newRecord.WarehouseId,
            newRecord.WarehouseName,
            newRecord.ArticleId,
            newRecord.ArticleName,
            newRecord.CurrentStock,
            newRecord.Quantity));
    }

    public async Task<Result<IReadOnlyList<RecoveredWorkshopMaterialDto>>> ListRecoveredMaterialsLegacyAsync(
        int companyId,
        int? warehouseId = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.RecoveredWorkshopMaterialRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId);

        if (warehouseId.HasValue && warehouseId.Value > 0)
        {
            query = query.Where(m => m.WarehouseId == warehouseId.Value);
        }

        var list = await query
            .OrderByDescending(m => m.Id)
            .Select(m => new RecoveredWorkshopMaterialDto(
                m.Id,
                m.CompanyId,
                m.WarehouseId,
                m.WarehouseName,
                m.ArticleId,
                m.ArticleName,
                m.CurrentStock,
                m.Quantity))
            .ToListAsync(ct);

        return Result<IReadOnlyList<RecoveredWorkshopMaterialDto>>.Success(list);
    }
}
