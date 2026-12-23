using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialFormulasWarehouseService
{
    #region Industrial Formulas

    public async Task<IReadOnlyList<IndustrialFormulaDto>> GetFormulasAsync(int companyId, string? search = null, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.IndustrialFormulas
            .Include(f => f.Details)
            .Where(f => f.CompanyId == companyId && !f.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(f => f.Folio.ToLower().Contains(s) || f.Code.ToLower().Contains(s) || f.Name.ToLower().Contains(s) || f.OutputProductName.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(f => f.Status == status);
        }

        var list = await query.OrderByDescending(f => f.CreatedAtUtc).ToListAsync(ct);
        return list.Select(MapToFormulaDto).ToList();
    }

    public async Task<IndustrialFormulaDto?> GetFormulaByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.IndustrialFormulas
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted, ct);

        return entity is null ? null : MapToFormulaDto(entity);
    }

    public async Task<IndustrialFormulaDto> CreateFormulaAsync(int companyId, CreateIndustrialFormulaRequest request, string createdBy, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialFormulasWarehousePolicy>(companyId);

        var count = await _dbContext.IndustrialFormulas.CountAsync(f => f.CompanyId == companyId, ct);
        var folio = $"FORM-{(count + 1):D6}";

        var totalAmount = request.Details.Sum(d => d.RequiredQuantity * d.UnitPrice);
        var avgCost = request.Quantity > 0 ? totalAmount / request.Quantity : 0;

        if (policy.RequiresMassBalanceVerification(companyId))
        {
            var tolerance = policy.GetMaxMassBalanceTolerancePercentage(companyId);
            var expectedWeight = request.TotalWeightKg;
            if (expectedWeight <= 0)
            {
                throw new InvalidOperationException("La política multi-tenant de manufactura estricta exige definir un balance de masa total positivo.");
            }
        }

        var formula = new IndustrialFormula
        {
            Folio = folio,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            OutputProductId = request.OutputProductId,
            OutputProductName = request.OutputProductName.Trim(),
            Quantity = request.Quantity,
            MeasurementUnitId = request.MeasurementUnitId,
            MeasurementUnitCode = request.MeasurementUnitCode.Trim().ToUpperInvariant(),
            TotalAmount = totalAmount,
            TotalWeightKg = request.TotalWeightKg,
            AverageCost = avgCost,
            Status = "ACTIVA",
            StatusFormula = "VIGENTE",
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        foreach (var d in request.Details)
        {
            formula.Details.Add(new IndustrialFormulaDetail
            {
                IngredientProductId = d.IngredientProductId,
                IngredientCode = d.IngredientCode.Trim().ToUpperInvariant(),
                IngredientName = d.IngredientName.Trim(),
                RequiredQuantity = d.RequiredQuantity,
                UnitPrice = d.UnitPrice,
                TotalPrice = d.RequiredQuantity * d.UnitPrice,
                MeasurementUnitId = d.MeasurementUnitId,
                MeasurementUnitCode = d.MeasurementUnitCode.Trim().ToUpperInvariant(),
                ConversionFactor = d.ConversionFactor > 0 ? d.ConversionFactor : 1.0m,
                ScrapTolerancePercentage = d.ScrapTolerancePercentage,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = createdBy
            });
        }

        _dbContext.IndustrialFormulas.Add(formula);
        await _dbContext.SaveChangesAsync(ct);

        return MapToFormulaDto(formula);
    }

    public async Task<IndustrialFormulaDto> UpdateFormulaAsync(int id, UpdateIndustrialFormulaRequest request, string updatedBy, CancellationToken ct = default)
    {
        var formula = await _dbContext.IndustrialFormulas
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Fórmula con ID {id} no encontrada.");

        formula.Name = request.Name.Trim();
        formula.Status = request.Status;
        formula.StatusFormula = request.StatusFormula;
        formula.TotalWeightKg = request.TotalWeightKg;
        formula.UpdatedAtUtc = DateTime.UtcNow;
        formula.UpdatedBy = updatedBy;

        await _dbContext.SaveChangesAsync(ct);
        return MapToFormulaDto(formula);
    }

    public async Task<bool> DeleteFormulaAsync(int id, string deletedBy, CancellationToken ct = default)
    {
        var formula = await _dbContext.IndustrialFormulas.FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted, ct);
        if (formula is null) return false;

        formula.IsDeleted = true;
        formula.DeletedAtUtc = DateTime.UtcNow;
        formula.DeletedBy = deletedBy;

        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IndustrialFormulaDetailDto> AddFormulaDetailAsync(int formulaId, AddFormulaDetailRequest request, string createdBy, CancellationToken ct = default)
    {
        var formula = await _dbContext.IndustrialFormulas
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.Id == formulaId && !f.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Fórmula con ID {formulaId} no encontrada.");

        var detail = new IndustrialFormulaDetail
        {
            FormulaId = formulaId,
            IngredientProductId = request.IngredientProductId,
            IngredientCode = request.IngredientCode.Trim().ToUpperInvariant(),
            IngredientName = request.IngredientName.Trim(),
            RequiredQuantity = request.RequiredQuantity,
            UnitPrice = request.UnitPrice,
            TotalPrice = request.RequiredQuantity * request.UnitPrice,
            MeasurementUnitId = request.MeasurementUnitId,
            MeasurementUnitCode = request.MeasurementUnitCode.Trim().ToUpperInvariant(),
            ConversionFactor = request.ConversionFactor > 0 ? request.ConversionFactor : 1.0m,
            ScrapTolerancePercentage = request.ScrapTolerancePercentage,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _dbContext.IndustrialFormulaDetails.Add(detail);

        formula.TotalAmount += detail.TotalPrice;
        if (formula.Quantity > 0) formula.AverageCost = formula.TotalAmount / formula.Quantity;
        formula.UpdatedAtUtc = DateTime.UtcNow;
        formula.UpdatedBy = createdBy;

        await _dbContext.SaveChangesAsync(ct);
        return MapToFormulaDetailDto(detail);
    }

    public async Task<bool> RemoveFormulaDetailAsync(int formulaId, int detailId, CancellationToken ct = default)
    {
        var detail = await _dbContext.IndustrialFormulaDetails
            .FirstOrDefaultAsync(d => d.Id == detailId && d.FormulaId == formulaId, ct);
        if (detail is null) return false;

        var formula = await _dbContext.IndustrialFormulas.FirstOrDefaultAsync(f => f.Id == formulaId, ct);
        if (formula is not null)
        {
            formula.TotalAmount -= detail.TotalPrice;
            if (formula.TotalAmount < 0) formula.TotalAmount = 0;
            if (formula.Quantity > 0) formula.AverageCost = formula.TotalAmount / formula.Quantity;
            formula.UpdatedAtUtc = DateTime.UtcNow;
        }

        _dbContext.IndustrialFormulaDetails.Remove(detail);
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    #endregion

    #region Production Batch Mixes

    public async Task<IReadOnlyList<ProductionBatchMixDto>> GetBatchMixesAsync(int companyId, int? warehouseId = null, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.ProductionBatchMixes
            .Include(m => m.Details)
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .AsNoTracking();

        if (warehouseId.HasValue && warehouseId.Value > 0)
        {
            query = query.Where(m => m.WarehouseId == warehouseId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(m => m.Status == status);
        }

        var list = await query.OrderByDescending(m => m.CreatedAtUtc).ToListAsync(ct);
        return list.Select(MapToBatchMixDto).ToList();
    }

    public async Task<ProductionBatchMixDto?> GetBatchMixByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.ProductionBatchMixes
            .Include(m => m.Details)
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

        return entity is null ? null : MapToBatchMixDto(entity);
    }

    public async Task<ProductionBatchMixDto> CreateBatchMixAsync(int companyId, CreateProductionBatchMixRequest request, string createdBy, CancellationToken ct = default)
    {
        var formula = await _dbContext.IndustrialFormulas
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.Id == request.FormulaId && !f.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Fórmula con ID {request.FormulaId} no existe.");

        var count = await _dbContext.ProductionBatchMixes.CountAsync(m => m.CompanyId == companyId, ct);
        var folio = count + 1;

        var mix = new ProductionBatchMix
        {
            Folio = folio,
            FormulaId = formula.Id,
            FormulaFolio = formula.Folio,
            TargetProductId = request.TargetProductId,
            TargetProductName = request.TargetProductName.Trim(),
            WarehouseId = request.WarehouseId,
            WarehouseName = request.WarehouseName.Trim(),
            ScheduledQuantity = request.ScheduledQuantity,
            ConfirmedQuantity = 0,
            MeasurementUnitId = request.MeasurementUnitId,
            MeasurementUnitName = request.MeasurementUnitName.Trim(),
            PreparationDate = request.PreparationDate,
            Status = "PROGRAMADA",
            PreparationStatus = "PENDIENTE",
            ResponsibleUserId = request.ResponsibleUserId,
            ResponsibleUserName = request.ResponsibleUserName.Trim(),
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        var factor = formula.Quantity > 0 ? request.ScheduledQuantity / formula.Quantity : 1.0m;
        foreach (var fDetail in formula.Details)
        {
            var plannedQty = Math.Round(fDetail.RequiredQuantity * factor, 4);
            mix.Details.Add(new ProductionBatchMixDetail
            {
                FormulaId = formula.Id,
                IngredientProductId = fDetail.IngredientProductId,
                IngredientCode = fDetail.IngredientCode,
                IngredientName = fDetail.IngredientName,
                PlannedQuantity = plannedQty,
                FinalActualQuantity = plannedQty,
                UnitPrice = fDetail.UnitPrice,
                TotalPrice = Math.Round(plannedQty * fDetail.UnitPrice, 2),
                MeasurementUnitId = fDetail.MeasurementUnitId,
                MeasurementUnitName = fDetail.MeasurementUnitCode,
                Status = "PENDIENTE_CONFIRMACION",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = createdBy
            });
        }

        _dbContext.ProductionBatchMixes.Add(mix);
        await _dbContext.SaveChangesAsync(ct);

        return MapToBatchMixDto(mix);
    }

    public async Task<ProductionBatchMixDto> ConfirmBatchMixAsync(int id, ConfirmMixPreparationRequest request, string confirmedBy, CancellationToken ct = default)
    {
        var mix = await _dbContext.ProductionBatchMixes
            .Include(m => m.Details)
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Lote de mezcla {id} no encontrado.");

        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialFormulasWarehousePolicy>(mix.CompanyId);
        var maxVariance = policy.GetMaxMixQuantityVariancePercentage(mix.CompanyId);

        var variance = Math.Abs(request.ConfirmedQuantity - mix.ScheduledQuantity);
        var variancePct = mix.ScheduledQuantity > 0 ? (variance / mix.ScheduledQuantity) * 100 : 0;

        if (variancePct > maxVariance && string.IsNullOrWhiteSpace(request.SupervisorAuthorizationCode))
        {
            throw new InvalidOperationException($"La variación de mezcla ({variancePct:F2}%) supera el límite permitido ({maxVariance}%). Requiere código de autorización de supervisión.");
        }

        mix.ConfirmedQuantity = request.ConfirmedQuantity;
        mix.Status = "CONFIRMADA";
        mix.PreparationStatus = "FINALIZADA";
        mix.FinalizedAtUtc = DateTime.UtcNow;
        mix.FinalizedBy = confirmedBy;
        mix.UpdatedAtUtc = DateTime.UtcNow;
        mix.UpdatedBy = confirmedBy;

        foreach (var d in mix.Details)
        {
            d.Status = "CONFIRMADO";
            d.FinalActualQuantity = Math.Round(d.PlannedQuantity * (request.ConfirmedQuantity / (mix.ScheduledQuantity > 0 ? mix.ScheduledQuantity : 1.0m)), 4);
            d.TotalPrice = Math.Round(d.FinalActualQuantity * d.UnitPrice, 2);
            d.UpdatedAtUtc = DateTime.UtcNow;
            d.UpdatedBy = confirmedBy;
        }

        await _dbContext.SaveChangesAsync(ct);
        return MapToBatchMixDto(mix);
    }

    #endregion
}
