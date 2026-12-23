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

public partial class CartaPorte31Service
{
    private static readonly string[] LiquidDensityUnitTokens = ["K62", "LTR", "NE", "STL"];

    public async Task<Result<CargoProductLegacyDto>> SaveCargoProductLegacyAsync(
        SaveCargoProductLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0)
            return Result<CargoProductLegacyDto>.Failure("Empresa requerida.");

        if (request.BaseProductId <= 0 && string.IsNullOrWhiteSpace(request.ProductCode))
            return Result<CargoProductLegacyDto>.Failure("Debe seleccionar un Producto válido");

        if (string.IsNullOrWhiteSpace(request.Description) || string.IsNullOrWhiteSpace(request.SatProductKey) || string.IsNullOrWhiteSpace(request.SatUnitKey))
            return Result<CargoProductLegacyDto>.Failure("Descripción, clave de producto SAT y clave de unidad SAT son obligatorias.");

        if (string.IsNullOrWhiteSpace(request.CurrencyCode))
            return Result<CargoProductLegacyDto>.Failure("Debe seleccionar un tipo de moneda");

        var validateDensity = await _dbContext.WorkflowActiveValidationRules
            .AsNoTracking()
            .AnyAsync(r =>
                r.CompanyId == request.CompanyId &&
                r.ValidationRuleCode == "VALIDA_DENSIDAD_PRODUCTOS_EN_LITROS" &&
                r.IsActiveForCompany &&
                !r.IsDeleted, ct);

        if (validateDensity)
        {
            var unitUpper = request.SatUnitKey.Trim().ToUpperInvariant();
            if (LiquidDensityUnitTokens.Any(tok => unitUpper.Contains(tok, StringComparison.Ordinal)) && request.Density <= 0m)
                return Result<CargoProductLegacyDto>.Failure("Favor de llenar la densidad del producto");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var hazmatKey = request.IsHazardousMaterial ? request.SatHazmatKey?.Trim() : null;
        var packagingKey = request.IsHazardousMaterial ? request.PackagingKey?.Trim() : null;

        CargoProductProfile? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.CargoProductProfiles
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);
            if (entity == null)
                return Result<CargoProductLegacyDto>.Failure("Producto de carga no encontrado.");

