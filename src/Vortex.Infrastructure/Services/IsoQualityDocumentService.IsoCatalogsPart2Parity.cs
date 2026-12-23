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

public partial class IsoQualityDocumentService
{
    // =========================================================================
    // 3. abcDocumentosISORegistroSinControl.aspx
    // =========================================================================
    public async Task<Result<IsoUncontrolledCopyCatalogLegacyDto>> SaveUncontrolledCopyCatalogLegacyAsync(SaveIsoUncontrolledCopyCatalogLegacyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<IsoUncontrolledCopyCatalogLegacyDto>.Failure("El nombre del registro de control es requerido.");
        }

        IsoDocumentUncontrolledCopyControlCatalog? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _db.IsoDocumentUncontrolledCopyControlCatalogs
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, ct);

            if (item == null)
            {
                return Result<IsoUncontrolledCopyCatalogLegacyDto>.Failure($"Registro de control con ID {request.Id.Value} no encontrado.");
            }

            item.Nombre = request.Nombre.Trim().ToUpperInvariant();
            item.Descripcion = request.Descripcion.Trim().ToUpperInvariant();
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            item = new IsoDocumentUncontrolledCopyControlCatalog
            {
                CompanyId = request.CompanyId,
                Nombre = request.Nombre.Trim().ToUpperInvariant(),
                Descripcion = request.Descripcion.Trim().ToUpperInvariant(),
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _db.IsoDocumentUncontrolledCopyControlCatalogs.Add(item);
        }

        await _db.SaveChangesAsync(ct);

        var dto = new IsoUncontrolledCopyCatalogLegacyDto(
            item.Id,
            item.CompanyId,
            item.Nombre,
            item.Descripcion,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoUncontrolledCopyCatalogLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteUncontrolledCopyCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentUncontrolledCopyControlCatalogs
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<string>.Failure($"Registro de control {id} no encontrado.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;

        await _db.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b> {id} </b> fue actualizado!.");
    }

    public async Task<Result<IsoUncontrolledCopyCatalogLegacyDto>> GetUncontrolledCopyCatalogByIdLegacyAsync(int companyId, int id, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentUncontrolledCopyControlCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<IsoUncontrolledCopyCatalogLegacyDto>.Failure($"Registro de control {id} no encontrado.");
        }

        var dto = new IsoUncontrolledCopyCatalogLegacyDto(
            item.Id,
            item.CompanyId,
            item.Nombre,
            item.Descripcion,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoUncontrolledCopyCatalogLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<IsoUncontrolledCopyCatalogLegacyDto>>> GetUncontrolledCopyCatalogsLegacyAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _db.IsoDocumentUncontrolledCopyControlCatalogs
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.Nombre)
            .Select(d => new IsoUncontrolledCopyCatalogLegacyDto(
                d.Id,
                d.CompanyId,
                d.Nombre,
                d.Descripcion,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<IsoUncontrolledCopyCatalogLegacyDto>>.Success(list);
    }

    // =========================================================================
    // 4. abcDocumentosISOTiempoRetencion.aspx
    // =========================================================================
    public async Task<Result<IsoRetentionTimeLegacyDto>> SaveRetentionTimeLegacyAsync(SaveIsoRetentionTimeLegacyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<IsoRetentionTimeLegacyDto>.Failure("El nombre del tiempo de retención es requerido.");
        }

        IsoDocumentRetentionPolicy? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _db.IsoDocumentRetentionPolicies
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, ct);

            if (item == null)
            {
                return Result<IsoRetentionTimeLegacyDto>.Failure($"Tiempo de retención con ID {request.Id.Value} no encontrado.");
            }

            item.PolicyCode = request.Codigo.Trim().ToUpperInvariant();
            item.PolicyName = request.Nombre.Trim().ToUpperInvariant();
            item.Description = request.Descripcion.Trim().ToUpperInvariant();
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            item = new IsoDocumentRetentionPolicy
            {
                CompanyId = request.CompanyId,
                PolicyCode = request.Codigo.Trim().ToUpperInvariant(),
                PolicyName = request.Nombre.Trim().ToUpperInvariant(),
                Description = request.Descripcion.Trim().ToUpperInvariant(),
                ActiveArchiveYears = 5,
                InactiveArchiveYears = 5,
                FinalDispositionMethod = "DestruccionSegura",
                LegalBasis = "ISO 9001:2015",
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _db.IsoDocumentRetentionPolicies.Add(item);
        }

        await _db.SaveChangesAsync(ct);

        var dto = new IsoRetentionTimeLegacyDto(
            item.Id,
            item.CompanyId,
            item.PolicyCode,
            item.PolicyName,
            item.Description,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoRetentionTimeLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteRetentionTimeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentRetentionPolicies
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<string>.Failure($"Tiempo de retención {id} no encontrado.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;

        await _db.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b> {id} </b> fue actualizado!.");
    }

    public async Task<Result<IsoRetentionTimeLegacyDto>> GetRetentionTimeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentRetentionPolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<IsoRetentionTimeLegacyDto>.Failure($"Tiempo de retención {id} no encontrado.");
        }

        var dto = new IsoRetentionTimeLegacyDto(
            item.Id,
            item.CompanyId,
            item.PolicyCode,
            item.PolicyName,
            item.Description,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoRetentionTimeLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<IsoRetentionTimeLegacyDto>>> GetRetentionTimesLegacyAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _db.IsoDocumentRetentionPolicies
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.PolicyName)
            .Select(d => new IsoRetentionTimeLegacyDto(
                d.Id,
                d.CompanyId,
                d.PolicyCode,
                d.PolicyName,
                d.Description,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<IsoRetentionTimeLegacyDto>>.Success(list);
    }

    // =========================================================================
    // 5. abcDocumentosISOTipoDocumento.aspx
    // =========================================================================
    public async Task<Result<IsoDocumentTypeLegacyDto>> SaveDocumentTypeLegacyAsync(SaveIsoDocumentTypeLegacyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<IsoDocumentTypeLegacyDto>.Failure("El nombre del tipo de documento es requerido.");
        }

        IsoDocumentTypeCatalog? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _db.IsoDocumentTypeCatalogs
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, ct);

            if (item == null)
            {
                return Result<IsoDocumentTypeLegacyDto>.Failure($"Tipo de documento con ID {request.Id.Value} no encontrado.");
            }

            item.TypeCode = request.Codigo.Trim().ToUpperInvariant();
            item.TypeName = request.Nombre.Trim().ToUpperInvariant();
            item.Description = request.Descripcion.Trim().ToUpperInvariant();
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            item = new IsoDocumentTypeCatalog
            {
                CompanyId = request.CompanyId,
                TypeCode = request.Codigo.Trim().ToUpperInvariant(),
                TypeName = request.Nombre.Trim().ToUpperInvariant(),
                Description = request.Descripcion.Trim().ToUpperInvariant(),
                HierarchyRank = 1,
                MandatoryApprovalFlow = true,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _db.IsoDocumentTypeCatalogs.Add(item);
        }

        await _db.SaveChangesAsync(ct);

        var dto = new IsoDocumentTypeLegacyDto(
            item.Id,
            item.CompanyId,
            item.TypeCode,
            item.TypeName,
            item.Description,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoDocumentTypeLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteDocumentTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentTypeCatalogs
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<string>.Failure($"Tipo de documento {id} no encontrado.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;

        await _db.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b> {id} </b> fue actualizado!.");
    }

    public async Task<Result<IsoDocumentTypeLegacyDto>> GetDocumentTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentTypeCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<IsoDocumentTypeLegacyDto>.Failure($"Tipo de documento {id} no encontrado.");
        }

        var dto = new IsoDocumentTypeLegacyDto(
            item.Id,
            item.CompanyId,
            item.TypeCode,
            item.TypeName,
            item.Description,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoDocumentTypeLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<IsoDocumentTypeLegacyDto>>> GetDocumentTypesLegacyAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _db.IsoDocumentTypeCatalogs
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.TypeName)
            .Select(d => new IsoDocumentTypeLegacyDto(
                d.Id,
                d.CompanyId,
                d.TypeCode,
                d.TypeName,
                d.Description,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<IsoDocumentTypeLegacyDto>>.Success(list);
    }
}
