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
    public async Task<Result<IReadOnlyList<SoilTerrainTypeDto>>> GetSoilTypesAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.SoilTerrainTypes
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(s => s.Code.ToLower().Contains(term) || s.Description.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(s => s.Code)
            .Select(s => new SoilTerrainTypeDto(
                s.Id,
                s.CompanyId,
                s.Code,
                s.Description,
                s.TerrainCategory,
                s.RollingResistanceFactor,
                s.TireWearImpactFactor,
                s.RequiresAllTerrainTractor,
                s.IsActive,
                s.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SoilTerrainTypeDto>>.Success(items);
    }

    public async Task<Result<SoilTerrainTypeDto>> CreateSoilTypeAsync(int companyId, CreateSoilTerrainTypeRequest request, CancellationToken ct = default)
    {
        var codeUpper = request.Code.Trim().ToUpper();
        var exists = await _dbContext.SoilTerrainTypes.AnyAsync(s => s.CompanyId == companyId && s.Code == codeUpper && !s.IsDeleted, ct);
        if (exists)
            return Result<SoilTerrainTypeDto>.Failure($"Ya existe un tipo de suelo con la clave '{codeUpper}'.", "DUPLICATE_SOIL_TYPE");

        var soil = new SoilTerrainTypeRecord
        {
            CompanyId = companyId,
            Code = codeUpper,
            Description = request.Description.Trim(),
            TerrainCategory = request.TerrainCategory.Trim().ToUpper(),
            RollingResistanceFactor = request.RollingResistanceFactor,
            TireWearImpactFactor = request.TireWearImpactFactor,
            RequiresAllTerrainTractor = request.RequiresAllTerrainTractor,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.SoilTerrainTypes.Add(soil);
        await _dbContext.SaveChangesAsync(ct);

        return Result<SoilTerrainTypeDto>.Success(new SoilTerrainTypeDto(
            soil.Id,
            soil.CompanyId,
            soil.Code,
            soil.Description,
            soil.TerrainCategory,
            soil.RollingResistanceFactor,
            soil.TireWearImpactFactor,
            soil.RequiresAllTerrainTractor,
            soil.IsActive,
            soil.CreatedAtUtc));
    }

    public async Task<Result<IReadOnlyList<GeographicAddressDto>>> GetAddressesAsync(int companyId, string? targetEntity = null, string? filter = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.GeographicAddresses
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(targetEntity))
            query = query.Where(a => a.TargetEntity == targetEntity.Trim().ToUpper());

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(a => a.Street.ToLower().Contains(term) || a.SettlementName.ToLower().Contains(term) || a.PostalCode.Contains(term));
        }

        var items = await query
            .OrderByDescending(a => a.CreatedAtUtc)
            .Select(a => new GeographicAddressDto(
                a.Id,
                a.CompanyId,
                a.TargetEntity,
                a.TargetEntityId,
                a.Street,
                a.ExteriorNumber,
                a.InteriorNumber,
                a.PostalCode,
                a.SettlementName,
                a.MunicipalityName,
                a.StateProvinceName,
                a.CountryCode,
                a.Latitude,
                a.Longitude,
                a.AddressType,
                a.DeliveryAccessNotes,
                a.IsActive,
                a.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<GeographicAddressDto>>.Success(items);
    }

    public async Task<Result<GeographicAddressDto>> CreateAddressAsync(int companyId, CreateGeographicAddressRequest request, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IGeographicTerritorialPolicy>(companyId);

        if (policy.RequirePreciseCoordinatesForDeliveryAddresses(companyId) && (request.Latitude == 0 || request.Longitude == 0))
        {
            return Result<GeographicAddressDto>.Failure("La política especializada Seguridad exige coordenadas geodésicas (Lat/Lon) con precisión decimal para direcciones de entrega.", "PRECISE_COORDINATES_REQUIRED");
        }

        var addr = new GeographicAddressRecord
        {
            CompanyId = companyId,
            TargetEntity = request.TargetEntity.Trim().ToUpper(),
            TargetEntityId = request.TargetEntityId,
            Street = request.Street.Trim(),
            ExteriorNumber = request.ExteriorNumber.Trim(),
            InteriorNumber = request.InteriorNumber?.Trim(),
            PostalCode = request.PostalCode.Trim(),
            SettlementName = request.SettlementName.Trim(),
            MunicipalityName = request.MunicipalityName.Trim(),
            StateProvinceName = request.StateProvinceName.Trim(),
            CountryCode = request.CountryCode.Trim().ToUpper(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            AddressType = request.AddressType.Trim().ToUpper(),
            DeliveryAccessNotes = request.DeliveryAccessNotes?.Trim(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.GeographicAddresses.Add(addr);
        await _dbContext.SaveChangesAsync(ct);

        return Result<GeographicAddressDto>.Success(new GeographicAddressDto(
            addr.Id,
            addr.CompanyId,
            addr.TargetEntity,
            addr.TargetEntityId,
            addr.Street,
            addr.ExteriorNumber,
            addr.InteriorNumber,
            addr.PostalCode,
            addr.SettlementName,
            addr.MunicipalityName,
            addr.StateProvinceName,
            addr.CountryCode,
            addr.Latitude,
            addr.Longitude,
            addr.AddressType,
            addr.DeliveryAccessNotes,
            addr.IsActive,
            addr.CreatedAtUtc));
    }
}
