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

public partial class FleetPreventiveMaintenanceService
{
    public async Task<Result<IReadOnlyList<OperationsIncidentCatalogDto>>> GetOperationsIncidentsCatalogAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var query = _dbContext.OperationsIncidentCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => i.CompanyId == cid && !i.IsDeleted && i.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(i => i.Name.ToLower().Contains(term) || i.Description.ToLower().Contains(term));
        }

        var list = await query.OrderBy(i => i.Name)
            .Select(i => new OperationsIncidentCatalogDto(i.Id, i.CompanyId, i.Name, i.Description, i.Status, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<OperationsIncidentCatalogDto>>.Success(list);
    }

    public async Task<Result<OperationsIncidentCatalogDto>> GetOperationsIncidentCatalogByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.OperationsIncidentCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyId == cid && !i.IsDeleted, ct);

        if (entity is null)
            return Result<OperationsIncidentCatalogDto>.Failure("Incidencia operativa no encontrada.");

        return Result<OperationsIncidentCatalogDto>.Success(
            new OperationsIncidentCatalogDto(entity.Id, entity.CompanyId, entity.Name, entity.Description, entity.Status, string.Empty));
    }

    public async Task<Result<OperationsIncidentCatalogDto>> SaveOperationsIncidentCatalogAsync(
        int companyId,
        SaveOperationsIncidentCatalogRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<OperationsIncidentCatalogDto>.Failure("Nombre de incidencia requerido.");

        var cid = companyId > 0 ? companyId : 1;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        OperationsIncidentCatalogItem? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.OperationsIncidentCatalogItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(i => i.Id == request.Id.Value && i.CompanyId == cid && !i.IsDeleted, ct);
            if (entity is null)
                return Result<OperationsIncidentCatalogDto>.Failure("Incidencia operativa no encontrada.");
        }

        if (entity is null)
        {
            entity = new OperationsIncidentCatalogItem
            {
                CompanyId = cid,
                Name = request.Name.Trim(),
                Description = request.Description?.Trim() ?? string.Empty,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant(),
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.OperationsIncidentCatalogItems.Add(entity);
        }
        else
        {
            entity.Name = request.Name.Trim();
            entity.Description = request.Description?.Trim() ?? string.Empty;
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<OperationsIncidentCatalogDto>.Success(
            new OperationsIncidentCatalogDto(entity.Id, entity.CompanyId, entity.Name, entity.Description, entity.Status, "Incidencia Guardada con éxito"));
    }

    public async Task<Result<string>> DeleteOperationsIncidentCatalogAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Para eliminar Incidencia debe ingresar el id");

        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.OperationsIncidentCatalogItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyId == cid && !i.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Incidencia operativa no encontrada.");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Incidencia Eliminada");
    }
}
