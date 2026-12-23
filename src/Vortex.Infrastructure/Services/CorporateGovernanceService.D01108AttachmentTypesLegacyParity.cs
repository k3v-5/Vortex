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
    public async Task<Result<IReadOnlyList<DocumentAttachmentTypeCatalogLegacyDto>>> ListDocumentAttachmentTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DocumentAttachmentTypeCatalogLegacyDto>>.Failure("Empresa requerida.");

        var groups = await _dbContext.AttachmentTypeGroupCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(g => !g.IsDeleted && g.CompanyId == companyId)
            .ToDictionaryAsync(g => g.Id, g => g.Name, ct);

        var query = _dbContext.DocumentAttachmentTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToLowerInvariant();
            query = query.Where(x => x.ShortName.ToLower().Contains(term));
        }

        var rows = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.ShortName)
            .ToListAsync(ct);

        var result = rows.Select(x => new DocumentAttachmentTypeCatalogLegacyDto(
            x.Id,
            x.CompanyId,
            x.ShortName,
            x.CatalogId,
            x.GroupId,
            x.GroupId.HasValue && groups.TryGetValue(x.GroupId.Value, out var gn) ? gn : null,
            x.DaysLimit,
            x.DisplayOrder,
            x.ShowInDispatch,
            x.ShowInOperations,
            x.Comments,
            x.Status,
            string.Empty)).ToList();

        return Result<IReadOnlyList<DocumentAttachmentTypeCatalogLegacyDto>>.Success(result);
    }

    public async Task<Result<DocumentAttachmentTypeCatalogLegacyDto>> GetDocumentAttachmentTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DocumentAttachmentTypeCatalogLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.DocumentAttachmentTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id && x.Status == "ACTIVO", ct);

        if (entity is null)
            return Result<DocumentAttachmentTypeCatalogLegacyDto>.Failure("Tipo de adjunto no encontrado.", "NOT_FOUND");

        string? groupName = null;
        if (entity.GroupId.HasValue)
        {
            groupName = await _dbContext.AttachmentTypeGroupCatalogItems
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(g => !g.IsDeleted && g.CompanyId == companyId && g.Id == entity.GroupId.Value)
                .Select(g => g.Name)
                .FirstOrDefaultAsync(ct);
        }

        return Result<DocumentAttachmentTypeCatalogLegacyDto>.Success(new DocumentAttachmentTypeCatalogLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ShortName,
            entity.CatalogId,
            entity.GroupId,
            groupName,
            entity.DaysLimit,
            entity.DisplayOrder,
            entity.ShowInDispatch,
            entity.ShowInOperations,
            entity.Comments,
            entity.Status,
            string.Empty));
    }

    public async Task<Result<DocumentAttachmentTypeCatalogLegacyDto>> SaveDocumentAttachmentTypeLegacyAsync(
        int companyId,
        SaveDocumentAttachmentTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DocumentAttachmentTypeCatalogLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.NombreCorto))
            return Result<DocumentAttachmentTypeCatalogLegacyDto>.Failure("El nombre corto es requerido.");

        string? groupName = null;
        if (request.IdNombreGrupo.HasValue && request.IdNombreGrupo.Value > 0)
        {
            var group = await _dbContext.AttachmentTypeGroupCatalogItems
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(g => !g.IsDeleted && g.CompanyId == companyId && g.Id == request.IdNombreGrupo.Value, ct);

            if (group is null)
                return Result<DocumentAttachmentTypeCatalogLegacyDto>.Failure("El grupo de tipo de adjunto especificado no existe.", "NOT_FOUND");

            groupName = group.Name;
        }

        var normalizedName = request.NombreCorto.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var duplicate = await _dbContext.DocumentAttachmentTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO"
                && x.ShortName.ToUpper() == normalizedName.ToUpper()
                && (request.Id <= 0 || x.Id != request.Id), ct);

        if (duplicate)
            return Result<DocumentAttachmentTypeCatalogLegacyDto>.Failure($"El tipo de adjunto '{normalizedName}' ya existe.", "CONFLICT");

        DocumentAttachmentTypeCatalogRecord? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.DocumentAttachmentTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.Id, ct);

            if (entity is null)
                return Result<DocumentAttachmentTypeCatalogLegacyDto>.Failure("Tipo de adjunto no encontrado.", "NOT_FOUND");
        }

        if (entity is null)
        {
            entity = new DocumentAttachmentTypeCatalogRecord
            {
                CompanyId = companyId,
                ShortName = normalizedName,
                CatalogId = request.Catalogo,
                GroupId = request.IdNombreGrupo is > 0 ? request.IdNombreGrupo : null,
                DaysLimit = request.LimiteDias,
                DisplayOrder = request.OrdenAparicion,
                ShowInDispatch = request.MostrarEnDespacho,
                ShowInOperations = request.MostrarEnOperaciones,
                Comments = request.Comments?.Trim(),
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.DocumentAttachmentTypeCatalogRecords.Add(entity);
        }
        else
        {
            entity.ShortName = normalizedName;
            entity.CatalogId = request.Catalogo;
            entity.GroupId = request.IdNombreGrupo is > 0 ? request.IdNombreGrupo : null;
            entity.DaysLimit = request.LimiteDias;
            entity.DisplayOrder = request.OrdenAparicion;
            entity.ShowInDispatch = request.MostrarEnDespacho;
            entity.ShowInOperations = request.MostrarEnOperaciones;
            entity.Comments = request.Comments?.Trim();
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<DocumentAttachmentTypeCatalogLegacyDto>.Success(new DocumentAttachmentTypeCatalogLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ShortName,
            entity.CatalogId,
            entity.GroupId,
            groupName,
            entity.DaysLimit,
            entity.DisplayOrder,
            entity.ShowInDispatch,
            entity.ShowInOperations,
            entity.Comments,
            entity.Status,
            "Tipo de Adjunto guardado."));
    }

    public async Task<Result<string>> DeleteDocumentAttachmentTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.DocumentAttachmentTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de adjunto no encontrado.", "NOT_FOUND");

        var inUseByBeneficiaries = await _dbContext.BeneficiaryDocumentAttachments
            .IgnoreQueryFilters()
            .AnyAsync(d => !d.IsDeleted && d.CompanyId == companyId && d.DocumentType.ToUpper() == entity.ShortName.ToUpper(), ct);

        if (inUseByBeneficiaries)
            return Result<string>.Failure("El tipo de adjunto tiene documentos registrados activos y no puede eliminarse.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Tipo de Adjunto eliminado correctamente.");
    }
}
