using System.Collections.Generic;
using System.Linq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class GeographicTerritoryService
{
    public async Task<Result<LegacyStateDto>> SaveLegacyStateAsync(LegacyStateSaveRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<LegacyStateDto>.Failure("El identificador de empresa es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<LegacyStateDto>.Failure("El nombre del estado es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.StateCode))
        {
            return Result<LegacyStateDto>.Failure("La clave del estado es requerida.");
        }

        StateProvinceRecord? entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.StateProvinces
                .FirstOrDefaultAsync(s => s.Id == request.Id.Value && s.CompanyId == request.CompanyId && !s.IsDeleted, ct);

            if (entity == null)
            {
                return Result<LegacyStateDto>.Failure($"No se encontró el estado con identificador {request.Id.Value}.");
            }

            entity.CountryId = request.CountryId > 0 ? request.CountryId : 1;
            entity.Name = request.Name.Trim();
            entity.SatStateCode = request.StateCode.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "LEGACY_USER" : request.User.Trim();
        }
        else
        {
            entity = new StateProvinceRecord
            {
                CompanyId = request.CompanyId,
                CountryId = request.CountryId > 0 ? request.CountryId : 1,
                CountryCode = "MEX",
                Name = request.Name.Trim(),
                SatStateCode = request.StateCode.Trim().ToUpperInvariant(),
                CapitalCity = string.Empty,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "LEGACY_USER" : request.User.Trim()
            };
            _dbContext.StateProvinces.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var message = $"El registro <b>{entity.Id}</b> fue guardado!.";
        return Result<LegacyStateDto>.Success(new LegacyStateDto(
            entity.Id,
            entity.CompanyId,
            entity.CountryId,
            entity.Name,
            entity.SatStateCode,
            entity.IsActive,
            message
        ));
    }

    public async Task<Result<bool>> DeleteLegacyStateAsync(int id, int companyId, string user, CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return Result<bool>.Failure("El identificador del registro es inválido.");
        }

        var entity = await _dbContext.StateProvinces
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId && !s.IsDeleted, ct);

        if (entity == null)
        {
            return Result<bool>.Failure($"El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "LEGACY_USER" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<LegacyStateDto>> GetLegacyStateByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var entity = await _dbContext.StateProvinces
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId && !s.IsDeleted, ct);

        if (entity == null)
        {
            return Result<LegacyStateDto>.Failure($"No se encontró el estado con identificador {id}.");
        }

        return Result<LegacyStateDto>.Success(new LegacyStateDto(
            entity.Id,
            entity.CompanyId,
            entity.CountryId,
            entity.Name,
            entity.SatStateCode,
            entity.IsActive,
            "Consulta exitosa."
        ));
    }

    public async Task<Result<IReadOnlyList<LegacyStateOptionDto>>> GetLegacyStateOptionsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LegacyStateOptionDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _dbContext.StateProvinces
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderBy(s => s.Name)
            .Select(s => new LegacyStateOptionDto(s.Id, s.Name, s.SatStateCode))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LegacyStateOptionDto>>.Success(items);
    }

    public async Task<Result<LegacyMunicipalityDto>> SaveLegacyMunicipalityAsync(
        SaveLegacyMunicipalityRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacyMunicipalityDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.StateProvinceId <= 0 || string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Clave))
        {
            return Result<LegacyMunicipalityDto>.Failure(
                "El estado, la clave y el nombre del municipio son requeridos.",
                "VALIDATION_ERROR");
        }

        var state = await _dbContext.StateProvinces
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.StateProvinceId && s.CompanyId == request.CompanyId && !s.IsDeleted, ct);

        if (state == null)
            return Result<LegacyMunicipalityDto>.Failure("Estado no encontrado para la empresa indicada.", "STATE_NOT_FOUND");

        var normalizedName = request.Name.Trim().ToUpperInvariant();
        var normalizedClave = request.Clave.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        MunicipalityRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.Municipalities
                .FirstOrDefaultAsync(m => m.Id == request.Id && m.CompanyId == request.CompanyId && !m.IsDeleted, ct);

            if (existing == null)
            {
                return Result<LegacyMunicipalityDto>.Failure(
                    "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.",
                    "UPDATE_FAILED");
            }

            existing.StateProvinceId = state.Id;
            existing.StateProvinceCode = state.SatStateCode;
            existing.SatMunicipalityCode = normalizedClave;
            existing.Name = normalizedName;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new MunicipalityRecord
            {
                CompanyId = request.CompanyId,
                StateProvinceId = state.Id,
                StateProvinceCode = state.SatStateCode,
                SatMunicipalityCode = normalizedClave,
                Name = normalizedName,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.Municipalities.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyMunicipalityDto>.Success(new LegacyMunicipalityDto(
            entity.Id,
            entity.CompanyId,
            entity.StateProvinceId,
            entity.StateProvinceCode,
            entity.SatMunicipalityCode,
            entity.Name,
            entity.IsActive,
            "El registro fue guardado!."));
    }

    public async Task<Result<LegacyMunicipalityDto>> GetLegacyMunicipalityByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyMunicipalityDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _dbContext.Municipalities
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, ct);

        if (entity == null)
            return Result<LegacyMunicipalityDto>.Failure("Municipio no encontrado.", "NOT_FOUND");

        return Result<LegacyMunicipalityDto>.Success(new LegacyMunicipalityDto(
            entity.Id,
            entity.CompanyId,
            entity.StateProvinceId,
            entity.StateProvinceCode,
            entity.SatMunicipalityCode,
            entity.Name,
            entity.IsActive,
            "Consulta exitosa."));
    }

    public async Task<Result<string>> DeleteLegacyMunicipalityAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.Municipalities
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, ct);

        if (existing == null)
        {
            return Result<string>.Failure(
                "El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.",
                "DELETE_FAILED");
        }

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("El registro fue Eliminado!.");
    }
}
