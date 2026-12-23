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

public partial class TripOperationalIncidentService
{
    public async Task<Result<IReadOnlyList<ClientIncidentTypeLegacyCatalogDto>>> ListClientIncidentTypesLegacyCatalogAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ClientIncidentTypeLegacyCatalogDto>>.Failure("Empresa requerida.");

        var query = _dbContext.ClientOperationalIncidentTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && t.Status != "ELIMINADO");

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToLowerInvariant();
            query = query.Where(t =>
                t.Description.ToLower().Contains(term) ||
                t.Code.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(t => t.Description)
            .Select(t => new ClientIncidentTypeLegacyCatalogDto(
                t.Id,
                t.CompanyId,
                t.Code,
                t.Description,
                t.OperationType,
                t.BillingImpact,
                t.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ClientIncidentTypeLegacyCatalogDto>>.Success(list);
    }

    public async Task<Result<ClientIncidentTypeLegacyCatalogDto>> GetClientIncidentTypeLegacyCatalogByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientIncidentTypeLegacyCatalogDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.ClientOperationalIncidentTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Status != "ELIMINADO" && t.Id == id, ct);

        if (entity is null)
            return Result<ClientIncidentTypeLegacyCatalogDto>.Failure("Tipo de incidencia de cliente no encontrado.", "NOT_FOUND");

        return Result<ClientIncidentTypeLegacyCatalogDto>.Success(
            MapClientIncidentTypeCatalogDto(entity, string.Empty));
    }

    public async Task<Result<ClientIncidentTypeLegacyCatalogDto>> SaveClientIncidentTypeLegacyCatalogAsync(
        int companyId,
        SaveClientIncidentTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientIncidentTypeLegacyCatalogDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Descripcion))
            return Result<ClientIncidentTypeLegacyCatalogDto>.Failure("La descripción es obligatoria.");

        var normalizedDesc = request.Descripcion.Trim().ToUpperInvariant();
        var operationType = string.IsNullOrWhiteSpace(request.OperationType)
            ? "Patio / Maniobra"
            : request.OperationType.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var duplicate = await _dbContext.ClientOperationalIncidentTypes
            .IgnoreQueryFilters()
            .AnyAsync(
                t => !t.IsDeleted
                     && t.CompanyId == companyId
                     && t.Status != "ELIMINADO"
                     && t.Description.ToUpper() == normalizedDesc
                     && t.Id != request.Id,
                ct);

        if (duplicate)
            return Result<ClientIncidentTypeLegacyCatalogDto>.Failure($"Ya existe un tipo de incidencia con descripción '{normalizedDesc}'.", "CONFLICT");

        ClientOperationalIncidentTypeRecord entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.ClientOperationalIncidentTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Status != "ELIMINADO" && t.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
                return Result<ClientIncidentTypeLegacyCatalogDto>.Failure("Tipo de incidencia de cliente no encontrado.", "NOT_FOUND");

            entity.Description = normalizedDesc;
            if (!string.IsNullOrWhiteSpace(request.Code))
                entity.Code = request.Code.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(request.OperationType))
                entity.OperationType = operationType;
            entity.BillingImpact = request.BillingImpact;
            entity.Status = "ACTIVE";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var nextSeq = await _dbContext.ClientOperationalIncidentTypes
                .IgnoreQueryFilters()
                .CountAsync(t => t.CompanyId == companyId, ct) + 1;
            var code = string.IsNullOrWhiteSpace(request.Code)
                ? $"CLI-{nextSeq:0000}"
                : request.Code.Trim().ToUpperInvariant();

            while (await _dbContext.ClientOperationalIncidentTypes.IgnoreQueryFilters().AnyAsync(t => t.CompanyId == companyId && t.Code == code, ct))
            {
                nextSeq++;
                code = $"CLI-{nextSeq:0000}";
            }

            entity = new ClientOperationalIncidentTypeRecord
            {
                CompanyId = companyId,
                Code = code,
                Description = normalizedDesc,
                ClientName = "General",
                OperationType = operationType,
                BillingImpact = request.BillingImpact,
                Status = "ACTIVE",
                CreatedAtUtc = now,
                CreatedBy = actor
            };

            await _dbContext.ClientOperationalIncidentTypes.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ClientIncidentTypeLegacyCatalogDto>.Success(
            MapClientIncidentTypeCatalogDto(entity, "El registro fue guardado correctamente."));
    }

    public async Task<Result<string>> DeleteClientIncidentTypeLegacyCatalogAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.ClientOperationalIncidentTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Status != "ELIMINADO" && t.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de incidencia de cliente no encontrado.", "NOT_FOUND");

        var isReferenced = await _dbContext.ClientIncidentReportRecords
            .IgnoreQueryFilters()
            .AnyAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.ClientIncidentTypeId == id, ct);

        if (isReferenced)
            return Result<string>.Failure("No se puede eliminar el tipo de incidencia porque está en uso por incidencias de cliente activas.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente");
    }

    private static ClientIncidentTypeLegacyCatalogDto MapClientIncidentTypeCatalogDto(
        ClientOperationalIncidentTypeRecord entity,
        string message) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Description,
            entity.OperationType,
            entity.BillingImpact,
            entity.Status,
            message);
}
