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
    private int ResolveGovernanceCompanyId(int? companyId) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : CurrentCompanyId;

    public async Task<Result<CorporateCompanyGroupLegacyDto>> GetCompanyGroupLegacyByIdAsync(
        int id,
        int? companyId,
        CancellationToken ct = default)
    {
        var cid = ResolveGovernanceCompanyId(companyId);
        var entity = await _dbContext.CorporateCompanyGroups
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && e.CompanyId == cid && !e.IsDeleted, ct);

        if (entity is null)
            return Result<CorporateCompanyGroupLegacyDto>.Failure("Grupo de empresas no encontrado.");

        return Result<CorporateCompanyGroupLegacyDto>.Success(MapCompanyGroupLegacyDto(entity, string.Empty));
    }

    public async Task<Result<CorporateCompanyGroupLegacyDto>> SaveCompanyGroupLegacyAsync(
        SaveCorporateCompanyGroupLegacyRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.GroupName))
            return Result<CorporateCompanyGroupLegacyDto>.Failure("El campo Nombre es requerido.");
        if (string.IsNullOrWhiteSpace(request.GroupType))
            return Result<CorporateCompanyGroupLegacyDto>.Failure("El campo Tipo es requerido.");
        if (string.IsNullOrWhiteSpace(request.Description))
            return Result<CorporateCompanyGroupLegacyDto>.Failure("El campo Descripcion es requerido.");

        var cid = ResolveGovernanceCompanyId(request.CompanyId);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var normalizedName = request.GroupName.Trim().ToUpperInvariant();
        var normalizedType = request.GroupType.Trim().ToUpperInvariant();
        var normalizedDescription = request.Description.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var activeDuplicate = await _dbContext.CorporateCompanyGroups
            .IgnoreQueryFilters()
            .AnyAsync(
                e => e.CompanyId == cid
                    && !e.IsDeleted
                    && e.GroupName.ToUpper() == normalizedName
                    && (!request.Id.HasValue || request.Id.Value <= 0 || e.Id != request.Id.Value),
                ct);

        if (activeDuplicate)
            return Result<CorporateCompanyGroupLegacyDto>.Failure("Grupo ya registrado, cambie el nombre.");

        CorporateCompanyGroup? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.CorporateCompanyGroups
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == request.Id.Value && e.CompanyId == cid, ct);
        }
        else
        {
            entity = await _dbContext.CorporateCompanyGroups
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.CompanyId == cid && e.IsDeleted && e.GroupName.ToUpper() == normalizedName, ct);
        }

        if (entity is null)
        {
            var code = string.IsNullOrWhiteSpace(request.GroupCode)
                ? $"GE-{cid}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 100000}"
                : request.GroupCode.Trim().ToUpperInvariant();

            entity = new CorporateCompanyGroup
            {
                CompanyId = cid,
                GroupCode = code,
                GroupName = normalizedName,
                GroupType = normalizedType,
                Description = normalizedDescription,
                ShareData = request.ShareData,
                ShareCompanies = request.ShareCompanies,
                Status = "ACTIVO",
                IsDeleted = false,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.CorporateCompanyGroups.Add(entity);
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(request.GroupCode))
                entity.GroupCode = request.GroupCode.Trim().ToUpperInvariant();

            entity.GroupName = normalizedName;
            entity.GroupType = normalizedType;
            entity.Description = normalizedDescription;
            entity.ShareData = request.ShareData;
            entity.ShareCompanies = request.ShareCompanies;
            entity.Status = "ACTIVO";
            entity.IsDeleted = false;
            entity.DeletedAtUtc = null;
            entity.DeletedBy = null;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CorporateCompanyGroupLegacyDto>.Success(MapCompanyGroupLegacyDto(entity, "Guardado correctamente"));
    }

    public async Task<Result<CorporateCompanyGroupLegacyDto>> ChangeCompanyGroupStatusLegacyAsync(
        int id,
        ChangeCorporateCompanyGroupStatusRequest request,
        CancellationToken ct = default)
    {
        var cid = ResolveGovernanceCompanyId(request.CompanyId);
        var entity = await _dbContext.CorporateCompanyGroups
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.Id == id && e.CompanyId == cid && !e.IsDeleted, ct);

        if (entity is null)
            return Result<CorporateCompanyGroupLegacyDto>.Failure("Grupo de empresas no encontrado.");

        var normalizedStatus = (request.Status ?? string.Empty).Trim().ToUpperInvariant();
        if (normalizedStatus != "ACTIVO" && normalizedStatus != "INACTIVO")
            return Result<CorporateCompanyGroupLegacyDto>.Failure("Estatus inválido. Use ACTIVO o INACTIVO.");

        entity.Status = normalizedStatus;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<CorporateCompanyGroupLegacyDto>.Success(MapCompanyGroupLegacyDto(entity, "Estatus actualizado correctamente."));
    }

    public async Task<Result<string>> DeleteCompanyGroupLegacyAsync(
        int id,
        int? companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = ResolveGovernanceCompanyId(companyId);
        var entity = await _dbContext.CorporateCompanyGroups
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.Id == id && e.CompanyId == cid && !e.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("No se pudo eliminar el grupo empresa, por favor, vuelva a intentar mas tarde o contacte a soporte.");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Eliminado correctamente");
    }

    public async Task<Result<IReadOnlyList<AttachmentTypeGroupCatalogDto>>> GetAttachmentTypeGroupsLegacyAsync(
        int? companyId,
        string? filter,
        CancellationToken ct = default)
    {
        var cid = ResolveGovernanceCompanyId(companyId);
        var query = _dbContext.AttachmentTypeGroupCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.CompanyId == cid && !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(e => e.Name.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(e => e.SortOrder)
            .ThenBy(e => e.Name)
            .Select(e => new AttachmentTypeGroupCatalogDto(e.Id, e.CompanyId, e.Name, e.Status, e.SortOrder, e.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AttachmentTypeGroupCatalogDto>>.Success(items);
    }

    public async Task<Result<AttachmentTypeGroupCatalogDto>> GetAttachmentTypeGroupLegacyByIdAsync(
        int id,
        int? companyId,
        CancellationToken ct = default)
    {
        var cid = ResolveGovernanceCompanyId(companyId);
        var entity = await _dbContext.AttachmentTypeGroupCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && e.CompanyId == cid && !e.IsDeleted, ct);

        if (entity is null)
            return Result<AttachmentTypeGroupCatalogDto>.Failure("Grupo tipo de adjunto no encontrado.");

        return Result<AttachmentTypeGroupCatalogDto>.Success(
            new AttachmentTypeGroupCatalogDto(entity.Id, entity.CompanyId, entity.Name, entity.Status, entity.SortOrder, entity.CreatedAtUtc));
    }

    public async Task<Result<AttachmentTypeGroupCatalogDto>> SaveAttachmentTypeGroupLegacyAsync(
        SaveAttachmentTypeGroupRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<AttachmentTypeGroupCatalogDto>.Failure("El nombre del grupo es requerido.");

        var status = (request.Status ?? string.Empty).Trim().ToUpperInvariant();
        if (status != "ACTIVO" && status != "ELIMINADO")
            return Result<AttachmentTypeGroupCatalogDto>.Failure("estatus es requerido.");

        if (request.SortOrder <= 0)
            return Result<AttachmentTypeGroupCatalogDto>.Failure("Orden es requerido.");

        var cid = ResolveGovernanceCompanyId(request.CompanyId);
        var normalizedName = request.Name.Trim();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        var duplicate = await _dbContext.AttachmentTypeGroupCatalogItems
            .IgnoreQueryFilters()
            .AnyAsync(
                e => e.CompanyId == cid
                    && !e.IsDeleted
                    && e.Name.ToUpper() == normalizedName.ToUpper()
                    && (!request.Id.HasValue || request.Id.Value <= 0 || e.Id != request.Id.Value),
                ct);

        if (duplicate)
            return Result<AttachmentTypeGroupCatalogDto>.Failure("El grupo tipo de adjunto ya existe.");

        AttachmentTypeGroupCatalogItem? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.AttachmentTypeGroupCatalogItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == request.Id.Value && e.CompanyId == cid && !e.IsDeleted, ct);
        }

        if (entity is null)
        {
            entity = new AttachmentTypeGroupCatalogItem
            {
                CompanyId = cid,
                Name = normalizedName,
                Status = status,
                SortOrder = request.SortOrder,
                IsDeleted = status == "ELIMINADO",
                DeletedAtUtc = status == "ELIMINADO" ? now : null,
                DeletedBy = status == "ELIMINADO" ? actor : null,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.AttachmentTypeGroupCatalogItems.Add(entity);
        }
        else
        {
            entity.Name = normalizedName;
            entity.Status = status;
            entity.SortOrder = request.SortOrder;
            entity.IsDeleted = status == "ELIMINADO";
            entity.DeletedAtUtc = status == "ELIMINADO" ? now : null;
            entity.DeletedBy = status == "ELIMINADO" ? actor : null;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<AttachmentTypeGroupCatalogDto>.Success(
            new AttachmentTypeGroupCatalogDto(entity.Id, entity.CompanyId, entity.Name, entity.Status, entity.SortOrder, entity.CreatedAtUtc));
    }

    public async Task<Result<string>> DeleteAttachmentTypeGroupLegacyAsync(
        int id,
        int? companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = ResolveGovernanceCompanyId(companyId);
        var entity = await _dbContext.AttachmentTypeGroupCatalogItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.Id == id && e.CompanyId == cid && !e.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El Registro {id} fue Eliminado !.");
    }

    private static CorporateCompanyGroupLegacyDto MapCompanyGroupLegacyDto(CorporateCompanyGroup entity, string message) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.GroupCode,
            entity.GroupName,
            entity.GroupType,
            entity.Description,
            entity.ShareData,
            entity.ShareCompanies,
            entity.Status,
            message,
            entity.CreatedAtUtc);
}
