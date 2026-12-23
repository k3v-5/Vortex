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

public partial class DriverSettlementPayrollService
{
    public async Task<Result<IReadOnlyList<SettlementSupportTypeDto>>> ListSettlementSupportTypesLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SettlementSupportTypeDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.SettlementSupportTypeCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(x => x.Code.Contains(term) || x.ConceptDescription.Contains(term));
        }

        IReadOnlyList<SettlementSupportTypeDto> list = await query
            .OrderBy(x => x.ConceptDescription)
            .Select(x => new SettlementSupportTypeDto(x.Id, x.CompanyId, x.Code, x.ConceptDescription, x.ExpenseConceptId, x.Status))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SettlementSupportTypeDto>>.Success(list);
    }

    public async Task<Result<SettlementSupportTypeDto>> GetSettlementSupportTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SettlementSupportTypeDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.SettlementSupportTypeCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO", cancellationToken);

        return entity is null
            ? Result<SettlementSupportTypeDto>.Failure("Tipo de apoyo no encontrado.", "NOT_FOUND")
            : Result<SettlementSupportTypeDto>.Success(MapSupportTypeDto(entity));
    }

    public async Task<Result<SettlementSupportTypeDto>> SaveSettlementSupportTypeLegacyAsync(
        int companyId,
        SaveSettlementSupportTypeRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var effectiveCompanyId = companyId > 0 ? companyId : request.CompanyId;
        if (effectiveCompanyId <= 0)
            return Result<SettlementSupportTypeDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var upperCode = request.Code.Trim().ToUpperInvariant();
        var upperConcept = request.ConceptDescription.Trim().ToUpperInvariant();
        var editingId = request.Id ?? 0;

        var duplicateCode = await _context.SettlementSupportTypeCatalogItems
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.CompanyId == effectiveCompanyId &&
                !x.IsDeleted &&
                x.Status == "ACTIVO" &&
                x.Id != editingId &&
                x.Code == upperCode, cancellationToken);

        if (duplicateCode)
            return Result<SettlementSupportTypeDto>.Failure($"El código de tipo de apoyo {upperCode} ya existe.", "DUPLICATE_CODE");

        var actor = string.IsNullOrWhiteSpace(user) ? (string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()) : user.Trim();
        var now = DateTime.UtcNow;
        SettlementSupportTypeCatalogItem? entity;

        if (editingId > 0)
        {
            entity = await _context.SettlementSupportTypeCatalogItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == editingId && x.CompanyId == effectiveCompanyId && !x.IsDeleted, cancellationToken);
            if (entity is null)
                return Result<SettlementSupportTypeDto>.Failure("Tipo de apoyo no encontrado.", "NOT_FOUND");

            entity.Code = upperCode;
            entity.ConceptDescription = upperConcept;
            entity.ExpenseConceptId = request.ExpenseConceptId;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new SettlementSupportTypeCatalogItem
            {
                CompanyId = effectiveCompanyId,
                Code = upperCode,
                ConceptDescription = upperConcept,
                ExpenseConceptId = request.ExpenseConceptId,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.SettlementSupportTypeCatalogItems.Add(entity);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<SettlementSupportTypeDto>.Success(MapSupportTypeDto(entity));
    }

    public async Task<Result<string>> DeleteSettlementSupportTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.SettlementSupportTypeCatalogItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("Tipo de apoyo no encontrado.", "NOT_FOUND");

        entity.Status = "BAJA";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Tipo de apoyo eliminado correctamente.");
    }

    private static SettlementSupportTypeDto MapSupportTypeDto(SettlementSupportTypeCatalogItem e) =>
        new(e.Id, e.CompanyId, e.Code, e.ConceptDescription, e.ExpenseConceptId, e.Status);
}
