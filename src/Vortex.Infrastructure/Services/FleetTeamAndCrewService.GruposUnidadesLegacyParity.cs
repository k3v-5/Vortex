using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetTeamAndCrewService
{
    public async Task<Result<FleetUnitGroupLegacyDto>> GetUnitGroupLegacyByIdAsync(
        int id,
        int? companyId = null,
        CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var entity = await _dbContext.FleetUnitGroups
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id && g.CompanyId == cid && !g.IsDeleted, ct);

        if (entity is null)
            return Result<FleetUnitGroupLegacyDto>.Failure("Grupo de unidades no encontrado.");

        return Result<FleetUnitGroupLegacyDto>.Success(MapUnitGroupLegacyDto(entity, string.Empty));
    }

    public async Task<Result<FleetUnitGroupLegacyDto>> SaveUnitGroupLegacyAsync(
        SaveFleetUnitGroupLegacyRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<FleetUnitGroupLegacyDto>.Failure("El nombre del grupo de unidades es requerido.");

        var status = (request.Status ?? string.Empty).Trim().ToUpperInvariant();
        if (status != "ACTIVO" && status != "INACTIVO")
            return Result<FleetUnitGroupLegacyDto>.Failure("El estatus debe ser ACTIVO o INACTIVO.");

        var cid = ResolveCompanyId(request.CompanyId);
        var trimmedName = request.Name.Trim();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        var duplicate = await _dbContext.FleetUnitGroups
            .IgnoreQueryFilters()
            .AnyAsync(
                g => g.CompanyId == cid
                    && !g.IsDeleted
                    && g.Name.ToUpper() == trimmedName.ToUpper()
                    && (!request.Id.HasValue || request.Id.Value <= 0 || g.Id != request.Id.Value),
                ct);

        if (duplicate)
            return Result<FleetUnitGroupLegacyDto>.Failure("El grupo de unidades ya existe.");

        FleetUnitGroup? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.FleetUnitGroups
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(g => g.Id == request.Id.Value && g.CompanyId == cid && !g.IsDeleted, ct);
        }

        if (entity is null)
        {
            var code = string.IsNullOrWhiteSpace(request.GroupCode)
                ? $"GU-{cid}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 100000}"
                : request.GroupCode.Trim().ToUpperInvariant();

            entity = new FleetUnitGroup
            {
                CompanyId = cid,
                GroupCode = code,
                Name = trimmedName,
                Description = request.Description?.Trim() ?? string.Empty,
                OperatingBase = request.OperatingBase?.Trim() ?? string.Empty,
                DedicatedClient = request.DedicatedClient?.Trim() ?? string.Empty,
                TotalUnits = request.TotalUnits < 0 ? 0 : request.TotalUnits,
                IsActive = status == "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.FleetUnitGroups.Add(entity);
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(request.GroupCode))
                entity.GroupCode = request.GroupCode.Trim().ToUpperInvariant();

            entity.Name = trimmedName;
            entity.Description = request.Description?.Trim() ?? string.Empty;
            entity.OperatingBase = request.OperatingBase?.Trim() ?? string.Empty;
            entity.DedicatedClient = request.DedicatedClient?.Trim() ?? string.Empty;
            entity.TotalUnits = request.TotalUnits < 0 ? 0 : request.TotalUnits;
            entity.IsActive = status == "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<FleetUnitGroupLegacyDto>.Success(MapUnitGroupLegacyDto(entity, "Grupo de unidades guardado correctamente."));
    }

    public async Task<Result<string>> DeleteUnitGroupLegacyAsync(
        int id,
        int? companyId = null,
        string? user = null,
        CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var entity = await _dbContext.FleetUnitGroups
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(g => g.Id == id && g.CompanyId == cid && !g.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Grupo de unidades no encontrado.");

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Grupo de unidades eliminado correctamente.");
    }

    private static FleetUnitGroupLegacyDto MapUnitGroupLegacyDto(FleetUnitGroup entity, string message) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.GroupCode,
            entity.Name,
            entity.Description,
            entity.OperatingBase,
            entity.DedicatedClient,
            entity.TotalUnits,
            entity.IsActive ? "ACTIVO" : "INACTIVO",
            entity.IsActive,
            message);
}
