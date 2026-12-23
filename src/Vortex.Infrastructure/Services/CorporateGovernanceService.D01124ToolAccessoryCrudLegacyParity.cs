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

public partial class CorporateGovernanceService
{
    public async Task<Result<IReadOnlyList<ToolAccessoryCatalogItemDto>>> ListToolAccessoryTypesLegacyAsync(int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ToolAccessoryCatalogItemDto>>.Failure("Empresa requerida.");

        var rows = await _dbContext.ToolAccessoryTypeCatalogs
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.Status != "ELIMINADO")
            .OrderBy(t => t.Name)
            .Select(t => new ToolAccessoryCatalogItemDto(t.Id, null, t.Code, t.Name, t.Status))
            .ToListAsync(ct);
        return Result<IReadOnlyList<ToolAccessoryCatalogItemDto>>.Success(rows);
    }

    public async Task<Result<ToolAccessoryCatalogItemDto>> SaveToolAccessoryTypeLegacyAsync(
        int companyId,
        SaveToolAccessoryTypeRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ToolAccessoryCatalogItemDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<ToolAccessoryCatalogItemDto>.Failure("El nombre del tipo es requerido.");

        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var now = DateTime.UtcNow;
        ToolAccessoryTypeCatalog? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.ToolAccessoryTypeCatalogs
                .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == request.Id && !t.IsDeleted, ct);
            if (entity is null)
                return Result<ToolAccessoryCatalogItemDto>.Failure("Tipo de asignación no encontrado.", "NOT_FOUND");
        }
        else
        {
            entity = new ToolAccessoryTypeCatalog { CompanyId = companyId, CreatedAtUtc = now, CreatedBy = normalizedActor };
            _dbContext.ToolAccessoryTypeCatalogs.Add(entity);
        }

        entity.Code = (request.Code ?? string.Empty).Trim().ToUpperInvariant();
        entity.Name = request.Name.Trim();
        entity.Status = "ACTIVO";
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = normalizedActor;
        await _dbContext.SaveChangesAsync(ct);
        return Result<ToolAccessoryCatalogItemDto>.Success(new ToolAccessoryCatalogItemDto(entity.Id, null, entity.Code, entity.Name, entity.Status));
    }

    public async Task<Result<IReadOnlyList<ToolAccessoryCatalogItemDto>>> ListToolAccessorySubTypesLegacyAsync(int companyId, int? typeId = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ToolAccessoryCatalogItemDto>>.Failure("Empresa requerida.");

        var query = _dbContext.ToolAccessorySubTypeCatalogs
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.Status != "ELIMINADO");
        if (typeId.HasValue && typeId.Value > 0)
            query = query.Where(s => s.TypeId == null || s.TypeId == typeId.Value);

        var rows = await query
            .OrderBy(s => s.Name)
            .Select(s => new ToolAccessoryCatalogItemDto(s.Id, s.TypeId, s.Code, s.Name, s.Status))
            .ToListAsync(ct);
        return Result<IReadOnlyList<ToolAccessoryCatalogItemDto>>.Success(rows);
    }

    public async Task<Result<ToolAccessoryCatalogItemDto>> SaveToolAccessorySubTypeLegacyAsync(
        int companyId,
        SaveToolAccessoryTypeRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ToolAccessoryCatalogItemDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<ToolAccessoryCatalogItemDto>.Failure("El nombre del subtipo es requerido.");

        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var now = DateTime.UtcNow;
        ToolAccessorySubTypeCatalog? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.ToolAccessorySubTypeCatalogs
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.Id && !s.IsDeleted, ct);
            if (entity is null)
                return Result<ToolAccessoryCatalogItemDto>.Failure("Subtipo de asignación no encontrado.", "NOT_FOUND");
        }
        else
        {
            entity = new ToolAccessorySubTypeCatalog { CompanyId = companyId, CreatedAtUtc = now, CreatedBy = normalizedActor };
            _dbContext.ToolAccessorySubTypeCatalogs.Add(entity);
        }

        entity.TypeId = request.TypeId;
        entity.Code = (request.Code ?? string.Empty).Trim().ToUpperInvariant();
        entity.Name = request.Name.Trim();
        entity.Status = "ACTIVO";
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = normalizedActor;
        await _dbContext.SaveChangesAsync(ct);
        return Result<ToolAccessoryCatalogItemDto>.Success(new ToolAccessoryCatalogItemDto(entity.Id, entity.TypeId, entity.Code, entity.Name, entity.Status));
    }

    public async Task<Result<IReadOnlyList<ToolAccessoryHeaderDto>>> ListToolAccessoryHeadersLegacyAsync(
        int companyId,
        int? typeId = null,
        int? subTypeId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ToolAccessoryHeaderDto>>.Failure("Empresa requerida.");

        var query = from h in _dbContext.ToolAccessoryAssignmentHeaders.AsNoTracking()
                    join t in _dbContext.ToolAccessoryTypeCatalogs.AsNoTracking() on h.TypeId equals t.Id into tg
                    from t in tg.DefaultIfEmpty()
                    join s in _dbContext.ToolAccessorySubTypeCatalogs.AsNoTracking() on h.SubTypeId equals s.Id into sg
                    from s in sg.DefaultIfEmpty()
                    where h.CompanyId == companyId && !h.IsDeleted && h.Status != "ELIMINADO"
                    select new { h, TypeName = t != null ? t.Name : string.Empty, SubTypeName = s != null ? s.Name : string.Empty };

        if (typeId.HasValue && typeId.Value > 0)
            query = query.Where(x => x.h.TypeId == typeId.Value);
        if (subTypeId.HasValue && subTypeId.Value > 0)
            query = query.Where(x => x.h.SubTypeId == subTypeId.Value);

        var rows = await query
            .OrderByDescending(x => x.h.Id)
            .Select(x => new ToolAccessoryHeaderDto(
                x.h.Id,
                x.h.CompanyId,
                x.h.TypeId,
                x.TypeName,
                x.h.SubTypeId,
                x.SubTypeName,
                x.h.DestinationText,
                x.h.Observations,
                x.h.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ToolAccessoryHeaderDto>>.Success(rows);
    }

    public async Task<Result<ToolAccessoryHeaderDto>> SaveToolAccessoryHeaderLegacyAsync(
        int companyId,
        SaveToolAccessoryHeaderRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ToolAccessoryHeaderDto>.Failure("Empresa requerida.");
        if (request.TypeId <= 0 || request.SubTypeId <= 0)
            return Result<ToolAccessoryHeaderDto>.Failure("Es necesario elegir un Tipo y SubTipo");

        var typeItem = await _dbContext.ToolAccessoryTypeCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == request.TypeId && !t.IsDeleted, ct);
        if (typeItem is null)
            return Result<ToolAccessoryHeaderDto>.Failure("Tipo de asignación no encontrado.", "NOT_FOUND");

        var subTypeItem = await _dbContext.ToolAccessorySubTypeCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.SubTypeId && !s.IsDeleted, ct);
        if (subTypeItem is null)
            return Result<ToolAccessoryHeaderDto>.Failure("Subtipo de asignación no encontrado.", "NOT_FOUND");

        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var now = DateTime.UtcNow;
        ToolAccessoryAssignmentHeader? header = null;
        if (request.Id > 0)
        {
            header = await _dbContext.ToolAccessoryAssignmentHeaders
                .FirstOrDefaultAsync(h => h.CompanyId == companyId && h.Id == request.Id && !h.IsDeleted, ct);
            if (header is null)
                return Result<ToolAccessoryHeaderDto>.Failure("Encabezado de asignación no encontrado.", "NOT_FOUND");
        }
        else
        {
            header = new ToolAccessoryAssignmentHeader { CompanyId = companyId, CreatedAtUtc = now, CreatedBy = normalizedActor };
            _dbContext.ToolAccessoryAssignmentHeaders.Add(header);
        }

        header.TypeId = request.TypeId;
        header.SubTypeId = request.SubTypeId;
        header.DestinationText = (request.DestinationText ?? string.Empty).Trim();
        header.Observations = (request.Observations ?? string.Empty).Trim();
        header.Status = "ACTIVO";
        header.UpdatedAtUtc = now;
        header.UpdatedBy = normalizedActor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ToolAccessoryHeaderDto>.Success(new ToolAccessoryHeaderDto(
            header.Id, header.CompanyId, header.TypeId, typeItem.Name, header.SubTypeId, subTypeItem.Name,
            header.DestinationText, header.Observations, header.Status, "El registro se guardó correctamente."));
    }

    public async Task<Result<string>> DeleteToolAccessoryHeaderLegacyAsync(int companyId, int headerId, string actor, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var header = await _dbContext.ToolAccessoryAssignmentHeaders
            .FirstOrDefaultAsync(h => h.CompanyId == companyId && h.Id == headerId && !h.IsDeleted, ct);
        if (header is null)
            return Result<string>.Failure("Asignación no encontrada.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        header.Status = "ELIMINADO";
        header.IsDeleted = true;
        header.DeletedAtUtc = now;
        header.DeletedBy = normalizedActor;
        header.UpdatedAtUtc = now;
        header.UpdatedBy = normalizedActor;

        var details = await _dbContext.ToolAccessoryAssignmentDetails
            .Where(d => d.CompanyId == companyId && d.HeaderId == headerId && !d.IsDeleted)
            .ToListAsync(ct);
        foreach (var d in details)
        {
            d.Status = "ELIMINADO";
            d.IsDeleted = true;
            d.DeletedAtUtc = now;
            d.DeletedBy = normalizedActor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<ToolAccessoryDetailDto>>> ListToolAccessoryDetailsLegacyAsync(int companyId, int headerId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ToolAccessoryDetailDto>>.Failure("Empresa requerida.");

        var rows = await _dbContext.ToolAccessoryAssignmentDetails
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.HeaderId == headerId && !d.IsDeleted && d.Status != "ELIMINADO")
            .OrderByDescending(d => d.Id)
            .Select(d => MapToolDetailDto(d))
            .ToListAsync(ct);
        return Result<IReadOnlyList<ToolAccessoryDetailDto>>.Success(rows);
    }

    public async Task<Result<ToolAccessoryDetailDto>> AddToolAccessoryDetailLegacyAsync(
        int companyId,
        AddToolAccessoryDetailRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ToolAccessoryDetailDto>.Failure("Empresa requerida.");
        if (request.WorkerId <= 0 || request.UnitId <= 0)
            return Result<ToolAccessoryDetailDto>.Failure("Selecciona un Trabajador y una Unidad");

        var header = await _dbContext.ToolAccessoryAssignmentHeaders
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.CompanyId == companyId && h.Id == request.HeaderId && !h.IsDeleted, ct);
        if (header is null)
            return Result<ToolAccessoryDetailDto>.Failure("Encabezado de asignación no encontrado.", "NOT_FOUND");

        var duplicateUnit = await _dbContext.ToolAccessoryAssignmentDetails
            .AsNoTracking()
            .AnyAsync(d => d.CompanyId == companyId && d.UnitId == request.UnitId && !d.IsDeleted && d.Status != "ELIMINADO", ct);
        if (duplicateUnit)
            return Result<ToolAccessoryDetailDto>.Failure("La unidad ya ha sido asignada, favor de elegir una diferente", "CONFLICT");

        var worker = await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.WorkerId && !e.IsDeleted, ct);
        if (worker is null)
            return Result<ToolAccessoryDetailDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var unit = await _dbContext.Units
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.CompanyId == companyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<ToolAccessoryDetailDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var now = DateTime.UtcNow;
        var detail = new ToolAccessoryAssignmentDetail
        {
            CompanyId = companyId,
            HeaderId = header.Id,
            WorkerId = worker.Id,
            WorkerName = worker.FullName,
            UnitId = unit.Id,
            UnitEconomicNumber = unit.EconomicNumber,
            Observations = (request.Observations ?? string.Empty).Trim(),
            Status = "PENDIENTE",
            CreatedAtUtc = now,
            CreatedBy = normalizedActor,
            UpdatedAtUtc = now,
            UpdatedBy = normalizedActor
        };
        _dbContext.ToolAccessoryAssignmentDetails.Add(detail);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ToolAccessoryDetailDto>.Success(MapToolDetailDto(detail));
    }

    public async Task<Result<string>> DeleteToolAccessoryDetailLegacyAsync(
        int companyId,
        int detailId,
        string? deletionComment,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var detail = await _dbContext.ToolAccessoryAssignmentDetails
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == detailId && !d.IsDeleted, ct);
        if (detail is null)
            return Result<string>.Failure("Detalle de asignación no encontrado.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        detail.Status = "ELIMINADO";
        detail.DeletionComment = (deletionComment ?? string.Empty).Trim();
        detail.IsDeleted = true;
        detail.DeletedAtUtc = now;
        detail.DeletedBy = normalizedActor;
        detail.UpdatedAtUtc = now;
        detail.UpdatedBy = normalizedActor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Detalle eliminado correctamente.");
    }

    private static ToolAccessoryDetailDto MapToolDetailDto(ToolAccessoryAssignmentDetail d) => new(
        d.Id,
        d.CompanyId,
        d.HeaderId,
        d.WorkerId,
        d.WorkerName,
        d.UnitId,
        d.UnitEconomicNumber,
        d.ResponsibleChangedAtUtc,
        d.Observations,
        d.Status);
}
