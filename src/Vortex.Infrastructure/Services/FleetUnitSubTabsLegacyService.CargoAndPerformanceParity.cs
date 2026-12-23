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

public partial class FleetUnitSubTabsLegacyService
{
    public async Task<Result<IReadOnlyList<UnitSatCargoProductDto>>> ListUnitSatCargoProductsAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitSatCargoProductDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await _context.UnitSatCargoProductLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(s => s.CompanyId == companyId && s.UnitId == unitId && !s.IsDeleted)
            .OrderByDescending(s => s.Id)
            .Select(s => new UnitSatCargoProductDto(
                s.Id, s.CompanyId, s.UnitId, s.SatProductId, s.ClaveSat, s.ProductDescription, s.Status, s.CreatedAtUtc, s.CreatedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitSatCargoProductDto>>.Success(rows);
    }

    public async Task<Result<UnitSatCargoProductDto>> SaveUnitSatCargoProductAsync(
        SaveUnitSatCargoProductRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitSatCargoProductDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (request.UnitId <= 0)
            return Result<UnitSatCargoProductDto>.Failure("Favor de seleccionar una unidad", "VALIDATION_ERROR");
        if (request.SatProductId <= 0)
            return Result<UnitSatCargoProductDto>.Failure("Favor de seleccionar un producto", "VALIDATION_ERROR");

        bool unitExists = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (!unitExists)
            return Result<UnitSatCargoProductDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var claveSat = request.ClaveSat.Trim().ToUpperInvariant();
        bool duplicate = await _context.UnitSatCargoProductLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(s => s.CompanyId == request.CompanyId && s.UnitId == request.UnitId
                && !s.IsDeleted && s.ClaveSat == claveSat, ct);
        if (duplicate)
            return Result<UnitSatCargoProductDto>.Failure("La clave SAT ya está asociada a esta unidad.", "CONFLICT");

        var actor = NormalizeActor(user);
        var entity = new UnitSatCargoProductLink
        {
            CompanyId = request.CompanyId,
            UnitId = request.UnitId,
            SatProductId = request.SatProductId,
            ClaveSat = claveSat,
            ProductDescription = request.ProductDescription?.Trim() ?? string.Empty,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        _context.UnitSatCargoProductLinks.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<UnitSatCargoProductDto>.Success(new UnitSatCargoProductDto(
            entity.Id, entity.CompanyId, entity.UnitId, entity.SatProductId, entity.ClaveSat,
            entity.ProductDescription, entity.Status, entity.CreatedAtUtc, entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteUnitSatCargoProductAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.UnitSatCargoProductLinks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Producto SAT no encontrado en la unidad.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Producto eliminado.");
    }

    public async Task<Result<IReadOnlyList<UnitPerformanceCategoryRateDto>>> ListUnitPerformanceRatesAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitPerformanceCategoryRateDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await _context.UnitPerformanceCategoryRates
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(r => r.CompanyId == companyId && r.UnitId == unitId && !r.IsDeleted)
            .OrderBy(r => r.CategoryName)
            .Select(r => new UnitPerformanceCategoryRateDto(
                r.Id, r.CompanyId, r.UnitId, r.FuelPerformanceCategoryId, r.CategoryName,
                r.ExpectedYieldKmPerLiter, r.Status, r.CreatedAtUtc, r.CreatedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitPerformanceCategoryRateDto>>.Success(rows);
    }

    public async Task<Result<UnitPerformanceCategoryRateDto>> SaveUnitPerformanceRateAsync(
        SaveUnitPerformanceCategoryRateRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitPerformanceCategoryRateDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (request.UnitId <= 0)
            return Result<UnitPerformanceCategoryRateDto>.Failure("Favor de seleccionar la unidad primero.", "VALIDATION_ERROR");
        if (request.ExpectedYieldKmPerLiter <= 0m)
            return Result<UnitPerformanceCategoryRateDto>.Failure("Favor de capturar el Rendimiento.", "VALIDATION_ERROR");
        if (request.FuelPerformanceCategoryId <= 0)
            return Result<UnitPerformanceCategoryRateDto>.Failure("Favor de capturar la Categoría Rendimiento.", "VALIDATION_ERROR");

        bool unitExists = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (!unitExists)
            return Result<UnitPerformanceCategoryRateDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var categoryName = await _context.FuelPerformanceCategories
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(c => c.CompanyId == request.CompanyId && c.Id == request.FuelPerformanceCategoryId && !c.IsDeleted)
            .Select(c => c.Name)
            .FirstOrDefaultAsync(ct) ?? request.CategoryName?.Trim() ?? string.Empty;

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        var entity = await _context.UnitPerformanceCategoryRates
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && !r.IsDeleted
                && ((request.Id > 0 && r.Id == request.Id)
                    || (r.UnitId == request.UnitId && r.FuelPerformanceCategoryId == request.FuelPerformanceCategoryId)), ct);

        if (entity is null)
        {
            entity = new UnitPerformanceCategoryRateRecord
            {
                CompanyId = request.CompanyId,
                UnitId = request.UnitId,
                FuelPerformanceCategoryId = request.FuelPerformanceCategoryId,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.UnitPerformanceCategoryRates.Add(entity);
        }
        else
        {
            entity.FuelPerformanceCategoryId = request.FuelPerformanceCategoryId;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }

        entity.CategoryName = categoryName;
        entity.ExpectedYieldKmPerLiter = request.ExpectedYieldKmPerLiter;
        await _context.SaveChangesAsync(ct);

        return Result<UnitPerformanceCategoryRateDto>.Success(new UnitPerformanceCategoryRateDto(
            entity.Id, entity.CompanyId, entity.UnitId, entity.FuelPerformanceCategoryId,
            entity.CategoryName, entity.ExpectedYieldKmPerLiter, entity.Status, entity.CreatedAtUtc, entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteUnitPerformanceRateAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.UnitPerformanceCategoryRates
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == id && !r.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Rendimiento por categoría no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Rendimiento eliminado.");
    }
}
