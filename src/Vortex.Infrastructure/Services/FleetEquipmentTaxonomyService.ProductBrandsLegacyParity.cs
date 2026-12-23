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

public partial class FleetEquipmentTaxonomyService
{
    public async Task<Result<ProductBrandLegacyDto>> GetProductBrandLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.ProductBrandLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == id, ct);

        if (record == null)
        {
            return Result<ProductBrandLegacyDto>.Failure("Marca de producto no encontrada.");
        }

        return Result<ProductBrandLegacyDto>.Success(new ProductBrandLegacyDto(
            record.Id,
            record.CompanyId,
            record.BrandCode,
            record.Description));
    }

    public async Task<Result<IReadOnlyList<ProductBrandLegacyDto>>> ListProductBrandsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.ProductBrandLegacyRecords
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId)
            .OrderBy(b => b.Description)
            .Select(b => new ProductBrandLegacyDto(
                b.Id,
                b.CompanyId,
                b.BrandCode,
                b.Description))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ProductBrandLegacyDto>>.Success(list);
    }

    public async Task<Result<ProductBrandLegacyDto>> SaveProductBrandLegacyAsync(
        int companyId,
        SaveProductBrandLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return Result<ProductBrandLegacyDto>.Failure("La descripción de la marca es requerida.");
        }

        string normalizedCode = (request.BrandCode ?? string.Empty).Trim().ToUpperInvariant();
        string normalizedDesc = request.Description.Trim().ToUpperInvariant();

        if (request.Id is null or 0)
        {
            var newRecord = new ProductBrandLegacyRecord
            {
                CompanyId = companyId,
                BrandCode = normalizedCode,
                Description = normalizedDesc,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.ProductBrandLegacyRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ProductBrandLegacyDto>.Success(new ProductBrandLegacyDto(
                newRecord.Id,
                newRecord.CompanyId,
                newRecord.BrandCode,
                newRecord.Description));
        }
        else
        {
            var existing = await _dbContext.ProductBrandLegacyRecords
                .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == request.Id.Value, ct);

            if (existing == null)
            {
                return Result<ProductBrandLegacyDto>.Failure("Marca no encontrada para actualizar.");
            }

            existing.BrandCode = normalizedCode;
            existing.Description = normalizedDesc;
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            return Result<ProductBrandLegacyDto>.Success(new ProductBrandLegacyDto(
                existing.Id,
                existing.CompanyId,
                existing.BrandCode,
                existing.Description));
        }
    }

    public async Task<Result<string>> DeleteProductBrandLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.ProductBrandLegacyRecords
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Marca no encontrada.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("¡Registro eliminado!.");
    }
}
