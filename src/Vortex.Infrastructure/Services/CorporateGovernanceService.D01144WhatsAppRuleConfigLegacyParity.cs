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
    public async Task<Result<List<UserValidationRuleWhatsAppGroupLegacyDto>>> ListUserWhatsAppRuleConfigsLegacyAsync(
        int companyId,
        int? targetUserId = null,
        string? filter = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _dbContext.UserValidationRuleWhatsAppGroupRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (targetUserId is > 0)
            query = query.Where(x => x.TargetUserId == targetUserId.Value);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.TargetUsername.ToLower().Contains(term)
                || x.RuleCode.ToLower().Contains(term)
                || x.WhatsAppGroupId.ToLower().Contains(term));
        }

        var rows = await query.OrderBy(x => x.RuleCode).ThenBy(x => x.Id).ToListAsync(ct);
        return Result<List<UserValidationRuleWhatsAppGroupLegacyDto>>.Success(rows.Select(MapWhatsAppRuleDto).ToList());
    }

    public async Task<Result<UserValidationRuleWhatsAppGroupLegacyDto>> SaveUserWhatsAppRuleGroupLegacyAsync(
        SaveUserWhatsAppRuleGroupLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveUserWhatsAppRuleGroupLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<UserValidationRuleWhatsAppGroupLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var trimmedGroupId = request.WhatsAppGroupId.Trim();
        if (string.IsNullOrEmpty(trimmedGroupId) || trimmedGroupId.Length > 100)
            return Result<UserValidationRuleWhatsAppGroupLegacyDto>.Failure(
                "El idGrupoWhatsApp no puede estar vacío y debe tener como máximo 100 caracteres.",
                "VALIDATION_ERROR");

        var ruleCode = request.RuleCode.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        UserValidationRuleWhatsAppGroupRecord? entity = null;
        if (request.RecordId is > 0)
        {
            entity = await _dbContext.UserValidationRuleWhatsAppGroupRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.RecordId.Value, ct);
        }

        entity ??= await _dbContext.UserValidationRuleWhatsAppGroupRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.TargetUserId == request.TargetUserId && x.RuleCode == ruleCode, ct);

        if (entity == null)
        {
            entity = new UserValidationRuleWhatsAppGroupRecord
            {
                CompanyId = companyId,
                TargetUserId = request.TargetUserId,
                TargetUsername = request.TargetUsername.Trim(),
                RuleCode = ruleCode,
                RuleDescription = request.RuleDescription?.Trim() ?? string.Empty,
                WhatsAppGroupId = trimmedGroupId,
                IsActive = true,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.UserValidationRuleWhatsAppGroupRecords.Add(entity);
        }
        else
        {
            entity.TargetUsername = request.TargetUsername.Trim();
            entity.RuleCode = ruleCode;
            if (!string.IsNullOrWhiteSpace(request.RuleDescription))
                entity.RuleDescription = request.RuleDescription.Trim();
            entity.WhatsAppGroupId = trimmedGroupId;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<UserValidationRuleWhatsAppGroupLegacyDto>.Success(MapWhatsAppRuleDto(entity));
    }

    private static UserValidationRuleWhatsAppGroupLegacyDto MapWhatsAppRuleDto(UserValidationRuleWhatsAppGroupRecord x) => new(
        x.Id, x.CompanyId, x.TargetUserId, x.TargetUsername, x.RuleCode, x.RuleDescription, x.WhatsAppGroupId, x.IsActive);
}
