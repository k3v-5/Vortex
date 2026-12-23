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

public partial class EcmTelematicsAndGpsService
{
    public async Task<Result<MeasurementDeviceLegacyDto>> SaveMeasurementDeviceLegacyAsync(
        SaveMeasurementDeviceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<MeasurementDeviceLegacyDto>.Failure("La empresa es requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<MeasurementDeviceLegacyDto>.Failure("El campo <b>Nombre</b> es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.Descripcion))
        {
            return Result<MeasurementDeviceLegacyDto>.Failure("El campo <b>Descripción</b> es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.UnidadMedida))
        {
            return Result<MeasurementDeviceLegacyDto>.Failure("El campo <b>Unidad de Medida</b> es requerido.");
        }

        string user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        MeasurementDeviceCatalogRecord entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.MeasurementDeviceCatalogRecords
                .FirstOrDefaultAsync(m => m.Id == request.Id.Value && m.CompanyId == request.CompanyId && !m.IsDeleted, ct);

            if (existing == null)
            {
                return Result<MeasurementDeviceLegacyDto>.Failure("Dispositivo de medición no encontrado.");
            }

            existing.Name = request.Nombre.Trim();
            existing.Description = request.Descripcion.Trim();
            existing.UnitOfMeasure = request.UnidadMedida.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
            entity = existing;
        }
        else
        {
            entity = new MeasurementDeviceCatalogRecord
            {
                CompanyId = request.CompanyId,
                Name = request.Nombre.Trim(),
                Description = request.Descripcion.Trim(),
                UnitOfMeasure = request.UnidadMedida.Trim(),
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.MeasurementDeviceCatalogRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new MeasurementDeviceLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Description,
            entity.UnitOfMeasure,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<MeasurementDeviceLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteMeasurementDeviceLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var existing = await _dbContext.MeasurementDeviceCatalogRecords
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, ct);

        if (existing == null)
        {
            return Result<string>.Failure("No se pudo eliminar el registro, intente de nuevo más tarde o contacte a soporte, por favor.");
        }

        existing.IsDeleted = true;
        existing.Status = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente");
    }

    public async Task<Result<MeasurementDeviceLegacyDto?>> GetMeasurementDeviceByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.MeasurementDeviceCatalogRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, ct);

        if (entity == null)
        {
            return Result<MeasurementDeviceLegacyDto?>.Success(null);
        }

        var dto = new MeasurementDeviceLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Description,
            entity.UnitOfMeasure,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<MeasurementDeviceLegacyDto?>.Success(dto);
    }

    public async Task<Result<List<MeasurementDeviceLegacyDto>>> GetMeasurementDevicesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var items = await _dbContext.MeasurementDeviceCatalogRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .OrderByDescending(m => m.Id)
            .Select(entity => new MeasurementDeviceLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.Name,
                entity.Description,
                entity.UnitOfMeasure,
                entity.Status,
                entity.CreatedAtUtc,
                entity.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<List<MeasurementDeviceLegacyDto>>.Success(items);
    }
}
