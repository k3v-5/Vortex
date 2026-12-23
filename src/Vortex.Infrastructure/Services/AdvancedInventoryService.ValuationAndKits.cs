using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.AdvancedInventory.Dtos;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedInventoryService
{
    public async Task<PagedResult<InventoryValuationBatchDto>> GetValuationBatchesAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {

        var query = _dbContext.InventoryValuationBatches
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId);

        int total = await query.CountAsync(ct);
        var batches = await query
            .OrderByDescending(v => v.ValuationDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new InventoryValuationBatchDto(
                v.Id,
                v.CompanyId,
                v.BatchFolio,
                v.WarehouseId,
                v.WarehouseName,
                v.ValuationMethod,
                v.TotalProductsValuated,
                v.TotalInventoryCostValue,
                v.CriticalItemsBelowMinimum,
                v.OverstockedItemsAboveMaximum,
                v.ValuationDateUtc,
                v.ValuationStatus,
                v.PerformedByUserName,
                v.AuditorNotes,
                new List<InventoryValuationItemDto>()
            ))
            .ToListAsync(ct);

        return PagedResult<InventoryValuationBatchDto>.Create(batches, page, pageSize, total);
    }

    public async Task<Result<InventoryValuationBatchDto>> ProcessValuationAsync(int companyId, RunInventoryValuationRequest request, CancellationToken ct = default)
    {

        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedInventoryPolicy>(companyId);
        string method = !string.IsNullOrWhiteSpace(request.ValuationMethod) ? request.ValuationMethod : policy.DefaultValuationMethod;

        var items = await GetCriticalStockItemsAsync(companyId, request.WarehouseId, ct);
        var valList = items.Value ?? new List<InventoryValuationItemDto>();

        decimal totalValue = valList.Sum(i => i.TotalValuationAmount);
        int belowMin = valList.Count(i => i.IsBelowMinimum);
        int overMax = valList.Count(i => i.IsOverMaximum);

        var folio = $"VAL-{DateTime.UtcNow:yyyyMMdd}-{RandomNumberGenerator.GetInt32(1000, 9999)}";

        var batch = new InventoryValuationBatch
        {
            CompanyId = companyId,
            BatchFolio = folio,
            WarehouseId = request.WarehouseId,
            WarehouseName = request.WarehouseName,
            ValuationMethod = method,
            TotalProductsValuated = valList.Count,
            TotalInventoryCostValue = totalValue,
            CriticalItemsBelowMinimum = belowMin,
            OverstockedItemsAboveMaximum = overMax,
            ValuationDateUtc = DateTime.UtcNow,
            ValuationStatus = "CERTIFIED",
            PerformedByUserName = request.PerformedByUserName,
            AuditorNotes = request.AuditorNotes ?? $"Valuación calculada mediante método {method}.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.PerformedByUserName
        };

        _dbContext.InventoryValuationBatches.Add(batch);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Ejecutada valuación {Folio}: {Count} items, valor total ${Value:N2} MXN", folio, valList.Count, totalValue);

        return Result<InventoryValuationBatchDto>.Success(new InventoryValuationBatchDto(
            batch.Id,
            batch.CompanyId,
            batch.BatchFolio,
            batch.WarehouseId,
            batch.WarehouseName,
            batch.ValuationMethod,
            batch.TotalProductsValuated,
            batch.TotalInventoryCostValue,
            batch.CriticalItemsBelowMinimum,
            batch.OverstockedItemsAboveMaximum,
            batch.ValuationDateUtc,
            batch.ValuationStatus,
            batch.PerformedByUserName,
            batch.AuditorNotes,
            valList
        ));
    }

    public async Task<Result<List<InventoryValuationItemDto>>> GetCriticalStockItemsAsync(int companyId, int warehouseId, CancellationToken ct = default)
    {

        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedInventoryPolicy>(companyId);

        var mockCatalog = new List<InventoryValuationItemDto>
        {
            new(101, "REF-FLT-2026", "Filtro de Aceite Sintético Heavy Duty DD15", "Filtros y Lubricantes", 12m, 450m, 5400m, 20m, 100m, true, false),
            new(102, "BAL-FRE-009", "Juego de Balatas Delanteras Bendix Spicer", "Frenos y Tambores", 8m, 1850m, 14800m, 15m, 60m, true, false),
            new(103, "AMOR-TRA-55", "Amortiguador Gabriel Fleet King Eje Trasero", "Suspensión", 24m, 1150m, 27600m, 10m, 50m, false, false),
            new(104, "FLT-COM-DD15", "Filtro Primario Combustible Separador Agua", "Filtros y Lubricantes", 5m, 850m, 4250m, 18m, 80m, true, false),
            new(105, "ROT-SUSP-10", "Rótula de Dirección Heavy Duty Cascadia", "Suspensión y Dirección", 14m, 2200m, 30800m, 8m, 30m, false, false),
            new(106, "MANG-TURB-01", "Manguera de Silicón Alta Temperatura Turbocharger", "Motor y Enfriamiento", 3m, 1600m, 4800m, 6m, 25m, true, false),
            new(107, "BAND-SERP-8PK", "Banda Serpentina 8 Nervaduras Micro-V", "Motor", 28m, 720m, 20160m, 12m, 40m, false, false),
            new(108, "VALV-PURGA-AD9", "Válvula de Purga Secador de Aire Bendix AD-9", "Neumática y Frenos", 4m, 2900m, 11600m, 8m, 25m, true, false),
            new(109, "FARO-LED-CASC", "Faro Principal LED Cascadia 2026 Alta Intensidad", "Eléctrico e Iluminación", 18m, 5400m, 97200m, 4m, 15m, false, true),
            new(110, "TERMOSTATO-DD", "Termostato Doble Detroit Diesel 180°F", "Enfriamiento", 16m, 980m, 15680m, 6m, 30m, false, false)
        };

        var evaluated = mockCatalog.Select(item =>
        {
            decimal effectiveMin = item.MinimumStockAlert * policy.CriticalStockSafetyMultiplier;
            bool isBelow = item.CurrentStockQuantity <= effectiveMin;
            bool isOver = item.CurrentStockQuantity > item.MaximumStockLimit;
            return item with { IsBelowMinimum = isBelow, IsOverMaximum = isOver };
        }).ToList();

        return await Task.FromResult(Result<List<InventoryValuationItemDto>>.Success(evaluated));
    }

    public async Task<PagedResult<WarehouseProductKitDto>> GetProductKitsAsync(int companyId, int page, int pageSize, string? category = null, CancellationToken ct = default)
    {

        var query = _dbContext.WarehouseProductKits
            .AsNoTracking()
            .Where(k => k.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(k => k.MaintenanceCategory == category);

        int total = await query.CountAsync(ct);
        var kits = await query
            .OrderBy(k => k.KitCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var kitIds = kits.Select(k => k.Id).ToList();
        var components = await _dbContext.WarehouseKitComponents
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && kitIds.Contains(c.WarehouseProductKitId))
            .ToListAsync(ct);

        var resultList = kits.Select(k => new WarehouseProductKitDto(
            k.Id,
            k.CompanyId,
            k.KitCode,
            k.KitName,
            k.MaintenanceCategory,
            k.Description,
            k.EstimatedTotalCost,
            k.IsActive,
            k.CompatibleVehicleModels,
            k.CreatedAtUtc,
            components.Where(c => c.WarehouseProductKitId == k.Id).Select(c => new WarehouseKitComponentDto(
                c.Id,
                c.ProductId,
                c.ProductCode,
                c.ProductName,
                c.RequiredQuantity,
                c.UnitOfMeasure,
                c.UnitCost,
                c.IsMandatory
            )).ToList()
        )).ToList();

        return PagedResult<WarehouseProductKitDto>.Create(resultList, page, pageSize, total);
    }

    public async Task<Result<WarehouseProductKitDto>> CreateProductKitAsync(int companyId, CreateProductKitRequest request, CancellationToken ct = default)
    {

        if (await _dbContext.WarehouseProductKits.AnyAsync(k => k.CompanyId == companyId && k.KitCode == request.KitCode, ct))
            return Result<WarehouseProductKitDto>.Failure($"Ya existe un kit con el código '{request.KitCode}'.");

        decimal totalCost = request.Components.Sum(c => c.RequiredQuantity * c.UnitCost);

        var kit = new WarehouseProductKit
        {
            CompanyId = companyId,
            KitCode = request.KitCode,
            KitName = request.KitName,
            MaintenanceCategory = request.MaintenanceCategory,
            Description = request.Description,
            EstimatedTotalCost = totalCost,
            IsActive = true,
            CompatibleVehicleModels = request.CompatibleVehicleModels ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PARTS_MANAGER"
        };

        _dbContext.WarehouseProductKits.Add(kit);
        await _dbContext.SaveChangesAsync(ct);

        foreach (var c in request.Components)
        {
            _dbContext.WarehouseKitComponents.Add(new WarehouseKitComponent
            {
                CompanyId = companyId,
                WarehouseProductKitId = kit.Id,
                ProductId = c.ProductId,
                ProductCode = c.ProductCode,
                ProductName = c.ProductName,
                RequiredQuantity = c.RequiredQuantity,
                UnitOfMeasure = c.UnitOfMeasure,
                UnitCost = c.UnitCost,
                IsMandatory = c.IsMandatory,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "PARTS_MANAGER"
            });
        }

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Creado Kit de Refacciones {Code} con {Count} componentes por ${Cost} MXN", kit.KitCode, request.Components.Count, totalCost);

        var createdComponents = request.Components.Select((c, idx) => new WarehouseKitComponentDto(
            idx + 1,
            c.ProductId,
            c.ProductCode,
            c.ProductName,
            c.RequiredQuantity,
            c.UnitOfMeasure,
            c.UnitCost,
            c.IsMandatory
        )).ToList();

        return Result<WarehouseProductKitDto>.Success(new WarehouseProductKitDto(
            kit.Id,
            kit.CompanyId,
            kit.KitCode,
            kit.KitName,
            kit.MaintenanceCategory,
            kit.Description,
            kit.EstimatedTotalCost,
            kit.IsActive,
            kit.CompatibleVehicleModels,
            kit.CreatedAtUtc,
            createdComponents
        ));
    }
}
