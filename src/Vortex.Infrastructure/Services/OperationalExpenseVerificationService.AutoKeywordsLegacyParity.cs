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

public partial class OperationalExpenseVerificationService
{
    public async Task<Result<IReadOnlyList<AutoKeywordRuleLegacyDto>>> ListAutoKeywordRulesLegacyAsync(
        int companyId,
        string? tipo = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AutoKeywordRuleLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.CfdiAutoKeywordRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(k => k.CompanyId == companyId && !k.IsDeleted);

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            var tipoFilter = tipo.Trim().ToUpperInvariant();
            query = query.Where(k => k.ExpenseTypeClassification.ToUpper() == tipoFilter);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(k =>
                k.KeywordPattern.ToUpper().Contains(term) ||
                k.ExpenseTypeClassification.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(k => k.ExpenseTypeClassification)
            .ThenBy(k => k.KeywordPattern)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<AutoKeywordRuleLegacyDto>>.Success(
            items.Select(MapAutoKeywordLegacy).ToList());
    }

    public async Task<Result<AutoKeywordRuleLegacyDto>> GetAutoKeywordRuleLegacyByIdAsync(
        int companyId,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<AutoKeywordRuleLegacyDto>.Failure("Empresa requerida.");

        var item = await _dbContext.CfdiAutoKeywordRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.CompanyId == companyId && k.Id == id && !k.IsDeleted, cancellationToken);

        if (item == null)
            return Result<AutoKeywordRuleLegacyDto>.Failure("No se encontró la palabra clave solicitada [WARN_GET_CON].");

        return Result<AutoKeywordRuleLegacyDto>.Success(MapAutoKeywordLegacy(item));
    }

    public async Task<Result<(string Message, AutoKeywordRuleLegacyDto Data)>> SaveAutoKeywordRuleLegacyAsync(
        SaveAutoKeywordRuleLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<(string Message, AutoKeywordRuleLegacyDto Data)>.Failure("Empresa requerida.");

        var tipo = request.Tipo?.Trim() ?? string.Empty;
        var keyword = request.PalabraClave?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(tipo) || string.IsNullOrWhiteSpace(keyword))
            return Result<(string Message, AutoKeywordRuleLegacyDto Data)>.Failure(
                "Debe capturar Tipo y PalabraClave [WARN_SET_CON].");

        var tipoUpper = tipo.ToUpperInvariant();
        var keywordUpper = keyword.ToUpperInvariant();
        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var duplicateExists = await _dbContext.CfdiAutoKeywordRules
            .IgnoreQueryFilters()
            .AnyAsync(
                k => k.CompanyId == request.CompanyId &&
                     !k.IsDeleted &&
                     (!request.Id.HasValue || k.Id != request.Id.Value) &&
                     k.KeywordPattern.ToUpper() == keywordUpper,
                cancellationToken);

        if (duplicateExists)
            return Result<(string Message, AutoKeywordRuleLegacyDto Data)>.Failure(
                "Ya existe la palabra clave registrada para esta empresa [WARN_SET_CON].");

        CfdiAutoKeywordRule entity;
        if (!request.Id.HasValue || request.Id.Value == Guid.Empty)
        {
            var count = await _dbContext.CfdiAutoKeywordRules
                .IgnoreQueryFilters()
                .CountAsync(k => k.CompanyId == request.CompanyId, cancellationToken);

            entity = new CfdiAutoKeywordRule
            {
                Id = Guid.NewGuid(),
                CompanyId = request.CompanyId,
                RuleCode = $"KW-LEG-{(count + 1):D4}",
                KeywordPattern = keyword,
                ExpenseTypeClassification = tipoUpper,
                LedgerAccountCode = string.IsNullOrWhiteSpace(request.TargetAccountingAccount)
                    ? "5100-99-001"
                    : request.TargetAccountingAccount.Trim(),
                LedgerAccountName = $"Gasto {tipoUpper}",
                MaxAutoApproveAmountMxn = request.MaxAutoApproveAmountMxn ?? 5000m,
                RequiresXmlUuidMatch = true,
                IsActive = request.IsActive,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.CfdiAutoKeywordRules.AddAsync(entity, cancellationToken);
        }
        else
        {
            var existing = await _dbContext.CfdiAutoKeywordRules
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(
                    k => k.CompanyId == request.CompanyId && k.Id == request.Id.Value && !k.IsDeleted,
                    cancellationToken);

            if (existing == null)
                return Result<(string Message, AutoKeywordRuleLegacyDto Data)>.Failure(
                    "No se encontró el registro a actualizar [WARN_SET_CON].");

            existing.KeywordPattern = keyword;
            existing.ExpenseTypeClassification = tipoUpper;
            if (!string.IsNullOrWhiteSpace(request.TargetAccountingAccount))
                existing.LedgerAccountCode = request.TargetAccountingAccount.Trim();
            if (request.MaxAutoApproveAmountMxn.HasValue)
                existing.MaxAutoApproveAmountMxn = request.MaxAutoApproveAmountMxn.Value;
            existing.IsActive = request.IsActive;
            existing.UpdatedBy = user;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            entity = existing;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<(string Message, AutoKeywordRuleLegacyDto Data)>.Success(
            ("Palabra clave guardada correctamente.", MapAutoKeywordLegacy(entity)));
    }

    public async Task<Result<string>> DeleteAutoKeywordRuleLegacyAsync(
        int companyId,
        Guid id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var existing = await _dbContext.CfdiAutoKeywordRules
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(k => k.CompanyId == companyId && k.Id == id && !k.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("No se encontró el registro a eliminar [WARN_DEL_CON].");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        existing.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Palabra clave eliminada correctamente.");
    }

    private static AutoKeywordRuleLegacyDto MapAutoKeywordLegacy(CfdiAutoKeywordRule k) => new(
        k.Id,
        k.CompanyId,
        k.ExpenseTypeClassification,
        k.KeywordPattern,
        k.LedgerAccountCode,
        k.MaxAutoApproveAmountMxn,
        1,
        k.IsActive,
        k.IsActive ? "ACTIVA" : "INACTIVA",
        k.CreatedAtUtc,
        k.CreatedBy);
}
