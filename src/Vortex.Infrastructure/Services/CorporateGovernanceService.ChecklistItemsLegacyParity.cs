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
    public async Task<Result<RequisitionChecklistItemCatalogsDto>> GetChecklistItemCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RequisitionChecklistItemCatalogsDto>.Failure("Empresa requerida.");

        var sections = await _dbContext.RequisitionChecklistSections
            .IgnoreQueryFilters()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderBy(s => s.Order)
            .Select(s => new RequisitionChecklistCatalogOptionDto(s.Id, s.SectionCode, s.SectionName))
            .ToListAsync(ct);

        var workerTypes = await _dbContext.RequisitionChecklistWorkerTypeCatalogs
            .IgnoreQueryFilters()
            .Where(w => w.CompanyId == companyId && !w.IsDeleted && w.IsActive)
            .OrderBy(w => w.DisplayOrder)
            .ToListAsync(ct);

        if (workerTypes.Count == 0)
        {
            var defaults = new[]
            {
                new RequisitionChecklistWorkerTypeCatalog { CompanyId = companyId, Code = "OPERADOR", Name = "Operador de Tractocamión", DisplayOrder = 1 },
                new RequisitionChecklistWorkerTypeCatalog { CompanyId = companyId, Code = "ADMINISTRATIVO", Name = "Personal Administrativo", DisplayOrder = 2 },
                new RequisitionChecklistWorkerTypeCatalog { CompanyId = companyId, Code = "TECNICO_TALLER", Name = "Técnico / Taller", DisplayOrder = 3 },
                new RequisitionChecklistWorkerTypeCatalog { CompanyId = companyId, Code = "TODOS", Name = "Todos los Trabajadores", DisplayOrder = 4 }
            };
            _dbContext.RequisitionChecklistWorkerTypeCatalogs.AddRange(defaults);
            await _dbContext.SaveChangesAsync(ct);
            workerTypes = defaults.ToList();
        }

        var wtOptions = workerTypes
            .OrderBy(w => w.DisplayOrder)
            .Select(w => new RequisitionChecklistCatalogOptionDto(w.Id, w.Code, w.Name))
            .ToList();

        return Result<RequisitionChecklistItemCatalogsDto>.Success(
            new RequisitionChecklistItemCatalogsDto(sections, wtOptions));
    }

    public async Task<Result<IReadOnlyList<RequisitionChecklistItemLegacyDto>>> ListChecklistItemsLegacyAsync(
        int companyId,
        int? sectionId,
        int? applicabilityTypeId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<RequisitionChecklistItemLegacyDto>>.Failure("Empresa requerida.");

        var query = from i in _dbContext.RequisitionChecklistItems.IgnoreQueryFilters()
                    join s in _dbContext.RequisitionChecklistSections.IgnoreQueryFilters()
                        on i.SectionId equals s.Id into sGroup
                    from s in sGroup.DefaultIfEmpty()
                    join ext in _dbContext.RequisitionChecklistItemLegacyExtensions.IgnoreQueryFilters()
                        on i.Id equals ext.RequisitionChecklistItemId into extGroup
                    from ext in extGroup.DefaultIfEmpty()
                    where i.CompanyId == companyId && !i.IsDeleted && (ext == null || !ext.IsDeleted)
                    select new { Item = i, Section = s, Ext = ext };

        if (sectionId is > 0)
            query = query.Where(x => x.Item.SectionId == sectionId.Value);
        if (applicabilityTypeId is > 0)
            query = query.Where(x => x.Ext != null && x.Ext.ApplicabilityTypeId == applicabilityTypeId.Value);

        var rows = await query.OrderBy(x => x.Item.Order).ThenBy(x => x.Item.Id).ToListAsync(ct);
        var list = rows.Select(r => new RequisitionChecklistItemLegacyDto(
            r.Item.Id,
            r.Item.CompanyId,
            r.Item.SectionId,
            r.Section?.SectionName ?? string.Empty,
            r.Ext?.ApplicabilityTypeId ?? 0,
            r.Ext?.ApplicabilityName ?? r.Item.DocumentType,
            r.Item.ItemCode,
            r.Item.ItemDescription,
            r.Item.DocumentType,
            r.Item.Order,
            r.Item.IsMandatory,
            r.Item.RequiresFileAttachment,
            r.Item.ExpiryValidationRequired,
            r.Item.Status)).ToList();

        return Result<IReadOnlyList<RequisitionChecklistItemLegacyDto>>.Success(list);
    }

    public async Task<Result<RequisitionChecklistItemLegacyDto>> GetChecklistItemLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<RequisitionChecklistItemLegacyDto>.Failure("Registro no encontrado.");

        var row = await (from i in _dbContext.RequisitionChecklistItems.IgnoreQueryFilters()
                         join s in _dbContext.RequisitionChecklistSections.IgnoreQueryFilters()
                             on i.SectionId equals s.Id into sGroup
                         from s in sGroup.DefaultIfEmpty()
                         join ext in _dbContext.RequisitionChecklistItemLegacyExtensions.IgnoreQueryFilters()
                             on i.Id equals ext.RequisitionChecklistItemId into extGroup
                         from ext in extGroup.DefaultIfEmpty()
                         where i.Id == id && i.CompanyId == companyId && !i.IsDeleted && (ext == null || !ext.IsDeleted)
                         select new { Item = i, Section = s, Ext = ext })
            .FirstOrDefaultAsync(ct);

        if (row == null)
            return Result<RequisitionChecklistItemLegacyDto>.Failure("Registro no encontrado.");

        return Result<RequisitionChecklistItemLegacyDto>.Success(new RequisitionChecklistItemLegacyDto(
            row.Item.Id, row.Item.CompanyId, row.Item.SectionId, row.Section?.SectionName ?? string.Empty,
            row.Ext?.ApplicabilityTypeId ?? 0, row.Ext?.ApplicabilityName ?? row.Item.DocumentType,
            row.Item.ItemCode, row.Item.ItemDescription, row.Item.DocumentType,
            row.Item.Order, row.Item.IsMandatory, row.Item.RequiresFileAttachment,
            row.Item.ExpiryValidationRequired, row.Item.Status));
    }

    public async Task<Result<SaveRequisitionChecklistItemLegacyResultDto>> SaveChecklistItemLegacyAsync(
        int companyId,
        SaveRequisitionChecklistItemLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.SectionId <= 0 || string.IsNullOrWhiteSpace(request.ConceptDescription))
            return Result<SaveRequisitionChecklistItemLegacyResultDto>.Failure("¡Error al agregar a Items! ");

        var section = await _dbContext.RequisitionChecklistSections.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.Id == request.SectionId && s.CompanyId == companyId && !s.IsDeleted, ct);
        if (section == null)
            return Result<SaveRequisitionChecklistItemLegacyResultDto>.Failure("¡Error al agregar a Items! ");

        var applicability = await _dbContext.RequisitionChecklistWorkerTypeCatalogs.IgnoreQueryFilters()
            .FirstOrDefaultAsync(w => w.Id == request.ApplicabilityTypeId && w.CompanyId == companyId && !w.IsDeleted, ct);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var conceptUpper = request.ConceptDescription.Trim().ToUpperInvariant();
        var editingId = request.Id ?? 0;

        RequisitionChecklistItem? entity = editingId > 0
            ? await _dbContext.RequisitionChecklistItems.IgnoreQueryFilters()
                .FirstOrDefaultAsync(i => i.Id == editingId && i.CompanyId == companyId && !i.IsDeleted, ct)
            : null;

        if (entity == null)
        {
            entity = new RequisitionChecklistItem
            {
                CompanyId = companyId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.RequisitionChecklistItems.Add(entity);
        }

        entity.SectionId = request.SectionId;
        entity.ItemCode = !string.IsNullOrWhiteSpace(request.ItemCode)
            ? request.ItemCode.Trim().ToUpperInvariant()
            : $"CHK-{request.SectionId}-{(request.Order > 0 ? request.Order : 1)}";
        entity.ItemDescription = conceptUpper;
        entity.DocumentType = !string.IsNullOrWhiteSpace(request.DocumentType)
            ? request.DocumentType.Trim().ToUpperInvariant()
            : (applicability?.Code ?? "GENERAL");
        entity.Order = request.Order > 0 ? request.Order : 1;
        entity.IsMandatory = request.IsMandatory;
        entity.RequiresFileAttachment = request.RequiresFileAttachment;
        entity.ExpiryValidationRequired = request.ExpiryValidationRequired;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.RequisitionChecklistItemLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.RequisitionChecklistItemId == entity.Id && x.CompanyId == companyId, ct);
        if (ext == null)
        {
            ext = new RequisitionChecklistItemLegacyExtension
            {
                CompanyId = companyId,
                RequisitionChecklistItemId = entity.Id,
                CreatedBy = actor
            };
            _dbContext.RequisitionChecklistItemLegacyExtensions.Add(ext);
        }

        ext.ApplicabilityTypeId = request.ApplicabilityTypeId;
        ext.ApplicabilityName = applicability?.Name ?? entity.DocumentType;
        ext.IsDeleted = false;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var dto = new RequisitionChecklistItemLegacyDto(
            entity.Id, entity.CompanyId, entity.SectionId, section.SectionName,
            ext.ApplicabilityTypeId, ext.ApplicabilityName, entity.ItemCode,
            entity.ItemDescription, entity.DocumentType, entity.Order,
            entity.IsMandatory, entity.RequiresFileAttachment, entity.ExpiryValidationRequired, entity.Status);

        return Result<SaveRequisitionChecklistItemLegacyResultDto>.Success(
            new SaveRequisitionChecklistItemLegacyResultDto(
                entity.Id,
                $"¡Se agrego correctamente el elemento {entity.Id} a Items!",
                dto));
    }

    public async Task<Result<string>> DeleteChecklistItemLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("¡Error al eliminar Item!");

        var item = await _dbContext.RequisitionChecklistItems.IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (item == null)
            return Result<string>.Failure("¡Error al eliminar Item!");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        item.IsDeleted = true;
        item.Status = "INACTIVO";
        item.DeletedAtUtc = now;
        item.DeletedBy = actor;

        var ext = await _dbContext.RequisitionChecklistItemLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.RequisitionChecklistItemId == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"¡Se Eliminó el Item! {id}");
    }
}
