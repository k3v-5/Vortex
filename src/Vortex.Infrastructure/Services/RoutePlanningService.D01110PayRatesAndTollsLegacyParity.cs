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
    public async Task<Result<IReadOnlyList<RouteLegOperatorPayRateLegacyDto>>> ListRouteLegOperatorPayRatesLegacyAsync(
        int companyId,
        int legId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<RouteLegOperatorPayRateLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var items = await _context.RouteLegOperatorPayRates
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId && p.RouteLegId == legId && !p.IsDeleted && p.Status == "ACTIVO")
            .OrderBy(p => p.Id)
            .ToListAsync(ct);

        return Result<IReadOnlyList<RouteLegOperatorPayRateLegacyDto>>.Success(items.Select(MapOperatorPayRateDto).ToList());
    }

    public async Task<Result<RouteLegOperatorPayRateLegacyDto>> SaveRouteLegOperatorPayRateLegacyAsync(
        int companyId,
        SaveRouteLegOperatorPayRateRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RouteLegOperatorPayRateLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        bool legExists = await _context.RouteLegs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(l => l.CompanyId == companyId && l.Id == request.RouteLegId && !l.IsDeleted, ct);

        if (!legExists)
            return Result<RouteLegOperatorPayRateLegacyDto>.Failure("Tramo no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        RouteLegOperatorPayRate? entity;
        if (request.Id > 0)
        {
            entity = await _context.RouteLegOperatorPayRates
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == request.Id && !p.IsDeleted, ct);

            if (entity is null)
                return Result<RouteLegOperatorPayRateLegacyDto>.Failure("Regla de pago de tramo no encontrada.", "NOT_FOUND");
        }
        else
        {
            entity = new RouteLegOperatorPayRate
            {
                CompanyId = companyId,
                RouteLegId = request.RouteLegId,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.RouteLegOperatorPayRates.Add(entity);
        }

        entity.SubWorkerTypeId = request.SubWorkerTypeId;
        entity.SubWorkerTypeName = (request.SubWorkerTypeName ?? string.Empty).Trim();
        entity.OperatorLicenseType = (request.OperatorLicenseType ?? string.Empty).Trim();
        entity.UnitSubType = (request.UnitSubType ?? string.Empty).Trim();
        entity.MovementType = string.IsNullOrWhiteSpace(request.MovementType) ? "CARGADO" : request.MovementType.Trim().ToUpperInvariant();
        entity.LegMovementType = string.IsNullOrWhiteSpace(request.LegMovementType) ? "NORMAL" : request.LegMovementType.Trim().ToUpperInvariant();
        entity.MovementClassificationId = request.MovementClassificationId;
        entity.CustomerId = request.CustomerId;
        entity.PaymentAmount = request.PaymentAmount;
        entity.PaymentPercentage = request.PaymentPercentage;
        entity.FreightRate = request.FreightRate;
        entity.Status = "ACTIVO";
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        await _context.SaveChangesAsync(ct);
        return Result<RouteLegOperatorPayRateLegacyDto>.Success(MapOperatorPayRateDto(entity));
    }

    public async Task<Result<string>> DeleteRouteLegOperatorPayRateLegacyAsync(
        int companyId,
        int legId,
        int payRateId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.RouteLegOperatorPayRates
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.RouteLegId == legId && p.Id == payRateId && !p.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Regla de pago de tramo no encontrada.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Regla de pago eliminada correctamente.");
    }

    public async Task<Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>> ListRouteLegTollBoothsLegacyAsync(
        int companyId,
        int legId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var items = await _context.RouteLegTollBoothLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(t => t.CompanyId == companyId && t.RouteLegId == legId && !t.IsDeleted && t.Status == "ACTIVO")
            .OrderBy(t => t.SequenceOrder).ThenBy(t => t.Id)
            .ToListAsync(ct);

        return Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>.Success(items.Select(MapTollBoothDto).ToList());
    }

    public async Task<Result<RouteLegTollBoothLegacyDto>> AddRouteLegTollBoothLegacyAsync(
        int companyId,
        SaveRouteLegTollBoothRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RouteLegTollBoothLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        bool legExists = await _context.RouteLegs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(l => l.CompanyId == companyId && l.Id == request.RouteLegId && !l.IsDeleted, ct);

        if (!legExists)
            return Result<RouteLegTollBoothLegacyDto>.Failure("Tramo no encontrado.", "NOT_FOUND");

        int maxOrder = await _context.RouteLegTollBoothLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(t => t.CompanyId == companyId && t.RouteLegId == request.RouteLegId && !t.IsDeleted && t.Status == "ACTIVO")
            .Select(t => (int?)t.SequenceOrder)
            .MaxAsync(ct) ?? 0;

        bool usesCash = request.TagOrAgreedCost <= 0m;
        var entity = new RouteLegTollBoothLink
        {
            CompanyId = companyId,
            RouteLegId = request.RouteLegId,
            TollBoothCatalogId = request.TollBoothCatalogId,
            BoothName = request.BoothName.Trim(),
            HighwayName = request.HighwayName?.Trim(),
            StateName = request.StateName?.Trim(),
            CountryCode = string.IsNullOrWhiteSpace(request.CountryCode) ? "MEX" : request.CountryCode.Trim().ToUpperInvariant(),
            AxleCount = request.AxleCount is >= 2 and <= 9 ? request.AxleCount : 5,
            TagOrAgreedCost = request.TagOrAgreedCost,
            CashCost = request.CashCost,
            UsesCashFallback = usesCash,
            IsAgreed = request.IsAgreed,
            SequenceOrder = maxOrder + 1,
            RoutingProvider = string.IsNullOrWhiteSpace(request.RoutingProvider) ? "tollguru" : request.RoutingProvider.Trim().ToLowerInvariant(),
            Status = "ACTIVO",
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        _context.RouteLegTollBoothLinks.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<RouteLegTollBoothLegacyDto>.Success(MapTollBoothDto(entity));
    }

    public async Task<Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>> SyncRouteLegTollBoothsBatchLegacyAsync(
        int companyId,
        SyncRouteLegTollBoothsBatchRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        bool legExists = await _context.RouteLegs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(l => l.CompanyId == companyId && l.Id == request.RouteLegId && !l.IsDeleted, ct);

        if (!legExists)
            return Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>.Failure("Tramo no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var existing = await _context.RouteLegTollBoothLinks
            .IgnoreQueryFilters()
            .Where(t => t.CompanyId == companyId && t.RouteLegId == request.RouteLegId && !t.IsDeleted)
            .ToListAsync(ct);

        foreach (var item in existing)
        {
            item.Status = "ELIMINADO";
            item.IsDeleted = true;
            item.DeletedBy = actor;
            item.DeletedAtUtc = now;
        }

        int seq = 1;
        int defaultAxles = request.AxleCount is >= 2 and <= 9 ? request.AxleCount : 5;
        foreach (var toll in request.Tolls)
        {
            _context.RouteLegTollBoothLinks.Add(new RouteLegTollBoothLink
            {
                CompanyId = companyId,
                RouteLegId = request.RouteLegId,
                TollBoothCatalogId = toll.TollBoothCatalogId,
                BoothName = toll.BoothName.Trim(),
                HighwayName = toll.HighwayName?.Trim(),
                StateName = toll.StateName?.Trim(),
                CountryCode = string.IsNullOrWhiteSpace(toll.CountryCode) ? "MEX" : toll.CountryCode.Trim().ToUpperInvariant(),
                AxleCount = toll.AxleCount is >= 2 and <= 9 ? toll.AxleCount : defaultAxles,
                TagOrAgreedCost = toll.TagOrAgreedCost,
                CashCost = toll.CashCost,
                UsesCashFallback = toll.TagOrAgreedCost <= 0m,
                IsAgreed = toll.IsAgreed,
                SequenceOrder = seq++,
                RoutingProvider = string.IsNullOrWhiteSpace(toll.RoutingProvider) ? "tollguru" : toll.RoutingProvider.Trim().ToLowerInvariant(),
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = now
            });
        }

        await _context.SaveChangesAsync(ct);
        return await ListRouteLegTollBoothsLegacyAsync(companyId, request.RouteLegId, ct);
    }

    public async Task<Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>> ReorderRouteLegTollBoothLegacyAsync(
        int companyId,
        int legId,
        int tollBoothLinkId,
        string direction,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var booths = await _context.RouteLegTollBoothLinks
            .IgnoreQueryFilters()
            .Where(t => t.CompanyId == companyId && t.RouteLegId == legId && !t.IsDeleted && t.Status == "ACTIVO")
            .OrderBy(t => t.SequenceOrder).ThenBy(t => t.Id)
            .ToListAsync(ct);

        int index = booths.FindIndex(t => t.Id == tollBoothLinkId);
        if (index < 0)
            return Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>.Failure("Caseta en tramo no encontrada.", "NOT_FOUND");

        bool moveUp = string.Equals(direction, "UP", StringComparison.OrdinalIgnoreCase);
        int swapIndex = moveUp ? index - 1 : index + 1;
        if (swapIndex >= 0 && swapIndex < booths.Count)
        {
            (booths[index], booths[swapIndex]) = (booths[swapIndex], booths[index]);
            var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
            var now = DateTime.UtcNow;
            for (int i = 0; i < booths.Count; i++)
            {
                booths[i].SequenceOrder = i + 1;
                booths[i].UpdatedBy = actor;
                booths[i].UpdatedAtUtc = now;
            }
            await _context.SaveChangesAsync(ct);
        }

        return Result<IReadOnlyList<RouteLegTollBoothLegacyDto>>.Success(booths.Select(MapTollBoothDto).ToList());
    }

    public async Task<Result<string>> DeleteRouteLegTollBoothLegacyAsync(
        int companyId,
        int legId,
        int tollBoothLinkId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.RouteLegTollBoothLinks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.RouteLegId == legId && t.Id == tollBoothLinkId && !t.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Caseta en tramo no encontrada.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Caseta eliminada del tramo.");
    }
}
