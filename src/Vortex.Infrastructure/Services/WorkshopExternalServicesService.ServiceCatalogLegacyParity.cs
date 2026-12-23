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

public partial class WorkshopExternalServicesService
{
    public async Task<Result<IReadOnlyList<ExternalMaintenanceServiceCatalogLegacyDto>>> ListExternalServiceCatalogLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ExternalMaintenanceServiceCatalogLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.ExternalMaintenanceServiceCatalogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(s => s.Description.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(s => s.Description)
            .Select(s => new ExternalMaintenanceServiceCatalogLegacyDto(
                s.Id,
                s.CompanyId,
                s.Description,
                s.Status,
                s.SystemComments,
                s.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ExternalMaintenanceServiceCatalogLegacyDto>>.Success(items);
    }

    public async Task<Result<ExternalMaintenanceServiceCatalogLegacyDto>> GetExternalServiceCatalogLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ExternalMaintenanceServiceCatalogLegacyDto>.Failure("Empresa requerida.");

        var item = await _context.ExternalMaintenanceServiceCatalogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);

        if (item == null)
            return Result<ExternalMaintenanceServiceCatalogLegacyDto>.Failure("Servicio externo no encontrado.", "NOT_FOUND");

        return Result<ExternalMaintenanceServiceCatalogLegacyDto>.Success(
            new ExternalMaintenanceServiceCatalogLegacyDto(
                item.Id,
                item.CompanyId,
                item.Description,
                item.Status,
                item.SystemComments,
                item.CreatedAtUtc));
    }

    public async Task<Result<SaveExternalMaintenanceServiceCatalogResultDto>> SaveExternalServiceCatalogLegacyAsync(
        SaveExternalMaintenanceServiceCatalogRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SaveExternalMaintenanceServiceCatalogResultDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Description))
            return Result<SaveExternalMaintenanceServiceCatalogResultDto>.Failure("Ingresar una Descripción!.");

        var description = request.Description.Trim();
        var normalized = description.ToUpperInvariant();
        var duplicate = await _context.ExternalMaintenanceServiceCatalogs
            .IgnoreQueryFilters()
            .AnyAsync(s =>
                s.CompanyId == request.CompanyId &&
                !s.IsDeleted &&
                s.Status == "ACTIVO" &&
                s.Description.ToUpper() == normalized &&
                s.Id != request.Id, ct);

        if (duplicate)
            return Result<SaveExternalMaintenanceServiceCatalogResultDto>.Failure("Ya existe un servicio externo con la misma descripción.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        ExternalMaintenanceServiceCatalog entity;

        if (request.Id > 0)
        {
            var found = await _context.ExternalMaintenanceServiceCatalogs
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.Id == request.Id && !s.IsDeleted, ct);
            if (found == null)
                return Result<SaveExternalMaintenanceServiceCatalogResultDto>.Failure($"Servicio externo {request.Id} no encontrado.", "NOT_FOUND");
            entity = found;

            entity.Description = description;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            entity = new ExternalMaintenanceServiceCatalog
            {
                CompanyId = request.CompanyId,
                Description = description,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _context.ExternalMaintenanceServiceCatalogs.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        var dto = new ExternalMaintenanceServiceCatalogLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Description,
            entity.Status,
            entity.SystemComments,
            entity.CreatedAtUtc);

        return Result<SaveExternalMaintenanceServiceCatalogResultDto>.Success(
            new SaveExternalMaintenanceServiceCatalogResultDto(
                entity.Id,
                "El registro se guardo correctamente.",
                dto));
    }

    public async Task<Result<string>> DeleteExternalServiceCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        if (id <= 0)
            return Result<string>.Failure("Debe Seleccionar un registro a eliminar!.");

        var entity = await _context.ExternalMaintenanceServiceCatalogs
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("Debe Seleccionar un registro a eliminar!.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _dbSaveExternalChangesAsync(ct);
        return Result<string>.Success("Servicio eliminado correctamente");
    }

    private Task _dbSaveExternalChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);
}
