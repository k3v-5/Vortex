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

public partial class RoutePlanningService
{
    public async Task<Result<IReadOnlyList<ClientRouteTariffBrandLegacyDto>>> AddClientRouteTariffBrandLegacyAsync(
        int companyId, int tariffId, AddClientRouteTariffBrandLegacyRequest request, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ClientRouteTariffBrandLegacyDto>>.Failure("Empresa requerida.");

        if (request.BrandId <= 0)
            return Result<IReadOnlyList<ClientRouteTariffBrandLegacyDto>>.Failure("Seleccionar una Marca");

        var masterExists = await _context.ClientRouteTariffMasters
            .AnyAsync(t => t.Id == tariffId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (!masterExists)
            return Result<IReadOnlyList<ClientRouteTariffBrandLegacyDto>>.Failure("Tarifa de cliente no encontrada.", "NOT_FOUND");

        var resolvedName = !string.IsNullOrWhiteSpace(request.BrandName)
            ? request.BrandName.Trim()
            : await _context.VehicleBrandLegacyRecords
                .Where(b => b.Id == request.BrandId && !b.IsDeleted)
                .Select(b => b.BrandName)
                .FirstOrDefaultAsync(ct) ?? $"MARCA-{request.BrandId}";

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        _context.ClientRouteTariffBrandLinks.Add(new ClientRouteTariffBrandLink
        {
            CompanyId = companyId,
            ClientRouteTariffMasterId = tariffId,
            BrandId = request.BrandId,
            BrandName = resolvedName,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        });
        await _context.SaveChangesAsync(ct);

        var list = await LoadTariffBrandsAsync(companyId, tariffId, ct);
        return Result<IReadOnlyList<ClientRouteTariffBrandLegacyDto>>.Success(list);
    }

    public async Task<Result<string>> DeleteClientRouteTariffBrandLegacyAsync(
        int companyId, int tariffId, int brandLinkId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var link = await _context.ClientRouteTariffBrandLinks
            .FirstOrDefaultAsync(b => b.Id == brandLinkId && b.ClientRouteTariffMasterId == tariffId && b.CompanyId == companyId && !b.IsDeleted, ct);
        if (link == null)
            return Result<string>.Failure("Marca de tarifa no encontrada.", "NOT_FOUND");

        link.IsDeleted = true;
        link.IsActive = false;
        link.DeletedAtUtc = DateTime.UtcNow;
        link.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Marca eliminada.");
    }

    public async Task<Result<ClientRouteTariffConceptsSummaryDto>> ListClientRouteTariffConceptsLegacyAsync(
        int companyId, int tariffId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientRouteTariffConceptsSummaryDto>.Failure("Empresa requerida.");

        return Result<ClientRouteTariffConceptsSummaryDto>.Success(await LoadTariffConceptsSummaryAsync(companyId, tariffId, ct));
    }

    public async Task<Result<ClientRouteTariffConceptsSummaryDto>> SaveClientRouteTariffConceptLegacyAsync(
        int companyId, int tariffId, SaveClientRouteTariffConceptLegacyRequest request, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientRouteTariffConceptsSummaryDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.ConceptCode) || string.IsNullOrWhiteSpace(request.ConceptName))
            return Result<ClientRouteTariffConceptsSummaryDto>.Failure("Código y nombre de concepto son obligatorios.");

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        _context.ClientRouteTariffConcepts.Add(new ClientRouteTariffConcept
        {
            CompanyId = companyId,
            ClientRouteTariffMasterId = tariffId,
            ConceptCode = request.ConceptCode.Trim().ToUpperInvariant(),
            ConceptName = request.ConceptName.Trim(),
            Amount = request.Amount,
            VatAmount = request.VatAmount,
            RetentionAmount = request.RetentionAmount,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        });
        await _context.SaveChangesAsync(ct);
        return Result<ClientRouteTariffConceptsSummaryDto>.Success(await LoadTariffConceptsSummaryAsync(companyId, tariffId, ct));
    }

    public async Task<Result<IReadOnlyList<ClientRouteDistributorRateLegacyDto>>> SaveClientRouteDistributorRateLegacyAsync(
        int companyId, int tariffId, SaveClientRouteDistributorRateLegacyRequest request, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ClientRouteDistributorRateLegacyDto>>.Failure("Empresa requerida.");

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        _context.ClientRouteDistributorRates.Add(new ClientRouteDistributorRate
        {
            CompanyId = companyId,
            ClientRouteTariffMasterId = tariffId,
            DistributorId = request.DistributorId,
            DistributorName = string.IsNullOrWhiteSpace(request.DistributorName) ? $"DIST-{request.DistributorId}" : request.DistributorName.Trim(),
            TariffAmount = request.TariffAmount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            EffectiveFrom = request.EffectiveFrom == default ? DateTime.UtcNow.Date : request.EffectiveFrom.Date,
            Notes = request.Notes?.Trim() ?? string.Empty,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        });
        await _context.SaveChangesAsync(ct);

        var list = await LoadDistributorRatesAsync(companyId, tariffId, ct);
        return Result<IReadOnlyList<ClientRouteDistributorRateLegacyDto>>.Success(list);
    }

    public async Task<Result<string>> DeleteClientRouteDistributorRateLegacyAsync(
        int companyId, int tariffId, int distributorRateId, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var item = await _context.ClientRouteDistributorRates
            .FirstOrDefaultAsync(d => d.Id == distributorRateId && d.ClientRouteTariffMasterId == tariffId && d.CompanyId == companyId && !d.IsDeleted, ct);
        if (item == null)
            return Result<string>.Failure("Tarifa de distribuidor no encontrada.", "NOT_FOUND");

        item.IsDeleted = true;
        item.IsActive = false;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Tarifa de distribuidor eliminada.");
    }

    private async Task<ClientRouteTariffLegacyDto> BuildClientTariffDtoAsync(
        int companyId, ClientRouteTariffMaster m, CancellationToken ct)
    {
        var rates = await _context.ClientRouteTariffRateDetails
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.ClientRouteTariffMasterId == m.Id && !r.IsDeleted)
            .OrderByDescending(r => r.Id)
            .Select(r => new ClientRouteTariffRateDetailLegacyDto(
                r.Id, r.EffectiveDate, r.BillingTypePrimary, r.RatePerVehicle, r.RatePerTrip, r.RatePerKm, r.OtherCharge,
                r.BillingTypeSecondary, r.RatePerVehicleSec, r.RatePerTripSec, r.RatePerKmSec, r.OtherChargeSec,
                r.AutoHaulerCapacity, r.FlagfallAmount, r.BranchLineAmount, r.TollTariffAmount))
            .ToListAsync(ct);

        var brands = await LoadTariffBrandsAsync(companyId, m.Id, ct);
        var concepts = await LoadTariffConceptsSummaryAsync(companyId, m.Id, ct);
        var distRates = await LoadDistributorRatesAsync(companyId, m.Id, ct);

        return new ClientRouteTariffLegacyDto(
            m.Id, m.CompanyId, m.CustomerId, m.CustomerName, m.ManufacturerId, m.ManufacturerName,
            m.OriginLocalityId, m.DestinationLocalityId, m.OriginStateId, m.DestinationStateId,
            m.AlternateLocalityId, m.AlternateLocalityName, m.Kilometers, m.Corridor, m.Zone, m.Currency,
            m.EffectiveFrom, m.OperatorMatrixId, m.LegacyStatus, m.Notes,
            rates, brands, concepts, distRates);
    }

    private async Task<IReadOnlyList<ClientRouteTariffBrandLegacyDto>> LoadTariffBrandsAsync(
        int companyId, int tariffId, CancellationToken ct)
        => await _context.ClientRouteTariffBrandLinks
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && b.ClientRouteTariffMasterId == tariffId && !b.IsDeleted)
            .OrderBy(b => b.BrandName)
            .Select(b => new ClientRouteTariffBrandLegacyDto(b.Id, b.BrandId, b.BrandName))
            .ToListAsync(ct);

    private async Task<ClientRouteTariffConceptsSummaryDto> LoadTariffConceptsSummaryAsync(
        int companyId, int tariffId, CancellationToken ct)
    {
        var items = await _context.ClientRouteTariffConcepts
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.ClientRouteTariffMasterId == tariffId && !c.IsDeleted)
            .OrderBy(c => c.ConceptCode)
            .Select(c => new ClientRouteTariffConceptLegacyDto(c.Id, c.ConceptCode, c.ConceptName, c.Amount, c.VatAmount, c.RetentionAmount))
            .ToListAsync(ct);

        var imp = items.Sum(i => i.Amount);
        var iva = items.Sum(i => i.VatAmount);
        var ret = items.Sum(i => i.RetentionAmount);
        return new ClientRouteTariffConceptsSummaryDto(imp, iva, ret, imp + iva - ret, items);
    }

    private async Task<IReadOnlyList<ClientRouteDistributorRateLegacyDto>> LoadDistributorRatesAsync(
        int companyId, int tariffId, CancellationToken ct)
        => await _context.ClientRouteDistributorRates
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.ClientRouteTariffMasterId == tariffId && !d.IsDeleted)
            .OrderByDescending(d => d.EffectiveFrom)
            .Select(d => new ClientRouteDistributorRateLegacyDto(
                d.Id, d.DistributorId, d.DistributorName, d.TariffAmount, d.Currency, d.EffectiveFrom, d.Notes))
            .ToListAsync(ct);
}
