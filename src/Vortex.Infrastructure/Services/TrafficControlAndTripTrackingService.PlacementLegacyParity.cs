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

public partial class TrafficControlAndTripTrackingService
{
    public async Task<Result<PlacementLookupsLegacyDto>> GetPlacementLookupsLegacyAsync(
        int companyId,
        int? customerId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<PlacementLookupsLegacyDto>.Failure("Empresa requerida.");

        var origins = await _dbContext.OperatingBases.IgnoreQueryFilters().AsNoTracking()
            .Where(b => !b.IsDeleted && b.CompanyId == companyId)
            .OrderBy(b => b.Name)
            .Select(b => new PlacementCatalogOptionDto(b.Id, b.Name))
            .ToListAsync(cancellationToken);

        if (origins.Count == 0)
        {
            origins = await _dbContext.GeographicLocalityLegacyRecords.IgnoreQueryFilters().AsNoTracking()
                .Where(l => !l.IsDeleted && l.CompanyId == companyId)
                .OrderBy(l => l.LocalityName)
                .Select(l => new PlacementCatalogOptionDto(l.Id, l.LocalityName))
                .ToListAsync(cancellationToken);
        }

        var destinations = await _dbContext.GeographicLocalityLegacyRecords.IgnoreQueryFilters().AsNoTracking()
            .Where(l => !l.IsDeleted && l.CompanyId == companyId)
            .OrderBy(l => l.LocalityName)
            .Select(l => new PlacementCatalogOptionDto(l.Id, l.LocalityName))
            .ToListAsync(cancellationToken);

        string? customerName = null;
        if (customerId.HasValue && customerId.Value > 0)
        {
            customerName = await _dbContext.Customers.IgnoreQueryFilters().AsNoTracking()
                .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == customerId.Value)
                .Select(c => !string.IsNullOrWhiteSpace(c.TradeName) ? c.TradeName : c.LegalName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        return Result<PlacementLookupsLegacyDto>.Success(
            new PlacementLookupsLegacyDto(companyId, customerId, customerName, origins, destinations));
    }

    public async Task<Result<PlacementUnitLookupLegacyDto>> FindUnitForPlacementLegacyAsync(
        int companyId,
        string economicNumber,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<PlacementUnitLookupLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(economicNumber))
            return Result<PlacementUnitLookupLegacyDto>.Success(new PlacementUnitLookupLegacyDto(false, 0, string.Empty, 0, string.Empty));

        var term = economicNumber.Trim();
        var unit = await _dbContext.Units.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(u => !u.IsDeleted && u.CompanyId == companyId && u.EconomicNumber == term, cancellationToken);

        if (unit is null)
            return Result<PlacementUnitLookupLegacyDto>.Success(new PlacementUnitLookupLegacyDto(false, 0, term, 0, string.Empty));

        var driverId = await _dbContext.AssignmentOrders.IgnoreQueryFilters()
            .Include(a => a.Resources)
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId && a.Resources != null && a.Resources.UnitId == unit.Id)
            .OrderByDescending(a => a.Id)
            .Select(a => a.Resources!.PrimaryDriverId)
            .FirstOrDefaultAsync(cancellationToken);

        var driverName = driverId > 0
            ? await _dbContext.Employees.IgnoreQueryFilters().AsNoTracking()
                .Where(e => !e.IsDeleted && e.CompanyId == companyId && e.Id == driverId)
                .Select(e => e.FullName)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty
            : string.Empty;

