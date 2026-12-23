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
    public async Task<Result<TireModelLegacyResponse>> GetTireModelLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.TireModelCatalogLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id, ct);

        if (record == null)
        {
            return Result<TireModelLegacyResponse>.Failure("Modelo de llanta no encontrado.");
        }

        return Result<TireModelLegacyResponse>.Success(new TireModelLegacyResponse(
            record.Id,
            record.Nombre,
            record.Estatus));
    }

    public async Task<Result<IReadOnlyList<TireModelLegacyResponse>>> ListTireModelsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.TireModelCatalogLegacyRecords
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId)
            .OrderBy(s => s.Nombre)
            .Select(s => new TireModelLegacyResponse(
                s.Id,
                s.Nombre,
                s.Estatus))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireModelLegacyResponse>>.Success(list);
    }

    public async Task<Result<TireModelLegacyOperationResult>> SaveTireModelLegacyAsync(
        int companyId,
        SaveTireModelLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<TireModelLegacyOperationResult>.Failure("El nombre del modelo de llanta es requerido.");
        }

        string normalizedName = request.Nombre.Trim().ToUpperInvariant();
        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();

        if (request.Id <= 0)
        {
            var newRecord = new TireModelCatalogLegacyRecord
            {
                CompanyId = companyId,
                Nombre = normalizedName,
                Estatus = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.TireModelCatalogLegacyRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            string message = $"El registro <b>{newRecord.Id}</b> fue guardado!.";
            return Result<TireModelLegacyOperationResult>.Success(new TireModelLegacyOperationResult(true, message, newRecord.Id));
        }
        else
        {
            var existing = await _dbContext.TireModelCatalogLegacyRecords
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.Id, ct);

            if (existing == null)
            {
                return Result<TireModelLegacyOperationResult>.Failure("Modelo de llanta no encontrado para actualizar.");
            }

            existing.Nombre = normalizedName;
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            string message = $"El registro <b>{existing.Id}</b> fue guardado!.";
            return Result<TireModelLegacyOperationResult>.Success(new TireModelLegacyOperationResult(true, message, existing.Id));
        }
    }

    public async Task<Result<string>> DeleteTireModelLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.TireModelCatalogLegacyRecords
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Modelo de llanta no encontrado.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"ID {id} Eliminado.");
    }
}
