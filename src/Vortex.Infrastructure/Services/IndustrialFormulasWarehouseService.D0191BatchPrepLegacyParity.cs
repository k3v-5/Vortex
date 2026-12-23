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
    public async Task<Result<BatchMixPrepLegacyDto>> GetBatchMixLegacyByIdAsync(
        int companyId,
        int mixId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BatchMixPrepLegacyDto>.Failure("Empresa requerida.");

        var mix = await _dbContext.ProductionBatchMixes
            .AsNoTracking()
            .Include(m => m.Details)
            .FirstOrDefaultAsync(m => m.Id == mixId && m.CompanyId == companyId && !m.IsDeleted, ct);

        if (mix == null)
            return Result<BatchMixPrepLegacyDto>.Failure("Preparación de armado no encontrada.");

        return Result<BatchMixPrepLegacyDto>.Success(MapBatchMixLegacyDto(mix));
    }

    public async Task<Result<BatchMixUnitConversionResultDto>> GetMixUnitConversionFactorLegacyAsync(
        int companyId,
        int articleUnitId,
        int requestedUnitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BatchMixUnitConversionResultDto>.Failure("Empresa requerida.");

        var factor = await ResolveConversionFactorAsync(companyId, articleUnitId, requestedUnitId, ct);
        if (factor == null)
            return Result<BatchMixUnitConversionResultDto>.Failure("No se encontró factor de conversión entre las unidades seleccionadas.");

        return Result<BatchMixUnitConversionResultDto>.Success(
            new BatchMixUnitConversionResultDto(articleUnitId, requestedUnitId, factor.Value, "Factor de conversión calculado."));
    }

    public async Task<Result<IReadOnlyList<UnitConversionLegacyDto>>> ListPurchaseUnitsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitConversionLegacyDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.MeasurementUnitConversionRecords
            .AsNoTracking()
            .Where(u => u.CompanyId == companyId && !u.IsDeleted && u.Status == "ACTIVO")
            .OrderBy(u => u.PurchaseUnitName)
            .Select(u => new UnitConversionLegacyDto(
                u.Id,
                u.CompanyId,
                u.PurchaseUnitId,
                u.PurchaseUnitCode,
                u.PurchaseUnitName,
                u.OutputUnitId,
                u.OutputUnitCode,
                u.OutputUnitName,
                u.ConversionFactor,
                u.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitConversionLegacyDto>>.Success(items);
    }

    public async Task<Result<BatchMixPrepOperationResultDto>> SaveBatchMixPreparationLegacyAsync(
        int companyId,
        SaveBatchMixPrepLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BatchMixPrepOperationResultDto>.Failure("Empresa requerida.");

        if (request.FormulaId <= 0 || request.ScheduledQuantity <= 0)
            return Result<BatchMixPrepOperationResultDto>.Failure("Fórmula y cantidad programada válidas son requeridas.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        ProductionBatchMix? mix;

        if (request.Id > 0)
        {
            mix = await _dbContext.ProductionBatchMixes
                .Include(m => m.Details)
                .FirstOrDefaultAsync(m => m.Id == request.Id && m.CompanyId == companyId && !m.IsDeleted, ct);

            if (mix == null)
                return Result<BatchMixPrepOperationResultDto>.Failure("Preparación de armado no encontrada.");

            if (IsMixLockedStatus(mix.PreparationStatus))
                return Result<BatchMixPrepOperationResultDto>.Failure("No se puede modificar una preparación en estatus EN PROCESO o FINALIZADO.");

            mix.WarehouseId = request.WarehouseId;
            mix.WarehouseName = request.WarehouseName.Trim();
            mix.ScheduledQuantity = request.ScheduledQuantity;
            mix.MeasurementUnitId = request.MeasurementUnitId;
            mix.MeasurementUnitName = request.MeasurementUnitName.Trim();
            mix.PreparationDate = request.PreparationDate;
            mix.UpdatedAtUtc = now;
            mix.UpdatedBy = actor;
        }
        else
        {
            var nextFolio = request.Folio > 0
                ? request.Folio
                : (await _dbContext.ProductionBatchMixes.Where(m => m.CompanyId == companyId).Select(m => (int?)m.Folio).MaxAsync(ct) ?? 0) + 1;

            mix = new ProductionBatchMix
            {
                CompanyId = companyId,
                Folio = nextFolio,
                FormulaId = request.FormulaId,
                FormulaFolio = request.FormulaFolio.Trim(),
                TargetProductId = request.TargetProductId,
                TargetProductName = request.TargetProductName.Trim(),
                WarehouseId = request.WarehouseId,
                WarehouseName = request.WarehouseName.Trim(),
                ScheduledQuantity = request.ScheduledQuantity,
                MeasurementUnitId = request.MeasurementUnitId,
                MeasurementUnitName = request.MeasurementUnitName.Trim(),
                PreparationDate = request.PreparationDate,
                Status = "PROGRAMADA",
                PreparationStatus = "PENDIENTE",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.ProductionBatchMixes.Add(mix);
        }

        foreach (var line in request.Details)
        {
            var factor = await ResolveConversionFactorAsync(companyId, line.ArticleUnitId, line.RequestedUnitId, ct);
            if (factor == null)
                return Result<BatchMixPrepOperationResultDto>.Failure($"No existe conversión de unidad {line.ArticleUnitId} a {line.RequestedUnitId}.");

            var requiredQty = Math.Round(line.PlannedQuantity * line.WarehouseEntryQuantity * factor.Value, 4, MidpointRounding.AwayFromZero);
            var saldo = Math.Round(requiredQty * line.UnitPrice, 2, MidpointRounding.AwayFromZero);

            var existing = line.Id > 0 ? mix.Details.FirstOrDefault(d => d.Id == line.Id) : null;
            if (existing != null)
            {
                existing.PlannedQuantity = line.PlannedQuantity;
                existing.FinalActualQuantity = requiredQty;
                existing.UnitPrice = line.UnitPrice;
                existing.TotalPrice = saldo;
                existing.MeasurementUnitId = line.RequestedUnitId;
                existing.MeasurementUnitName = line.RequestedUnitName.Trim();
                existing.UpdatedAtUtc = now;
                existing.UpdatedBy = actor;
            }
            else
            {
                mix.Details.Add(new ProductionBatchMixDetail
                {
                    FormulaId = mix.FormulaId,
                    IngredientProductId = line.IngredientProductId,
                    IngredientCode = line.IngredientCode.Trim(),
                    IngredientName = line.IngredientName.Trim(),
                    PlannedQuantity = line.PlannedQuantity,
                    FinalActualQuantity = requiredQty,
                    UnitPrice = line.UnitPrice,
                    TotalPrice = saldo,
                    MeasurementUnitId = line.RequestedUnitId,
                    MeasurementUnitName = line.RequestedUnitName.Trim(),
                    Status = "CONSUMIDO",
                    CreatedAtUtc = now,
                    CreatedBy = actor
                });
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<BatchMixPrepOperationResultDto>.Success(
            new BatchMixPrepOperationResultDto(mix.Id, $"El registro {mix.Folio} fue Actualizado!.", MapBatchMixLegacyDto(mix)));
    }

    public async Task<Result<string>> DeleteBatchMixLegacyAsync(
        int companyId,
        int mixId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var mix = await _dbContext.ProductionBatchMixes
            .FirstOrDefaultAsync(m => m.Id == mixId && m.CompanyId == companyId && !m.IsDeleted, ct);

        if (mix == null)
            return Result<string>.Failure("Preparación de armado no encontrada.");

        if (IsMixLockedStatus(mix.PreparationStatus))
            return Result<string>.Failure("No se puede eliminar una preparación en estatus EN PROCESO o FINALIZADO.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        mix.IsDeleted = true;
        mix.DeletedAtUtc = now;
        mix.DeletedBy = actor;
        mix.UpdatedAtUtc = now;
        mix.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {mix.Folio} fue eliminado!.");
    }

    public async Task<Result<string>> DeleteBatchMixDetailLegacyAsync(
        int companyId,
        int mixId,
        int detailId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var mix = await _dbContext.ProductionBatchMixes
            .Include(m => m.Details)
            .FirstOrDefaultAsync(m => m.Id == mixId && m.CompanyId == companyId && !m.IsDeleted, ct);

        if (mix == null)
            return Result<string>.Failure("Preparación de armado no encontrada.");

        if (IsMixLockedStatus(mix.PreparationStatus))
            return Result<string>.Failure("No se puede eliminar detalle de una preparación en estatus EN PROCESO o FINALIZADO.");

        var detail = mix.Details.FirstOrDefault(d => d.Id == detailId);
        if (detail == null)
            return Result<string>.Failure("Detalle de preparación no encontrado.");

        _dbContext.ProductionBatchMixDetails.Remove(detail);
        mix.UpdatedAtUtc = DateTime.UtcNow;
        mix.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Detalle Eliminado!");
    }

    private async Task<decimal?> ResolveConversionFactorAsync(
        int companyId,
        int articleUnitId,
        int requestedUnitId,
        CancellationToken ct)
    {
        if (articleUnitId == requestedUnitId || articleUnitId <= 0 || requestedUnitId <= 0)
            return 1m;

        var direct = await _dbContext.MeasurementUnitConversionRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.CompanyId == companyId && !u.IsDeleted && u.Status == "ACTIVO"
                    && u.PurchaseUnitId == articleUnitId && u.OutputUnitId == requestedUnitId,
                ct);

        if (direct != null && direct.ConversionFactor > 0)
            return direct.ConversionFactor;

        var inverse = await _dbContext.MeasurementUnitConversionRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.CompanyId == companyId && !u.IsDeleted && u.Status == "ACTIVO"
                    && u.PurchaseUnitId == requestedUnitId && u.OutputUnitId == articleUnitId,
                ct);

        if (inverse != null && inverse.ConversionFactor > 0)
            return Math.Round(1m / inverse.ConversionFactor, 6, MidpointRounding.AwayFromZero);

        return null;
    }

    private static bool IsMixLockedStatus(string? prepStatus) =>
        string.Equals(prepStatus, "EN PROCESO", StringComparison.OrdinalIgnoreCase)
        || string.Equals(prepStatus, "FINALIZADO", StringComparison.OrdinalIgnoreCase);

    private static BatchMixPrepLegacyDto MapBatchMixLegacyDto(ProductionBatchMix mix) =>
        new(
            mix.Id,
            mix.Folio,
            mix.FormulaId,
            mix.FormulaFolio,
            mix.TargetProductId,
            mix.TargetProductName,
            mix.WarehouseId,
            mix.WarehouseName,
            mix.ScheduledQuantity,
            mix.ConfirmedQuantity,
            mix.MeasurementUnitId,
            mix.MeasurementUnitName,
            mix.PreparationDate,
            mix.Status,
            mix.PreparationStatus,
            IsMixLockedStatus(mix.PreparationStatus),
            mix.Details.OrderBy(d => d.Id).Select(d => new BatchMixPrepDetailLegacyDto(
                d.Id,
                d.MixId,
                d.IngredientProductId,
                d.IngredientCode,
                d.IngredientName,
                d.PlannedQuantity,
                d.FinalActualQuantity,
                d.UnitPrice,
                d.TotalPrice,
                d.MeasurementUnitId,
                d.MeasurementUnitName,
                d.Status)).ToList());
}
