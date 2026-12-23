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

public partial class BeneficiaryMasterService
{
    public async Task<Result<IReadOnlyList<SupplierTypeCatalogLegacyDto>>> ListSupplierTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SupplierTypeCatalogLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.SupplierTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToLowerInvariant();
            query = query.Where(x => x.Name.ToLower().Contains(term) || x.Comment.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.Name)
            .Select(x => new SupplierTypeCatalogLegacyDto(x.Id, x.CompanyId, x.Name, x.Comment, x.Status, string.Empty))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SupplierTypeCatalogLegacyDto>>.Success(items);
    }

    public async Task<Result<SupplierTypeCatalogLegacyDto>> GetSupplierTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SupplierTypeCatalogLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.SupplierTypeCatalogRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id && x.Status == "ACTIVO", cancellationToken);

        if (entity is null)
            return Result<SupplierTypeCatalogLegacyDto>.Failure("No se encontro el tipo de proveedor.", "NOT_FOUND");

        return Result<SupplierTypeCatalogLegacyDto>.Success(
            new SupplierTypeCatalogLegacyDto(entity.Id, entity.CompanyId, entity.Name, entity.Comment, entity.Status, string.Empty));
    }

    public async Task<Result<SupplierTypeCatalogLegacyDto>> SaveSupplierTypeLegacyAsync(
        int companyId,
        SaveSupplierTypeCatalogLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SupplierTypeCatalogLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<SupplierTypeCatalogLegacyDto>.Failure("El nombre del tipo de proveedor es requerido.");

        var normalizedName = request.Nombre.Trim();
        var comment = request.Comentario?.Trim() ?? string.Empty;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var duplicate = await _dbContext.SupplierTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO"
                && x.Name.ToUpper() == normalizedName.ToUpper()
                && (request.Id <= 0 || x.Id != request.Id), cancellationToken);

        if (duplicate)
            return Result<SupplierTypeCatalogLegacyDto>.Failure("El tipo de proveedor ya existe.", "CONFLICT");

        SupplierTypeCatalogRecord? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.SupplierTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.Id, cancellationToken);

            if (entity is null)
                return Result<SupplierTypeCatalogLegacyDto>.Failure("No se encontro el tipo de proveedor.", "NOT_FOUND");
        }

        if (entity is null)
        {
            entity = new SupplierTypeCatalogRecord
            {
                CompanyId = companyId,
                Name = normalizedName,
                Comment = comment,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.SupplierTypeCatalogRecords.Add(entity);
        }
        else
        {
            entity.Name = normalizedName;
            entity.Comment = comment;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SupplierTypeCatalogLegacyDto>.Success(
            new SupplierTypeCatalogLegacyDto(entity.Id, entity.CompanyId, entity.Name, entity.Comment, entity.Status, "Se guardo correctamente."));
    }

    public async Task<Result<string>> DeleteSupplierTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.SupplierTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("No se encontro el tipo de proveedor.", "NOT_FOUND");

        var referencedInVendorDescriptions = await _dbContext.BeneficiaryMasters
            .IgnoreQueryFilters()
            .AnyAsync(b => !b.IsDeleted && b.CompanyId == companyId
                && b.VendorDescription != null && b.VendorDescription.ToUpper() == entity.Name.ToUpper(), cancellationToken);

        if (referencedInVendorDescriptions)
            return Result<string>.Failure("El tipo de proveedor esta asignado a beneficiarios activos.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Se elimino con exito");
    }
}
