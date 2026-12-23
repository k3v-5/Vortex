using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.GeographicTerritory.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class GeographicTerritoryService
{
    public async Task<Result<IReadOnlyList<CountryDto>>> GetCountriesAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.Countries
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(c => c.Code.ToLower().Contains(term) || c.Name.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(c => c.Name)
            .Select(c => new CountryDto(
                c.Id,
                c.CompanyId,
                c.Code,
                c.Iso2Code,
                c.Name,
                c.Continent,
                c.PhonePrefix,
                c.CurrencyCode,
                c.IsActive,
                c.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CountryDto>>.Success(items);
    }

    public async Task<Result<CountryDto>> CreateCountryAsync(int companyId, CreateCountryRequest request, CancellationToken ct = default)
    {
        var codeUpper = request.Code.Trim().ToUpper();
        var exists = await _dbContext.Countries.AnyAsync(c => c.CompanyId == companyId && c.Code == codeUpper && !c.IsDeleted, ct);
        if (exists)
            return Result<CountryDto>.Failure($"Ya existe un país registrado con el código ISO '{codeUpper}'.", "DUPLICATE_CODE");

        var country = new CountryRecord
        {
            CompanyId = companyId,
            Code = codeUpper,
            Iso2Code = request.Iso2Code.Trim().ToUpper(),
            Name = request.Name.Trim(),
            Continent = request.Continent.Trim().ToUpper(),
            PhonePrefix = request.PhonePrefix.Trim(),
            CurrencyCode = request.CurrencyCode.Trim().ToUpper(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.Countries.Add(country);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CountryDto>.Success(new CountryDto(
            country.Id,
            country.CompanyId,
            country.Code,
            country.Iso2Code,
            country.Name,
            country.Continent,
            country.PhonePrefix,
            country.CurrencyCode,
            country.IsActive,
            country.CreatedAtUtc));
    }

    public async Task<Result<IReadOnlyList<StateProvinceDto>>> GetStatesAsync(int companyId, int? countryId = null, string? filter = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.StateProvinces
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted);

        if (countryId.HasValue && countryId.Value > 0)
            query = query.Where(s => s.CountryId == countryId.Value);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(s => s.SatStateCode.ToLower().Contains(term) || s.Name.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(s => s.Name)
            .Select(s => new StateProvinceDto(
                s.Id,
                s.CompanyId,
                s.CountryId,
                s.CountryCode,
                s.SatStateCode,
                s.Name,
                s.NissanCode,
                s.CapitalCity,
                s.IsActive,
                s.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<StateProvinceDto>>.Success(items);
    }

    public async Task<Result<StateProvinceDto>> CreateStateAsync(int companyId, CreateStateProvinceRequest request, CancellationToken ct = default)
    {
        var satCode = request.SatStateCode.Trim().ToUpper();
        var exists = await _dbContext.StateProvinces.AnyAsync(s => s.CompanyId == companyId && s.SatStateCode == satCode && !s.IsDeleted, ct);
        if (exists)
            return Result<StateProvinceDto>.Failure($"Ya existe una entidad federativa con la clave SAT '{satCode}'.", "DUPLICATE_SAT_CODE");

        var state = new StateProvinceRecord
        {
            CompanyId = companyId,
            CountryId = request.CountryId,
            CountryCode = request.CountryCode.Trim().ToUpper(),
            SatStateCode = satCode,
            Name = request.Name.Trim(),
            NissanCode = request.NissanCode?.Trim().ToUpper(),
            CapitalCity = request.CapitalCity.Trim(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.StateProvinces.Add(state);
        await _dbContext.SaveChangesAsync(ct);

        return Result<StateProvinceDto>.Success(new StateProvinceDto(
            state.Id,
            state.CompanyId,
            state.CountryId,
            state.CountryCode,
            state.SatStateCode,
            state.Name,
            state.NissanCode,
            state.CapitalCity,
            state.IsActive,
            state.CreatedAtUtc));
    }
}
