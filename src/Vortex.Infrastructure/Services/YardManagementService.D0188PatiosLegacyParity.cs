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

public partial class YardManagementService
{
    public async Task<Result<List<YardPatioLegacyDto>>> ListPatiosLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<List<YardPatioLegacyDto>>.Failure("Empresa requerida.");
        }

        var yards = await _context.YardFacilities
            .AsNoTracking()
            .Where(y => y.CompanyId == companyId && !y.IsDeleted)
            .OrderBy(y => y.YardName)
            .ToListAsync(ct);

        var visibilities = await _context.YardFacilityLegacyVisibilities
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted)
            .ToDictionaryAsync(v => v.YardFacilityId, ct);

        var items = yards.Select(y =>
        {
            visibilities.TryGetValue(y.Id, out var vis);
            return MapToPatioLegacyDto(y, vis);
        }).ToList();

        return Result<List<YardPatioLegacyDto>>.Success(items);
    }

    public async Task<Result<YardPatioLegacyDto>> GetPatioByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<YardPatioLegacyDto>.Failure("Empresa requerida.");
        }

        var yard = await _context.YardFacilities
            .AsNoTracking()
            .FirstOrDefaultAsync(y => y.CompanyId == companyId && y.Id == id && !y.IsDeleted, ct);

        if (yard == null)
        {
            return Result<YardPatioLegacyDto>.Failure($"Patio con ID {id} no encontrado.");
        }

        var vis = await _context.YardFacilityLegacyVisibilities
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.YardFacilityId == id && !v.IsDeleted, ct);

        return Result<YardPatioLegacyDto>.Success(MapToPatioLegacyDto(yard, vis));
    }

    public async Task<Result<(string Message, YardPatioLegacyDto Data)>> SavePatioLegacyAsync(
        SaveYardPatioLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<(string, YardPatioLegacyDto)>.Failure("Empresa requerida.");
        }

        if (request.IdBase <= 0)
        {
            return Result<(string, YardPatioLegacyDto)>.Failure("Debe seleccionar una Base!.");
        }

        if (string.IsNullOrWhiteSpace(request.Descripcion))
        {
            return Result<(string, YardPatioLegacyDto)>.Failure("Ingresar una Descripción!.");
        }

        var baseEntity = await _context.OperatingBases
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.Id == request.IdBase && !b.IsDeleted, ct);

        if (baseEntity == null)
        {
            return Result<(string, YardPatioLegacyDto)>.Failure("La Base seleccionada no existe para la empresa.");
        }

        var desc = request.Descripcion.Trim();
        var editingId = request.Id ?? 0;
        var actor = string.IsNullOrWhiteSpace(request.User)
            ? (_tenantContext.CurrentUser ?? "SYSTEM")
            : request.User.Trim();

        YardFacility? yard;
        if (editingId > 0)
        {
            yard = await _context.YardFacilities
                .FirstOrDefaultAsync(y => y.CompanyId == request.CompanyId && y.Id == editingId && !y.IsDeleted, ct);
            if (yard == null)
            {
                return Result<(string, YardPatioLegacyDto)>.Failure($"Patio con ID {editingId} no encontrado.");
            }
            yard.UpdatedBy = actor;
            yard.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            yard = new YardFacility
            {
                CompanyId = request.CompanyId,
                YardCode = $"PAT-{request.IdBase}-{DateTime.UtcNow:yyMMddHHmmssfff}",
                IsActive = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.YardFacilities.Add(yard);
        }

        yard.BaseLocationId = request.IdBase;
        yard.BaseLocationName = baseEntity.Name;
        yard.YardName = desc;
        yard.YardSignatureSha256 = ComputeYardSignature(yard);

        await _context.SaveChangesAsync(ct);

        var vis = await _context.YardFacilityLegacyVisibilities
            .FirstOrDefaultAsync(v => v.YardFacilityId == yard.Id && v.CompanyId == request.CompanyId && !v.IsDeleted, ct);

        if (vis == null)
        {
            vis = new YardFacilityLegacyVisibility
            {
                CompanyId = request.CompanyId,
                YardFacilityId = yard.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.YardFacilityLegacyVisibilities.Add(vis);
        }
        else
        {
            vis.UpdatedBy = actor;
            vis.UpdatedAtUtc = DateTime.UtcNow;
        }

        vis.ShowInHistory = request.MostrarEnHistorial;
        vis.HideInTracking = request.NoMostrarEnSeguimiento;
        vis.ShowInOperatorApp = request.MostrarEnAppOperadores;
        vis.IsGrouping = request.EsAgrupacion;

        await _context.SaveChangesAsync(ct);

        return Result<(string, YardPatioLegacyDto)>.Success(
            ("Patio guardado correctamente", MapToPatioLegacyDto(yard, vis)));
    }

    public async Task<Result<string>> DeletePatioLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.");
        }

        var yard = await _context.YardFacilities
            .FirstOrDefaultAsync(y => y.CompanyId == companyId && y.Id == id && !y.IsDeleted, ct);

        if (yard == null)
        {
            return Result<string>.Failure($"Patio con ID {id} no encontrado.");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        yard.IsDeleted = true;
        yard.IsActive = false;
        yard.DeletedAtUtc = DateTime.UtcNow;
        yard.DeletedBy = actor;

        var vis = await _context.YardFacilityLegacyVisibilities
            .FirstOrDefaultAsync(v => v.YardFacilityId == yard.Id && v.CompanyId == companyId && !v.IsDeleted, ct);
        if (vis != null)
        {
            vis.IsDeleted = true;
            vis.DeletedAtUtc = DateTime.UtcNow;
            vis.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Patio eliminado correctamente");
    }

    private static YardPatioLegacyDto MapToPatioLegacyDto(
        YardFacility yard,
        YardFacilityLegacyVisibility? vis) => new(
        yard.Id,
        yard.CompanyId,
        yard.BaseLocationId,
        yard.BaseLocationName,
        yard.YardCode,
        yard.YardName,
        vis?.ShowInHistory ?? false,
        vis?.HideInTracking ?? false,
        vis?.ShowInOperatorApp ?? true,
        vis?.IsGrouping ?? false,
        yard.IsActive ? "ACTIVO" : "BAJA",
        yard.CreatedAtUtc,
        yard.UpdatedAtUtc);
}
