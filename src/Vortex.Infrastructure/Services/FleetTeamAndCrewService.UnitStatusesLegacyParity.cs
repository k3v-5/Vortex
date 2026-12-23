using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetTeamAndCrewService
{
    public async Task<Result<LegacyUnitStatusDto>> SaveLegacyUnitStatusAsync(LegacyUnitStatusSaveRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<LegacyUnitStatusDto>.Failure("El identificador de empresa es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return Result<LegacyUnitStatusDto>.Failure("Favor de capturar la Descripción");
        }

        FleetUnitOperationalStatus? entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.FleetUnitOperationalStatuses
                .FirstOrDefaultAsync(s => s.Id == request.Id.Value && s.CompanyId == request.CompanyId && !s.IsDeleted, ct);

            if (entity == null)
            {
                return Result<LegacyUnitStatusDto>.Failure($"No se encontró el estatus de unidad con ID {request.Id.Value}.");
            }

            entity.Name = request.Description.Trim();
            entity.Description = request.Description.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "LEGACY_USER" : request.User.Trim();
        }
        else
        {
            entity = new FleetUnitOperationalStatus
            {
                CompanyId = request.CompanyId,
                StatusCode = request.Description.Trim().ToUpperInvariant().Replace(" ", "_"),
                Name = request.Description.Trim(),
                Description = request.Description.Trim(),
                ColorHex = "#10B981",
                AllowsDispatch = true,
                RequiresReason = false,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "LEGACY_USER" : request.User.Trim()
            };
            _dbContext.FleetUnitOperationalStatuses.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyUnitStatusDto>.Success(new LegacyUnitStatusDto(
            entity.Id,
            entity.CompanyId,
            entity.StatusCode,
            entity.Description,
            entity.IsActive,
            "Registro Guardado."
        ));
    }

    public async Task<Result<string>> DeleteLegacyUnitStatusAsync(int id, int? companyId = null, string? user = null, CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return Result<string>.Failure("Favor de seleccionar un registro.");
        }

        var cid = ResolveCompanyId(companyId);
        var entity = await _dbContext.FleetUnitOperationalStatuses
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == cid && !s.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("Ocurrió un error al eliminar el registro. Favor de contactar a soporte.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "LEGACY_USER" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro Eliminado.");
    }

    public async Task<Result<LegacyUnitStatusDto>> GetLegacyUnitStatusByIdAsync(int id, int? companyId = null, CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var entity = await _dbContext.FleetUnitOperationalStatuses
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == cid && !s.IsDeleted, ct);

        if (entity == null)
        {
            return Result<LegacyUnitStatusDto>.Failure($"No se encontró el estatus de unidad con ID {id}.");
        }

        return Result<LegacyUnitStatusDto>.Success(new LegacyUnitStatusDto(
            entity.Id,
            entity.CompanyId,
            entity.StatusCode,
            entity.Description,
            entity.IsActive,
            "Consulta exitosa."
        ));
    }
}
