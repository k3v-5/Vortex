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
    public async Task<Result<TireSizeCatalogLegacyDto>> GetTireSizeCatalogLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.TireSizeCatalogLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id, ct);

        if (record == null)
        {
            return Result<TireSizeCatalogLegacyDto>.Failure("Medida de llanta no encontrada.");
        }

        return Result<TireSizeCatalogLegacyDto>.Success(new TireSizeCatalogLegacyDto(
            record.Id,
            record.CompanyId,
            record.SizeName,
            record.IsActive));
    }

    public async Task<Result<IReadOnlyList<TireSizeCatalogLegacyDto>>> ListTireSizesCatalogLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.TireSizeCatalogLegacyRecords
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId)
            .OrderBy(s => s.SizeName)
            .Select(s => new TireSizeCatalogLegacyDto(
                s.Id,
                s.CompanyId,
                s.SizeName,
                s.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireSizeCatalogLegacyDto>>.Success(list);
    }

    public async Task<Result<TireSizeCatalogLegacyDto>> SaveTireSizeCatalogLegacyAsync(
        int companyId,
        SaveTireSizeCatalogLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.SizeName))
        {
            return Result<TireSizeCatalogLegacyDto>.Failure("La medida de la llanta es requerida.");
        }

        string normalizedName = request.SizeName.Trim().ToUpperInvariant();

        if (request.Id is null or 0)
        {
            var newRecord = new TireSizeCatalogLegacyRecord
            {
                CompanyId = companyId,
                SizeName = normalizedName,
                IsActive = true,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.TireSizeCatalogLegacyRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            return Result<TireSizeCatalogLegacyDto>.Success(new TireSizeCatalogLegacyDto(
                newRecord.Id,
                newRecord.CompanyId,
                newRecord.SizeName,
                newRecord.IsActive));
        }
        else
        {
            var existing = await _dbContext.TireSizeCatalogLegacyRecords
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.Id.Value, ct);

            if (existing == null)
            {
                return Result<TireSizeCatalogLegacyDto>.Failure("Medida no encontrada para actualizar.");
            }

            existing.SizeName = normalizedName;
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            return Result<TireSizeCatalogLegacyDto>.Success(new TireSizeCatalogLegacyDto(
                existing.Id,
                existing.CompanyId,
                existing.SizeName,
                existing.IsActive));
        }
    }

    public async Task<Result<string>> DeleteTireSizeCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.TireSizeCatalogLegacyRecords
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Medida no encontrada.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"ID {id} Eliminado.");
    }
}
