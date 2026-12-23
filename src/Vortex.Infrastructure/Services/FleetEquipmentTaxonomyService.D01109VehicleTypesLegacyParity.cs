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
    private const string GlobalVehicleTypePermissionMessage = "No tiene permisos para editar, guardar o eliminar este registro";
    private const string DuplicateVehicleTypeMessage = "El registro ya existe con el codigo o con el nombre.";

    public async Task<Result<IReadOnlyList<VehicleTypeCatalogLegacyDto>>> ListVehicleTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<VehicleTypeCatalogLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.VehicleTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => !x.IsDeleted && (x.CompanyId == null || x.CompanyId == companyId));

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.Code.ToUpper().Contains(term) ||
                x.Name.ToUpper().Contains(term) ||
                x.SubType.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.Name)
            .Select(x => MapVehicleTypeDto(x, companyId, ""))
            .ToListAsync(ct);

        return Result<IReadOnlyList<VehicleTypeCatalogLegacyDto>>.Success(items);
    }

    public async Task<Result<VehicleTypeCatalogLegacyDto>> GetVehicleTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VehicleTypeCatalogLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (id <= 0)
            return Result<VehicleTypeCatalogLegacyDto>.Failure("Tipo de vehículo no encontrado.", "NOT_FOUND");

        var entity = await _dbContext.VehicleTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && (x.CompanyId == null || x.CompanyId == companyId), ct);

        return entity is null
            ? Result<VehicleTypeCatalogLegacyDto>.Failure("Tipo de vehículo no encontrado.", "NOT_FOUND")
            : Result<VehicleTypeCatalogLegacyDto>.Success(MapVehicleTypeDto(entity, companyId, ""));
    }

    public async Task<Result<VehicleTypeCatalogLegacyDto>> SaveVehicleTypeLegacyAsync(
        int companyId,
        SaveVehicleTypeCatalogLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VehicleTypeCatalogLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var codigo = (request.Codigo ?? string.Empty).Trim().ToUpperInvariant();
        var nombre = (request.Nombre ?? string.Empty).Trim();
        var subTipo = (request.SubTipo ?? string.Empty).Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        if (string.IsNullOrWhiteSpace(codigo) || codigo.Length > 20)
            return Result<VehicleTypeCatalogLegacyDto>.Failure("Ingresar el Código.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50)
            return Result<VehicleTypeCatalogLegacyDto>.Failure("Ingresar el Nombre.", "VALIDATION_ERROR");

        if (subTipo is not "" and not "CON MOTOR" and not "SIN MOTOR")
            return Result<VehicleTypeCatalogLegacyDto>.Failure("El SubTipo debe ser CON MOTOR, SIN MOTOR o vacío.", "VALIDATION_ERROR");

        var now = DateTime.UtcNow;
        var nombreUpper = nombre.ToUpperInvariant();
        VehicleTypeCatalogRecord? entity;
        string msg;

        if (request.Id > 0)
        {
            entity = await _dbContext.VehicleTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted && (x.CompanyId == null || x.CompanyId == companyId), ct);

            if (entity is null)
                return Result<VehicleTypeCatalogLegacyDto>.Failure("Tipo de vehículo no encontrado.", "NOT_FOUND");

            if (entity.CompanyId is null)
                return Result<VehicleTypeCatalogLegacyDto>.Failure(GlobalVehicleTypePermissionMessage, "CONFLICT");

            bool duplicate = await _dbContext.VehicleTypeCatalogRecords
                .IgnoreQueryFilters()
                .AnyAsync(x =>
                    !x.IsDeleted &&
                    x.Id != entity.Id &&
                    (x.CompanyId == null || x.CompanyId == companyId) &&
                    (x.Code.ToUpper() == codigo || x.Name.ToUpper() == nombreUpper), ct);

            if (duplicate)
                return Result<VehicleTypeCatalogLegacyDto>.Failure(DuplicateVehicleTypeMessage, "CONFLICT");

            entity.Code = codigo;
            entity.Name = nombre;
            entity.SubType = subTipo;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            msg = "Registro Actualizado Correctamente";
        }
        else
        {
            bool duplicate = await _dbContext.VehicleTypeCatalogRecords
                .IgnoreQueryFilters()
                .AnyAsync(x =>
                    !x.IsDeleted &&
                    (x.CompanyId == null || x.CompanyId == companyId) &&
                    (x.Code.ToUpper() == codigo || x.Name.ToUpper() == nombreUpper), ct);

            if (duplicate)
                return Result<VehicleTypeCatalogLegacyDto>.Failure(DuplicateVehicleTypeMessage, "CONFLICT");

            entity = new VehicleTypeCatalogRecord
            {
                CompanyId = companyId,
                Code = codigo,
                Name = nombre,
                SubType = subTipo,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.VehicleTypeCatalogRecords.Add(entity);
            msg = "Registro Guardado Correctamente";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<VehicleTypeCatalogLegacyDto>.Success(MapVehicleTypeDto(entity, companyId, msg));
    }

    public async Task<Result<string>> DeleteVehicleTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.VehicleTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && (x.CompanyId == null || x.CompanyId == companyId), ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de vehículo no encontrado.", "NOT_FOUND");

        if (entity.CompanyId is null)
            return Result<string>.Failure(GlobalVehicleTypePermissionMessage, "CONFLICT");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Tipo de Vehículo Eliminado Correctamente");
    }

    private static VehicleTypeCatalogLegacyDto MapVehicleTypeDto(VehicleTypeCatalogRecord e, int companyId, string message) =>
        new(e.Id, e.CompanyId, e.Code, e.Name, e.SubType, e.Status, e.CompanyId is null, e.CompanyId == companyId, message);
}
