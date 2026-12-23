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

public partial class GeographicTerritoryService
{
    private static readonly string[] DefaultContinents =
    [
        "AFRICA",
        "AMERICA",
        "ANTARTIDA",
        "ASIA",
        "EUROPA",
        "OCEANIA"
    ];

    public async Task<Result<IReadOnlyList<string>>> GetContinentsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<string>>.Failure("Empresa requerida.");

        var existing = await _dbContext.Countries
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && !string.IsNullOrWhiteSpace(c.Continent))
            .Select(c => c.Continent.Trim().ToUpperInvariant())
            .Distinct()
            .ToListAsync(ct);

        var combined = DefaultContinents
            .Concat(existing)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        return Result<IReadOnlyList<string>>.Success(combined);
    }

    public async Task<Result<LegacyCountryDto>> GetCountryByIdLegacyAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyCountryDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.Countries
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (entity == null)
            return Result<LegacyCountryDto>.Failure("País no encontrado.");

        return Result<LegacyCountryDto>.Success(new LegacyCountryDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Continent,
            entity.Code,
            entity.Iso2Code,
            entity.IsActive,
            string.Empty));
    }

    public async Task<Result<LegacyCountryDto>> SaveCountryLegacyAsync(
        SaveLegacyCountryRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacyCountryDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<LegacyCountryDto>.Failure("El nombre del país es requerido.");

        var code = string.IsNullOrWhiteSpace(request.Code) ? request.Name.Trim().ToUpperInvariant() : request.Code.Trim().ToUpperInvariant();
        var iso2 = code.Length >= 2 ? code[..2] : code;
        var continent = string.IsNullOrWhiteSpace(request.Continent) ? "AMERICA" : request.Continent.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        CountryRecord? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.Countries
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);

            if (entity == null)
                return Result<LegacyCountryDto>.Failure("País no encontrado.");

            entity.Name = request.Name.Trim();
            entity.Continent = continent;
            entity.Code = code;
            entity.Iso2Code = iso2;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new CountryRecord
            {
                CompanyId = request.CompanyId,
                Name = request.Name.Trim(),
                Continent = continent,
                Code = code,
                Iso2Code = iso2,
                PhonePrefix = "+52",
                CurrencyCode = "MXN",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.Countries.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyCountryDto>.Success(new LegacyCountryDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Continent,
            entity.Code,
            entity.Iso2Code,
            entity.IsActive,
            $"El registro <b>{entity.Id}</b> fue guardado!."));
    }

    public async Task<Result<string>> DeleteCountryLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        if (id <= 0)
            return Result<string>.Failure("El identificador del registro es inválido.");

        var entity = await _dbContext.Countries
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

        if (entity == null || entity.CompanyId != companyId)
            return Result<string>.Failure("Solo se pueden eliminar regstros creados por la empresa!");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }
}
