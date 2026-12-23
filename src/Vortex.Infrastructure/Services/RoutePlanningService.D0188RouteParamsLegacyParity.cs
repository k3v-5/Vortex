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
    public async Task<Result<List<CompanyRouteParameterLegacyDto>>> ListCompanyRouteParametersLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<List<CompanyRouteParameterLegacyDto>>.Failure("Empresa requerida.");
        }

        var items = await _context.CompanyRouteParameterRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .OrderBy(r => r.Description)
            .Select(r => MapToRouteParameterLegacyDto(r))
            .ToListAsync(ct);

        return Result<List<CompanyRouteParameterLegacyDto>>.Success(items);
    }

    public async Task<Result<CompanyRouteParameterLegacyDto>> GetCompanyRouteParameterByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<CompanyRouteParameterLegacyDto>.Failure("Empresa requerida.");
        }

        var entity = await _context.CompanyRouteParameterRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == id && !r.IsDeleted, ct);

        if (entity == null)
        {
            return Result<CompanyRouteParameterLegacyDto>.Failure("Parámetro de ruta no encontrado.");
        }

        return Result<CompanyRouteParameterLegacyDto>.Success(MapToRouteParameterLegacyDto(entity));
    }

    public async Task<Result<(string Message, CompanyRouteParameterLegacyDto Data)>> SaveCompanyRouteParameterLegacyAsync(
        SaveCompanyRouteParameterLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<(string, CompanyRouteParameterLegacyDto)>.Failure("Empresa requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Descripcion) ||
            string.IsNullOrWhiteSpace(request.TipoRuta) ||
            string.IsNullOrWhiteSpace(request.TipoActivo))
        {
            return Result<(string, CompanyRouteParameterLegacyDto)>.Failure(
                "Descripción, Tipo de Ruta y Tipo de Activo son obligatorios.");
        }

        var desc = request.Descripcion.Trim();
        var routeType = request.TipoRuta.Trim();
        var assetType = request.TipoActivo.Trim();
        var editingId = request.Id ?? 0;

        var duplicateExists = await _context.CompanyRouteParameterRecords
            .AnyAsync(r => r.CompanyId == request.CompanyId
                        && !r.IsDeleted
                        && r.Id != editingId
                        && r.Description.ToLower() == desc.ToLower()
                        && r.RouteType.ToLower() == routeType.ToLower()
                        && r.AssetType.ToLower() == assetType.ToLower(), ct);

        if (duplicateExists)
        {
            return Result<(string, CompanyRouteParameterLegacyDto)>.Failure(
                "El parámetro que intenta guardar ya existe.");
        }

        var actor = string.IsNullOrWhiteSpace(request.User)
            ? (_tenantContext.CurrentUser ?? "SYSTEM")
            : request.User.Trim();

        CompanyRouteParameterRecord? entity;
        if (editingId > 0)
        {
            entity = await _context.CompanyRouteParameterRecords
                .FirstOrDefaultAsync(r => r.Id == editingId && r.CompanyId == request.CompanyId && !r.IsDeleted, ct);
            if (entity == null)
            {
                return Result<(string, CompanyRouteParameterLegacyDto)>.Failure(
                    $"Parámetro de ruta {editingId} no encontrado.");
            }
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            entity = new CompanyRouteParameterRecord
            {
                CompanyId = request.CompanyId,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.CompanyRouteParameterRecords.Add(entity);
        }

        entity.Description = desc;
        entity.RouteType = routeType;
        entity.AssetType = assetType;
        entity.IsHazardousMaterial = request.EsMaterialPeligroso;
        entity.SctConfigurationCode = request.ConfiguracionSct?.Trim() ?? string.Empty;
        entity.SatProductServiceCode = request.ClaveProductoServicio?.Trim() ?? string.Empty;
        entity.FuelEfficiencyKmPerLiter = request.RendimientoKmPorLitro;
        entity.IsRefrigerated = request.EsRefrigerado;

        await _context.SaveChangesAsync(ct);

        return Result<(string, CompanyRouteParameterLegacyDto)>.Success(
            ("Se guardó el parámetro correctamente.", MapToRouteParameterLegacyDto(entity)));
    }

    public async Task<Result<string>> DeleteCompanyRouteParameterLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.");
        }

        var entity = await _context.CompanyRouteParameterRecords
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("Parámetro de ruta no encontrado.");
        }

        entity.IsDeleted = true;
        entity.Status = "BAJA";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se eliminó el parámetro correctamente.");
    }

    private static CompanyRouteParameterLegacyDto MapToRouteParameterLegacyDto(CompanyRouteParameterRecord e) => new(
        e.Id,
        e.CompanyId,
        e.Description,
        e.RouteType,
        e.AssetType,
        e.IsHazardousMaterial,
        e.SctConfigurationCode,
        e.SatProductServiceCode,
        e.FuelEfficiencyKmPerLiter,
        e.IsRefrigerated,
        e.Status,
        e.CreatedAtUtc,
        e.UpdatedAtUtc);
}
