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

public partial class TireLifecycleService
{
    public async Task<Result<TireBrandCatalogLegacyDto>> GetTireBrandCatalogLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.TireBrandCatalogLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == id, ct);

        if (record == null)
        {
            return Result<TireBrandCatalogLegacyDto>.Failure("Marca de llanta no encontrada.");
        }

        return Result<TireBrandCatalogLegacyDto>.Success(new TireBrandCatalogLegacyDto(
            record.Id,
            record.CompanyId,
            record.BrandName,
            record.IsActive));
    }

    public async Task<Result<IReadOnlyList<TireBrandCatalogLegacyDto>>> ListTireBrandCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.TireBrandCatalogLegacyRecords
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId)
            .OrderBy(b => b.BrandName)
            .Select(b => new TireBrandCatalogLegacyDto(
                b.Id,
                b.CompanyId,
                b.BrandName,
                b.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireBrandCatalogLegacyDto>>.Success(list);
    }

    public async Task<Result<TireBrandCatalogLegacyDto>> SaveTireBrandCatalogLegacyAsync(
        int companyId,
        SaveTireBrandCatalogLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.BrandName))
        {
            return Result<TireBrandCatalogLegacyDto>.Failure("El nombre de la marca es requerido.");
        }

        string normalizedName = request.BrandName.Trim().ToUpperInvariant();

        if (request.Id is null or 0)
        {
            var newRecord = new TireBrandCatalogLegacyRecord
            {
                CompanyId = companyId,
                BrandName = normalizedName,
                IsActive = true,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.TireBrandCatalogLegacyRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            return Result<TireBrandCatalogLegacyDto>.Success(new TireBrandCatalogLegacyDto(
                newRecord.Id,
                newRecord.CompanyId,
                newRecord.BrandName,
                newRecord.IsActive));
        }
        else
        {
            var existing = await _dbContext.TireBrandCatalogLegacyRecords
                .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == request.Id.Value, ct);

            if (existing == null)
            {
                return Result<TireBrandCatalogLegacyDto>.Failure("Marca de llanta no encontrada para actualizar.");
            }

            existing.BrandName = normalizedName;
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            return Result<TireBrandCatalogLegacyDto>.Success(new TireBrandCatalogLegacyDto(
                existing.Id,
                existing.CompanyId,
                existing.BrandName,
                existing.IsActive));
        }
    }

    public async Task<Result<string>> DeleteTireBrandCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.TireBrandCatalogLegacyRecords
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Marca no encontrada.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"ID {id} Eliminado.");
    }
}
