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

public partial class CommercialChannelsExecutiveService
{
    public async Task<Result<IReadOnlyList<ReturnTypeCatalogLegacyDto>>> ListReturnTypesCatalogLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ReturnTypeCatalogLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.CommercialReturnReasons
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != "ELIMINADO");

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.ReturnTypeName.ToLower().Contains(term) ||
                x.ReturnTypeCode.ToLower().Contains(term) ||
                x.Category.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.ReturnTypeName)
            .Select(x => new ReturnTypeCatalogLegacyDto(
                x.Id,
                x.CompanyId,
                x.ReturnTypeCode,
                x.ReturnTypeName,
                x.Category,
                x.GeneratesCreditNote,
                x.RequiresClaimInspection,
                x.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ReturnTypeCatalogLegacyDto>>.Success(items);
    }

    public async Task<Result<ReturnTypeCatalogLegacyDto>> GetReturnTypeCatalogLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReturnTypeCatalogLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.CommercialReturnReasons
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != "ELIMINADO" && x.Id == id, ct);

        if (entity is null)
            return Result<ReturnTypeCatalogLegacyDto>.Failure("Tipo de devolución no encontrado.", "NOT_FOUND");

        return Result<ReturnTypeCatalogLegacyDto>.Success(MapReturnTypeCatalogLegacyDto(entity, string.Empty));
    }

    public async Task<Result<ReturnTypeCatalogLegacyDto>> SaveReturnTypeCatalogLegacyAsync(
        int companyId,
        SaveReturnTypeCatalogLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReturnTypeCatalogLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<ReturnTypeCatalogLegacyDto>.Failure("Favor de capturar el Nombre.");

        var normalizedName = request.Nombre.Trim().ToUpperInvariant();
        var normalizedCategory = string.IsNullOrWhiteSpace(request.Category)
            ? "OPERATIVA"
            : request.Category.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var duplicate = await _dbContext.CommercialReturnReasons
            .IgnoreQueryFilters()
            .AnyAsync(
                x => !x.IsDeleted
                     && x.CompanyId == companyId
                     && x.Status != "ELIMINADO"
                     && x.ReturnTypeName.ToUpper() == normalizedName
                     && x.Id != request.Id,
                ct);

        if (duplicate)
            return Result<ReturnTypeCatalogLegacyDto>.Failure($"Ya existe un tipo de devolución con nombre '{normalizedName}'.", "CONFLICT");

        CommercialReturnReason entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.CommercialReturnReasons
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != "ELIMINADO" && x.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
                return Result<ReturnTypeCatalogLegacyDto>.Failure("Tipo de devolución no encontrado.", "NOT_FOUND");

            entity.ReturnTypeName = normalizedName;
            if (!string.IsNullOrWhiteSpace(request.Code))
                entity.ReturnTypeCode = request.Code.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(request.Category))
                entity.Category = normalizedCategory;
            entity.GeneratesCreditNote = request.GeneratesCreditNote;
            entity.RequiresClaimInspection = request.RequiresClaimInspection;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var nextSeq = await _dbContext.CommercialReturnReasons
                .IgnoreQueryFilters()
                .CountAsync(x => x.CompanyId == companyId, ct) + 1;
            var code = string.IsNullOrWhiteSpace(request.Code)
                ? $"DEV-{nextSeq:0000}"
                : request.Code.Trim().ToUpperInvariant();

            entity = new CommercialReturnReason
            {
                CompanyId = companyId,
                ReturnTypeCode = code,
                ReturnTypeName = normalizedName,
                Category = normalizedCategory,
                GeneratesCreditNote = request.GeneratesCreditNote,
                RequiresClaimInspection = request.RequiresClaimInspection,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };

            await _dbContext.CommercialReturnReasons.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ReturnTypeCatalogLegacyDto>.Success(
            MapReturnTypeCatalogLegacyDto(entity, "Registro guardado correctamente"));
    }

    public async Task<Result<string>> DeleteReturnTypeCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.CommercialReturnReasons
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != "ELIMINADO" && x.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de devolución no encontrado.", "NOT_FOUND");

        var isReferenced = await _dbContext.ReturnOrderLegacyExtensions
            .IgnoreQueryFilters()
            .AnyAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.ReturnTypeId == id, ct);

        if (isReferenced)
            return Result<string>.Failure("No se puede eliminar el tipo de devolución porque está asignado a devoluciones activas.", "CONFLICT");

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

    private static ReturnTypeCatalogLegacyDto MapReturnTypeCatalogLegacyDto(CommercialReturnReason entity, string message) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.ReturnTypeCode,
            entity.ReturnTypeName,
            entity.Category,
            entity.GeneratesCreditNote,
            entity.RequiresClaimInspection,
            entity.Status,
            message);
}
