using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RouteOperationService
{
    private int ResolveLegacyCompanyId(int? companyId) =>
        companyId.HasValue && companyId.Value > 0
            ? companyId.Value
            : (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

    public async Task<Result<IReadOnlyList<GeoPointGeofenceLegacyDto>>> GetGeofencesByCompanyLegacyAsync(
        int? companyId,
        int? clientId,
        int? routeId,
        string? filter,
        CancellationToken ct = default)
    {
        var cid = ResolveLegacyCompanyId(companyId);

        var geoQuery = _context.GeoPointGeofences
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(g => g.Vertices)
            .Where(g => g.CompanyId == cid && !g.IsDeleted);

        if (clientId.HasValue && clientId.Value > 0)
            geoQuery = geoQuery.Where(g => g.ClientId == clientId.Value);

        if (routeId.HasValue && routeId.Value > 0)
            geoQuery = geoQuery.Where(g => g.RouteId == routeId.Value);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            geoQuery = geoQuery.Where(g => g.Name.ToLower().Contains(term) || g.GeofenceCode.ToLower().Contains(term));
        }

        var geoItems = await geoQuery
            .OrderByDescending(g => g.Id)
            .ToListAsync(ct);

        var results = geoItems.Select(MapGeoPointDto).ToList();

        if (!clientId.HasValue || clientId.Value <= 0)
        {
            var routeQuery = _context.RouteGeofences
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(r => r.CompanyId == cid && !r.IsDeleted);

            if (routeId.HasValue && routeId.Value > 0)
                routeQuery = routeQuery.Where(r => r.RouteId == routeId.Value);

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var term = filter.Trim().ToLowerInvariant();
                routeQuery = routeQuery.Where(r => r.Name.ToLower().Contains(term) || r.GeofenceCode.ToLower().Contains(term));
            }

            var routeItems = await routeQuery.OrderByDescending(r => r.Id).ToListAsync(ct);
            results.AddRange(routeItems.Select(r => new GeoPointGeofenceLegacyDto(
                r.Id,
                r.CompanyId,
                0,
                r.RouteId,
                r.GeofenceCode,
                r.Name,
                string.IsNullOrWhiteSpace(r.GeofenceType) ? "CIRCLE" : r.GeofenceType.ToUpperInvariant(),
                r.CenterLatitude,
                r.CenterLongitude,
                r.RadiusMeters,
                r.IsActive ? "ACTIVO" : "INACTIVO",
                r.IsActive,
                "RouteGeofence",
                ParseVerticesFromGeoJson(r.PolygonCoordinatesGeoJson),
                r.CreatedAtUtc)));
        }

        return Result<IReadOnlyList<GeoPointGeofenceLegacyDto>>.Success(results);
    }

    public async Task<Result<GeoPointGeofenceLegacyDto>> GetGeoPointLegacyByIdAsync(
        int id,
        int? companyId,
        CancellationToken ct = default)
    {
        var cid = ResolveLegacyCompanyId(companyId);
        var entity = await _context.GeoPointGeofences
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(g => g.Vertices)
            .FirstOrDefaultAsync(g => g.Id == id && g.CompanyId == cid && !g.IsDeleted, ct);

        if (entity is null)
            return Result<GeoPointGeofenceLegacyDto>.Failure("Geocerca no encontrada.");

        return Result<GeoPointGeofenceLegacyDto>.Success(MapGeoPointDto(entity));
    }

    public async Task<Result<GeoPointGeofenceLegacyDto>> SaveGeoPointLegacyAsync(
        SaveGeoPointLegacyRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<GeoPointGeofenceLegacyDto>.Failure("El nombre de la geocerca es requerido.");
        if (request.CenterLatitude < -90 || request.CenterLatitude > 90)
            return Result<GeoPointGeofenceLegacyDto>.Failure("La latitud debe estar entre -90 y 90.");
        if (request.CenterLongitude < -180 || request.CenterLongitude > 180)
            return Result<GeoPointGeofenceLegacyDto>.Failure("La longitud debe estar entre -180 y 180.");
        if (request.RadiusMeters <= 0)
            return Result<GeoPointGeofenceLegacyDto>.Failure("El radio en metros debe ser mayor a cero.");

        var cid = ResolveLegacyCompanyId(request.CompanyId);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var status = NormalizeGeoStatus(request.Status);
        var now = DateTime.UtcNow;

        GeoPointGeofenceLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.GeoPointGeofences
                .IgnoreQueryFilters()
                .Include(g => g.Vertices)
                .FirstOrDefaultAsync(g => g.Id == request.Id.Value && g.CompanyId == cid && !g.IsDeleted, ct);
        }

        if (entity is null)
        {
            entity = new GeoPointGeofenceLegacyRecord
            {
                CompanyId = cid,
                ClientId = request.ClientId,
                RouteId = request.RouteId,
                GeofenceCode = string.IsNullOrWhiteSpace(request.GeofenceCode)
                    ? $"GEO-{cid}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 100000}"
                    : request.GeofenceCode.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                GeoType = "CIRCLE",
                CenterLatitude = request.CenterLatitude,
                CenterLongitude = request.CenterLongitude,
                RadiusMeters = request.RadiusMeters,
                Status = status,
                IsActive = status == "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.GeoPointGeofences.Add(entity);
        }
        else
        {
            entity.ClientId = request.ClientId;
            entity.RouteId = request.RouteId;
            if (!string.IsNullOrWhiteSpace(request.GeofenceCode))
                entity.GeofenceCode = request.GeofenceCode.Trim().ToUpperInvariant();
            entity.Name = request.Name.Trim();
            entity.GeoType = "CIRCLE";
            entity.CenterLatitude = request.CenterLatitude;
            entity.CenterLongitude = request.CenterLongitude;
            entity.RadiusMeters = request.RadiusMeters;
            entity.Status = status;
            entity.IsActive = status == "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<GeoPointGeofenceLegacyDto>.Success(MapGeoPointDto(entity));
    }

    public async Task<Result<GeoPointGeofenceLegacyDto>> SaveGeofencePolygonLegacyAsync(
        SaveGeofencePolygonLegacyRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<GeoPointGeofenceLegacyDto>.Failure("El nombre de la geocerca es requerido.");
        if (request.Vertices is null || request.Vertices.Count < 3)
            return Result<GeoPointGeofenceLegacyDto>.Failure("El polígono requiere al menos 3 vértices.");

        foreach (var v in request.Vertices)
        {
            if (v.Latitude < -90 || v.Latitude > 90 || v.Longitude < -180 || v.Longitude > 180)
                return Result<GeoPointGeofenceLegacyDto>.Failure("Todos los vértices deben tener coordenadas geográficas válidas.");
        }

        var cid = ResolveLegacyCompanyId(request.CompanyId);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var status = NormalizeGeoStatus(request.Status);
        var now = DateTime.UtcNow;
        var avgLat = request.Vertices.Average(v => v.Latitude);
        var avgLng = request.Vertices.Average(v => v.Longitude);

        GeoPointGeofenceLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.GeoPointGeofences
                .IgnoreQueryFilters()
                .Include(g => g.Vertices)
                .FirstOrDefaultAsync(g => g.Id == request.Id.Value && g.CompanyId == cid && !g.IsDeleted, ct);
        }

        if (entity is null)
        {
            entity = new GeoPointGeofenceLegacyRecord
            {
                CompanyId = cid,
                ClientId = request.ClientId,
                RouteId = request.RouteId,
                GeofenceCode = string.IsNullOrWhiteSpace(request.GeofenceCode)
                    ? $"POLY-{cid}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 100000}"
                    : request.GeofenceCode.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                GeoType = "POLYGON",
                CenterLatitude = avgLat,
                CenterLongitude = avgLng,
                RadiusMeters = 0,
                Status = status,
                IsActive = status == "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.GeoPointGeofences.Add(entity);
            await _context.SaveChangesAsync(ct);
        }
        else
        {
            foreach (var existingVertex in entity.Vertices.Where(v => !v.IsDeleted))
            {
                existingVertex.IsDeleted = true;
                existingVertex.DeletedAtUtc = now;
                existingVertex.DeletedBy = actor;
            }

            entity.ClientId = request.ClientId;
            entity.RouteId = request.RouteId;
            entity.Name = request.Name.Trim();
            entity.GeoType = "POLYGON";
            entity.CenterLatitude = avgLat;
            entity.CenterLongitude = avgLng;
            entity.Status = status;
            entity.IsActive = status == "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        var ordered = request.Vertices.Select((v, index) => new GeoPointGeofenceVertexItem
        {
            CompanyId = cid,
            GeoPointGeofenceId = entity.Id,
            VertexOrder = v.VertexOrder > 0 ? v.VertexOrder : index + 1,
            Latitude = v.Latitude,
            Longitude = v.Longitude,
            CreatedAtUtc = now,
            CreatedBy = actor
        }).ToList();

        _context.GeoPointGeofenceVertices.AddRange(ordered);
        await _context.SaveChangesAsync(ct);

        await _context.Entry(entity).Collection(e => e.Vertices).LoadAsync(ct);
        return Result<GeoPointGeofenceLegacyDto>.Success(MapGeoPointDto(entity));
    }

    public async Task<Result<DeleteGeofenceVerticesResultDto>> DeleteGeofenceVerticesLegacyAsync(
        int id,
        int? companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = ResolveLegacyCompanyId(companyId);
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var entity = await _context.GeoPointGeofences
            .IgnoreQueryFilters()
            .Include(g => g.Vertices)
            .FirstOrDefaultAsync(g => g.Id == id && g.CompanyId == cid && !g.IsDeleted, ct);

        if (entity is null)
            return Result<DeleteGeofenceVerticesResultDto>.Failure("Geocerca no encontrada.");

        var activeVertices = entity.Vertices.Where(v => !v.IsDeleted).ToList();
        var now = DateTime.UtcNow;
        foreach (var v in activeVertices)
        {
            v.IsDeleted = true;
            v.DeletedAtUtc = now;
            v.DeletedBy = actor;
        }

        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<DeleteGeofenceVerticesResultDto>.Success(
            new DeleteGeofenceVerticesResultDto(id, activeVertices.Count, "Vértices eliminados correctamente."));
    }

    private static string NormalizeGeoStatus(string? status)
    {
        var normalized = (status ?? "ACTIVO").Trim().ToUpperInvariant();
        return normalized == "INACTIVO" ? "INACTIVO" : "ACTIVO";
    }

    private static GeoPointGeofenceLegacyDto MapGeoPointDto(GeoPointGeofenceLegacyRecord entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.ClientId,
            entity.RouteId,
            entity.GeofenceCode,
            entity.Name,
            entity.GeoType,
            entity.CenterLatitude,
            entity.CenterLongitude,
            entity.RadiusMeters,
            entity.Status,
            entity.IsActive,
            "GeoPoint",
            entity.Vertices
                .Where(v => !v.IsDeleted)
                .OrderBy(v => v.VertexOrder)
                .Select(v => new GeoPointGeofenceVertexDto(v.VertexOrder, v.Latitude, v.Longitude))
                .ToList(),
            entity.CreatedAtUtc);

    private IReadOnlyList<GeoPointGeofenceVertexDto> ParseVerticesFromGeoJson(string geoJson)
    {
        if (string.IsNullOrWhiteSpace(geoJson) || (!geoJson.TrimStart().StartsWith('[') && !geoJson.TrimStart().StartsWith('{')))
            return Array.Empty<GeoPointGeofenceVertexDto>();

        try
        {
            using var doc = JsonDocument.Parse(geoJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
                return Array.Empty<GeoPointGeofenceVertexDto>();

            var list = new List<GeoPointGeofenceVertexDto>();
            var order = 1;
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Object
                    && item.TryGetProperty("lat", out var latEl)
                    && item.TryGetProperty("lng", out var lngEl)
                    && latEl.TryGetDouble(out var lat)
                    && lngEl.TryGetDouble(out var lng))
                {
                    list.Add(new GeoPointGeofenceVertexDto(order++, lat, lng));
                }
            }
            return list;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "GeoJSON de vértices de geocerca inválido.");
            return Array.Empty<GeoPointGeofenceVertexDto>();
        }
    }
}
