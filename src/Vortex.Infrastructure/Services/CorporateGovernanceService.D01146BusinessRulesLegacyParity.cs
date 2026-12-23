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

public partial class CorporateGovernanceService
{
    public async Task<Result<List<CompanyBusinessRuleLegacyDto>>> ListCompanyBusinessRulesLegacyAsync(
        int companyId,
        string? domainCategory = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _dbContext.CompanyBusinessRuleConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (!string.IsNullOrWhiteSpace(domainCategory))
        {
            var cat = domainCategory.Trim().ToUpperInvariant();
            query = query.Where(x => x.DomainCategory == cat);
        }

        var rows = await query.OrderBy(x => x.DomainCategory).ThenBy(x => x.RuleName).ToListAsync(ct);
        return Result<List<CompanyBusinessRuleLegacyDto>>.Success(rows.Select(MapCompanyBusinessRuleDto).ToList());
    }

    public async Task<Result<CompanyBusinessRuleLegacyDto>> UpsertCompanyBusinessRuleLegacyAsync(
        UpsertCompanyBusinessRuleLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertCompanyBusinessRuleLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyBusinessRuleLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var code = request.RuleCode.Trim().ToUpperInvariant();
        var category = string.IsNullOrWhiteSpace(request.DomainCategory) ? "GENERAL" : request.DomainCategory.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.CompanyBusinessRuleConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.RuleCode == code, ct);

        if (entity == null)
        {
            entity = new CompanyBusinessRuleConfigRecord
            {
                CompanyId = request.CompanyId,
                RuleCode = code,
                RuleName = request.RuleName.Trim(),
                DomainCategory = category,
                IsActive = request.IsActive,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.CompanyBusinessRuleConfigRecords.Add(entity);
        }
        else
        {
            entity.RuleName = request.RuleName.Trim();
            entity.DomainCategory = category;
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyBusinessRuleLegacyDto>.Success(MapCompanyBusinessRuleDto(entity));
    }

    public async Task<Result<CompanyBusinessRuleLegacyDto>> ToggleCompanyBusinessRuleLegacyAsync(
        ToggleCompanyBusinessRuleLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ToggleCompanyBusinessRuleLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyBusinessRuleLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.CompanyBusinessRuleConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RuleId, ct);

        if (entity == null)
            return Result<CompanyBusinessRuleLegacyDto>.Failure("Regla de negocio no encontrada.", "NOT_FOUND");

        entity.IsActive = request.IsActive;
        entity.LastModifiedReason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyBusinessRuleLegacyDto>.Success(MapCompanyBusinessRuleDto(entity));
    }

    private static CompanyBusinessRuleLegacyDto MapCompanyBusinessRuleDto(CompanyBusinessRuleConfigRecord x) =>
        new(x.Id, x.CompanyId, x.RuleCode, x.RuleName, x.DomainCategory, x.IsActive, x.LastModifiedReason);
}
