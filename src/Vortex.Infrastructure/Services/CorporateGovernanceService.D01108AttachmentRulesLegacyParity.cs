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

public partial class CorporateGovernanceService
{
    public async Task<Result<IReadOnlyList<DocumentAttachmentRuleItemLegacyDto>>> ListDocumentAttachmentRulesLegacyAsync(
        int companyId,
        int attachmentTypeId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DocumentAttachmentRuleItemLegacyDto>>.Failure("Empresa requerida.");

        var existsType = await _dbContext.DocumentAttachmentTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == attachmentTypeId, ct);

        if (!existsType)
            return Result<IReadOnlyList<DocumentAttachmentRuleItemLegacyDto>>.Failure("Tipo de adjunto no encontrado.", "NOT_FOUND");

        var rules = await _dbContext.WorkflowActiveValidationRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId)
            .OrderBy(r => r.ValidationRuleCode)
            .ToListAsync(ct);

        var links = await _dbContext.DocumentAttachmentValidationRuleLinks
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(l => !l.IsDeleted && l.CompanyId == companyId && l.DocumentAttachmentTypeId == attachmentTypeId)
            .ToListAsync(ct);

        var linkMap = links.ToDictionary(l => (l.ValidationRuleId, l.RuleKind.ToUpperInvariant()));
        var result = new List<DocumentAttachmentRuleItemLegacyDto>();

        foreach (var rule in rules)
        {
            var kind = string.Equals(rule.ValidationBehavior, "ADVERTENCIA", StringComparison.OrdinalIgnoreCase)
                ? "WARNING"
                : "VALIDATION";
            linkMap.TryGetValue((rule.Id, kind), out var matched);
            result.Add(new DocumentAttachmentRuleItemLegacyDto(
                rule.Id,
                rule.ValidationRuleCode,
                rule.ValidationRuleName,
                rule.WorkflowArea,
                kind,
                matched?.IsEnabled ?? false,
                matched?.ParameterDataType ?? "STRING",
                matched?.ParameterValue ?? rule.ConditionExpression ?? string.Empty));
        }

        foreach (var link in links.Where(l => rules.All(r => r.Id != l.ValidationRuleId)))
        {
            result.Add(new DocumentAttachmentRuleItemLegacyDto(
                link.ValidationRuleId,
                $"RULE-{link.ValidationRuleId}",
                string.Empty,
                "DOCUMENTOS",
                link.RuleKind,
                link.IsEnabled,
                link.ParameterDataType,
                link.ParameterValue));
        }

        return Result<IReadOnlyList<DocumentAttachmentRuleItemLegacyDto>>.Success(result);
    }

    public Task<Result<DocumentAttachmentRuleItemLegacyDto>> SaveDocumentAttachmentRuleStatusLegacyAsync(
        int companyId,
        SaveDocumentAttachmentRuleStatusLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        return UpsertDocumentRuleLinkAsync(
            companyId,
            request.DocumentAttachmentTypeId,
            request.ValidationRuleId,
            request.RuleKind,
            request.Habilitado,
            null,
            null,
            user,
            ct);
    }

    public Task<Result<DocumentAttachmentRuleItemLegacyDto>> UpdateDocumentAttachmentRuleParameterLegacyAsync(
        int companyId,
        UpdateDocumentAttachmentRuleParameterLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        var dataType = string.IsNullOrWhiteSpace(request.TipoDatoParametro)
            ? "STRING"
            : request.TipoDatoParametro.Trim().ToUpperInvariant();

        if (dataType == "INT" && !int.TryParse(request.ValorParametroEmpresa?.Trim(), out _))
        {
            return Task.FromResult(Result<DocumentAttachmentRuleItemLegacyDto>.Failure(
                "El valor del parámetro debe ser numérico entero."));
        }

        return UpsertDocumentRuleLinkAsync(
            companyId,
            request.DocumentAttachmentTypeId,
            request.ValidationRuleId,
            request.RuleKind,
            null,
            dataType,
            request.ValorParametroEmpresa?.Trim() ?? string.Empty,
            user,
            ct);
    }

    private async Task<Result<DocumentAttachmentRuleItemLegacyDto>> UpsertDocumentRuleLinkAsync(
        int companyId,
        int attachmentTypeId,
        int validationRuleId,
        string ruleKind,
        bool? enabled,
        string? parameterDataType,
        string? parameterValue,
        string user,
        CancellationToken ct)
    {
        if (companyId <= 0)
            return Result<DocumentAttachmentRuleItemLegacyDto>.Failure("Empresa requerida.");

        var attachment = await _dbContext.DocumentAttachmentTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == attachmentTypeId, ct);
        if (attachment is null)
            return Result<DocumentAttachmentRuleItemLegacyDto>.Failure("Tipo de adjunto no encontrado.", "NOT_FOUND");

        var rule = await _dbContext.WorkflowActiveValidationRules
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == validationRuleId, ct);
        if (rule is null)
            return Result<DocumentAttachmentRuleItemLegacyDto>.Failure("Regla de validación no encontrada.", "NOT_FOUND");

        var normalizedKind = ruleKind.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var link = await _dbContext.DocumentAttachmentValidationRuleLinks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                l => !l.IsDeleted
                    && l.CompanyId == companyId
                    && l.DocumentAttachmentTypeId == attachmentTypeId
                    && l.ValidationRuleId == validationRuleId
                    && l.RuleKind == normalizedKind,
                ct);

        if (link is null)
        {
            link = new DocumentAttachmentValidationRuleLink
            {
                CompanyId = companyId,
                DocumentAttachmentTypeId = attachmentTypeId,
                ValidationRuleId = validationRuleId,
                RuleKind = normalizedKind,
                IsEnabled = enabled ?? true,
                ParameterDataType = parameterDataType ?? "STRING",
                ParameterValue = parameterValue ?? rule.ConditionExpression ?? string.Empty,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.DocumentAttachmentValidationRuleLinks.Add(link);
        }
        else
        {
            if (enabled.HasValue) link.IsEnabled = enabled.Value;
            if (parameterDataType is not null) link.ParameterDataType = parameterDataType;
            if (parameterValue is not null) link.ParameterValue = parameterValue;
            link.UpdatedAtUtc = now;
            link.UpdatedBy = actor;
        }

        if (parameterValue is not null)
        {
            rule.ConditionExpression = parameterValue;
            rule.UpdatedAtUtc = now;
            rule.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<DocumentAttachmentRuleItemLegacyDto>.Success(new DocumentAttachmentRuleItemLegacyDto(
            rule.Id,
            rule.ValidationRuleCode,
            rule.ValidationRuleName,
            rule.WorkflowArea,
            link.RuleKind,
            link.IsEnabled,
            link.ParameterDataType,
            link.ParameterValue));
    }
}
