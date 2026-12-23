using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<List<CompanySettlementRuleActivationLegacyDto>>> ListCompanySettlementRulesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveD01142CompanyId(companyId);
        var rows = await _context.CompanySettlementRuleActivationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId)
            .OrderBy(x => x.RuleCode)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

        return Result<List<CompanySettlementRuleActivationLegacyDto>>.Success(rows.Select(MapSettlementRuleDto).ToList());
    }

    public async Task<Result<CompanySettlementRuleActivationLegacyDto>> UpsertCompanySettlementRuleLegacyAsync(
        UpsertCompanySettlementRuleLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertCompanySettlementRuleLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanySettlementRuleActivationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var code = request.RuleCode.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.CompanySettlementRuleActivationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.RuleCode == code, ct);

        if (entity == null)
        {
            entity = new CompanySettlementRuleActivationRecord
            {
                CompanyId = companyId,
                RuleCode = code,
                RuleName = request.RuleName.Trim(),
                RuleCategory = string.IsNullOrWhiteSpace(request.RuleCategory) ? "LIQUIDACION" : request.RuleCategory.Trim().ToUpperInvariant(),
                IsActive = request.IsActive,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.CompanySettlementRuleActivationRecords.Add(entity);
        }
        else
        {
            entity.RuleName = request.RuleName.Trim();
            if (!string.IsNullOrWhiteSpace(request.RuleCategory))
                entity.RuleCategory = request.RuleCategory.Trim().ToUpperInvariant();
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<CompanySettlementRuleActivationLegacyDto>.Success(MapSettlementRuleDto(entity));
    }

    public async Task<Result<CompanySettlementRuleActivationLegacyDto>> ToggleCompanySettlementRuleStatusLegacyAsync(
        ToggleCompanySettlementRuleStatusLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ToggleCompanySettlementRuleStatusLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanySettlementRuleActivationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = ResolveD01142CompanyId(request.CompanyId);
        var entity = await _context.CompanySettlementRuleActivationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.RuleId, ct);
        if (entity == null)
            return Result<CompanySettlementRuleActivationLegacyDto>.Failure("Regla de liquidación no encontrada.", "NOT_FOUND");

        entity.IsActive = request.IsActive;
        entity.LastModifiedReason = request.Reason?.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<CompanySettlementRuleActivationLegacyDto>.Success(MapSettlementRuleDto(entity));
    }

    private static CompanySettlementRuleActivationLegacyDto MapSettlementRuleDto(CompanySettlementRuleActivationRecord x) => new(
        x.Id, x.CompanyId, x.RuleCode, x.RuleName, x.RuleCategory, x.IsActive, x.LastModifiedReason);
}
