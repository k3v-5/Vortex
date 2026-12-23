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
    private const string MsgSettlementConceptSaveError = "No se pudo guardar, por favor contacte a soporte";
    private const string MsgSettlementConceptSaved = "Guardado Correctamente";
    private const string MsgSettlementConceptDeleteError = "No se pudo eliminar, por favor contacte a soporte";
    private const string MsgSettlementConceptDeleted = "Eliminado Correctamente";

    public async Task<Result<IReadOnlyList<SettlementExpenseConceptLegacyDto>>> GetSettlementExpenseConceptsLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.SettlementExpenseConceptCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(x => x.Code.Contains(term) || x.Concept.Contains(term));
        }

        var items = await query.OrderBy(x => x.Concept).ToListAsync(cancellationToken);
        IReadOnlyList<SettlementExpenseConceptLegacyDto> dtos = items.Select(MapSettlementConceptDto).ToList();
        return Result<IReadOnlyList<SettlementExpenseConceptLegacyDto>>.Success(dtos);
    }

    public async Task<Result<(string Message, SettlementExpenseConceptLegacyDto Data)>> SaveSettlementExpenseConceptLegacyAsync(
        SaveSettlementExpenseConceptLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<(string, SettlementExpenseConceptLegacyDto)>.Failure(MsgSettlementConceptSaveError);

        var code = (request.Code ?? string.Empty).Trim().ToUpperInvariant();
        var concept = (request.Concept ?? string.Empty).Trim().ToUpperInvariant();
        var acct = request.AccountingAccount?.Trim();
        var acctConcept = request.AccountingConcept?.Trim();
        var perceptionFlag = string.Equals(request.PerceptionFlag?.Trim(), "SI", StringComparison.OrdinalIgnoreCase)
            ? "SI"
            : "NO";

        if (string.IsNullOrWhiteSpace(concept)
            || code.Length > 10
            || concept.Length > 30
            || (acct is not null && acct.Length > 20)
            || (acctConcept is not null && acctConcept.Length > 50))
        {
            return Result<(string, SettlementExpenseConceptLegacyDto)>.Failure(MsgSettlementConceptSaveError);
        }

        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        SettlementExpenseConceptCatalogItem entity;

        if (request.Id > 0)
        {
            var existing = await _context.SettlementExpenseConceptCatalogItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (existing is null)
                return Result<(string, SettlementExpenseConceptLegacyDto)>.Failure(MsgSettlementConceptSaveError);

            existing.Code = code;
            existing.Concept = concept;
            existing.AccountingAccount = acct;
            existing.AccountingConcept = acctConcept;
            existing.IsPerception = perceptionFlag == "SI";
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
            entity = existing;
        }
        else
        {
            entity = new SettlementExpenseConceptCatalogItem
            {
                CompanyId = request.CompanyId,
                Code = code,
                Concept = concept,
                AccountingAccount = acct,
                AccountingConcept = acctConcept,
                IsPerception = perceptionFlag == "SI",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.SettlementExpenseConceptCatalogItems.Add(entity);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<(string, SettlementExpenseConceptLegacyDto)>.Success((MsgSettlementConceptSaved, MapSettlementConceptDto(entity)));
    }

    public async Task<Result<string>> DeleteSettlementExpenseConceptLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        var entity = await _context.SettlementExpenseConceptCatalogItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (entity is null)
            return Result<string>.Failure(MsgSettlementConceptDeleteError);

        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(MsgSettlementConceptDeleted);
    }

    private static SettlementExpenseConceptLegacyDto MapSettlementConceptDto(SettlementExpenseConceptCatalogItem e) =>
        new(e.Id, e.CompanyId, e.Code, e.Concept, e.AccountingAccount, e.AccountingConcept, e.IsPerception ? "SI" : "NO", e.IsPerception, e.IsActive);
}
