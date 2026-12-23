using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    private static readonly JsonSerializerOptions PositionalJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<Result<PositionalChecklistFormLegacyDto>> GetPositionalChecklistFormAsync(
        int companyId,
        int templateId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || templateId <= 0)
            return Result<PositionalChecklistFormLegacyDto>.Failure("Identificador de empresa o plantilla inválido.", "VALIDATION_ERROR");

        var template = await _dbContext.DynamicChecklistTemplateRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == templateId, ct);

        if (template == null)
            return Result<PositionalChecklistFormLegacyDto>.Failure("Plantilla de checklist no encontrada.", "NOT_FOUND");

        var elements = ParsePositionalElements(template.ElementsJson);

        var progress = await _dbContext.DynamicChecklistProgressRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.ChecklistTemplateId == templateId && x.Status == "EN PROCESO")
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);

        return Result<PositionalChecklistFormLegacyDto>.Success(
            new PositionalChecklistFormLegacyDto(
                MapTemplateDto(template),
                elements.Count,
                progress?.FormDataJson,
                progress?.UpdatedAtUtc ?? progress?.CreatedAtUtc,
                elements));
    }

    public async Task<Result<DynamicChecklistCompletionItemLegacyDto>> GeneratePositionalChecklistHtmlAsync(
        CompletePositionalChecklistLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CompletePositionalChecklistLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<DynamicChecklistCompletionItemLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        if (!TryValidateNonEmptyJsonArray(request.FormDataJson))
            return Result<DynamicChecklistCompletionItemLegacyDto>.Failure("FormDataJson debe contener un arreglo JSON válido con los valores del formulario.", "VALIDATION_ERROR");

        var template = await _dbContext.DynamicChecklistTemplateRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ChecklistTemplateId, ct);

        if (template == null)
            return Result<DynamicChecklistCompletionItemLegacyDto>.Failure("La plantilla de checklist especificada no existe.", "NOT_FOUND");

        var elements = ParsePositionalElements(template.ElementsJson);
        var formAnswers = ParsePositionalAnswers(request.FormDataJson);
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        var title = string.IsNullOrWhiteSpace(request.Title)
            ? $"{template.Name} - {nowUtc:dd/MM/yyyy HH:mm}"
            : request.Title.Trim();

        var html = BuildLegacyPositionalHtml(template.Name, template.Description ?? string.Empty, elements, formAnswers, nowUtc);

        var completion = new DynamicChecklistCompletionRecord
        {
            CompanyId = request.CompanyId,
            ChecklistTemplateId = template.Id,
            Title = title,
            CompletedDataJson = request.FormDataJson.Trim(),
            RenderedHtml = html,
            CompletedByUser = actor,
            Status = "COMPLETADO",
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };
        _dbContext.DynamicChecklistCompletionRecords.Add(completion);

        var openDrafts = await _dbContext.DynamicChecklistProgressRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ChecklistTemplateId == template.Id && x.Status == "EN PROCESO")
            .ToListAsync(ct);

        foreach (var draft in openDrafts)
        {
            draft.FormDataJson = completion.CompletedDataJson;
            draft.Status = "COMPLETADO";
            draft.UpdatedAtUtc = nowUtc;
            draft.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<DynamicChecklistCompletionItemLegacyDto>.Success(MapCompletionDto(completion));
    }

    private static List<PositionalChecklistElementDto> ParsePositionalElements(string elementsJson)
    {
        try
        {
            var items = JsonSerializer.Deserialize<List<PositionalChecklistElementDto>>(elementsJson, PositionalJsonOptions);
            return items ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static List<PositionalAnswerPayload> ParsePositionalAnswers(string formDataJson)
    {
        try
        {
            var items = JsonSerializer.Deserialize<List<PositionalAnswerPayload>>(formDataJson, PositionalJsonOptions);
            return items ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static string BuildLegacyPositionalHtml(
        string name,
        string description,
        IReadOnlyList<PositionalChecklistElementDto> elements,
        IReadOnlyList<PositionalAnswerPayload> formData,
        DateTime completedAtUtc)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html><html lang=\"es\"><head><meta charset=\"UTF-8\">");
        sb.AppendLine($"<title>{WebUtility.HtmlEncode(name)}</title>");
        sb.AppendLine("</head><body>");
        sb.AppendLine("<div class=\"header\">");
        sb.AppendLine($"<h1>{WebUtility.HtmlEncode(name)}</h1>");
        sb.AppendLine($"<p>{WebUtility.HtmlEncode(description)}</p>");
        sb.AppendLine($"<div class=\"date\">Completado el: {completedAtUtc:dd/MM/yyyy} a las {completedAtUtc:HH:mm}</div>");
        sb.AppendLine("</div><div class=\"content-area\">");

        for (var i = 0; i < elements.Count; i++)
        {
            var el = elements[i];
            var answer = i < formData.Count ? formData[i] : null;
            AppendPositionalElementHtml(sb, el, answer);
        }

        sb.AppendLine("</div></body></html>");
        return sb.ToString();
    }

    private static void AppendPositionalElementHtml(
        StringBuilder sb,
        PositionalChecklistElementDto el,
        PositionalAnswerPayload? answer)
    {
        var type = (el.Type ?? string.Empty).Trim().ToLowerInvariant();
        var style = $"left: {el.X}px; top: {el.Y}px; width: {el.Width}px;";
        var encodedText = WebUtility.HtmlEncode(el.Text ?? string.Empty);

        switch (type)
        {
            case "section":
                sb.AppendLine($"<div class=\"form-element section-title\" style=\"{style}\">{encodedText}</div>");
                break;

            case "subtitle":
                sb.AppendLine($"<div class=\"form-element subtitle-element\" style=\"{style}\">{encodedText}</div>");
                break;

            case "checkbox":
                var isChecked = answer?.Checked == true;
                sb.AppendLine($"<div class=\"form-element{(isChecked ? " completed" : "")}\" style=\"{style}\"><span>{(isChecked ? "☑️" : "☐")}</span><strong>{encodedText}</strong></div>");
                break;

            case "checkbox-text":
                var isCheckedText = answer?.Checked == true;
                var valText = WebUtility.HtmlEncode(answer?.TextValue ?? string.Empty);
                sb.AppendLine($"<div class=\"form-element{(isCheckedText ? " completed" : "")}\" style=\"{style}\"><span>{(isCheckedText ? "☑️" : "☐")}</span><strong>{encodedText}</strong><input type=\"text\" value=\"{valText}\" readonly /></div>");
                break;

            case "text-only":
                var textOnlyVal = WebUtility.HtmlEncode(answer?.TextValue ?? string.Empty);
                sb.AppendLine($"<div class=\"form-element\" style=\"{style}\"><strong>{encodedText}</strong><input type=\"text\" value=\"{textOnlyVal}\" readonly /></div>");
                break;

            case "radio-group-horizontal":
                sb.AppendLine($"<div class=\"form-element\" style=\"{style}\"><div class=\"radio-group-horizontal\">");
                if (el.Options != null)
                {
                    foreach (var opt in el.Options)
                    {
                        var selected = answer?.SelectedOptions?.Exists(o => o.Text == opt.Text && o.Selected) == true || opt.Selected;
                        sb.AppendLine($"<div class=\"radio-option-horizontal\"><span>{(selected ? "☑️" : "☐")}</span><strong>{WebUtility.HtmlEncode(opt.Text)}</strong></div>");
                    }
                }
                sb.AppendLine("</div></div>");
                break;
        }
    }

    private sealed class PositionalAnswerPayload
    {
        public string? ElementId { get; set; }
        public bool Checked { get; set; }
        public string? TextValue { get; set; }
        public List<PositionalOptionPayload>? SelectedOptions { get; set; }
    }

    private sealed class PositionalOptionPayload
    {
        public string Text { get; set; } = string.Empty;
        public bool Selected { get; set; }
    }
}
