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

public partial class IndustrialFormulasWarehouseService
{
    public async Task<Result<ProductKitLegacyDto>> GetProductKitLegacyByIdAsync(
        int companyId,
        int kitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || kitId <= 0)
            return Result<ProductKitLegacyDto>.Failure("Kit de productos inválido.");

        var kit = await _dbContext.ProductKitMasters
            .IgnoreQueryFilters()
            .Include(k => k.Items)
            .FirstOrDefaultAsync(k => k.Id == kitId && k.CompanyId == companyId && !k.IsDeleted, ct);

        if (kit == null)
            return Result<ProductKitLegacyDto>.Failure($"No existe el kit de productos {kitId}.");

        return Result<ProductKitLegacyDto>.Success(MapKitLegacyDto(kit));
    }

    public async Task<Result<SaveProductKitHeaderLegacyResultDto>> SaveProductKitHeaderLegacyAsync(
        int companyId,
        SaveProductKitHeaderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(request.Name))
            return Result<SaveProductKitHeaderLegacyResultDto>.Failure(
                "El registro no fue Actualizado! intente mas tarde o llame a soporte por favor.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var editingId = request.Id ?? 0;
        var kitName = request.Name.Trim();

        ProductKitMaster? kit = editingId > 0
            ? await _dbContext.ProductKitMasters.IgnoreQueryFilters()
                .Include(k => k.Items)
                .FirstOrDefaultAsync(k => k.Id == editingId && k.CompanyId == companyId && !k.IsDeleted, ct)
            : null;

        if (kit == null)
        {
            var code = !string.IsNullOrWhiteSpace(request.KitCode)
                ? request.KitCode.Trim().ToUpperInvariant()
                : $"KIT-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
            kit = new ProductKitMaster
            {
                CompanyId = companyId,
                KitCode = code,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.ProductKitMasters.Add(kit);
        }
        else if (!string.IsNullOrWhiteSpace(request.KitCode))
        {
            kit.KitCode = request.KitCode.Trim().ToUpperInvariant();
        }

        kit.Name = kitName;
        kit.Description = request.Description?.Trim() ?? kit.Description;
        kit.UpdatedAtUtc = DateTime.UtcNow;
        kit.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<SaveProductKitHeaderLegacyResultDto>.Success(
            new SaveProductKitHeaderLegacyResultDto(
                kit.Id,
                $"El registro <b>{kit.Id}</b> fue Agregado!.",
                MapKitLegacyDto(kit)));
    }

    public async Task<Result<IReadOnlyList<ProductKitItemLegacyDto>>> ListProductKitItemsLegacyAsync(
        int companyId,
        int kitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || kitId <= 0)
            return Result<IReadOnlyList<ProductKitItemLegacyDto>>.Failure("Kit inválido.");

        var kit = await _dbContext.ProductKitMasters
            .IgnoreQueryFilters()
            .Include(k => k.Items)
            .FirstOrDefaultAsync(k => k.Id == kitId && k.CompanyId == companyId && !k.IsDeleted, ct);
        if (kit == null)
            return Result<IReadOnlyList<ProductKitItemLegacyDto>>.Failure("Kit no encontrado.");

        return Result<IReadOnlyList<ProductKitItemLegacyDto>>.Success(MapKitLegacyDto(kit).Items);
    }

    public async Task<Result<ProductKitItemLegacyDto>> SaveProductKitItemLegacyAsync(
        int companyId,
        SaveProductKitItemLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.KitId <= 0 || request.ProductId <= 0 || request.Quantity <= 0m)
            return Result<ProductKitItemLegacyDto>.Failure("Datos de artículo inválidos.");

        var kit = await _dbContext.ProductKitMasters
            .IgnoreQueryFilters()
            .Include(k => k.Items)
            .FirstOrDefaultAsync(k => k.Id == request.KitId && k.CompanyId == companyId && !k.IsDeleted, ct);
        if (kit == null)
            return Result<ProductKitItemLegacyDto>.Failure("Kit de productos no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var item = request.Id is > 0
            ? kit.Items.FirstOrDefault(i => i.Id == request.Id.Value)
            : null;

        if (item == null)
        {
            item = new ProductKitItem
            {
                KitId = kit.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            kit.Items.Add(item);
        }

        item.ProductId = request.ProductId;
        item.ProductCode = !string.IsNullOrWhiteSpace(request.ProductCode)
            ? request.ProductCode.Trim().ToUpperInvariant()
            : $"PROD-{request.ProductId}";
        item.ProductName = !string.IsNullOrWhiteSpace(request.ProductName)
            ? request.ProductName.Trim()
            : item.ProductCode;
        item.Quantity = request.Quantity;
        item.MeasurementUnitId = request.MeasurementUnitId;
        item.MeasurementUnitCode = !string.IsNullOrWhiteSpace(request.MeasurementUnitCode)
            ? request.MeasurementUnitCode.Trim().ToUpperInvariant()
            : "PZA";
        item.UnitCost = request.UnitCost;
        item.IsRequired = request.IsRequired;
        item.Status = "ACTIVO";

        kit.EstimatedTotalCost = kit.Items.Where(i => i.Status == "ACTIVO").Sum(i => i.Quantity * i.UnitCost);
        kit.UpdatedAtUtc = DateTime.UtcNow;
        kit.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ProductKitItemLegacyDto>.Success(new ProductKitItemLegacyDto(
            item.Id, item.KitId, item.ProductId, item.ProductCode, item.ProductName,
            item.Quantity, item.MeasurementUnitId, item.MeasurementUnitCode,
            item.UnitCost, item.IsRequired, item.Status));
    }

    public async Task<Result<string>> DeleteProductKitItemLegacyAsync(
        int companyId,
        int kitId,
        int itemId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || kitId <= 0 || itemId <= 0)
            return Result<string>.Failure(
                "El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

        var kit = await _dbContext.ProductKitMasters
            .IgnoreQueryFilters()
            .Include(k => k.Items)
            .FirstOrDefaultAsync(k => k.Id == kitId && k.CompanyId == companyId && !k.IsDeleted, ct);
        var item = kit?.Items.FirstOrDefault(i => i.Id == itemId && i.Status == "ACTIVO");
        if (kit == null || item == null)
            return Result<string>.Failure(
                "El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        item.Status = "CANCELADO";
        kit.EstimatedTotalCost = kit.Items.Where(i => i.Status == "ACTIVO").Sum(i => i.Quantity * i.UnitCost);
        kit.UpdatedAtUtc = DateTime.UtcNow;
        kit.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("El Articulo fue Eliminado!.");
    }

    private static ProductKitLegacyDto MapKitLegacyDto(ProductKitMaster kit) => new(
        kit.Id,
        kit.CompanyId,
        kit.KitCode,
        kit.Name,
        kit.Description,
        kit.EstimatedTotalCost,
        kit.Status,
        kit.Items.Where(i => i.Status == "ACTIVO")
            .OrderBy(i => i.Id)
            .Select(i => new ProductKitItemLegacyDto(
                i.Id, i.KitId, i.ProductId, i.ProductCode, i.ProductName,
                i.Quantity, i.MeasurementUnitId, i.MeasurementUnitCode,
                i.UnitCost, i.IsRequired, i.Status))
            .ToList());
}
