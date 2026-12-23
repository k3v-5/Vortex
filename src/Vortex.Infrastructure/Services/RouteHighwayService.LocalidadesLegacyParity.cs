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

public partial class RouteHighwayService
{
    public async Task<Result<ValidateLocalityNameLegacyResponse>> ValidateLocalityNameLegacyAsync(
        int companyId,
        int localityId,
        string name,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<ValidateLocalityNameLegacyResponse>.Success(
                new ValidateLocalityNameLegacyResponse(false, "El nombre es obligatorio"));
        }

        string normalizedName = name.Trim().ToUpperInvariant();
        bool exists = await _dbContext.GeographicLocalityLegacyRecords
            .AsNoTracking()
            .AnyAsync(l => l.CompanyId == companyId &&
                           l.Id != localityId &&
                           l.LocalityName.ToUpper() == normalizedName, ct);

        if (exists)
        {
            return Result<ValidateLocalityNameLegacyResponse>.Success(
                new ValidateLocalityNameLegacyResponse(false, "Ya existe una localidad con ese nombre"));
        }

        return Result<ValidateLocalityNameLegacyResponse>.Success(
            new ValidateLocalityNameLegacyResponse(true, "Disponible"));
    }

    public async Task<Result<GeographicLocalityLegacyDto>> GetLocalityLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.GeographicLocalityLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == id, ct);

        if (record == null)
        {
            return Result<GeographicLocalityLegacyDto>.Failure("Localidad no encontrada.");
        }

        return Result<GeographicLocalityLegacyDto>.Success(MapToGeographicLocalityLegacyDto(record));
    }

    public async Task<Result<IReadOnlyList<GeographicLocalityLegacyDto>>> ListLocalitiesLegacyAsync(
        int companyId,
        string? filter,
        CancellationToken ct = default)
    {
        var query = _dbContext.GeographicLocalityLegacyRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            string f = filter.Trim().ToUpperInvariant();
            query = query.Where(l => l.LocalityName.ToUpper().Contains(f) ||
                                     l.PostalCode.Contains(f) ||
                                     (l.StateName != null && l.StateName.ToUpper().Contains(f)));
        }

        var list = await query
            .OrderBy(l => l.LocalityName)
            .Select(l => MapToGeographicLocalityLegacyDto(l))
            .ToListAsync(ct);

        return Result<IReadOnlyList<GeographicLocalityLegacyDto>>.Success(list);
    }

    public async Task<Result<GeographicLocalityLegacyDto>> SaveLocalityLegacyAsync(
        int companyId,
        SaveGeographicLocalityLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.PostalCode))
        {
            return Result<GeographicLocalityLegacyDto>.Failure("El codigo postal es obligatorio");
        }

        if (request.CountryId == 1 && (request.PostalCode.Trim().Length < 4 || request.PostalCode.Trim().Length > 10))
        {
            return Result<GeographicLocalityLegacyDto>.Failure("Capture un codigo postal válido para el catálogo del SAT.");
        }

        string normalizedName = request.LocalityName.Trim().ToUpperInvariant();

        if (request.Id is null or 0)
        {
            bool duplicate = await _dbContext.GeographicLocalityLegacyRecords
                .AnyAsync(l => l.CompanyId == companyId && l.LocalityName.ToUpper() == normalizedName, ct);

            if (duplicate)
            {
                return Result<GeographicLocalityLegacyDto>.Failure("La localidad que intenga guardar ya está registrada.");
            }

            var newRecord = new GeographicLocalityLegacyRecord
            {
                CompanyId = companyId,
                LocalityName = normalizedName,
                Street = request.Street?.Trim().ToUpperInvariant(),
                StateId = request.StateId,
                StateName = request.StateName?.Trim().ToUpperInvariant(),
                MunicipalityId = request.MunicipalityId,
                MunicipalityName = request.MunicipalityName?.Trim().ToUpperInvariant(),
                Neighborhood = request.Neighborhood?.Trim().ToUpperInvariant(),
                CountryId = request.CountryId,
                CountryName = request.CountryId == 1 ? "MEXICO" : "EXTRANJERO",
                PostalCode = request.PostalCode.Trim().ToUpperInvariant(),
                LocalityCode = request.LocalityCode?.Trim().ToUpperInvariant(),
                BorderCrossing = request.BorderCrossing,
                ReturnBaseId = request.ReturnBaseId,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.GeographicLocalityLegacyRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            return Result<GeographicLocalityLegacyDto>.Success(MapToGeographicLocalityLegacyDto(newRecord));
        }
        else
        {
            var existing = await _dbContext.GeographicLocalityLegacyRecords
                .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == request.Id.Value, ct);

            if (existing == null)
            {
                return Result<GeographicLocalityLegacyDto>.Failure("Localidad no encontrada para actualizar.");
            }

            existing.LocalityName = normalizedName;
            existing.Street = request.Street?.Trim().ToUpperInvariant();
            existing.StateId = request.StateId;
            existing.StateName = request.StateName?.Trim().ToUpperInvariant();
            existing.MunicipalityId = request.MunicipalityId;
            existing.MunicipalityName = request.MunicipalityName?.Trim().ToUpperInvariant();
            existing.Neighborhood = request.Neighborhood?.Trim().ToUpperInvariant();
            existing.CountryId = request.CountryId;
            existing.CountryName = request.CountryId == 1 ? "MEXICO" : "EXTRANJERO";
            existing.PostalCode = request.PostalCode.Trim().ToUpperInvariant();
            existing.LocalityCode = request.LocalityCode?.Trim().ToUpperInvariant();
            existing.BorderCrossing = request.BorderCrossing;
            existing.ReturnBaseId = request.ReturnBaseId;
            existing.Latitude = request.Latitude;
            existing.Longitude = request.Longitude;
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            return Result<GeographicLocalityLegacyDto>.Success(MapToGeographicLocalityLegacyDto(existing));
        }
    }

    public async Task<Result<string>> DeleteLocalityLegacyAsync(
        int companyId,
        int localityId,
        string user,
        CancellationToken ct = default)
    {
        var usage = await _dbContext.LocalityAgreementUsageRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.CompanyId == companyId && u.LocalityId == localityId, ct);

        if (usage != null)
        {
            return Result<string>.Failure(
                $"No se puede eliminar porque la localidad se encuentra en uso en {usage.TableName} con el id {usage.RecordId}");
        }

        var record = await _dbContext.GeographicLocalityLegacyRecords
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == localityId, ct);

        if (record == null)
        {
            return Result<string>.Failure("Localidad no encontrada.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Se eliminó la localidad");
    }

    public async Task<Result<IReadOnlyList<LocalityPostalCodeItemDto>>> ListLocalityPostalCodesLegacyAsync(
        int companyId,
        int localityId,
        string? municipality,
        string? postalCode,
        CancellationToken ct = default)
    {
        var query = _dbContext.LocalityPostalCodeItemRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.LocalityId == localityId);

        if (!string.IsNullOrWhiteSpace(municipality))
        {
            string m = municipality.Trim().ToUpperInvariant();
            query = query.Where(c => c.MunicipalityName != null && c.MunicipalityName.ToUpper().Contains(m));
        }

        if (!string.IsNullOrWhiteSpace(postalCode))
        {
            string cp = postalCode.Trim().ToUpperInvariant();
            query = query.Where(c => c.PostalCode.Contains(cp));
        }

        var list = await query
            .OrderBy(c => c.PostalCode)
            .Select(c => new LocalityPostalCodeItemDto(
                c.Id,
                c.CompanyId,
                c.LocalityId,
                c.PostalCode,
                c.MunicipalityId,
                c.MunicipalityName))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LocalityPostalCodeItemDto>>.Success(list);
    }

    public async Task<Result<LocalityPostalCodeItemDto>> AddLocalityPostalCodeLegacyAsync(
        int companyId,
        SaveLocalityPostalCodeItemRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.PostalCode))
        {
            return Result<LocalityPostalCodeItemDto>.Failure("Agregar un codigo postal");
        }

        string normalizedCp = request.PostalCode.Trim().ToUpperInvariant();

        bool duplicate = await _dbContext.LocalityPostalCodeItemRecords
            .AnyAsync(c => c.CompanyId == companyId &&
                           c.LocalityId == request.LocalityId &&
                           c.PostalCode == normalizedCp, ct);

        if (duplicate)
        {
            return Result<LocalityPostalCodeItemDto>.Failure("Este codigo postal ya está registrado");
        }

        var newCp = new LocalityPostalCodeItemRecord
        {
            CompanyId = companyId,
            LocalityId = request.LocalityId,
            PostalCode = normalizedCp,
            MunicipalityId = request.MunicipalityId,
            MunicipalityName = request.MunicipalityName?.Trim().ToUpperInvariant(),
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.LocalityPostalCodeItemRecords.AddAsync(newCp, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<LocalityPostalCodeItemDto>.Success(new LocalityPostalCodeItemDto(
            newCp.Id,
            newCp.CompanyId,
            newCp.LocalityId,
            newCp.PostalCode,
            newCp.MunicipalityId,
            newCp.MunicipalityName));
    }

    public async Task<Result<string>> DeleteLocalityPostalCodeLegacyAsync(
        int companyId,
        int localityId,
        string postalCode,
        string user,
        int? id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.LocalityPostalCodeItemRecords
            .FirstOrDefaultAsync(c => c.CompanyId == companyId &&
                                      c.LocalityId == localityId &&
                                      (id != null ? c.Id == id.Value : c.PostalCode == postalCode.Trim().ToUpperInvariant()), ct);

        if (record == null)
        {
            return Result<string>.Failure("Codigo postal no encontrado.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Codigo postal eliminado.");
    }

    public Task<Result<LocalityMapViewerDto>> GetLocalityMapViewerInfoAsync(
        int companyId,
        int routeContractId,
        int history,
        string user,
        CancellationToken ct = default)
    {
        return Task.FromResult(Result<LocalityMapViewerDto>.Success(
            new LocalityMapViewerDto(routeContractId, history, user)));
    }

    private static GeographicLocalityLegacyDto MapToGeographicLocalityLegacyDto(GeographicLocalityLegacyRecord r)
    {
        return new GeographicLocalityLegacyDto(
            r.Id,
            r.CompanyId,
            r.LocalityName,
            r.Street,
            r.StateId,
            r.StateName,
            r.MunicipalityId,
            r.MunicipalityName,
            r.Neighborhood,
            r.CountryId,
            r.CountryName,
            r.PostalCode,
            r.LocalityCode,
            r.BorderCrossing,
            r.ReturnBaseId,
            r.Latitude,
            r.Longitude);
    }
}
