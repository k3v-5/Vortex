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

public partial class PayrollService
{
    private static readonly HashSet<string> AllowedEmployeeTypeStatuses =
        new(StringComparer.OrdinalIgnoreCase) { "ACTIVO", "ELIMINADO", "CANCELADO" };

    public async Task<Result<IReadOnlyList<EmployeeTypeLegacyDto>>> ListEmployeeTypesLegacyAsync(
        int? companyId = null,
        string? filtro = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.EmployeeTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => !x.IsDeleted && (!companyId.HasValue || companyId.Value <= 0 || x.CompanyId == null || x.CompanyId == companyId.Value));

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToUpperInvariant();
            query = query.Where(x => x.Description.ToUpper().Contains(term));
        }

        var items = await query.OrderBy(x => x.Id).ToListAsync(ct);
        var ids = items.Select(x => x.Id).ToList();

        var links = ids.Count == 0
            ? []
            : await _dbContext.PdfTemplateAssignmentLinks
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(l => !l.IsDeleted && l.OriginTableName == "e_TipoTrabajador" && ids.Contains(l.OriginRecordId)
                    && (!companyId.HasValue || companyId.Value <= 0 || l.CompanyId == companyId.Value))
                .ToListAsync(ct);

        var lookup = links.GroupBy(l => l.OriginRecordId).ToDictionary(g => g.Key, g => g.ToList());
        var dtos = items
            .Select(x => MapEmployeeTypeDto(x, lookup.TryGetValue(x.Id, out var list) ? list : []))
            .ToList();

        return Result<IReadOnlyList<EmployeeTypeLegacyDto>>.Success(dtos);
    }

    public async Task<Result<EmployeeTypeLegacyDto>> GetEmployeeTypeLegacyByIdAsync(
        int? companyId,
        int id,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<EmployeeTypeLegacyDto>.Failure("Tipo de trabajador no encontrado.", "NOT_FOUND");

        var entity = await _dbContext.EmployeeTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted
                && (!companyId.HasValue || companyId.Value <= 0 || x.CompanyId == null || x.CompanyId == companyId.Value), ct);

        if (entity is null)
            return Result<EmployeeTypeLegacyDto>.Failure("Tipo de trabajador no encontrado.", "NOT_FOUND");

        var links = await _dbContext.PdfTemplateAssignmentLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(l => !l.IsDeleted && l.OriginTableName == "e_TipoTrabajador" && l.OriginRecordId == entity.Id
                && (!companyId.HasValue || companyId.Value <= 0 || l.CompanyId == companyId.Value))
            .OrderBy(l => l.Id)
            .ToListAsync(ct);

        return Result<EmployeeTypeLegacyDto>.Success(MapEmployeeTypeDto(entity, links));
    }

    public async Task<Result<EmployeeTypeLegacyDto>> SaveEmployeeTypeLegacyAsync(
        int? companyId,
        SaveEmployeeTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        var desc = (request.Descripcion ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(desc) || desc.Length > 50)
            return Result<EmployeeTypeLegacyDto>.Failure("La descripción es requerida y máximo 50 caracteres.", "VALIDATION_ERROR");

        var status = string.IsNullOrWhiteSpace(request.Estatus) ? "ACTIVO" : request.Estatus.Trim().ToUpperInvariant();
        if (!AllowedEmployeeTypeStatuses.Contains(status))
            return Result<EmployeeTypeLegacyDto>.Failure("El estatus permitido es ACTIVO, ELIMINADO o CANCELADO.", "VALIDATION_ERROR");

        var targetCompanyId = companyId is > 0 ? companyId : (request.CompanyId is > 0 ? request.CompanyId : null);
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        EmployeeTypeCatalogRecord? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.EmployeeTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted
                    && (!targetCompanyId.HasValue || x.CompanyId == null || x.CompanyId == targetCompanyId.Value), ct);

            if (entity is null)
                return Result<EmployeeTypeLegacyDto>.Failure("Tipo de trabajador no encontrado.", "NOT_FOUND");

            if (IsSystemProtectedEmployeeType(entity))
                return Result<EmployeeTypeLegacyDto>.Failure(
                    "No se puede editar este tipo de trabajador. Este tipo de trabajador es obligatorio por sistema.",
                    "CONFLICT");

            var duplicate = await _dbContext.EmployeeTypeCatalogRecords
                .IgnoreQueryFilters()
                .AnyAsync(x => !x.IsDeleted && x.Id != entity.Id && x.Description.ToUpper() == desc
                    && (!targetCompanyId.HasValue || x.CompanyId == null || x.CompanyId == targetCompanyId.Value), ct);

            if (duplicate)
                return Result<EmployeeTypeLegacyDto>.Failure("Ya existe un tipo de trabajador activo con esa descripción.", "CONFLICT");

            entity.Description = desc;
            entity.Status = status;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            var duplicate = await _dbContext.EmployeeTypeCatalogRecords
                .IgnoreQueryFilters()
                .AnyAsync(x => !x.IsDeleted && x.Description.ToUpper() == desc
                    && (!targetCompanyId.HasValue || x.CompanyId == null || x.CompanyId == targetCompanyId.Value), ct);

            if (duplicate)
                return Result<EmployeeTypeLegacyDto>.Failure("Ya existe un tipo de trabajador activo con esa descripción.", "CONFLICT");

            entity = new EmployeeTypeCatalogRecord
            {
                CompanyId = targetCompanyId,
                LegacySystemCode = request.LegacySystemCode,
                IsSystemRecord = request.IsSystemRecord || (request.LegacySystemCode is > 0 and < 9),
                Description = desc,
                Status = status,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.EmployeeTypeCatalogRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return await GetEmployeeTypeLegacyByIdAsync(targetCompanyId, entity.Id, ct);
    }

    public async Task<Result<string>> DeleteEmployeeTypeLegacyAsync(
        int? companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Tipo de trabajador no encontrado.", "NOT_FOUND");

        var entity = await _dbContext.EmployeeTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted
                && (!companyId.HasValue || companyId.Value <= 0 || x.CompanyId == null || x.CompanyId == companyId.Value), ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de trabajador no encontrado.", "NOT_FOUND");

        if (IsSystemProtectedEmployeeType(entity))
            return Result<string>.Failure(
                "No se puede eliminar este tipo de trabajador. Este tipo de trabajador es obligatorio por sistema.",
                "CONFLICT");

        var descUpper = entity.Description.Trim().ToUpperInvariant();
        var inUse = await _dbContext.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(e => !e.IsDeleted && e.EmploymentStatus != "TERMINATED"
                && (!companyId.HasValue || companyId.Value <= 0 || e.CompanyId == companyId.Value)
                && e.WorkerType.ToUpper() == descUpper, ct);

        if (inUse)
            return Result<string>.Failure("No se puede eliminar este tipo de trabajador porque está asignado a empleados activos.", "CONFLICT");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Tipo de trabajador eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<PdfTemplateCatalogLegacyDto>>> ListPdfTemplateCatalogLegacyAsync(
        int? companyId,
        string originModule,
        CancellationToken ct = default)
    {
        var normalized = (originModule ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalized))
            return Result<IReadOnlyList<PdfTemplateCatalogLegacyDto>>.Failure("El módulo de origen es requerido.", "VALIDATION_ERROR");

        var templates = await _dbContext.PdfTemplateCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(t => !t.IsDeleted && t.Status == "ACTIVO"
                && t.OriginModule.ToUpper() == normalized
                && (!companyId.HasValue || companyId.Value <= 0 || t.CompanyId == null || t.CompanyId == companyId.Value))
            .OrderBy(t => t.Id)
            .Select(t => new PdfTemplateCatalogLegacyDto(t.Id, t.CompanyId, t.TemplateType, t.Name, t.Description, t.Code, t.OriginModule, t.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PdfTemplateCatalogLegacyDto>>.Success(templates);
    }

    public async Task<Result<PdfTemplateLinkLegacyDto>> AttachPdfTemplateLinkLegacyAsync(
        SavePdfTemplateLinkRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PdfTemplateLinkLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (request.TemplateId <= 0 || request.OriginRecordId <= 0)
            return Result<PdfTemplateLinkLegacyDto>.Failure("Plantilla y registro origen son requeridos.", "VALIDATION_ERROR");

        var template = await _dbContext.PdfTemplateCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == request.TemplateId && !t.IsDeleted && t.Status == "ACTIVO"
                && (t.CompanyId == null || t.CompanyId == request.CompanyId), ct);

        if (template is null)
            return Result<PdfTemplateLinkLegacyDto>.Failure("La plantilla PDF seleccionada no existe.", "NOT_FOUND");

        var originModule = request.OriginModule.Trim().ToUpperInvariant();
        var originTable = request.OriginTableName.Trim();

        var existing = await _dbContext.PdfTemplateAssignmentLinks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => !l.IsDeleted && l.CompanyId == request.CompanyId
                && l.TemplateId == request.TemplateId
                && l.OriginRecordId == request.OriginRecordId
                && l.OriginTableName == originTable, ct);

        if (existing is not null)
            return Result<PdfTemplateLinkLegacyDto>.Success(MapTemplateLinkDto(existing));

        var link = new PdfTemplateAssignmentLink
        {
            CompanyId = request.CompanyId,
            TemplateId = template.Id,
            TemplateType = template.TemplateType,
            TemplateCode = template.Code,
            OriginModule = originModule,
            OriginRecordId = request.OriginRecordId,
            OriginTableName = originTable,
            Status = "ACTIVO",
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.PdfTemplateAssignmentLinks.Add(link);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PdfTemplateLinkLegacyDto>.Success(MapTemplateLinkDto(link));
    }

    public async Task<Result<string>> DeletePdfTemplateLinkLegacyAsync(
        int companyId,
        int linkId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var link = await _dbContext.PdfTemplateAssignmentLinks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.Id == linkId && l.CompanyId == companyId && !l.IsDeleted, ct);

        if (link is null)
            return Result<string>.Failure("Relación de plantilla PDF no encontrada.", "NOT_FOUND");

        link.Status = "ELIMINADO";
        link.IsDeleted = true;
        link.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        link.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Relación de plantilla PDF eliminada.");
    }

    private static bool IsSystemProtectedEmployeeType(EmployeeTypeCatalogRecord entity) =>
        entity.IsSystemRecord || (entity.LegacySystemCode is > 0 and < 9);

    private static EmployeeTypeLegacyDto MapEmployeeTypeDto(
        EmployeeTypeCatalogRecord entity,
        IReadOnlyList<PdfTemplateAssignmentLink> links) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.LegacySystemCode,
            IsSystemProtectedEmployeeType(entity),
            entity.Description,
            entity.Status,
            entity.CreatedAtUtc,
            links.Select(MapTemplateLinkDto).ToList());

    private static PdfTemplateLinkLegacyDto MapTemplateLinkDto(PdfTemplateAssignmentLink link) =>
        new(
            link.Id,
            link.CompanyId,
            link.TemplateId,
            link.TemplateType,
            link.TemplateCode,
            link.OriginModule,
            link.OriginRecordId,
            link.OriginTableName,
            link.Status);
}
