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

public partial class SpecializedDispatchService
{
    public async Task<Result<IReadOnlyList<SpecialRouteBaseOptionLegacyDto>>> ListSpecialRouteBasesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SpecialRouteBaseOptionLegacyDto>>.Failure("Empresa requerida.");

        var bases = await _dbContext.OperatingBases
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status == "ACTIVO")
            .OrderBy(b => b.Name)
            .Select(b => new SpecialRouteBaseOptionLegacyDto(b.Id, b.Code, b.Name))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SpecialRouteBaseOptionLegacyDto>>.Success(bases);
    }

    public async Task<Result<SpecialRouteLegacyDto>> GetSpecialRouteLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SpecialRouteLegacyDto>.Failure("Empresa requerida.");

        var route = await _dbContext.SpecialRoutes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (route == null)
            return Result<SpecialRouteLegacyDto>.Failure("La ruta especial no existe.", "NOT_FOUND");

        var ext = await _dbContext.SpecialRouteLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.SpecialRouteId == route.Id && e.CompanyId == companyId && !e.IsDeleted, ct);

        return Result<SpecialRouteLegacyDto>.Success(MapSpecialRouteLegacyDto(route, ext));
    }

    public async Task<Result<SpecialRouteSaveLegacyResultDto>> SaveSpecialRouteLegacyAsync(
        int companyId,
        SaveSpecialRouteLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SpecialRouteSaveLegacyResultDto>.Failure("Empresa requerida.");

        if (request.LocalidadOrigenId <= 0 || request.LocalidadDestinoId <= 0)
            return Result<SpecialRouteSaveLegacyResultDto>.Failure("Localidad origen y destino son obligatorias.");

        var actor = ResolveSpecialRouteActor(request.User, user);
        var originName = string.IsNullOrWhiteSpace(request.LocalidadOrigen)
            ? $"LOC-{request.LocalidadOrigenId}"
            : request.LocalidadOrigen.Trim();
        var destName = string.IsNullOrWhiteSpace(request.LocalidadDestino)
            ? $"LOC-{request.LocalidadDestinoId}"
            : request.LocalidadDestino.Trim();

        var baseName = request.BaseId > 0
            ? await _dbContext.OperatingBases
                .AsNoTracking()
                .Where(b => b.Id == request.BaseId && b.CompanyId == companyId && !b.IsDeleted)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(ct) ?? $"BASE-{request.BaseId}"
            : string.Empty;

        SpecialRoute? route;
        SpecialRouteLegacyExtension? ext;

        if (request.Id > 0)
        {
            route = await _dbContext.SpecialRoutes
                .FirstOrDefaultAsync(r => r.Id == request.Id && r.CompanyId == companyId && !r.IsDeleted, ct);

            if (route == null)
                return Result<SpecialRouteSaveLegacyResultDto>.Failure("La ruta especial no existe.", "NOT_FOUND");

            ext = await _dbContext.SpecialRouteLegacyExtensions
                .FirstOrDefaultAsync(e => e.SpecialRouteId == route.Id && e.CompanyId == companyId && !e.IsDeleted, ct);
        }
        else
        {
            route = new SpecialRoute
            {
                CompanyId = companyId,
                RouteCode = $"ESP-{companyId}-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.SpecialRoutes.Add(route);
            ext = null;
        }

        route.BaseOriginId = request.BaseId;
        route.BaseOriginName = baseName;
        route.DestinationCity = destName;
        route.RouteName = $"{originName} - {destName}";
        route.TotalKilometers = request.Kilometros < 0m ? 0m : request.Kilometros;
        route.ExtraDieselApprovedLiters = request.KilometrosDieselExtra < 0m ? 0m : request.KilometrosDieselExtra;
        route.Notes = request.Nota?.Trim() ?? string.Empty;
        route.UpdatedAtUtc = DateTime.UtcNow;
        route.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        if (ext == null)
        {
            ext = new SpecialRouteLegacyExtension
            {
                CompanyId = companyId,
                SpecialRouteId = route.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.SpecialRouteLegacyExtensions.Add(ext);
        }

        ext.IsDefault = request.Predeterminada;
        ext.OriginLocalityId = request.LocalidadOrigenId;
        ext.OriginLocalityName = originName;
        ext.DestinationLocalityId = request.LocalidadDestinoId;
        ext.DestinationLocalityName = destName;
        ext.NormalExpense = request.GastoNormal;
        ext.FullExpense = request.GastoFull;
        ext.IsReturnDefault = request.RetornoDefault;
        ext.ExtraDieselKm = request.KilometrosDieselExtra < 0m ? 0m : request.KilometrosDieselExtra;
        ext.Notes = request.Nota?.Trim() ?? string.Empty;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var msg = $"El registro <b>{route.Id}</b> fue actualizado!.";
        return Result<SpecialRouteSaveLegacyResultDto>.Success(
            new SpecialRouteSaveLegacyResultDto(route.Id, msg, MapSpecialRouteLegacyDto(route, ext)));
    }

    public async Task<Result<string>> DeleteSpecialRouteLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var route = await _dbContext.SpecialRoutes
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (route == null)
            return Result<string>.Failure("La ruta especial no existe.", "NOT_FOUND");

        var actor = ResolveSpecialRouteActor(user, "SYSTEM");
        var now = DateTime.UtcNow;
        route.IsDeleted = true;
        route.DeletedAtUtc = now;
        route.DeletedBy = actor;

        var ext = await _dbContext.SpecialRouteLegacyExtensions
            .FirstOrDefaultAsync(e => e.SpecialRouteId == id && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{id}</b> fue eliminado!.");
    }

    public async Task<Result<SpecialRouteSaveLegacyResultDto>> AddSpecialRouteSegmentLegacyAsync(
        int companyId,
        AddSpecialRouteSegmentLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SpecialRouteSaveLegacyResultDto>.Failure("Empresa requerida.");

        if (request.RouteId <= 0 || request.SegmentId <= 0)
            return Result<SpecialRouteSaveLegacyResultDto>.Failure("Ruta y tramo son requeridos.");

        var route = await _dbContext.SpecialRoutes
            .FirstOrDefaultAsync(r => r.Id == request.RouteId && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (route == null)
            return Result<SpecialRouteSaveLegacyResultDto>.Failure("La ruta especial no existe.", "NOT_FOUND");

        var actor = ResolveSpecialRouteActor(request.User, user);
        var tipo = string.IsNullOrWhiteSpace(request.Tipo) ? "CARGADO" : request.Tipo.Trim().ToUpperInvariant();
        var segName = string.IsNullOrWhiteSpace(request.SegmentName)
            ? $"TRAMO-{request.SegmentId}"
            : request.SegmentName.Trim();

        var link = new SpecialRouteSegmentLegacyLink
        {
            CompanyId = companyId,
            SpecialRouteId = route.Id,
            SegmentId = request.SegmentId,
            SegmentName = segName,
            MovementType = tipo,
            DistanceKm = request.DistanceKm < 0m ? 0m : request.DistanceKm,
            TollBoothCount = request.TollBoothCount < 0 ? 0 : request.TollBoothCount,
            Axles2Cost = request.Axles2Cost,
            Axles3Cost = request.Axles3Cost,
            Axles5Cost = request.Axles5Cost,
            Axles6Cost = request.Axles6Cost,
            Axles7Cost = request.Axles7Cost,
            CashTollCost = request.CashTollCost,
            AgreementTollCost = request.AgreementTollCost,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.SpecialRouteSegmentLegacyLinks.Add(link);
        await _dbContext.SaveChangesAsync(ct);

        await RecalculateSpecialRouteKilometersAsync(companyId, route, actor, ct);
        var ext = await _dbContext.SpecialRouteLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.SpecialRouteId == route.Id && e.CompanyId == companyId && !e.IsDeleted, ct);

        var msg = $"El registro <b>{request.SegmentId}</b> fue Agregado!.";
        return Result<SpecialRouteSaveLegacyResultDto>.Success(
            new SpecialRouteSaveLegacyResultDto(link.Id, msg, MapSpecialRouteLegacyDto(route, ext)));
    }

    public async Task<Result<string>> DeleteSpecialRouteSegmentLegacyAsync(
        int companyId,
        int routeId,
        int segmentLinkId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var link = await _dbContext.SpecialRouteSegmentLegacyLinks
            .FirstOrDefaultAsync(l => l.Id == segmentLinkId && l.SpecialRouteId == routeId && l.CompanyId == companyId && !l.IsDeleted, ct);

        if (link == null)
            return Result<string>.Failure("El tramo de ruta especial no existe.", "NOT_FOUND");

        var actor = ResolveSpecialRouteActor(user, "SYSTEM");
        link.IsDeleted = true;
        link.DeletedAtUtc = DateTime.UtcNow;
        link.DeletedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var route = await _dbContext.SpecialRoutes
            .FirstOrDefaultAsync(r => r.Id == routeId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (route != null)
            await RecalculateSpecialRouteKilometersAsync(companyId, route, actor, ct);

        return Result<string>.Success("Tramo eliminado correctamente.");
    }

    public async Task<Result<SpecialRouteSegmentsDetailSummaryDto>> GetSpecialRouteSegmentsDetailLegacyAsync(
        int companyId,
        int routeId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SpecialRouteSegmentsDetailSummaryDto>.Failure("Empresa requerida.");

        var items = await _dbContext.SpecialRouteSegmentLegacyLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.SpecialRouteId == routeId && !l.IsDeleted)
            .OrderBy(l => l.Id)
            .Select(l => new SpecialRouteSegmentLinkLegacyDto(
                l.Id, l.SpecialRouteId, l.SegmentId, l.SegmentName, l.MovementType,
                l.DistanceKm, l.TollBoothCount, l.Axles2Cost, l.Axles3Cost,
                l.Axles5Cost, l.Axles6Cost, l.Axles7Cost, l.CashTollCost, l.AgreementTollCost))
            .ToListAsync(ct);

        return Result<SpecialRouteSegmentsDetailSummaryDto>.Success(new SpecialRouteSegmentsDetailSummaryDto(
            routeId,
            items.Sum(i => i.DistanceKm),
            items.Sum(i => i.TollBoothCount),
            items.Sum(i => i.Axles2Cost),
            items.Sum(i => i.Axles3Cost),
            items.Sum(i => i.Axles5Cost),
            items.Sum(i => i.Axles6Cost),
            items.Sum(i => i.Axles7Cost),
            items.Sum(i => i.CashTollCost),
            items.Sum(i => i.AgreementTollCost),
            items));
    }

    public async Task<Result<IReadOnlyList<SpecialRouteExtraDieselFamilyLegacyDto>>> CalculateExtraDieselByFamilyLegacyAsync(
        int companyId,
        int routeId,
        decimal extraDieselKm,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SpecialRouteExtraDieselFamilyLegacyDto>>.Failure("Empresa requerida.");

        if (extraDieselKm < 0m)
            return Result<IReadOnlyList<SpecialRouteExtraDieselFamilyLegacyDto>>.Failure("Los kilómetros diesel extra no pueden ser negativos.");

        var route = await _dbContext.SpecialRoutes
            .Include(r => r.FuelBenchmarks)
            .FirstOrDefaultAsync(r => r.Id == routeId && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (route == null)
            return Result<IReadOnlyList<SpecialRouteExtraDieselFamilyLegacyDto>>.Failure("La ruta especial no existe.", "NOT_FOUND");

        var results = new List<SpecialRouteExtraDieselFamilyLegacyDto>();
        foreach (var bm in route.FuelBenchmarks.OrderBy(f => f.VehicleFamily))
        {
            var approvedLiters = bm.StandardKmPerLiter > 0m
                ? decimal.Round(extraDieselKm / bm.StandardKmPerLiter, 2, MidpointRounding.AwayFromZero)
                : 0m;
            bm.ExtraDieselApprovedLiters = approvedLiters;
            bm.UpdatedAtUtc = DateTime.UtcNow;
            results.Add(new SpecialRouteExtraDieselFamilyLegacyDto(
                bm.VehicleFamily, bm.StandardKmPerLiter, extraDieselKm, approvedLiters));
        }

        var ext = await _dbContext.SpecialRouteLegacyExtensions
            .FirstOrDefaultAsync(e => e.SpecialRouteId == routeId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (ext != null)
        {
            ext.ExtraDieselKm = extraDieselKm;
            ext.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<IReadOnlyList<SpecialRouteExtraDieselFamilyLegacyDto>>.Success(results);
    }

    private async Task RecalculateSpecialRouteKilometersAsync(
        int companyId, SpecialRoute route, string actor, CancellationToken ct)
    {
        var activeLinks = await _dbContext.SpecialRouteSegmentLegacyLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.SpecialRouteId == route.Id && !l.IsDeleted)
            .ToListAsync(ct);

        route.TotalKilometers = activeLinks.Sum(l => l.DistanceKm);
        route.EstimatedTollCost = activeLinks.Sum(l => l.CashTollCost);
        route.UpdatedAtUtc = DateTime.UtcNow;
        route.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);
    }

    private static SpecialRouteLegacyDto MapSpecialRouteLegacyDto(SpecialRoute r, SpecialRouteLegacyExtension? ext) => new(
        r.Id,
        r.CompanyId,
        r.BaseOriginId,
        r.BaseOriginName,
        r.RouteCode,
        r.RouteName,
        ext?.IsDefault ?? false,
        ext?.OriginLocalityId ?? 0,
        ext?.OriginLocalityName ?? string.Empty,
        ext?.DestinationLocalityId ?? 0,
        ext?.DestinationLocalityName ?? r.DestinationCity,
        r.TotalKilometers,
        ext?.NormalExpense ?? 0m,
        ext?.FullExpense ?? 0m,
        ext?.IsReturnDefault ?? false,
        ext?.ExtraDieselKm ?? 0m,
        ext?.Notes ?? r.Notes,
        r.IsActive);

    private static string ResolveSpecialRouteActor(string? reqUser, string fallbackUser)
        => !string.IsNullOrWhiteSpace(reqUser)
            ? reqUser.Trim()
            : (!string.IsNullOrWhiteSpace(fallbackUser) ? fallbackUser.Trim() : "SYSTEM");
}
