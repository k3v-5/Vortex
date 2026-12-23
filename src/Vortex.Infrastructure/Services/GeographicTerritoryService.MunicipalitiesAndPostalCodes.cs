using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.GeographicTerritory.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class GeographicTerritoryService
{
    public async Task<Result<IReadOnlyList<MunicipalityDto>>> GetMunicipalitiesAsync(int companyId, int? stateId = null, string? filter = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.Municipalities
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (stateId.HasValue && stateId.Value > 0)
            query = query.Where(m => m.StateProvinceId == stateId.Value);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(m => m.SatMunicipalityCode.ToLower().Contains(term) || m.Name.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(m => m.Name)
            .Select(m => new MunicipalityDto(
                m.Id,
                m.CompanyId,
                m.StateProvinceId,
                m.StateProvinceCode,
                m.SatMunicipalityCode,
                m.InegiCode,
                m.Name,
                m.IsActive,
                m.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MunicipalityDto>>.Success(items);
    }

    public async Task<Result<MunicipalityDto>> CreateMunicipalityAsync(int companyId, CreateMunicipalityRequest request, CancellationToken ct = default)
    {
        var muni = new MunicipalityRecord
        {
            CompanyId = companyId,
            StateProvinceId = request.StateProvinceId,
            StateProvinceCode = request.StateProvinceCode.Trim().ToUpper(),
            SatMunicipalityCode = request.SatMunicipalityCode.Trim(),
            InegiCode = request.InegiCode?.Trim(),
            Name = request.Name.Trim(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.Municipalities.Add(muni);
        await _dbContext.SaveChangesAsync(ct);

        return Result<MunicipalityDto>.Success(new MunicipalityDto(
            muni.Id,
            muni.CompanyId,
            muni.StateProvinceId,
            muni.StateProvinceCode,
            muni.SatMunicipalityCode,
            muni.InegiCode,
            muni.Name,
            muni.IsActive,
            muni.CreatedAtUtc));
    }

    public async Task<Result<IReadOnlyList<PostalCodeSettlementDto>>> GetSettlementsAsync(int companyId, string? postalCode = null, string? filter = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.PostalCodeSettlements
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(postalCode))
            query = query.Where(p => p.PostalCode == postalCode.Trim());

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(p => p.SettlementName.ToLower().Contains(term) || p.PostalCode.Contains(term));
        }

        var items = await query
            .OrderBy(p => p.PostalCode)
            .ThenBy(p => p.SettlementName)
            .Select(p => new PostalCodeSettlementDto(
                p.Id,
                p.CompanyId,
                p.MunicipalityId,
                p.StateProvinceCode,
                p.PostalCode,
                p.SettlementName,
                p.SettlementType,
                p.ZoneType,
                p.SatColoniaCode,
                p.IsActive,
                p.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PostalCodeSettlementDto>>.Success(items);
    }

    public async Task<Result<PostalCodeSettlementDto>> CreateSettlementAsync(int companyId, CreatePostalCodeSettlementRequest request, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IGeographicTerritorialPolicy>(companyId);

        if (policy.EnforceSepomexSettlementValidation(companyId) && string.IsNullOrWhiteSpace(request.SatColoniaCode))
        {
            return Result<PostalCodeSettlementDto>.Failure("La política especializada Seguridad exige clave c_Colonia SAT homologada.", "SEPOMEX_COLONIA_REQUIRED");
        }

        var settlement = new PostalCodeSettlementRecord
        {
            CompanyId = companyId,
            MunicipalityId = request.MunicipalityId,
            StateProvinceCode = request.StateProvinceCode.Trim().ToUpper(),
            PostalCode = request.PostalCode.Trim(),
            SettlementName = request.SettlementName.Trim(),
            SettlementType = request.SettlementType.Trim().ToUpper(),
            ZoneType = request.ZoneType.Trim().ToUpper(),
            SatColoniaCode = request.SatColoniaCode.Trim(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.PostalCodeSettlements.Add(settlement);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PostalCodeSettlementDto>.Success(new PostalCodeSettlementDto(
            settlement.Id,
            settlement.CompanyId,
            settlement.MunicipalityId,
            settlement.StateProvinceCode,
            settlement.PostalCode,
            settlement.SettlementName,
            settlement.SettlementType,
            settlement.ZoneType,
            settlement.SatColoniaCode,
            settlement.IsActive,
            settlement.CreatedAtUtc));
    }

    public async Task<Result<PostalCodeLookupResultDto>> LookupPostalCodeAsync(int companyId, string postalCode, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var cp = postalCode.Trim();
        var settlements = await _dbContext.PostalCodeSettlements
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.PostalCode == cp && !p.IsDeleted)
            .ToListAsync(ct);

        if (!settlements.Any())
            return Result<PostalCodeLookupResultDto>.Failure($"No se encontraron asentamientos para el código postal '{cp}'.", "CP_NOT_FOUND");

        var first = settlements.First();
        var muni = await _dbContext.Municipalities.FirstOrDefaultAsync(m => m.Id == first.MunicipalityId, ct);
        var state = await _dbContext.StateProvinces.FirstOrDefaultAsync(s => s.SatStateCode == first.StateProvinceCode, ct);

        var dto = new PostalCodeLookupResultDto(
            cp,
            first.StateProvinceCode,
            state?.Name ?? first.StateProvinceCode,
            muni?.Name ?? "Municipio No Especificado",
            settlements.Select(s => s.SettlementName).Distinct().OrderBy(s => s).ToList()
        );

        return Result<PostalCodeLookupResultDto>.Success(dto);
    }
}
