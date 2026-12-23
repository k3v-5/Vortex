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
    public async Task<Result<IReadOnlyList<CompanyGroupTypeLegacyDto>>> ListCompanyGroupTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CompanyGroupTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.CompanyGroupTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Name.ToLower().Contains(term) ||
                x.Description.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.Name)
            .Select(x => new CompanyGroupTypeLegacyDto(
                x.Id,
                x.CompanyId,
                x.Name,
                x.Description,
                x.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CompanyGroupTypeLegacyDto>>.Success(items);
    }

    public async Task<Result<CompanyGroupTypeLegacyDto>> GetCompanyGroupTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CompanyGroupTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.CompanyGroupTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO" && x.Id == id, ct);

        if (entity is null)
            return Result<CompanyGroupTypeLegacyDto>.Failure("Tipo de grupo empresa no encontrado.", "NOT_FOUND");

        return Result<CompanyGroupTypeLegacyDto>.Success(MapCompanyGroupTypeDto(entity, string.Empty));
    }

    public async Task<Result<CompanyGroupTypeLegacyDto>> SaveCompanyGroupTypeLegacyAsync(
        int companyId,
        SaveCompanyGroupTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CompanyGroupTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<CompanyGroupTypeLegacyDto>.Failure("El campo Nombre es requerido.");
        if (string.IsNullOrWhiteSpace(request.Descripcion))
            return Result<CompanyGroupTypeLegacyDto>.Failure("El campo Descripcion es requerido.");

        var normalizedName = request.Nombre.Trim().ToUpperInvariant();
        var normalizedDesc = request.Descripcion.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        // Paridad con stp_ValidaTipoGrupoEmpresa_Existente y stp_CambiaEstatusTipoGrupoEmpresa
        var existingByName = await _dbContext.CompanyGroupTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Name.ToUpper() == normalizedName, ct);

        if (request.Id <= 0 && existingByName is not null && !existingByName.IsDeleted && existingByName.Status == "ACTIVO")
            return Result<CompanyGroupTypeLegacyDto>.Failure("Tipo ya registrado, cambie el nombre.", "CONFLICT");

        if (request.Id > 0 && existingByName is not null && !existingByName.IsDeleted && existingByName.Status == "ACTIVO" && existingByName.Id != request.Id)
            return Result<CompanyGroupTypeLegacyDto>.Failure("Tipo ya registrado, cambie el nombre.", "CONFLICT");

        CompanyGroupTypeCatalogRecord entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.CompanyGroupTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
                return Result<CompanyGroupTypeLegacyDto>.Failure("Tipo de grupo empresa no encontrado.", "NOT_FOUND");

            entity.Name = normalizedName;
            entity.Description = normalizedDesc;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else if (existingByName is not null)
        {
            // Reactivación automática desde registro ELIMINADO
            entity = existingByName;
            entity.IsDeleted = false;
            entity.DeletedAtUtc = null;
            entity.DeletedBy = null;
            entity.Status = "ACTIVO";
            entity.Name = normalizedName;
            entity.Description = normalizedDesc;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new CompanyGroupTypeCatalogRecord
            {
                CompanyId = companyId,
                Name = normalizedName,
                Description = normalizedDesc,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };

            await _dbContext.CompanyGroupTypeCatalogRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyGroupTypeLegacyDto>.Success(MapCompanyGroupTypeDto(entity, "Guardado correctamente"));
    }

    public async Task<Result<string>> DeleteCompanyGroupTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.CompanyGroupTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO" && x.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de grupo empresa no encontrado.", "NOT_FOUND");

        var isReferenced = await _dbContext.CorporateCompanyGroups
            .IgnoreQueryFilters()
            .AnyAsync(g => !g.IsDeleted && g.CompanyId == companyId && g.GroupType.ToUpper() == entity.Name.ToUpper(), ct);

        if (isReferenced)
            return Result<string>.Failure("No se puede eliminar el tipo porque está asignado a grupos de empresas activos.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado correctamente");
    }

    private static CompanyGroupTypeLegacyDto MapCompanyGroupTypeDto(CompanyGroupTypeCatalogRecord entity, string message) =>
        new(entity.Id, entity.CompanyId, entity.Name, entity.Description, entity.Status, message);
}