            ApplyCargoProductFields(entity, request, hazmatKey, packagingKey, actor, now);
        }
        else
        {
            entity = new CargoProductProfile
            {
                CompanyId = request.CompanyId,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            ApplyCargoProductFields(entity, request, hazmatKey, packagingKey, actor, now);
            _dbContext.CargoProductProfiles.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return await GetCargoProductByIdLegacyAsync(request.CompanyId, entity.Id, ct);
    }

    public async Task<Result<CargoProductLegacyDto>> GetCargoProductByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<CargoProductLegacyDto>.Failure("Empresa y producto de carga requeridos.");

        var entity = await _dbContext.CargoProductProfiles
            .Include(c => c.TariffFractions.Where(t => !t.IsDeleted))
            .Include(c => c.Pedimentos.Where(p => !p.IsDeleted))
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        return entity == null
            ? Result<CargoProductLegacyDto>.Failure("Producto de carga no encontrado.")
            : Result<CargoProductLegacyDto>.Success(MapCargoProductDto(entity));
    }

    public async Task<Result<IReadOnlyList<CargoProductLegacyDto>>> ListCargoProductsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CargoProductLegacyDto>>.Failure("Empresa requerida.");

        var list = await _dbContext.CargoProductProfiles
            .Include(c => c.TariffFractions.Where(t => !t.IsDeleted))
            .Include(c => c.Pedimentos.Where(p => !p.IsDeleted))
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderBy(c => c.ProductCode)
            .ToListAsync(ct);

        return Result<IReadOnlyList<CargoProductLegacyDto>>.Success(list.Select(MapCargoProductDto).ToList());
    }

    public async Task<Result<string>> DeleteCargoProductLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Empresa y producto de carga requeridos.");

        var entity = await _dbContext.CargoProductProfiles
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Producto de carga no encontrado.");

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Producto Eliminado.");
    }

    public async Task<Result<CargoProductTariffFractionDto>> AddCargoProductTariffFractionLegacyAsync(
        AddCargoProductTariffFractionRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0 || request.CargoProductProfileId <= 0)
            return Result<CargoProductTariffFractionDto>.Failure("Debe guardar antes el producto de carga.");

        if (string.IsNullOrWhiteSpace(request.TariffFractionCode))
            return Result<CargoProductTariffFractionDto>.Failure("Fracción arancelaria requerida.");

        var parentExists = await _dbContext.CargoProductProfiles
            .AnyAsync(c => c.Id == request.CargoProductProfileId && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);
        if (!parentExists)
            return Result<CargoProductTariffFractionDto>.Failure("Debe guardar antes el producto de carga.");

        var code = request.TariffFractionCode.Trim();
        var duplicate = await _dbContext.CargoProductTariffFractions
            .AnyAsync(t => t.CompanyId == request.CompanyId && t.CargoProductProfileId == request.CargoProductProfileId && t.TariffFractionCode == code && !t.IsDeleted, ct);
        if (duplicate)
            return Result<CargoProductTariffFractionDto>.Failure("La fracción arancelaria ya está asociada al producto.");

        var entity = new CargoProductTariffFraction
        {
            CompanyId = request.CompanyId,
            CargoProductProfileId = request.CargoProductProfileId,
            TariffFractionCode = code,
            Description = string.IsNullOrWhiteSpace(request.Description) ? code : request.Description.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _dbContext.CargoProductTariffFractions.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CargoProductTariffFractionDto>.Success(
            new CargoProductTariffFractionDto(entity.Id, entity.CargoProductProfileId, entity.TariffFractionCode, entity.Description));
    }

    public async Task<Result<string>> DeleteCargoProductTariffFractionLegacyAsync(
        int companyId,
        int tariffId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || tariffId <= 0)
            return Result<string>.Failure("Identificadores inválidos.");

        var entity = await _dbContext.CargoProductTariffFractions
            .FirstOrDefaultAsync(t => t.Id == tariffId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Fracción arancelaria no encontrada.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Fracción arancelaria eliminada.");
    }

    public async Task<Result<CargoProductPedimentoDto>> AddCargoProductPedimentoLegacyAsync(
        AddCargoProductPedimentoRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0 || request.CargoProductProfileId <= 0)
            return Result<CargoProductPedimentoDto>.Failure("Debe guardar antes el producto de carga.");

        if (string.IsNullOrWhiteSpace(request.PedimentoNumber))
            return Result<CargoProductPedimentoDto>.Failure("Número de pedimento requerido.");

        var parentExists = await _dbContext.CargoProductProfiles
            .AnyAsync(c => c.Id == request.CargoProductProfileId && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);
        if (!parentExists)
            return Result<CargoProductPedimentoDto>.Failure("Debe guardar antes el producto de carga.");

        var num = request.PedimentoNumber.Trim();
        var duplicate = await _dbContext.CargoProductPedimentos
            .AnyAsync(p => p.CompanyId == request.CompanyId && p.CargoProductProfileId == request.CargoProductProfileId && p.PedimentoNumber == num && !p.IsDeleted, ct);
        if (duplicate)
            return Result<CargoProductPedimentoDto>.Failure("El pedimento ya está asociado al producto.");

        var entity = new CargoProductPedimento
        {
            CompanyId = request.CompanyId,
            CargoProductProfileId = request.CargoProductProfileId,
            PedimentoNumber = num,
            CustomsDateUtc = request.CustomsDateUtc,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _dbContext.CargoProductPedimentos.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CargoProductPedimentoDto>.Success(
            new CargoProductPedimentoDto(entity.Id, entity.CargoProductProfileId, entity.PedimentoNumber, entity.CustomsDateUtc));
    }

    public async Task<Result<string>> DeleteCargoProductPedimentoLegacyAsync(
        int companyId,
        int pedimentoId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || pedimentoId <= 0)
            return Result<string>.Failure("Identificadores inválidos.");

        var entity = await _dbContext.CargoProductPedimentos
            .FirstOrDefaultAsync(p => p.Id == pedimentoId && p.CompanyId == companyId && !p.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Pedimento no encontrado.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Pedimento eliminado.");
    }

    private static void ApplyCargoProductFields(
        CargoProductProfile entity,
        SaveCargoProductLegacyRequest req,
        string? hazmatKey,
        string? packagingKey,
        string actor,
        DateTime now)
    {
        entity.BaseProductId = req.BaseProductId;
        entity.ProductCode = string.IsNullOrWhiteSpace(req.ProductCode) ? $"CP-{req.BaseProductId}" : req.ProductCode.Trim();
        entity.Description = req.Description.Trim();
        entity.SatProductKey = req.SatProductKey.Trim();
        entity.SatProductDescription = req.SatProductDescription?.Trim() ?? string.Empty;
        entity.SatUnitKey = req.SatUnitKey.Trim();
        entity.SatUnitDescription = req.SatUnitDescription?.Trim() ?? string.Empty;
        entity.UnitWeightKg = req.UnitWeightKg;
        entity.UnitValue = req.UnitValue;
        entity.CurrencyCode = req.CurrencyCode.Trim().ToUpperInvariant();
        entity.IsHazardousMaterial = req.IsHazardousMaterial;
        entity.SatHazmatKey = hazmatKey;
        entity.PackagingKey = packagingKey;
        entity.Density = req.Density;
        entity.FraccionArancelaria = req.FraccionArancelaria?.Trim();
        entity.ForeignTradeUuid = req.ForeignTradeUuid?.Trim();
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;
    }

    private static CargoProductLegacyDto MapCargoProductDto(CargoProductProfile c) => new(
        c.Id,
        c.CompanyId,
        c.BaseProductId,
        c.ProductCode,
        c.Description,
        c.SatProductKey,
        c.SatUnitKey,
        c.UnitWeightKg,
        c.UnitValue,
        c.CurrencyCode,
        c.IsHazardousMaterial,
        c.SatHazmatKey,
        c.PackagingKey,
        c.Density,
        c.FraccionArancelaria,
        c.TariffFractions.OrderBy(t => t.Id).Select(t => new CargoProductTariffFractionDto(t.Id, t.CargoProductProfileId, t.TariffFractionCode, t.Description)).ToList(),
        c.Pedimentos.OrderBy(p => p.Id).Select(p => new CargoProductPedimentoDto(p.Id, p.CargoProductProfileId, p.PedimentoNumber, p.CustomsDateUtc)).ToList());
}
