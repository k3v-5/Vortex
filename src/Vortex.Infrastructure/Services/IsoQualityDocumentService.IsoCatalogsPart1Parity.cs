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
    // 1. abcDocumentosISODisposicionalTermino.aspx
    // =========================================================================
    public async Task<Result<IsoFinalDispositionLegacyDto>> SaveFinalDispositionLegacyAsync(SaveIsoFinalDispositionLegacyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<IsoFinalDispositionLegacyDto>.Failure("El nombre de la disposición final es requerido.");
        }

        IsoDocumentFinalDispositionCatalog? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _db.IsoDocumentFinalDispositionCatalogs
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, ct);

            if (item == null)
            {
                return Result<IsoFinalDispositionLegacyDto>.Failure($"Disposición final con ID {request.Id.Value} no encontrada.");
            }

            item.Nombre = request.Nombre.Trim().ToUpperInvariant();
            item.Descripcion = request.Descripcion.Trim().ToUpperInvariant();
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            item = new IsoDocumentFinalDispositionCatalog
            {
                CompanyId = request.CompanyId,
                Nombre = request.Nombre.Trim().ToUpperInvariant(),
                Descripcion = request.Descripcion.Trim().ToUpperInvariant(),
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _db.IsoDocumentFinalDispositionCatalogs.Add(item);
        }

        await _db.SaveChangesAsync(ct);

        var dto = new IsoFinalDispositionLegacyDto(
            item.Id,
            item.CompanyId,
            item.Nombre,
            item.Descripcion,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoFinalDispositionLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteFinalDispositionLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentFinalDispositionCatalogs
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<string>.Failure($"Disposición final {id} no encontrada.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;

        await _db.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }

    public async Task<Result<IsoFinalDispositionLegacyDto>> GetFinalDispositionByIdLegacyAsync(int companyId, int id, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentFinalDispositionCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<IsoFinalDispositionLegacyDto>.Failure($"Disposición final {id} no encontrada.");
        }

        var dto = new IsoFinalDispositionLegacyDto(
            item.Id,
            item.CompanyId,
            item.Nombre,
            item.Descripcion,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoFinalDispositionLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<IsoFinalDispositionLegacyDto>>> GetFinalDispositionsLegacyAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _db.IsoDocumentFinalDispositionCatalogs
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.Nombre)
            .Select(d => new IsoFinalDispositionLegacyDto(
                d.Id,
                d.CompanyId,
                d.Nombre,
                d.Descripcion,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<IsoFinalDispositionLegacyDto>>.Success(list);
    }

    // =========================================================================
    // 2. abcDocumentosISOJerarquia.aspx
    // =========================================================================
    public async Task<Result<IsoHierarchyLegacyDto>> SaveHierarchyLegacyAsync(SaveIsoHierarchyLegacyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<IsoHierarchyLegacyDto>.Failure("El nombre del nivel jerárquico es requerido.");
        }

        IsoDocumentHierarchy? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _db.IsoDocumentHierarchies
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, ct);

            if (item == null)
            {
                return Result<IsoHierarchyLegacyDto>.Failure($"Jerarquía ISO con ID {request.Id.Value} no encontrada.");
            }

            item.HierarchyCode = request.Codigo.Trim().ToUpperInvariant();
            item.LevelName = request.Nombre.Trim().ToUpperInvariant();
            item.Description = request.Descripcion.Trim().ToUpperInvariant();
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            item = new IsoDocumentHierarchy
            {
                CompanyId = request.CompanyId,
                HierarchyCode = request.Codigo.Trim().ToUpperInvariant(),
                LevelName = request.Nombre.Trim().ToUpperInvariant(),
                Description = request.Descripcion.Trim().ToUpperInvariant(),
                ProcessArea = "SGC",
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _db.IsoDocumentHierarchies.Add(item);
        }

        await _db.SaveChangesAsync(ct);

        var dto = new IsoHierarchyLegacyDto(
            item.Id,
            item.CompanyId,
            item.HierarchyCode,
            item.LevelName,
            item.Description,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoHierarchyLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteHierarchyLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentHierarchies
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<string>.Failure($"Jerarquía ISO {id} no encontrada.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;

        await _db.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b> {id} </b> fue actualizado!.");
    }

    public async Task<Result<IsoHierarchyLegacyDto>> GetHierarchyByIdLegacyAsync(int companyId, int id, CancellationToken ct = default)
    {
        var item = await _db.IsoDocumentHierarchies
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<IsoHierarchyLegacyDto>.Failure($"Jerarquía ISO {id} no encontrada.");
        }

        var dto = new IsoHierarchyLegacyDto(
            item.Id,
            item.CompanyId,
            item.HierarchyCode,
            item.LevelName,
            item.Description,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<IsoHierarchyLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<IsoHierarchyLegacyDto>>> GetHierarchiesLegacyAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _db.IsoDocumentHierarchies
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.LevelName)
            .Select(d => new IsoHierarchyLegacyDto(
                d.Id,
                d.CompanyId,
                d.HierarchyCode,
                d.LevelName,
                d.Description,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<IsoHierarchyLegacyDto>>.Success(list);
    }
}
