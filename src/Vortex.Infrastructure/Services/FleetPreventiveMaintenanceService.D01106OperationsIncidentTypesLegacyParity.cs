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
    public async Task<Result<IReadOnlyList<OperationsIncidentTypeLegacyDto>>> ListOperationsIncidentTypesLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<OperationsIncidentTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.OperationsIncidentCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId && i.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(i =>
                i.Code.ToLower().Contains(term) ||
                i.Name.ToLower().Contains(term) ||
                i.Description.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(i => i.Name)
            .Select(i => new OperationsIncidentTypeLegacyDto(
                i.Id,
                i.CompanyId,
                i.Code,
                i.Name,
                i.Description,
                i.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<OperationsIncidentTypeLegacyDto>>.Success(list);
    }

    public async Task<Result<OperationsIncidentTypeLegacyDto>> GetOperationsIncidentTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperationsIncidentTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.OperationsIncidentCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == id, ct);

        if (entity is null)
            return Result<OperationsIncidentTypeLegacyDto>.Failure("Tipo de incidencia de operaciones no encontrado.", "NOT_FOUND");

        return Result<OperationsIncidentTypeLegacyDto>.Success(new OperationsIncidentTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.Description,
            entity.Status,
            string.Empty));
    }

    public async Task<Result<OperationsIncidentTypeLegacyDto>> SaveOperationsIncidentTypeLegacyAsync(
        int companyId,
        SaveOperationsIncidentTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperationsIncidentTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Codigo))
            return Result<OperationsIncidentTypeLegacyDto>.Failure("Código De La Incidencia es requerido.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<OperationsIncidentTypeLegacyDto>.Failure("Nombre es requerido.");
        if (string.IsNullOrWhiteSpace(request.Descripcion))
            return Result<OperationsIncidentTypeLegacyDto>.Failure("Descripción es requerida.");

        var normalizedCode = request.Codigo.Trim().ToUpperInvariant();
        var normalizedName = request.Nombre.Trim();
        var normalizedDesc = request.Descripcion.Trim();
        var editingId = request.Id ?? 0;

        var duplicateCode = await _dbContext.OperationsIncidentCatalogItems
            .IgnoreQueryFilters()
            .AnyAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id != editingId &&
                           i.Code != string.Empty && i.Code.ToUpper() == normalizedCode, ct);

        if (duplicateCode)
            return Result<OperationsIncidentTypeLegacyDto>.Failure(
                $"Ya existe un tipo de incidencia con el código '{normalizedCode}'.", "CONFLICT");

        var duplicateName = await _dbContext.OperationsIncidentCatalogItems
            .IgnoreQueryFilters()
            .AnyAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id != editingId &&
                           i.Name.ToLower() == normalizedName.ToLower(), ct);

        if (duplicateName)
            return Result<OperationsIncidentTypeLegacyDto>.Failure(
                $"Ya existe un tipo de incidencia con el nombre '{normalizedName}'.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        OperationsIncidentCatalogItem entity;

        if (editingId > 0)
        {
            var found = await _dbContext.OperationsIncidentCatalogItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == editingId, ct);

            if (found is null)
                return Result<OperationsIncidentTypeLegacyDto>.Failure(
                    "Tipo de incidencia de operaciones no encontrado.", "NOT_FOUND");

            entity = found;
            entity.Code = normalizedCode;
            entity.Name = normalizedName;
            entity.Description = normalizedDesc;
            entity.Status = string.IsNullOrWhiteSpace(request.Status)
                ? "ACTIVO"
                : request.Status.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new OperationsIncidentCatalogItem
            {
                CompanyId = companyId,
                Code = normalizedCode,
                Name = normalizedName,
                Description = normalizedDesc,
                Status = string.IsNullOrWhiteSpace(request.Status)
                    ? "ACTIVO"
                    : request.Status.Trim().ToUpperInvariant(),
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.OperationsIncidentCatalogItems.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<OperationsIncidentTypeLegacyDto>.Success(new OperationsIncidentTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.Description,
            entity.Status,
            "Tipo De Incidencia Guardada con éxito"));
    }

    public async Task<Result<string>> DeleteOperationsIncidentTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("Para eliminar el Tipo de Incidencia debe ingresar el id");

        var entity = await _dbContext.OperationsIncidentCatalogItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de incidencia de operaciones no encontrado.", "NOT_FOUND");

        var linkedToTripIncident = await _dbContext.TripIncidentLegacyExtensions
            .IgnoreQueryFilters()
            .AnyAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.OperationsCauseTypeId == id, ct);

        var linkedToFaultNotice = await _dbContext.WorkshopNoticeOfFaultLegacyExtensions
            .IgnoreQueryFilters()
            .AnyAsync(w => !w.IsDeleted && w.CompanyId == companyId && w.OperationsIncidentId == id, ct);

        if (linkedToTripIncident || linkedToFaultNotice)
            return Result<string>.Failure(
                "No se puede eliminar el tipo de incidencia porque está ligado a reportes operativos o avisos de falla.",
                "CONFLICT");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Tipo De Incidencia Eliminada");
    }
}
