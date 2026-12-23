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
    private const string MsgFormulaSaveError = "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.";
    private const string MsgFormulaDeleteError = "El registro no fue eliminado! intente mas tarde o llame a soporte por favor.";

    public async Task<Result<FormulaHeaderLegacyDto>> GetFormulaLegacyByIdAsync(
        int companyId,
        int formulaId,
        CancellationToken ct = default)
    {
        var formula = await _dbContext.IndustrialFormulas
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.Id == formulaId && !f.IsDeleted && (companyId <= 0 || f.CompanyId == companyId), ct);
        if (formula is null)
            return Result<FormulaHeaderLegacyDto>.Failure("Fórmula no encontrada.");

        return Result<FormulaHeaderLegacyDto>.Success(MapFormulaHeaderLegacyDto(formula, "OK"));
    }

    public async Task<Result<FormulaHeaderLegacyDto>> SaveFormulaHeaderLegacyAsync(
        SaveFormulaHeaderLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.OutputProductId <= 0 || string.IsNullOrWhiteSpace(request.Code))
            return Result<FormulaHeaderLegacyDto>.Failure("El producto final y el código de fórmula son requeridos.");

        var companyId = request.CompanyId > 0 ? request.CompanyId : 1;
        var code = request.Code.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var duplicateCode = await _dbContext.IndustrialFormulas.AnyAsync(
            f => !f.IsDeleted && f.CompanyId == companyId && f.Id != request.Id && f.Code == code,
            ct);
        if (duplicateCode)
            return Result<FormulaHeaderLegacyDto>.Failure($"Ya existe una fórmula registrada con el código {code}.");

        var statusFormula = string.IsNullOrWhiteSpace(request.StatusFormula)
            ? "VIGENTE"
            : request.StatusFormula.Trim().ToUpperInvariant();

        IndustrialFormula? formula;
        if (request.Id > 0)
        {
            formula = await _dbContext.IndustrialFormulas
                .Include(f => f.Details)
                .FirstOrDefaultAsync(f => f.Id == request.Id && !f.IsDeleted && (request.CompanyId <= 0 || f.CompanyId == companyId), ct);
            if (formula is null)
                return Result<FormulaHeaderLegacyDto>.Failure(MsgFormulaSaveError);

            formula.OutputProductId = request.OutputProductId;
            formula.OutputProductName = string.IsNullOrWhiteSpace(request.OutputProductName)
                ? formula.OutputProductName
                : request.OutputProductName.Trim();
            formula.Code = code;
            formula.Name = string.IsNullOrWhiteSpace(request.Name) ? code : request.Name.Trim();
            formula.Quantity = request.BatchQuantity > 0m ? request.BatchQuantity : formula.Quantity;
            formula.MeasurementUnitId = request.MeasurementUnitId > 0 ? request.MeasurementUnitId : formula.MeasurementUnitId;
            if (!string.IsNullOrWhiteSpace(request.MeasurementUnitCode))
                formula.MeasurementUnitCode = request.MeasurementUnitCode.Trim().ToUpperInvariant();
            formula.StatusFormula = statusFormula;
            formula.TotalWeightKg = request.TotalWeightKg;
            formula.UpdatedAtUtc = DateTime.UtcNow;
            formula.UpdatedBy = actor;
            RecomputeFormulaTotals(formula);
        }
        else
        {
            var seq = await _dbContext.IndustrialFormulas.CountAsync(f => f.CompanyId == companyId, ct) + 1;
            formula = new IndustrialFormula
            {
                CompanyId = companyId,
                Folio = $"FORM-{seq:D6}",
                Code = code,
                Name = string.IsNullOrWhiteSpace(request.Name) ? $"Fórmula {code}" : request.Name.Trim(),
                OutputProductId = request.OutputProductId,
                OutputProductName = request.OutputProductName?.Trim() ?? string.Empty,
                Quantity = request.BatchQuantity > 0m ? request.BatchQuantity : 1m,
                MeasurementUnitId = request.MeasurementUnitId,
                MeasurementUnitCode = string.IsNullOrWhiteSpace(request.MeasurementUnitCode)
                    ? "PZA"
                    : request.MeasurementUnitCode.Trim().ToUpperInvariant(),
                Status = "ACTIVA",
                StatusFormula = statusFormula,
                TotalWeightKg = request.TotalWeightKg,
                CreatedAtUtc = request.CreatedDateUtc != default ? request.CreatedDateUtc : DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.IndustrialFormulas.Add(formula);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<FormulaHeaderLegacyDto>.Success(
            MapFormulaHeaderLegacyDto(formula, $"El registro {formula.Id} fue actualizado!."));
    }

    public async Task<Result<string>> DeleteFormulaHeaderLegacyAsync(
        int companyId,
        int formulaId,
        string? user,
        CancellationToken ct = default)
    {
        var formula = await _dbContext.IndustrialFormulas
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.Id == formulaId && !f.IsDeleted && (companyId <= 0 || f.CompanyId == companyId), ct);
        if (formula is null)
            return Result<string>.Failure(MsgFormulaDeleteError);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        formula.IsDeleted = true;
        formula.Status = "ELIMINADO";
        formula.DeletedAtUtc = now;
        formula.DeletedBy = actor;

        foreach (var d in formula.Details.Where(d => d.Status != "ELIMINADO"))
        {
            d.Status = "ELIMINADO";
            d.UpdatedAtUtc = now;
            d.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {formulaId} fue eliminado!.");
    }

    public async Task<Result<FormulaHeaderLegacyDto>> SaveFormulaDetailLegacyAsync(
        SaveFormulaDetailLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.FormulaId <= 0 || request.IngredientProductId <= 0)
            return Result<FormulaHeaderLegacyDto>.Failure("La fórmula y el producto ingrediente son requeridos.");

        if (request.Quantity <= 0m || request.UnitPrice < 0m)
            return Result<FormulaHeaderLegacyDto>.Failure("La cantidad debe ser mayor a cero y el precio unitario no negativo.");

        var companyId = request.CompanyId > 0 ? request.CompanyId : 1;
        var formula = await _dbContext.IndustrialFormulas
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.Id == request.FormulaId && !f.IsDeleted && (request.CompanyId <= 0 || f.CompanyId == companyId), ct);
        if (formula is null)
            return Result<FormulaHeaderLegacyDto>.Failure(MsgFormulaSaveError);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var conversionFactor = 1.0m;
        if (request.MeasurementUnitId > 0 && formula.MeasurementUnitId > 0)
        {
            var conv = await _dbContext.MeasurementUnitConversionRecords
                .FirstOrDefaultAsync(c => !c.IsDeleted
                    && c.CompanyId == formula.CompanyId
                    && c.Status != "ELIMINADO"
                    && c.PurchaseUnitId == request.MeasurementUnitId
                    && c.OutputUnitId == formula.MeasurementUnitId, ct);
            if (conv is not null && conv.ConversionFactor > 0m)
                conversionFactor = conv.ConversionFactor;
        }

        IndustrialFormulaDetail? detail = null;
        if (request.DetailId > 0)
        {
            detail = formula.Details.FirstOrDefault(d => d.Id == request.DetailId && d.Status != "ELIMINADO");
            if (detail is null)
                return Result<FormulaHeaderLegacyDto>.Failure(MsgFormulaSaveError);
        }

        var totalPrice = Math.Round(request.Quantity * request.UnitPrice, 4);
        if (detail is null)
        {
            detail = new IndustrialFormulaDetail
            {
                FormulaId = formula.Id,
                IngredientProductId = request.IngredientProductId,
                IngredientCode = request.IngredientCode?.Trim().ToUpperInvariant() ?? string.Empty,
                IngredientName = request.IngredientName?.Trim() ?? string.Empty,
                RequiredQuantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                TotalPrice = totalPrice,
                MeasurementUnitId = request.MeasurementUnitId,
                MeasurementUnitCode = request.MeasurementUnitCode?.Trim().ToUpperInvariant() ?? string.Empty,
                ConversionFactor = conversionFactor,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };

            formula.Details.Add(detail);
        }
        else
        {
            detail.IngredientProductId = request.IngredientProductId;
            if (!string.IsNullOrWhiteSpace(request.IngredientCode))
                detail.IngredientCode = request.IngredientCode.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(request.IngredientName))
                detail.IngredientName = request.IngredientName.Trim();
            detail.RequiredQuantity = request.Quantity;
            detail.UnitPrice = request.UnitPrice;
            detail.TotalPrice = totalPrice;
            detail.MeasurementUnitId = request.MeasurementUnitId;
            if (!string.IsNullOrWhiteSpace(request.MeasurementUnitCode))
                detail.MeasurementUnitCode = request.MeasurementUnitCode.Trim().ToUpperInvariant();
            detail.ConversionFactor = conversionFactor;
            detail.UpdatedAtUtc = DateTime.UtcNow;
            detail.UpdatedBy = actor;
        }
        formula.UpdatedAtUtc = DateTime.UtcNow;
        formula.UpdatedBy = actor;
        RecomputeFormulaTotals(formula);

        await _dbContext.SaveChangesAsync(ct);
        return Result<FormulaHeaderLegacyDto>.Success(
            MapFormulaHeaderLegacyDto(formula, "Detalle de fórmula guardado correctamente."));
    }

    public async Task<Result<string>> DeleteFormulaDetailLegacyAsync(
        int companyId,
        int formulaId,
        int detailId,
        string? user,
        CancellationToken ct = default)
    {
        var formula = await _dbContext.IndustrialFormulas
            .Include(f => f.Details)
            .FirstOrDefaultAsync(f => f.Id == formulaId && !f.IsDeleted && (companyId <= 0 || f.CompanyId == companyId), ct);
        if (formula is null)
            return Result<string>.Failure(MsgFormulaDeleteError);

        var detail = formula.Details.FirstOrDefault(d => d.Id == detailId && d.Status != "ELIMINADO");
        if (detail is null)
            return Result<string>.Failure(MsgFormulaDeleteError);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        detail.Status = "ELIMINADO";
        detail.UpdatedAtUtc = DateTime.UtcNow;
        detail.UpdatedBy = actor;

        formula.UpdatedAtUtc = DateTime.UtcNow;
        formula.UpdatedBy = actor;
        RecomputeFormulaTotals(formula);

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Detalle Eliminado!");
    }

    public async Task<Result<UnitConversionLegacyDto>> SaveUnitConversionLegacyAsync(
        SaveUnitConversionLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.PurchaseUnitId <= 0 || request.OutputUnitId <= 0 || request.ConversionFactor <= 0m)
            return Result<UnitConversionLegacyDto>.Failure("Las unidades y el factor de conversión positivo son requeridos.");

        var companyId = request.CompanyId > 0 ? request.CompanyId : 1;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        MeasurementUnitConversionRecord? record;
        if (request.Id > 0)
        {
            record = await _dbContext.MeasurementUnitConversionRecords
                .FirstOrDefaultAsync(c => c.Id == request.Id && !c.IsDeleted && (request.CompanyId <= 0 || c.CompanyId == companyId), ct);
            if (record is null)
                return Result<UnitConversionLegacyDto>.Failure("Conversión no encontrada.");

            record.PurchaseUnitId = request.PurchaseUnitId;
            record.PurchaseUnitCode = request.PurchaseUnitCode.Trim().ToUpperInvariant();
            record.PurchaseUnitName = request.PurchaseUnitName.Trim();
            record.OutputUnitId = request.OutputUnitId;
            record.OutputUnitCode = request.OutputUnitCode.Trim().ToUpperInvariant();
            record.OutputUnitName = request.OutputUnitName.Trim();
            record.ConversionFactor = request.ConversionFactor;
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = actor;
        }
        else
        {
            record = new MeasurementUnitConversionRecord
            {
                CompanyId = companyId,
                PurchaseUnitId = request.PurchaseUnitId,
                PurchaseUnitCode = request.PurchaseUnitCode.Trim().ToUpperInvariant(),
                PurchaseUnitName = request.PurchaseUnitName.Trim(),
                OutputUnitId = request.OutputUnitId,
                OutputUnitCode = request.OutputUnitCode.Trim().ToUpperInvariant(),
                OutputUnitName = request.OutputUnitName.Trim(),
                ConversionFactor = request.ConversionFactor,
                Status = "ACTIVO",
                CreatedBy = actor
            };
            _dbContext.MeasurementUnitConversionRecords.Add(record);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<UnitConversionLegacyDto>.Success(MapUnitConversionDto(record));
    }

    public async Task<Result<IReadOnlyList<UnitConversionLegacyDto>>> GetUnitConversionsLegacyAsync(
        int companyId,
        int? outputUnitId,
        CancellationToken ct = default)
    {
        var query = _dbContext.MeasurementUnitConversionRecords
            .Where(c => !c.IsDeleted && c.Status != "ELIMINADO" && (companyId <= 0 || c.CompanyId == companyId));

        if (outputUnitId.HasValue && outputUnitId.Value > 0)
            query = query.Where(c => c.OutputUnitId == outputUnitId.Value);

        var items = await query
            .OrderBy(c => c.PurchaseUnitName)
            .ThenBy(c => c.OutputUnitName)
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitConversionLegacyDto>>.Success(items.Select(MapUnitConversionDto).ToList());
    }

    private static void RecomputeFormulaTotals(IndustrialFormula formula)
    {
        var total = formula.Details
            .Where(d => d.Status != "ELIMINADO")
            .Sum(d => d.TotalPrice);

        formula.TotalAmount = Math.Round(total, 4);
        formula.AverageCost = formula.Quantity > 0m ? Math.Round(total / formula.Quantity, 4) : 0m;
    }

    private static FormulaHeaderLegacyDto MapFormulaHeaderLegacyDto(IndustrialFormula formula, string message)
    {
        var details = formula.Details
            .Where(d => d.Status != "ELIMINADO")
            .OrderBy(d => d.Id)
            .Select(d => new FormulaDetailLegacyDto(
                d.Id,
                d.FormulaId,
                d.IngredientProductId,
                d.IngredientCode,
                d.IngredientName,
                d.RequiredQuantity,
                d.UnitPrice,
                d.TotalPrice,
                d.MeasurementUnitId,
                d.MeasurementUnitCode,
                d.ConversionFactor,
                d.Status))
            .ToList();

        return new FormulaHeaderLegacyDto(
            formula.Id,
            formula.CompanyId,
            formula.Folio,
            formula.Code,
            formula.Name,
            formula.OutputProductId,
            formula.OutputProductName,
            formula.Quantity,
            formula.MeasurementUnitId,
            formula.MeasurementUnitCode,
            formula.TotalAmount,
            formula.AverageCost,
            formula.Status,
            formula.StatusFormula,
            formula.CreatedAtUtc,
            details,
            message);
    }

    private static UnitConversionLegacyDto MapUnitConversionDto(MeasurementUnitConversionRecord c) =>
        new(
            c.Id,
            c.CompanyId,
            c.PurchaseUnitId,
            c.PurchaseUnitCode,
            c.PurchaseUnitName,
            c.OutputUnitId,
            c.OutputUnitCode,
            c.OutputUnitName,
            c.ConversionFactor,
            c.Status);
}
