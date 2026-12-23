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
    public async Task<Result<VehicleBrandLegacyDto>> GetVehicleBrandLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.VehicleBrandLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(b => (b.CompanyId == companyId || b.IsGlobal) && b.Id == id, ct);

        if (record == null)
        {
            return Result<VehicleBrandLegacyDto>.Failure("Marca de vehículo no encontrada.");
        }

        return Result<VehicleBrandLegacyDto>.Success(new VehicleBrandLegacyDto(
            record.Id,
            record.CompanyId,
            record.BrandName,
            record.IsGlobal));
    }

    public async Task<Result<IReadOnlyList<VehicleBrandLegacyDto>>> ListVehicleBrandsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.VehicleBrandLegacyRecords
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId || b.IsGlobal)
            .OrderBy(b => b.BrandName)
            .Select(b => new VehicleBrandLegacyDto(
                b.Id,
                b.CompanyId,
                b.BrandName,
                b.IsGlobal))
            .ToListAsync(ct);

        return Result<IReadOnlyList<VehicleBrandLegacyDto>>.Success(list);
    }

    public async Task<Result<VehicleBrandLegacyDto>> SaveVehicleBrandLegacyAsync(
        int companyId,
        SaveVehicleBrandLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.BrandName))
        {
            return Result<VehicleBrandLegacyDto>.Failure("El nombre de la marca es requerido.");
        }

        string normalizedName = request.BrandName.Trim().ToUpperInvariant();

        if (request.Id is null or 0)
        {
            var newRecord = new VehicleBrandLegacyRecord
            {
                CompanyId = companyId,
                BrandName = normalizedName,
                IsGlobal = false,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.VehicleBrandLegacyRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            return Result<VehicleBrandLegacyDto>.Success(new VehicleBrandLegacyDto(
                newRecord.Id,
                newRecord.CompanyId,
                newRecord.BrandName,
                newRecord.IsGlobal));
        }
        else
        {
            var existing = await _dbContext.VehicleBrandLegacyRecords
                .FirstOrDefaultAsync(b => b.Id == request.Id.Value, ct);

            if (existing == null)
            {
                return Result<VehicleBrandLegacyDto>.Failure("Registro no encontrado para actualizar.");
            }

            if (existing.IsGlobal && existing.CompanyId != companyId)
            {
                return Result<VehicleBrandLegacyDto>.Failure("No tiene permisos para editar, guardar o eliminar este registro");
            }

            existing.BrandName = normalizedName;
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            return Result<VehicleBrandLegacyDto>.Success(new VehicleBrandLegacyDto(
                existing.Id,
                existing.CompanyId,
                existing.BrandName,
                existing.IsGlobal));
        }
    }

    public async Task<Result<string>> DeleteVehicleBrandLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.VehicleBrandLegacyRecords
            .FirstOrDefaultAsync(b => b.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Registro no encontrado.");
        }

        if (record.IsGlobal && record.CompanyId != companyId)
        {
            return Result<string>.Failure("No tiene permisos para editar, guardar o eliminar este registro");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro {id} fue Eliminado!.");
    }
}
