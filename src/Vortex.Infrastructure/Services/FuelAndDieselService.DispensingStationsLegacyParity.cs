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
    public async Task<Result<DieselDispensingStationLegacyDto>> SaveDieselDispensingStationLegacyAsync(
        SaveDieselDispensingStationLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<DieselDispensingStationLegacyDto>.Failure("La solicitud de estación de carga no puede ser nula.");

        if (request.CompanyId <= 0)
            return Result<DieselDispensingStationLegacyDto>.Failure("El identificador de empresa debe ser mayor a 0.");

        if (string.IsNullOrWhiteSpace(request.StationName))
            return Result<DieselDispensingStationLegacyDto>.Failure("El nombre de la estación no puede estar vacío");

        DieselDispensingStationRecord? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.DieselDispensingStationRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<DieselDispensingStationLegacyDto>.Failure($"No se encontró la estación con ID {request.Id.Value}.");

            entity.StationName = request.StationName.Trim();
            entity.SupplierId = request.SupplierId;
            entity.SupplierName = request.SupplierName?.Trim();
            entity.WarehouseStoreId = request.WarehouseStoreId;
            entity.WarehouseStoreName = request.WarehouseStoreName?.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        }
        else
        {
            entity = new DieselDispensingStationRecord
            {
                CompanyId = request.CompanyId,
                StationName = request.StationName.Trim(),
                SupplierId = request.SupplierId,
                SupplierName = request.SupplierName?.Trim(),
                WarehouseStoreId = request.WarehouseStoreId,
                WarehouseStoreName = request.WarehouseStoreName?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User
            };

            await _dbContext.DieselDispensingStationRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new DieselDispensingStationLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.StationName,
            entity.SupplierId,
            entity.SupplierName,
            entity.WarehouseStoreId,
            entity.WarehouseStoreName,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<DieselDispensingStationLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteDieselDispensingStationLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificadores inválidos para eliminación.");

        var entity = await _dbContext.DieselDispensingStationRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró la estación con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Estación con ID {id} eliminada exitosamente.");
    }

    public async Task<Result<DieselDispensingStationLegacyDto>> GetDieselDispensingStationByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<DieselDispensingStationLegacyDto>.Failure("Identificadores inválidos.");

        var entity = await _dbContext.DieselDispensingStationRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<DieselDispensingStationLegacyDto>.Failure($"No se encontró la estación con ID {id}.");

        var dto = new DieselDispensingStationLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.StationName,
            entity.SupplierId,
            entity.SupplierName,
            entity.WarehouseStoreId,
            entity.WarehouseStoreName,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<DieselDispensingStationLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<DieselDispensingStationLegacyDto>>> GetDieselDispensingStationsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DieselDispensingStationLegacyDto>>.Failure("El identificador de empresa debe ser mayor a 0.");

        var list = await _dbContext.DieselDispensingStationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.StationName)
            .Select(x => new DieselDispensingStationLegacyDto(
                x.Id,
                x.CompanyId,
                x.StationName,
                x.SupplierId,
                x.SupplierName,
                x.WarehouseStoreId,
                x.WarehouseStoreName,
                x.CreatedAtUtc,
                x.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<DieselDispensingStationLegacyDto>>.Success(list);
    }
}
