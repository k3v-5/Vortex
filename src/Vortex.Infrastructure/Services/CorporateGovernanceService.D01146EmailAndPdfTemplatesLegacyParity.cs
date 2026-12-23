using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
    private const string LegacyHtmlBreakToken = "|*HTML|br*|";
    private const string HtmlBreakTag = "<br/>";
    private static readonly Regex ReservedKeywordRegex = new(@"\|[^|]+\|", RegexOptions.Compiled);

    public async Task<Result<List<CompanyEmailTemplateConfigLegacyDto>>> ListCompanyEmailTemplatesLegacyAsync(
        int companyId,
        string? templateType = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _dbContext.CompanyEmailTemplateConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (!string.IsNullOrWhiteSpace(templateType))
        {
            var normalizedType = templateType.Trim();
            query = query.Where(x => x.TemplateType == normalizedType);
        }

        var rows = await query.OrderBy(x => x.TemplateType).ToListAsync(ct);
        var result = new List<CompanyEmailTemplateConfigLegacyDto>(rows.Count);
        foreach (var row in rows)
        {
            var keywords = await ResolveDynamicEmailKeywordsAsync(resolvedCompanyId, row.TemplateType, row.Subject, row.BodyHtml, ct);
            result.Add(MapCompanyEmailTemplateDto(row, keywords));
        }

        return Result<List<CompanyEmailTemplateConfigLegacyDto>>.Success(result);
    }

    public async Task<Result<CompanyEmailTemplateConfigLegacyDto>> GetCompanyEmailTemplateByTypeLegacyAsync(
        int companyId,
        string templateType,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(templateType))
            return Result<CompanyEmailTemplateConfigLegacyDto>.Failure("El tipo de plantilla es requerido.", "VALIDATION_ERROR");

        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var normalizedType = templateType.Trim();

        var entity = await _dbContext.CompanyEmailTemplateConfigRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.TemplateType == normalizedType, ct);

        if (entity == null)
            return Result<CompanyEmailTemplateConfigLegacyDto>.Failure("Plantilla de correo no encontrada.", "NOT_FOUND");

        var keywords = await ResolveDynamicEmailKeywordsAsync(resolvedCompanyId, entity.TemplateType, entity.Subject, entity.BodyHtml, ct);
        return Result<CompanyEmailTemplateConfigLegacyDto>.Success(MapCompanyEmailTemplateDto(entity, keywords));
    }

    public async Task<Result<CompanyEmailTemplateConfigLegacyDto>> SaveCompanyEmailTemplateLegacyAsync(
        SaveCompanyEmailTemplateLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveCompanyEmailTemplateLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyEmailTemplateConfigLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var type = request.TemplateType.Trim();
        var bodyHtml = request.BodyTemplate.Replace(LegacyHtmlBreakToken, HtmlBreakTag, StringComparison.Ordinal);
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        CompanyEmailTemplateConfigRecord? entity = null;
        if (request.TemplateConfigId is > 0)
        {
            entity = await _dbContext.CompanyEmailTemplateConfigRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == request.TemplateConfigId.Value && x.CompanyId == request.CompanyId, ct);
        }

        entity ??= await _dbContext.CompanyEmailTemplateConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TemplateType == type, ct);

        if (entity == null)
        {
            entity = new CompanyEmailTemplateConfigRecord
            {
                CompanyId = request.CompanyId,
                TemplateType = type,
                Subject = request.Subject.Trim(),
                BodyHtml = bodyHtml,
                CcEmails = string.IsNullOrWhiteSpace(request.CcEmails) ? null : request.CcEmails.Trim(),
                IsActive = true,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.CompanyEmailTemplateConfigRecords.Add(entity);
        }
        else
        {
            entity.TemplateType = type;
            entity.Subject = request.Subject.Trim();
            entity.BodyHtml = bodyHtml;
            entity.CcEmails = string.IsNullOrWhiteSpace(request.CcEmails) ? null : request.CcEmails.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        var keywords = await ResolveDynamicEmailKeywordsAsync(entity.CompanyId, entity.TemplateType, entity.Subject, entity.BodyHtml, ct);
        return Result<CompanyEmailTemplateConfigLegacyDto>.Success(MapCompanyEmailTemplateDto(entity, keywords));
    }

    public async Task<Result<List<ManualBeneficiaryEmailTemplateLegacyDto>>> ListManualBeneficiaryEmailTemplatesLegacyAsync(
        int companyId,
        int? beneficiaryId = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _dbContext.ManualBeneficiaryEmailTemplateRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (beneficiaryId is > 0)
            query = query.Where(x => x.BeneficiaryId == beneficiaryId.Value);

        var rows = await query.OrderBy(x => x.BeneficiaryName).ThenBy(x => x.TemplateType).ToListAsync(ct);
        return Result<List<ManualBeneficiaryEmailTemplateLegacyDto>>.Success(rows.Select(MapManualBeneficiaryTemplateDto).ToList());
    }

    public async Task<Result<ManualBeneficiaryEmailTemplateLegacyDto>> GetManualBeneficiaryEmailTemplateByIdLegacyAsync(
        int companyId,
        int configId,
        CancellationToken ct = default)
    {
        if (configId <= 0)
            return Result<ManualBeneficiaryEmailTemplateLegacyDto>.Failure("El ID de configuración es obligatorio.", "VALIDATION_ERROR");

        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var entity = await _dbContext.ManualBeneficiaryEmailTemplateRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.Id == configId, ct);

        return entity == null
            ? Result<ManualBeneficiaryEmailTemplateLegacyDto>.Failure("Configuración manual no encontrada.", "NOT_FOUND")
            : Result<ManualBeneficiaryEmailTemplateLegacyDto>.Success(MapManualBeneficiaryTemplateDto(entity));
    }

    public async Task<Result<ManualBeneficiaryEmailTemplateLegacyDto>> SaveManualBeneficiaryEmailTemplateLegacyAsync(
        SaveManualBeneficiaryEmailTemplateLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveManualBeneficiaryEmailTemplateLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ManualBeneficiaryEmailTemplateLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var type = request.TemplateType.Trim();
        var bodyHtml = request.BodyTemplate.Replace(LegacyHtmlBreakToken, HtmlBreakTag, StringComparison.Ordinal);
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        if (request.ConfigId is > 0)
        {
            var existing = await _dbContext.ManualBeneficiaryEmailTemplateRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ConfigId.Value, ct);

            if (existing == null)
                return Result<ManualBeneficiaryEmailTemplateLegacyDto>.Failure("Configuración manual no encontrada.", "NOT_FOUND");

            // Legacy parity (brwConfiguracionPlantillasCorreosManual.aspx.cs L51-52): BeneficiaryId and TemplateType remain locked on edit
            existing.Subject = request.Subject.Trim();
            existing.BodyHtml = bodyHtml;
            existing.RecipientEmails = request.RecipientEmails.Trim();
            existing.UpdatedAtUtc = nowUtc;
            existing.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(ct);
            return Result<ManualBeneficiaryEmailTemplateLegacyDto>.Success(MapManualBeneficiaryTemplateDto(existing));
        }

        // Legacy parity (brwConfiguracionPlantillasCorreosManual.aspx.cs L132-135): result == -1 duplicate guard
        var duplicateExists = await _dbContext.ManualBeneficiaryEmailTemplateRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.BeneficiaryId == request.BeneficiaryId
                && x.TemplateType == type, ct);

        if (duplicateExists)
            return Result<ManualBeneficiaryEmailTemplateLegacyDto>.Failure(
                "Este tipo de plantilla ya tiene una configuración con el beneficiario",
                "DUPLICATE_MANUAL_TEMPLATE");

        var created = new ManualBeneficiaryEmailTemplateRecord
        {
            CompanyId = request.CompanyId,
            BeneficiaryId = request.BeneficiaryId,
            BeneficiaryName = request.BeneficiaryName.Trim(),
            TemplateType = type,
            Subject = request.Subject.Trim(),
            BodyHtml = bodyHtml,
            RecipientEmails = request.RecipientEmails.Trim(),
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _dbContext.ManualBeneficiaryEmailTemplateRecords.Add(created);
        await _dbContext.SaveChangesAsync(ct);
        return Result<ManualBeneficiaryEmailTemplateLegacyDto>.Success(MapManualBeneficiaryTemplateDto(created));
    }

    public async Task<Result<bool>> DeleteManualBeneficiaryEmailTemplateLegacyAsync(
        int companyId,
        int configId,
        string user,
        CancellationToken ct = default)
    {
        if (configId <= 0)
            return Result<bool>.Failure("El ID de configuración es obligatorio.", "VALIDATION_ERROR");

        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var entity = await _dbContext.ManualBeneficiaryEmailTemplateRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.Id == configId, ct);

        if (entity == null)
            return Result<bool>.Failure("No ha sido posible eliminar la configuración, por favor intente de nuevo.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<CompanyPdfTemplateSelectionLegacyDto>>> ListCompanyPdfTemplateSelectionsLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _dbContext.CompanyPdfTemplateSelectionRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(x => x.TemplateType.Contains(term) || x.TemplateCode.Contains(term));
        }

        var rows = await query.OrderBy(x => x.TemplateType).ToListAsync(ct);
        return Result<List<CompanyPdfTemplateSelectionLegacyDto>>.Success(rows.Select(MapPdfTemplateSelectionDto).ToList());
    }

    public async Task<Result<CompanyPdfTemplateSelectionLegacyDto>> SaveCompanyPdfTemplateSelectionLegacyAsync(
        SaveCompanyPdfTemplateSelectionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveCompanyPdfTemplateSelectionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyPdfTemplateSelectionLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var type = request.TemplateType.Trim();
        var code = request.TemplateCode.Trim();
        var previewTokenKey = ResolvePdfPreviewTokenKey(type);
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.CompanyPdfTemplateSelectionRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TemplateType == type, ct);

        if (entity == null)
        {
            entity = new CompanyPdfTemplateSelectionRecord
            {
                CompanyId = request.CompanyId,
                TemplateType = type,
                TemplateId = request.TemplateId,
                TemplateCode = code,
                PreviewTokenKey = previewTokenKey,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.CompanyPdfTemplateSelectionRecords.Add(entity);
        }
        else
        {
            entity.TemplateId = request.TemplateId;
            entity.TemplateCode = code;
            entity.PreviewTokenKey = previewTokenKey;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyPdfTemplateSelectionLegacyDto>.Success(MapPdfTemplateSelectionDto(entity));
    }

    private async Task<List<string>> ResolveDynamicEmailKeywordsAsync(
        int companyId,
        string templateType,
        string subject,
        string bodyHtml,
        CancellationToken ct)
    {
        var paramKey = $"EMAIL_DYNAMIC_KEYWORDS_{templateType.Trim().ToUpperInvariant()}";
        var paramValue = await _dbContext.CompanyParameterSettings
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.ParameterKey == paramKey)
            .Select(x => x.ParameterValue)
            .FirstOrDefaultAsync(ct);

        var keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(paramValue))
        {
            foreach (var part in paramValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                keywords.Add(part);
        }

        foreach (Match m in ReservedKeywordRegex.Matches(subject ?? string.Empty))
        {
            if (!string.Equals(m.Value, LegacyHtmlBreakToken, StringComparison.Ordinal))
                keywords.Add(m.Value);
        }

        foreach (Match m in ReservedKeywordRegex.Matches(bodyHtml ?? string.Empty))
        {
            if (!string.Equals(m.Value, LegacyHtmlBreakToken, StringComparison.Ordinal))
                keywords.Add(m.Value);
        }

        return keywords.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static string? ResolvePdfPreviewTokenKey(string templateType)
    {
        if (string.Equals(templateType, "LIQUIDACION_B1", StringComparison.Ordinal))
            return "TokenLiquidacion";

        if (string.Equals(templateType, "TraspasosEntreAlmacen", StringComparison.Ordinal))
            return "TokenTraslados";

        return null;
    }

    private static CompanyEmailTemplateConfigLegacyDto MapCompanyEmailTemplateDto(
        CompanyEmailTemplateConfigRecord x,
        List<string> dynamicKeywords) =>
        new(
            x.Id,
            x.CompanyId,
            x.TemplateType,
            x.Subject,
            x.BodyHtml,
            x.BodyHtml.Replace(HtmlBreakTag, LegacyHtmlBreakToken, StringComparison.Ordinal),
            x.CcEmails,
            x.IsActive,
            dynamicKeywords);

    private static ManualBeneficiaryEmailTemplateLegacyDto MapManualBeneficiaryTemplateDto(ManualBeneficiaryEmailTemplateRecord x) =>
        new(x.Id, x.CompanyId, x.BeneficiaryId, x.BeneficiaryName, x.TemplateType, x.Subject, x.BodyHtml, x.RecipientEmails);

    private static CompanyPdfTemplateSelectionLegacyDto MapPdfTemplateSelectionDto(CompanyPdfTemplateSelectionRecord x) =>
        new(x.Id, x.CompanyId, x.TemplateType, x.TemplateId, x.TemplateCode, x.PreviewTokenKey);
}
