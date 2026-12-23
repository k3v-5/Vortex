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

public partial class WorkshopService
{
    public async Task<Result<MaintenanceCatalogLegacyDto>> GetMaintenanceCatalogLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.MaintenanceCatalogLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == id, ct);

        if (record == null)
        {
            return Result<MaintenanceCatalogLegacyDto>.Failure("Registro de catálogo de mantenimiento no encontrado.");
        }

        return Result<MaintenanceCatalogLegacyDto>.Success(new MaintenanceCatalogLegacyDto(
            record.Id,
            record.CompanyId,
            record.Name,
            record.Description,
            record.AccountingAccountId,
            record.AccountingAccountName));
    }

    public async Task<Result<IReadOnlyList<MaintenanceCatalogLegacyDto>>> ListMaintenanceCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.MaintenanceCatalogLegacyRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId)
            .OrderBy(m => m.Name)
            .Select(m => new MaintenanceCatalogLegacyDto(
                m.Id,
                m.CompanyId,
                m.Name,
                m.Description,
                m.AccountingAccountId,
                m.AccountingAccountName))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MaintenanceCatalogLegacyDto>>.Success(list);
    }

    public async Task<Result<MaintenanceCatalogLegacyDto>> SaveMaintenanceCatalogLegacyAsync(
        int companyId,
        SaveMaintenanceCatalogLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<MaintenanceCatalogLegacyDto>.Failure("El nombre es requerido.");
        }

        string normalizedName = request.Name.Trim();

        if (request.Id is null or 0)
        {
            var newRecord = new MaintenanceCatalogLegacyRecord
            {
                CompanyId = companyId,
                Name = normalizedName,
                Description = request.Description?.Trim(),
                AccountingAccountId = request.AccountingAccountId,
                AccountingAccountName = request.AccountingAccountName?.Trim(),
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.MaintenanceCatalogLegacyRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            return Result<MaintenanceCatalogLegacyDto>.Success(new MaintenanceCatalogLegacyDto(
                newRecord.Id,
                newRecord.CompanyId,
                newRecord.Name,
                newRecord.Description,
                newRecord.AccountingAccountId,
                newRecord.AccountingAccountName));
        }
        else
        {
            var existing = await _dbContext.MaintenanceCatalogLegacyRecords
                .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == request.Id.Value, ct);

            if (existing == null)
            {
                return Result<MaintenanceCatalogLegacyDto>.Failure("Registro de mantenimiento no encontrado para actualizar.");
            }

            existing.Name = normalizedName;
            existing.Description = request.Description?.Trim();
            existing.AccountingAccountId = request.AccountingAccountId;
            existing.AccountingAccountName = request.AccountingAccountName?.Trim();
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            return Result<MaintenanceCatalogLegacyDto>.Success(new MaintenanceCatalogLegacyDto(
                existing.Id,
                existing.CompanyId,
                existing.Name,
                existing.Description,
                existing.AccountingAccountId,
                existing.AccountingAccountName));
        }
    }

    public async Task<Result<string>> DeleteMaintenanceCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.MaintenanceCatalogLegacyRecords
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Registro no encontrado.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Eliminado correctamente.");
    }
}
