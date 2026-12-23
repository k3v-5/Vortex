using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TollAndTagService
{
    public async Task<IEnumerable<ElectronicTollTagDto>> GetElectronicTollTagsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var query = _context.ElectronicTollTags.AsNoTracking().Where(t => t.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        var list = await query.OrderBy(t => t.TagNumber).ToListAsync(cancellationToken);
        return list.Select(MapToTagDto);
    }

    public async Task<ElectronicTollTagDto?> GetElectronicTollTagByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var tag = await _context.ElectronicTollTags.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == targetCompanyId, cancellationToken);

        return tag != null ? MapToTagDto(tag) : null;
    }

    public async Task<ElectronicTollTagDto> CreateElectronicTollTagAsync(CreateElectronicTollTagDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createTagValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = new ElectronicTollTag
        {
            CompanyId = targetCompanyId,
            TagNumber = dto.TagNumber.Trim().ToUpperInvariant(),
            TagProvider = dto.TagProvider.Trim().ToUpperInvariant(),
            AssignedVehicleEconomicNumber = dto.AssignedVehicleEconomicNumber?.Trim(),
            AssignedDriverFullName = dto.AssignedDriverFullName?.Trim(),
            BalanceAmount = dto.BalanceAmount,
            Status = "ACTIVO",
            ActivationDateUtc = DateTime.UtcNow,
            Notes = dto.Notes
        };

        _context.ElectronicTollTags.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToTagDto(entity);
    }

    public async Task<ElectronicTollTagDto> UpdateElectronicTollTagAsync(int id, UpdateElectronicTollTagDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _updateTagValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = await _context.ElectronicTollTags
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == targetCompanyId, cancellationToken);

        if (entity == null)
            throw new KeyNotFoundException($"Tag de telepeaje #{id} no encontrado.");

        entity.TagProvider = dto.TagProvider.Trim().ToUpperInvariant();
        entity.AssignedVehicleEconomicNumber = dto.AssignedVehicleEconomicNumber?.Trim();
        entity.AssignedDriverFullName = dto.AssignedDriverFullName?.Trim();
        entity.BalanceAmount = dto.BalanceAmount;
        entity.Status = dto.Status.Trim();
        entity.Notes = dto.Notes;

        await _context.SaveChangesAsync(cancellationToken);
        return MapToTagDto(entity);
    }

    public async Task<IEnumerable<TollRouteConfigDto>> GetTollRouteConfigsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var query = _context.TollRouteConfigs.AsNoTracking().Where(r => r.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        var list = await query.OrderBy(r => r.RouteName).ToListAsync(cancellationToken);
        return list.Select(MapToRouteDto);
    }

    public async Task<TollRouteConfigDto?> GetTollRouteConfigByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var route = await _context.TollRouteConfigs.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == targetCompanyId, cancellationToken);

        return route != null ? MapToRouteDto(route) : null;
    }

    public async Task<TollRouteConfigDto> CreateTollRouteConfigAsync(CreateTollRouteConfigDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createRouteValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = new TollRouteConfig
        {
            CompanyId = targetCompanyId,
            RouteCode = dto.RouteCode.Trim().ToUpperInvariant(),
            RouteName = dto.RouteName.Trim(),
            OriginCity = dto.OriginCity.Trim(),
            DestinationCity = dto.DestinationCity.Trim(),
            TotalDistanceKm = dto.TotalDistanceKm,
            ExpectedTollCostC5 = dto.ExpectedTollCostC5,
            ExpectedTollCostC9 = dto.ExpectedTollCostC9,
            Status = "ACTIVO",
            Notes = dto.Notes
        };

        _context.TollRouteConfigs.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToRouteDto(entity);
    }

    public async Task<TollRouteConfigDto> UpdateTollRouteConfigAsync(int id, UpdateTollRouteConfigDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _updateRouteValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = await _context.TollRouteConfigs
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == targetCompanyId, cancellationToken);

        if (entity == null)
            throw new KeyNotFoundException($"Configuración de ruta #{id} no encontrada.");

        entity.RouteName = dto.RouteName.Trim();
        entity.OriginCity = dto.OriginCity.Trim();
        entity.DestinationCity = dto.DestinationCity.Trim();
        entity.TotalDistanceKm = dto.TotalDistanceKm;
        entity.ExpectedTollCostC5 = dto.ExpectedTollCostC5;
        entity.ExpectedTollCostC9 = dto.ExpectedTollCostC9;
        entity.Status = dto.Status.Trim();
        entity.Notes = dto.Notes;

        await _context.SaveChangesAsync(cancellationToken);
        return MapToRouteDto(entity);
    }

    private static ElectronicTollTagDto MapToTagDto(ElectronicTollTag t) => new(
        t.Id,
        t.CompanyId,
        t.TagNumber,
        t.TagProvider,
        t.AssignedVehicleEconomicNumber,
        t.AssignedDriverFullName,
        t.BalanceAmount,
        t.Status,
        t.ActivationDateUtc,
        t.LastRechargeDateUtc,
        t.Notes,
        t.CreatedAtUtc
    );

    private static TollRouteConfigDto MapToRouteDto(TollRouteConfig r) => new(
        r.Id,
        r.CompanyId,
        r.RouteCode,
        r.RouteName,
        r.OriginCity,
        r.DestinationCity,
        r.TotalDistanceKm,
        r.ExpectedTollCostC5,
        r.ExpectedTollCostC9,
        r.Status,
        r.Notes,
        r.CreatedAtUtc
    );
}
