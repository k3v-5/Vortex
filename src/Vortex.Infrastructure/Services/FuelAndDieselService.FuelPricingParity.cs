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

public partial class FuelAndDieselService
{
    public async Task<Result<FuelDieselPriceLegacyDto>> SaveFuelDieselPriceLegacyAsync(
        SaveFuelDieselPriceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<FuelDieselPriceLegacyDto>.Failure("La empresa es requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Tipo))
        {
            return Result<FuelDieselPriceLegacyDto>.Failure("El tipo de combustible es requerido.");
        }

        if (request.CostoInterior < 0 || request.CostoFrontera < 0)
        {
            return Result<FuelDieselPriceLegacyDto>.Failure("El costo no puede ser negativo.");
        }

        string user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        FuelDieselCostPriceRecord entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.FuelDieselCostPriceRecords
                .FirstOrDefaultAsync(p => p.Id == request.Id.Value && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);

            if (existing == null)
            {
                return Result<FuelDieselPriceLegacyDto>.Failure("El registro no fue actualizado, intente más tarde o llame a soporte por favor.");
            }

            existing.FuelType = request.Tipo.Trim();
            existing.InteriorCost = request.CostoInterior;
            existing.BorderCost = request.CostoFrontera;
            existing.PriceDate = request.Fecha == default ? DateTime.UtcNow : request.Fecha;
            existing.SupplierId = request.IdProveedor;
            existing.SupplierName = request.Proveedor?.Trim() ?? string.Empty;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
            entity = existing;
        }
        else
        {
            entity = new FuelDieselCostPriceRecord
            {
                CompanyId = request.CompanyId,
                PriceDate = request.Fecha == default ? DateTime.UtcNow : request.Fecha,
                FuelType = request.Tipo.Trim(),
                InteriorCost = request.CostoInterior,
                BorderCost = request.CostoFrontera,
                SupplierId = request.IdProveedor,
                SupplierName = request.Proveedor?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.FuelDieselCostPriceRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new FuelDieselPriceLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.FuelType,
            entity.InteriorCost,
            entity.BorderCost,
            entity.PriceDate,
            entity.SupplierId,
            entity.SupplierName,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<FuelDieselPriceLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteFuelDieselPriceLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var existing = await _dbContext.FuelDieselCostPriceRecords
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (existing == null)
        {
            return Result<string>.Failure("El registro no fue actualizado, intente más tarde o llame a soporte por favor.");
        }

        existing.IsDeleted = true;
        existing.Status = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("¡El registro se ha eliminado!");
    }

    public async Task<Result<FuelDieselPriceLegacyDto?>> GetFuelDieselPriceByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.FuelDieselCostPriceRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity == null)
        {
            return Result<FuelDieselPriceLegacyDto?>.Success(null);
        }

        var dto = new FuelDieselPriceLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.FuelType,
            entity.InteriorCost,
            entity.BorderCost,
            entity.PriceDate,
            entity.SupplierId,
            entity.SupplierName,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<FuelDieselPriceLegacyDto?>.Success(dto);
    }

    public async Task<Result<List<FuelDieselPriceLegacyDto>>> GetFuelDieselPricesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var items = await _dbContext.FuelDieselCostPriceRecords
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderByDescending(p => p.Id)
            .Select(entity => new FuelDieselPriceLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.FuelType,
                entity.InteriorCost,
                entity.BorderCost,
                entity.PriceDate,
                entity.SupplierId,
                entity.SupplierName,
                entity.Status,
                entity.CreatedAtUtc,
                entity.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<List<FuelDieselPriceLegacyDto>>.Success(items);
    }
}