        return Result<PlacementUnitLookupLegacyDto>.Success(
            new PlacementUnitLookupLegacyDto(true, unit.Id, unit.EconomicNumber, driverId, driverName));
    }

    public async Task<Result<decimal>> CalculatePlacementTariffLegacyAsync(
        int companyId,
        int customerId,
        int destinationId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<decimal>.Failure("Empresa requerida.");

        var pricings = await _dbContext.CommercialAgreementPricings.IgnoreQueryFilters().AsNoTracking()
            .Where(p => !p.IsDeleted && p.CompanyId == companyId && p.ClientBeneficiaryId == customerId && p.IsActive)
            .OrderByDescending(p => p.Id)
            .ToListAsync(cancellationToken);

        if (pricings.Count == 0)
            return Result<decimal>.Success(0m);

        var destName = destinationId > 0
            ? await _dbContext.GeographicLocalityLegacyRecords.IgnoreQueryFilters().AsNoTracking()
                .Where(l => !l.IsDeleted && l.CompanyId == companyId && l.Id == destinationId)
                .Select(l => l.LocalityName)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        var matched = !string.IsNullOrWhiteSpace(destName)
            ? pricings.FirstOrDefault(p => p.RouteDescription.Contains(destName, StringComparison.OrdinalIgnoreCase)) ?? pricings[0]
            : pricings[0];

        return Result<decimal>.Success(matched.AgreedBaseRateMxn);
    }

    public async Task<Result<EquipmentPlacementLegacyDto>> GetPlacementLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<EquipmentPlacementLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.FleetEquipmentPlacements.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.Id == id, cancellationToken);

        if (entity is null)
            return Result<EquipmentPlacementLegacyDto>.Failure("Registro de colocación no encontrado.");

        var ext = await _dbContext.FleetEquipmentPlacementLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.FleetEquipmentPlacementId == entity.Id, cancellationToken);

        return Result<EquipmentPlacementLegacyDto>.Success(MapPlacementLegacyDto(entity, ext));
    }

    public async Task<Result<EquipmentPlacementLegacyDto>> SavePlacementLegacyAsync(
        int companyId,
        SaveEquipmentPlacementLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<EquipmentPlacementLegacyDto>.Failure("Empresa requerida.");
        if (request.OriginLocationId <= 0)
            return Result<EquipmentPlacementLegacyDto>.Failure("Por favor seleccione un Origen válido.");
        if (request.DestinationLocationId <= 0)
            return Result<EquipmentPlacementLegacyDto>.Failure("Por favor seleccione un Destino válido.");

        var customerName = request.CustomerName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(customerName) && request.CustomerId > 0)
        {
            customerName = await _dbContext.Customers.IgnoreQueryFilters().AsNoTracking()
                .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == request.CustomerId)
                .Select(c => !string.IsNullOrWhiteSpace(c.TradeName) ? c.TradeName : c.LegalName)
                .FirstOrDefaultAsync(cancellationToken) ?? "Cliente";
        }

        var originName = request.OriginLocationName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(originName))
        {
            originName = await _dbContext.OperatingBases.IgnoreQueryFilters().AsNoTracking()
                .Where(b => !b.IsDeleted && b.CompanyId == companyId && b.Id == request.OriginLocationId)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(cancellationToken)
                ?? await _dbContext.GeographicLocalityLegacyRecords.IgnoreQueryFilters().AsNoTracking()
                    .Where(l => !l.IsDeleted && l.CompanyId == companyId && l.Id == request.OriginLocationId)
                    .Select(l => l.LocalityName)
                    .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        }

        var destName = request.DestinationLocationName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(destName))
        {
            destName = await _dbContext.GeographicLocalityLegacyRecords.IgnoreQueryFilters().AsNoTracking()
                .Where(l => !l.IsDeleted && l.CompanyId == companyId && l.Id == request.DestinationLocationId)
                .Select(l => l.LocalityName)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        }

        decimal tariff = request.TariffAmount ?? 0m;
        if (!request.TariffAmount.HasValue && request.CustomerId > 0)
        {
            var calc = await CalculatePlacementTariffLegacyAsync(companyId, request.CustomerId, request.DestinationLocationId, cancellationToken);
            if (calc.IsSuccess) tariff = calc.Value;
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        FleetEquipmentPlacement entity;
        if (request.Id > 0)
        {
            var found = await _dbContext.FleetEquipmentPlacements.IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.Id == request.Id, cancellationToken);
            if (found is null)
                return Result<EquipmentPlacementLegacyDto>.Failure("Registro de colocación no encontrado.");
            entity = found;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new FleetEquipmentPlacement
            {
                CompanyId = companyId,
                PlacementFolio = $"COL-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                Status = "PROGRAMADO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.FleetEquipmentPlacements.AddAsync(entity, cancellationToken);
        }

        entity.CustomerId = request.CustomerId;
        entity.CustomerName = string.IsNullOrWhiteSpace(customerName) ? "Cliente" : customerName;
        entity.OriginLocationId = request.OriginLocationId;
        entity.OriginLocationName = originName;
        entity.DestinationLocationName = destName;
        entity.UnitCode = request.UnitCode?.Trim() ?? string.Empty;
        entity.TrailerCode = request.TrailerCode?.Trim() ?? string.Empty;
        entity.PlacementDateUtc = request.PlacementDateUtc ?? now;
        entity.TargetLoadingDateUtc = request.TargetLoadingDateUtc ?? now.AddDays(1);
        entity.TariffAmount = tariff;
        entity.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        entity.Observations = request.Observations?.Trim() ?? string.Empty;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var ext = await _dbContext.FleetEquipmentPlacementLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.FleetEquipmentPlacementId == entity.Id, cancellationToken);
        if (ext is null)
        {
            ext = new FleetEquipmentPlacementLegacyExtension
            {
                CompanyId = companyId,
                FleetEquipmentPlacementId = entity.Id,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.FleetEquipmentPlacementLegacyExtensions.AddAsync(ext, cancellationToken);
        }
        else
        {
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = actor;
        }

        ext.DestinationLocationId = request.DestinationLocationId;
        ext.UnitId = request.UnitId;
        ext.OperatorId = request.OperatorId;
        ext.OperatorName = request.OperatorName?.Trim() ?? string.Empty;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EquipmentPlacementLegacyDto>.Success(
            MapPlacementLegacyDto(entity, ext, "El registro fue guardado con éxito."));
    }

    public async Task<Result<string>> DeletePlacementLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.FleetEquipmentPlacements.IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.Id == id, cancellationToken);
        if (entity is null)
            return Result<string>.Failure("Registro de colocación no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        entity.IsDeleted = true;
        entity.Status = "CANCELADO";
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;

        var ext = await _dbContext.FleetEquipmentPlacementLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.FleetEquipmentPlacementId == entity.Id, cancellationToken);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.Status = "CANCELADO";
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Registro Eliminado Correctamente.");
    }

    private static EquipmentPlacementLegacyDto MapPlacementLegacyDto(
        FleetEquipmentPlacement p,
        FleetEquipmentPlacementLegacyExtension? ext,
        string? message = null) =>
        new(
            p.Id,
            p.CompanyId,
            p.PlacementFolio,
            p.CustomerId,
            p.CustomerName,
            p.OriginLocationId ?? 0,
            p.OriginLocationName,
            ext?.DestinationLocationId ?? 0,
            p.DestinationLocationName,
            ext?.UnitId ?? 0,
            p.UnitCode,
            p.TrailerCode,
            ext?.OperatorId ?? 0,
            ext?.OperatorName ?? string.Empty,
            p.PlacementDateUtc,
            p.TargetLoadingDateUtc,
            p.TariffAmount,
            p.Currency,
            p.Observations,
            p.Status,
            message);
}
