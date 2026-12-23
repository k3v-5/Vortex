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
    public async Task<Result<IReadOnlyList<SpecialRouteBaseOptionLegacyDto>>> ListMasterRouteBasesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SpecialRouteBaseOptionLegacyDto>>.Failure("Empresa requerida.");

        var bases = await _context.OperatingBases
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status == "ACTIVO")
            .OrderBy(b => b.Name)
            .Select(b => new SpecialRouteBaseOptionLegacyDto(b.Id, b.Code, b.Name))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SpecialRouteBaseOptionLegacyDto>>.Success(bases);
    }

    public async Task<Result<MasterRouteLegacyDto>> GetMasterRouteLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MasterRouteLegacyDto>.Failure("Empresa requerida.");

        var route = await _context.MasterRoutes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (route == null)
            return Result<MasterRouteLegacyDto>.Failure("Ruta no encontrada.", "NOT_FOUND");

        var ext = await _context.MasterRouteLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.MasterRouteId == route.Id && e.CompanyId == companyId && !e.IsDeleted, ct);

        return Result<MasterRouteLegacyDto>.Success(MapMasterRouteLegacyDto(route, ext));
    }

    public async Task<Result<MasterRouteSaveLegacyResultDto>> SaveMasterRouteLegacyAsync(
        int companyId,
        SaveMasterRouteLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MasterRouteSaveLegacyResultDto>.Failure("Empresa requerida.");

        if (request.OriginLocationId <= 0 || request.DestinationLocationId <= 0)
            return Result<MasterRouteSaveLegacyResultDto>.Failure("Localidad origen y destino son obligatorias.");

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        var originName = string.IsNullOrWhiteSpace(request.OriginLocationName)
            ? $"LOC-{request.OriginLocationId}"
            : request.OriginLocationName.Trim();
        var destName = string.IsNullOrWhiteSpace(request.DestinationLocationName)
            ? $"LOC-{request.DestinationLocationId}"
            : request.DestinationLocationName.Trim();
        var baseName = request.BaseId > 0
            ? await _context.OperatingBases
                .AsNoTracking()
                .Where(b => b.Id == request.BaseId && b.CompanyId == companyId && !b.IsDeleted)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(ct) ?? $"BASE-{request.BaseId}"
            : string.Empty;

        MasterRoute? route;
        MasterRouteLegacyExtension? ext;

        if (request.Id > 0)
        {
            route = await _context.MasterRoutes
                .FirstOrDefaultAsync(r => r.Id == request.Id && r.CompanyId == companyId && !r.IsDeleted, ct);

            if (route == null)
                return Result<MasterRouteSaveLegacyResultDto>.Failure("Ruta no encontrada.", "NOT_FOUND");

            ext = await _context.MasterRouteLegacyExtensions
                .FirstOrDefaultAsync(e => e.MasterRouteId == route.Id && e.CompanyId == companyId && !e.IsDeleted, ct);
        }
        else
        {
            route = new MasterRoute
            {
                CompanyId = companyId,
                RouteCode = $"RUT-{companyId}-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.MasterRoutes.Add(route);
            ext = null;
        }

        route.RouteName = $"{originName} - {destName}";
        route.OriginLocationId = request.OriginLocationId;
        route.OriginLocationName = originName;
        route.DestinationLocationId = request.DestinationLocationId;
        route.DestinationLocationName = destName;
        route.TotalDistanceKm = request.Kilometros < 0m ? 0m : request.Kilometros;
        route.Comments = request.Nota?.Trim() ?? string.Empty;
        route.UpdatedAtUtc = DateTime.UtcNow;
        route.UpdatedBy = actor;
        route.AuditSignatureSha256 = ComputeRouteSignature(route);
        await _context.SaveChangesAsync(ct);

        if (ext == null)
        {
            ext = new MasterRouteLegacyExtension
            {
                CompanyId = companyId,
                MasterRouteId = route.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.MasterRouteLegacyExtensions.Add(ext);
        }

        ext.BaseId = request.BaseId;
        ext.BaseName = baseName;
        ext.IsDefault = request.Predeterminada;
        ext.NormalExpense = request.GastoNormal;
        ext.FullExpense = request.GastoFull;
        ext.IsReturnDefault = request.RetornoDefault;
        ext.RouteVersion = string.Equals(request.RouteVersion, "V2", StringComparison.OrdinalIgnoreCase) ? "V2" : "V1";
        ext.LegacyNote = request.Nota?.Trim() ?? string.Empty;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<MasterRouteSaveLegacyResultDto>.Success(
            new MasterRouteSaveLegacyResultDto(route.Id, "Guardado Correctamente", MapMasterRouteLegacyDto(route, ext)));
    }

    public async Task<Result<string>> DeleteMasterRouteLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var route = await _context.MasterRoutes
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (route == null)
            return Result<string>.Failure("Ruta no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        route.IsDeleted = true;
        route.DeletedAtUtc = now;
        route.DeletedBy = actor;

        var ext = await _context.MasterRouteLegacyExtensions
            .FirstOrDefaultAsync(e => e.MasterRouteId == id && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<string>> AddMasterRouteSegmentLegacyAsync(
        int companyId,
        AddMasterRouteSegmentLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        if (request.RouteId <= 0 || request.SegmentId <= 0)
            return Result<string>.Failure("Ruta y tramo son obligatorios.");

        var route = await _context.MasterRoutes
            .FirstOrDefaultAsync(r => r.Id == request.RouteId && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (route == null)
            return Result<string>.Failure("Ruta no encontrada.", "NOT_FOUND");

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        var nextOrder = request.SequenceOrder > 0
            ? request.SequenceOrder
            : (await _context.MasterRouteSegmentLegacyLinks
                .Where(l => l.CompanyId == companyId && l.MasterRouteId == route.Id && !l.IsDeleted)
                .Select(l => (int?)l.SequenceOrder)
                .MaxAsync(ct) ?? 0) + 1;

        var link = new MasterRouteSegmentLegacyLink
        {
            CompanyId = companyId,
            MasterRouteId = route.Id,
            SegmentId = request.SegmentId,
            SegmentName = string.IsNullOrWhiteSpace(request.SegmentName) ? $"TRAMO-{request.SegmentId}" : request.SegmentName.Trim(),
            MovementType = string.IsNullOrWhiteSpace(request.Tipo) ? "CARGADO" : request.Tipo.Trim().ToUpperInvariant(),
            SequenceOrder = nextOrder,
            DistanceKm = request.DistanceKm < 0m ? 0m : request.DistanceKm,
            TollBoothCount = request.TollBoothCount < 0 ? 0 : request.TollBoothCount,
            TollCostSingle = request.TollCostSingle,
            TollCostFull = request.TollCostFull,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _context.MasterRouteSegmentLegacyLinks.Add(link);
        await _context.SaveChangesAsync(ct);
        await RecalculateMasterRouteKilometersAsync(companyId, route, actor, ct);
        return Result<string>.Success("Guardado Correctamente");
    }

    public async Task<Result<string>> DeleteMasterRouteSegmentLegacyAsync(
        int companyId,
        int routeId,
        int segmentLinkId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var link = await _context.MasterRouteSegmentLegacyLinks
            .FirstOrDefaultAsync(l => l.Id == segmentLinkId && l.MasterRouteId == routeId && l.CompanyId == companyId && !l.IsDeleted, ct);

        if (link == null)
            return Result<string>.Failure("Tramo de ruta no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        link.IsDeleted = true;
        link.DeletedAtUtc = DateTime.UtcNow;
        link.DeletedBy = actor;
        await _context.SaveChangesAsync(ct);

        var route = await _context.MasterRoutes
            .FirstOrDefaultAsync(r => r.Id == routeId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (route != null)
            await RecalculateMasterRouteKilometersAsync(companyId, route, actor, ct);

        return Result<string>.Success("El Detalle fue Eliminado!.");
    }

    public async Task<Result<MasterRouteSegmentsDetailSummaryDto>> GetMasterRouteSegmentsDetailLegacyAsync(
        int companyId,
        int routeId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MasterRouteSegmentsDetailSummaryDto>.Failure("Empresa requerida.");

        var segments = await _context.MasterRouteSegmentLegacyLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.MasterRouteId == routeId && !l.IsDeleted)
            .OrderBy(l => l.SequenceOrder)
            .ThenBy(l => l.Id)
            .Select(l => new MasterRouteSegmentDetailLegacyDto(
                l.Id, l.MasterRouteId, l.SegmentId, l.SegmentName, l.MovementType,
                l.SequenceOrder, l.DistanceKm, l.TollBoothCount, l.TollCostSingle, l.TollCostFull))
            .ToListAsync(ct);

        return Result<MasterRouteSegmentsDetailSummaryDto>.Success(new MasterRouteSegmentsDetailSummaryDto(
            routeId,
            segments.Sum(s => s.DistanceKm),
            segments.Sum(s => s.TollBoothCount),
            segments.Sum(s => s.TollCostSingle),
            segments.Sum(s => s.TollCostFull),
            segments));
    }

    public async Task<Result<AuthorizeMasterRouteLegacyResultDto>> AuthorizeMasterRouteLegacyAsync(
        int companyId,
        int routeId,
        int autorizado,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AuthorizeMasterRouteLegacyResultDto>.Failure("Empresa requerida.");

        if (autorizado != 1 && autorizado != -1)
            return Result<AuthorizeMasterRouteLegacyResultDto>.Failure("El parámetro Autorizado debe ser 1 o -1.");

        var route = await _context.MasterRoutes
            .FirstOrDefaultAsync(r => r.Id == routeId && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (route == null)
            return Result<AuthorizeMasterRouteLegacyResultDto>.Failure("Ruta no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var isApproved = autorizado == 1;
        if (isApproved)
        {
            route.ApprovedByUser = actor;
            route.ApprovalDateUtc = DateTime.UtcNow;
        }
        else
        {
            route.ApprovedByUser = string.Empty;
            route.ApprovalDateUtc = null;
        }

        route.UpdatedAtUtc = DateTime.UtcNow;
        route.UpdatedBy = actor;
        route.AuditSignatureSha256 = ComputeRouteSignature(route);
        await _context.SaveChangesAsync(ct);

        var ext = await _context.MasterRouteLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.MasterRouteId == route.Id && e.CompanyId == companyId && !e.IsDeleted, ct);

        var message = isApproved
            ? $"La Ruta <b>{route.Id}<b> fue Autorizada!."
            : $"La Ruta <b>{route.Id}<b> ha quedado pendiente de autorización.";

        return Result<AuthorizeMasterRouteLegacyResultDto>.Success(new AuthorizeMasterRouteLegacyResultDto(
            route.Id,
            isApproved,
            route.ApprovedByUser,
            route.ApprovalDateUtc,
            message,
            MapMasterRouteLegacyDto(route, ext)));
    }

    private async Task RecalculateMasterRouteKilometersAsync(
        int companyId, MasterRoute route, string actor, CancellationToken ct)
    {
        var activeSegments = await _context.MasterRouteSegmentLegacyLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.MasterRouteId == route.Id && !l.IsDeleted)
            .ToListAsync(ct);

        route.TotalDistanceKm = activeSegments.Sum(s => s.DistanceKm);
        route.TollBoothsCount = activeSegments.Sum(s => s.TollBoothCount);
        route.EstimatedTollCostSingle = activeSegments.Sum(s => s.TollCostSingle);
        route.EstimatedTollCostFull = activeSegments.Sum(s => s.TollCostFull);
        route.UpdatedAtUtc = DateTime.UtcNow;
        route.UpdatedBy = actor;
        route.AuditSignatureSha256 = ComputeRouteSignature(route);
        await _context.SaveChangesAsync(ct);
    }

    private static MasterRouteLegacyDto MapMasterRouteLegacyDto(MasterRoute r, MasterRouteLegacyExtension? ext)
    {
        var isApproved = !string.IsNullOrWhiteSpace(r.ApprovedByUser) && r.ApprovalDateUtc.HasValue;
        return new MasterRouteLegacyDto(
            r.Id,
            r.CompanyId,
            ext?.BaseId ?? 0,
            ext?.BaseName ?? string.Empty,
            r.RouteCode,
            r.RouteName,
            ext?.IsDefault ?? false,
            r.ApprovedByUser,
            r.ApprovalDateUtc,
            !isApproved,
            isApproved,
            r.OriginLocationId,
            r.OriginLocationName,
            r.DestinationLocationId,
            r.DestinationLocationName,
            r.TotalDistanceKm,
            ext?.NormalExpense ?? 0m,
            ext?.FullExpense ?? 0m,
            ext?.IsReturnDefault ?? false,
            ext?.LegacyNote ?? r.Comments,
            ext?.RouteVersion ?? "V1",
            r.IsActive);
    }
}
