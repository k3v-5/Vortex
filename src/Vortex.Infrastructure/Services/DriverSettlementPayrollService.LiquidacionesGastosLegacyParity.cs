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
    private const string MsgSystemConceptLocked = "Este concepto no puede ser editado, ni eliminado. Es obligatorio por sistema.";
    private const string MsgConceptUsedInSettlements = "Este concepto no puede ser eliminado. Ya que fue utilizado dentro de las liquidaciones.";
    private const string MsgConceptDeleted = "Eliminado correctamente.";
    private const string MsgConceptRuleSaved = "Se actualizó la carga correctamente.";

    public async Task<Result<IReadOnlyList<SettlementExpenseConceptV9LegacyDto>>> GetSettlementExpenseConceptsV9LegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken cancellationToken = default)
    {
        var concepts = await _context.SettlementExpenseConceptCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.Concept)
            .ToListAsync(cancellationToken);

        var conceptIds = concepts.Select(c => c.Id).ToList();
        var extensions = await _context.SettlementExpenseConceptLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && conceptIds.Contains(x.SettlementExpenseConceptCatalogItemId))
            .ToDictionaryAsync(x => x.SettlementExpenseConceptCatalogItemId, cancellationToken);

        var list = new List<SettlementExpenseConceptV9LegacyDto>();
        foreach (var c in concepts)
        {
            extensions.TryGetValue(c.Id, out var ext);
            list.Add(new SettlementExpenseConceptV9LegacyDto(
                c.Id,
                c.CompanyId,
                c.Code,
                c.Concept,
                c.AccountingAccount,
                c.AccountingConcept,
                ext?.WorkerAccountType ?? "OPERADOR",
                c.IsPerception,
                ext?.IsFiscal ?? true,
                ext?.IsAdvance ?? false,
                ext?.IsExpense ?? false,
                ext?.IsLoan ?? false,
                ext?.IsBonus ?? false,
                ext?.IsDeduction ?? false,
                ext?.IsSystemConcept ?? (c.Id < 265),
                c.IsActive));
        }

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            list = list.Where(x => x.Code.Contains(term) || x.Concept.Contains(term)).ToList();
        }

        return Result<IReadOnlyList<SettlementExpenseConceptV9LegacyDto>>.Success(list);
    }

    public async Task<Result<(string Message, SettlementExpenseConceptV9LegacyDto Data)>> SaveSettlementExpenseConceptV9LegacyAsync(
        SaveSettlementExpenseConceptV9LegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<(string, SettlementExpenseConceptV9LegacyDto)>.Failure("Empresa requerida.");

        var concept = (request.Concept ?? string.Empty).Trim().ToUpperInvariant();
        var code = (request.Code ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(concept))
            return Result<(string, SettlementExpenseConceptV9LegacyDto)>.Failure("El concepto es requerido.");

        if (request.Id is > 0 and < 265)
            return Result<(string, SettlementExpenseConceptV9LegacyDto)>.Failure(MsgSystemConceptLocked);

        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        SettlementExpenseConceptCatalogItem item;

        if (request.Id is > 0)
        {
            var existing = await _context.SettlementExpenseConceptCatalogItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (existing is null)
                return Result<(string, SettlementExpenseConceptV9LegacyDto)>.Failure("Concepto no encontrado.");

            existing.Code = code;
            existing.Concept = concept;
            existing.AccountingAccount = request.AccountingAccount?.Trim();
            existing.AccountingConcept = request.AccountingConcept?.Trim();
            existing.IsPerception = request.IsPerception;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
            item = existing;
        }
        else
        {
            var maxId = await _context.SettlementExpenseConceptCatalogItems
                .IgnoreQueryFilters()
                .Select(x => (int?)x.Id)
                .MaxAsync(cancellationToken) ?? 0;
            var newId = Math.Max(300, maxId + 1);

            item = new SettlementExpenseConceptCatalogItem
            {
                Id = newId,
                CompanyId = request.CompanyId,
                Code = code,
                Concept = concept,
                AccountingAccount = request.AccountingAccount?.Trim(),
                AccountingConcept = request.AccountingConcept?.Trim(),
                IsPerception = request.IsPerception,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.SettlementExpenseConceptCatalogItems.Add(item);
        }

        await _context.SaveChangesAsync(cancellationToken);

        var extension = await _context.SettlementExpenseConceptLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.SettlementExpenseConceptCatalogItemId == item.Id && !x.IsDeleted, cancellationToken);

        if (extension is null)
        {
            extension = new SettlementExpenseConceptLegacyExtension
            {
                CompanyId = request.CompanyId,
                SettlementExpenseConceptCatalogItemId = item.Id,
                WorkerAccountType = string.IsNullOrWhiteSpace(request.WorkerAccountType) ? "OPERADOR" : request.WorkerAccountType.Trim(),
                IsFiscal = request.IsFiscal,
                IsAdvance = request.IsAdvance,
                IsExpense = request.IsExpense,
                IsLoan = request.IsLoan,
                IsBonus = request.IsBonus,
                IsDeduction = request.IsDeduction,
                IsSystemConcept = item.Id < 265,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.SettlementExpenseConceptLegacyExtensions.Add(extension);
        }
        else
        {
            extension.WorkerAccountType = string.IsNullOrWhiteSpace(request.WorkerAccountType) ? "OPERADOR" : request.WorkerAccountType.Trim();
            extension.IsFiscal = request.IsFiscal;
            extension.IsAdvance = request.IsAdvance;
            extension.IsExpense = request.IsExpense;
            extension.IsLoan = request.IsLoan;
            extension.IsBonus = request.IsBonus;
            extension.IsDeduction = request.IsDeduction;
            extension.UpdatedAtUtc = DateTime.UtcNow;
            extension.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(cancellationToken);

        var dto = new SettlementExpenseConceptV9LegacyDto(
            item.Id,
            item.CompanyId,
            item.Code,
            item.Concept,
            item.AccountingAccount,
            item.AccountingConcept,
            extension.WorkerAccountType,
            item.IsPerception,
            extension.IsFiscal,
            extension.IsAdvance,
            extension.IsExpense,
            extension.IsLoan,
            extension.IsBonus,
            extension.IsDeduction,
            extension.IsSystemConcept,
            item.IsActive);

        return Result<(string, SettlementExpenseConceptV9LegacyDto)>.Success(("Guardado Correctamente", dto));
    }

    public async Task<Result<string>> DeleteSettlementExpenseConceptWithLockLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (id < 265)
            return Result<string>.Failure(MsgSystemConceptLocked);

        var item = await _context.SettlementExpenseConceptCatalogItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (item is null)
            return Result<string>.Failure("Concepto no encontrado.");

        var isUsedInOperatorSettlements = await _context.Set<OperatorTripSettlementExpense>()
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted && (x.ConceptCode == item.Code || x.ConceptName == item.Concept), cancellationToken);

        var isUsedInDriverPayroll = await _context.Set<DriverSettlementExpenseLine>()
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.TicketInvoiceNumber == item.Code, cancellationToken);

        if (isUsedInOperatorSettlements || isUsedInDriverPayroll)
            return Result<string>.Failure(MsgConceptUsedInSettlements);

        var timestamp = DateTime.UtcNow;
        var opUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        item.IsActive = false;
        item.IsDeleted = true;
        item.DeletedAtUtc = timestamp;
        item.DeletedBy = opUser;

        var ext = await _context.SettlementExpenseConceptLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.SettlementExpenseConceptCatalogItemId == id && !x.IsDeleted, cancellationToken);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = timestamp;
            ext.DeletedBy = opUser;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success(MsgConceptDeleted);
    }

    public async Task<Result<IReadOnlyList<SettlementConceptRuleLegacyDto>>> GetSettlementConceptRulesLegacyAsync(
        int companyId,
        int conceptId,
        CancellationToken cancellationToken = default)
    {
        var rules = await _context.SettlementConceptRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.SettlementExpenseConceptCatalogItemId == conceptId && !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.RuleCode)
            .Select(x => new SettlementConceptRuleLegacyDto(x.Id, x.CompanyId, x.SettlementExpenseConceptCatalogItemId, x.RuleCode, x.RuleDescription, x.CalculationScope, x.IsActive))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SettlementConceptRuleLegacyDto>>.Success(rules);
    }

    public async Task<Result<string>> SaveSettlementConceptRuleLegacyAsync(
        SaveSettlementConceptRuleLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.SettlementExpenseConceptCatalogItemId <= 0)
            return Result<string>.Failure("Empresa y concepto requeridos.");

        var ruleCode = (request.RuleCode ?? string.Empty).Trim().ToUpperInvariant();
        var desc = (request.RuleDescription ?? string.Empty).Trim();
        var scope = string.IsNullOrWhiteSpace(request.CalculationScope) ? "TODOS" : request.CalculationScope.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(ruleCode))
            return Result<string>.Failure("El código de la regla es requerido.");

        if (request.Id is > 0)
        {
            var rule = await _context.SettlementConceptRules
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (rule is null)
                return Result<string>.Failure("Regla no encontrada.");

            rule.RuleCode = ruleCode;
            rule.RuleDescription = desc;
            rule.CalculationScope = scope;
            rule.UpdatedAtUtc = DateTime.UtcNow;
            rule.UpdatedBy = "SYSTEM";
        }
        else
        {
            var rule = new SettlementConceptRule
            {
                CompanyId = request.CompanyId,
                SettlementExpenseConceptCatalogItemId = request.SettlementExpenseConceptCatalogItemId,
                RuleCode = ruleCode,
                RuleDescription = desc,
                CalculationScope = scope,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _context.SettlementConceptRules.Add(rule);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success(MsgConceptRuleSaved);
    }
}
