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

public partial class SystemAdministrationService
{
    public async Task<Result<ActiveValidationsPanelLegacyDto>> GetActiveValidationsPanelLegacyAsync(
        int companyId,
        bool isAdminMode = false,
        string? areaFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<ActiveValidationsPanelLegacyDto>.Failure("Empresa requerida.");
        }

        var rulesQuery = _dbContext.WorkflowActiveValidationRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(areaFilter))
        {
            var area = areaFilter.Trim().ToUpperInvariant();
            rulesQuery = rulesQuery.Where(r => r.WorkflowArea.ToUpper().Contains(area));
        }

        var baseRules = await rulesQuery.OrderBy(r => r.ValidationRuleCode).ToListAsync(ct);
        var extensions = await _dbContext.ValidationRuleMetadataExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => !e.IsDeleted && e.CompanyId == companyId)
            .ToDictionaryAsync(e => e.WorkflowActiveValidationRuleId, ct);

        var mappedRules = baseRules
            .Select(r => MapValidationRuleDto(r, extensions.GetValueOrDefault(r.Id)))
            .ToList();

        var validationRules = mappedRules.Where(x => x.RuleKind != "WARNING").ToList();
        var warningRules = mappedRules.Where(x => x.RuleKind == "WARNING").ToList();
        var companyParameterized = mappedRules.Where(x => x.IsCompanyParameter || x.IsParameterized).ToList();

        var companyFlags = await _dbContext.CompanyDynamicValidationFlags
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(f => !f.IsDeleted && f.CompanyId == companyId)
            .OrderBy(f => f.FlagFieldName)
            .Select(f => new CompanyDynamicValidationFlagLegacyDto(
                f.Id,
                f.CompanyId,
                f.FlagFieldName,
                f.RuleCode,
                f.Description,
                f.IsEnabled,
                f.MenuOption,
                f.CallSite))
            .ToListAsync(ct);

        var customRules = await _dbContext.CustomScreenValidationSettings
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId && s.Status == "ACTIVO")
            .OrderBy(s => s.Component)
            .ThenBy(s => s.Module)
            .Select(s => new CustomScreenValidationLegacyDto(
                s.Id,
                s.CompanyId,
                s.Component,
                s.Module,
                s.SubModule,
                s.IsVisible,
                s.CanModify,
                s.Status))
            .ToListAsync(ct);

        return Result<ActiveValidationsPanelLegacyDto>.Success(new ActiveValidationsPanelLegacyDto(
            companyId,
            isAdminMode,
            validationRules,
            warningRules,
            companyParameterized,
            companyFlags,
            customRules));
    }

    public async Task<Result<int>> SaveValidationRuleBatchStatusLegacyAsync(
        SaveValidationRuleBatchStatusLegacyRequest request,
        CancellationToken ct = default)
    {
        var validator = new SaveValidationRuleBatchStatusLegacyRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<int>.Failure(validation.Errors[0].ErrorMessage);
        }

        var codes = request.Items
            .Select(i => i.RuleCode.Trim().ToUpperInvariant())
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .ToList();

        if (codes.Count == 0)
        {
            return Result<int>.Failure("Debe proporcionar códigos de regla válidos.");
        }

        var rules = await _dbContext.WorkflowActiveValidationRules
            .IgnoreQueryFilters()
            .Where(r => !r.IsDeleted && r.CompanyId == request.CompanyId && codes.Contains(r.ValidationRuleCode.ToUpper()))
            .ToListAsync(ct);

        var extensionsByRuleId = string.IsNullOrWhiteSpace(request.RuleKind)
            ? new Dictionary<int, ValidationRuleMetadataExtension>()
            : await _dbContext.ValidationRuleMetadataExtensions
                .IgnoreQueryFilters()
                .Where(e => !e.IsDeleted && e.CompanyId == request.CompanyId)
                .ToDictionaryAsync(e => e.WorkflowActiveValidationRuleId, ct);

        var targetByCode = request.Items
            .GroupBy(i => i.RuleCode.Trim().ToUpperInvariant())
            .ToDictionary(g => g.Key, g => g.Last().IsActive);

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var utcNow = DateTime.UtcNow;
        var updatedCount = 0;

        foreach (var rule in rules)
        {
            if (!string.IsNullOrWhiteSpace(request.RuleKind)
                && extensionsByRuleId.TryGetValue(rule.Id, out var ext)
                && !ext.RuleKind.Equals(request.RuleKind.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var codeKey = rule.ValidationRuleCode.Trim().ToUpperInvariant();
            if (targetByCode.TryGetValue(codeKey, out var newStatus))
            {
                rule.IsActiveForCompany = newStatus;
                rule.UpdatedAtUtc = utcNow;
                rule.UpdatedBy = actor;
                updatedCount++;
            }
        }

        if (updatedCount == 0)
        {
            return Result<int>.Failure("Ninguna regla activa coincidió con los códigos proporcionados.");
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(updatedCount);
    }

    public async Task<Result<ValidationRuleEvaluationResultDto>> EvaluateValidationRuleLegacyAsync(
        EvaluateValidationRuleLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || string.IsNullOrWhiteSpace(request.RuleCode))
        {
            return Result<ValidationRuleEvaluationResultDto>.Failure("Empresa y código de regla son requeridos.");
        }

        var normalizedCode = request.RuleCode.Trim().ToUpperInvariant();

        if (!string.IsNullOrWhiteSpace(request.Username))
        {
            var normalizedUser = request.Username.Trim().ToLowerInvariant();
            var userOverride = await _dbContext.UserValidationOverrideSettings
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(u => !u.IsDeleted
                    && u.CompanyId == request.CompanyId
                    && u.Username == normalizedUser
                    && u.RuleCode == normalizedCode, ct);

            if (userOverride is not null)
            {
                return Result<ValidationRuleEvaluationResultDto>.Success(new ValidationRuleEvaluationResultDto(
                    normalizedCode,
                    userOverride.IsEnabled,
                    string.Empty,
                    userOverride.IsEnabled ? "BLOQUEANTE" : "OMITIDA_USUARIO",
                    userOverride.IsEnabled ? 1 : 200,
                    userOverride.IsEnabled
                        ? "Regla habilitada por excepción de usuario."
                        : "Regla deshabilitada por excepción de usuario."));
            }
        }

        var flag = await _dbContext.CompanyDynamicValidationFlags
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(f => !f.IsDeleted
                && f.CompanyId == request.CompanyId
                && (f.RuleCode.ToUpper() == normalizedCode || f.FlagFieldName.ToUpper() == normalizedCode), ct);

        var rule = await _dbContext.WorkflowActiveValidationRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted
                && r.CompanyId == request.CompanyId
                && r.ValidationRuleCode.ToUpper() == normalizedCode, ct);

        if (rule is null && flag is null)
        {
            return Result<ValidationRuleEvaluationResultDto>.Success(new ValidationRuleEvaluationResultDto(
                normalizedCode,
                false,
                string.Empty,
                "NO_CONFIGURADA",
                404,
                "Regla no registrada para la empresa; validación omitida."));
        }

        if (rule is null && flag is not null)
        {
            return Result<ValidationRuleEvaluationResultDto>.Success(new ValidationRuleEvaluationResultDto(
                normalizedCode,
                flag.IsEnabled,
                flag.IsEnabled ? "1" : "0",
                flag.IsEnabled ? "BLOQUEANTE" : "INACTIVA",
                flag.IsEnabled ? 1 : 0,
                flag.Description));
        }

        var ext = await _dbContext.ValidationRuleMetadataExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == request.CompanyId && e.WorkflowActiveValidationRuleId == rule!.Id, ct);

        if (!string.IsNullOrWhiteSpace(request.RuleKind)
            && ext is not null
            && !ext.RuleKind.Equals(request.RuleKind.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return Result<ValidationRuleEvaluationResultDto>.Failure("El tipo de regla solicitado no coincide con la configuración.");
        }

        var active = flag?.IsEnabled ?? rule!.IsActiveForCompany;
        return Result<ValidationRuleEvaluationResultDto>.Success(new ValidationRuleEvaluationResultDto(
            rule!.ValidationRuleCode,
            active,
            ext?.CompanyParameterValue ?? string.Empty,
            rule.ValidationBehavior,
            active ? 1 : 0,
            string.IsNullOrWhiteSpace(rule.ErrorMessageText) ? rule.ValidationRuleName : rule.ErrorMessageText));
    }

    private static ValidationRuleExtendedLegacyDto MapValidationRuleDto(
        WorkflowActiveValidationRule rule,
        ValidationRuleMetadataExtension? ext)
    {
        var defaultKind = rule.ValidationBehavior.Equals("ADVERTENCIA", StringComparison.OrdinalIgnoreCase)
            ? "WARNING"
            : "VALIDATION";

        return new ValidationRuleExtendedLegacyDto(
            rule.Id,
            rule.CompanyId,
            rule.WorkflowArea,
            rule.ValidationRuleCode,
            rule.ValidationRuleName,
            rule.ValidationBehavior,
            rule.IsActiveForCompany,
            rule.ConditionExpression ?? string.Empty,
            rule.ErrorMessageText,
            ext?.RuleKind ?? defaultKind,
            ext?.CallSite ?? string.Empty,
            ext?.MenuOption ?? string.Empty,
            ext?.ModuleName ?? rule.WorkflowArea,
            ext?.IsCompanyParameter ?? false,
            ext?.CompanyParameterField ?? string.Empty,
            ext?.CompanyParameterName ?? string.Empty,
            ext?.CompanyParameterDataType ?? "STRING",
            ext?.CompanyParameterValue ?? string.Empty,
            ext?.IsParameterized ?? false);
    }
}
