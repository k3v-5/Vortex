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
    public async Task<Result<VehicleModelLegacyResponse>> GetVehicleModelLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.VehicleModelCatalogLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(m => (m.CompanyId == companyId || m.CompanyId == null) && m.Id == id, ct);

        if (record == null)
        {
            return Result<VehicleModelLegacyResponse>.Failure("Modelo de vehículo no encontrado.");
        }

        return Result<VehicleModelLegacyResponse>.Success(new VehicleModelLegacyResponse(
            record.Id,
            record.Nombre,
            record.StatusReg,
            record.CompanyId));
    }

    public async Task<Result<IReadOnlyList<VehicleModelLegacyResponse>>> ListVehicleModelsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.VehicleModelCatalogLegacyRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId || m.CompanyId == null)
            .OrderBy(m => m.Nombre)
            .Select(m => new VehicleModelLegacyResponse(
                m.Id,
                m.Nombre,
                m.StatusReg,
                m.CompanyId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<VehicleModelLegacyResponse>>.Success(list);
    }

    public async Task<Result<VehicleModelLegacyOperationResult>> SaveVehicleModelLegacyAsync(
        int companyId,
        SaveVehicleModelLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<VehicleModelLegacyOperationResult>.Failure("El nombre del modelo es requerido.");
        }

        string normalized = request.Nombre.Trim().ToUpperInvariant();
        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();

        if (request.Id <= 0)
        {
            var newRecord = new VehicleModelCatalogLegacyRecord
            {
                CompanyId = companyId,
                Nombre = normalized,
                StatusReg = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.VehicleModelCatalogLegacyRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            string msg = $"El registro <b>{newRecord.Id}</b> fue Agregado!.";
            return Result<VehicleModelLegacyOperationResult>.Success(new VehicleModelLegacyOperationResult(true, msg, newRecord.Id));
        }
        else
        {
            var existing = await _dbContext.VehicleModelCatalogLegacyRecords
                .FirstOrDefaultAsync(m => m.Id == request.Id, ct);

            if (existing == null)
            {
                return Result<VehicleModelLegacyOperationResult>.Failure("Modelo no encontrado para actualizar.");
            }

            if (existing.CompanyId == null)
            {
                return Result<VehicleModelLegacyOperationResult>.Failure("No tiene permisos para editar, guardar o eliminar este registro");
            }

            existing.Nombre = normalized;
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            string msg = $"El registro <b>{existing.Id}</b> fue Actualizado!.";
            return Result<VehicleModelLegacyOperationResult>.Success(new VehicleModelLegacyOperationResult(true, msg, existing.Id));
        }
    }

    public async Task<Result<string>> DeleteVehicleModelLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.VehicleModelCatalogLegacyRecords
            .FirstOrDefaultAsync(m => m.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Modelo de vehículo no encontrado.");
        }

        if (record.CompanyId == null)
        {
            return Result<string>.Failure("No tiene permisos para editar, guardar o eliminar este registro");
        }

        record.IsDeleted = true;
        record.StatusReg = false;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }
}
