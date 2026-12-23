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
    // =========================================================================
    // L719: brwchecklistdesigner.aspx (DynamicChecklistTemplateRecords)
    // =========================================================================

    public async Task<Result<List<DynamicChecklistTemplateItemLegacyDto>>> GetDynamicChecklistTemplatesAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<DynamicChecklistTemplateItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _dbContext.DynamicChecklistTemplateRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO");

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var term = filter.Trim().ToUpperInvariant();
                query = query.Where(x => x.Name.ToUpper().Contains(term) || (x.Description != null && x.Description.ToUpper().Contains(term)));
            }

            var entities = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
            return Result<List<DynamicChecklistTemplateItemLegacyDto>>.Success(entities.Select(MapTemplateDto).ToList());
        }
        catch (Exception ex)
        {
            return Result<List<DynamicChecklistTemplateItemLegacyDto>>.Failure($"Error al cargar plantillas de checklist: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<DynamicChecklistTemplateItemLegacyDto>> GetDynamicChecklistTemplateByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.DynamicChecklistTemplateRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, ct);

        return entity == null
            ? Result<DynamicChecklistTemplateItemLegacyDto>.Failure("Plantilla de checklist no encontrada.", "NOT_FOUND")
            : Result<DynamicChecklistTemplateItemLegacyDto>.Success(MapTemplateDto(entity));
    }

    public async Task<Result<DynamicChecklistTemplateItemLegacyDto>> SaveDynamicChecklistTemplateAsync(
        SaveDynamicChecklistTemplateLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SaveDynamicChecklistTemplateLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<DynamicChecklistTemplateItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            if (!TryValidateNonEmptyJsonArray(request.ElementsJson))
                return Result<DynamicChecklistTemplateItemLegacyDto>.Failure("Agrega al menos un elemento válido al checklist.", "EMPTY_CHECKLIST_ELEMENTS");

            var nowUtc = DateTime.UtcNow;
            var actor = request.User.Trim();
            DynamicChecklistTemplateRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _dbContext.DynamicChecklistTemplateRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

                if (entity == null)
                    return Result<DynamicChecklistTemplateItemLegacyDto>.Failure("Plantilla de checklist no encontrada.", "NOT_FOUND");

                entity.VersionNumber += 1;
            }
            else
            {
                entity = new DynamicChecklistTemplateRecord
                {
                    CompanyId = request.CompanyId,
                    VersionNumber = 1,
                    Status = "ACTIVO",
                    CreatedAtUtc = nowUtc,
                    CreatedBy = actor
                };
                _dbContext.DynamicChecklistTemplateRecords.Add(entity);
            }

            entity.Name = request.Name.Trim();
            entity.Description = request.Description?.Trim();
            entity.ElementsJson = request.ElementsJson.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(ct);
            return Result<DynamicChecklistTemplateItemLegacyDto>.Success(MapTemplateDto(entity));
        }
        catch (Exception ex)
        {
            return Result<DynamicChecklistTemplateItemLegacyDto>.Failure($"Error al guardar plantilla de checklist: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> DeleteDynamicChecklistTemplateAsync(
        DeleteDynamicChecklistTemplateLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new DeleteDynamicChecklistTemplateLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var entity = await _dbContext.DynamicChecklistTemplateRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

            if (entity == null)
                return Result<bool>.Failure("Plantilla de checklist no encontrada.", "NOT_FOUND");

            entity.IsDeleted = true;
            entity.Status = "ELIMINADO";
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = request.User.Trim();
            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al eliminar plantilla de checklist: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    // =========================================================================
    // L720: brwchecklistmanager.aspx (DynamicChecklistCompletionRecords)
    // =========================================================================

    public async Task<Result<List<DynamicChecklistCompletionItemLegacyDto>>> GetDynamicChecklistCompletionsAsync(
        int companyId,
        int? checklistTemplateId = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<DynamicChecklistCompletionItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _dbContext.DynamicChecklistCompletionRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != "ELIMINADO");

            if (checklistTemplateId.HasValue && checklistTemplateId.Value > 0)
                query = query.Where(x => x.ChecklistTemplateId == checklistTemplateId.Value);

            var entities = await query.OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
            return Result<List<DynamicChecklistCompletionItemLegacyDto>>.Success(entities.Select(MapCompletionDto).ToList());
        }
        catch (Exception ex)
        {
            return Result<List<DynamicChecklistCompletionItemLegacyDto>>.Failure($"Error al consultar checklists completados: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<DynamicChecklistCompletionItemLegacyDto>> GetDynamicChecklistCompletionByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.DynamicChecklistCompletionRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, ct);

        return entity == null
            ? Result<DynamicChecklistCompletionItemLegacyDto>.Failure("Checklist completado no encontrado.", "NOT_FOUND")
            : Result<DynamicChecklistCompletionItemLegacyDto>.Success(MapCompletionDto(entity));
    }

    public async Task<Result<DynamicChecklistCompletionItemLegacyDto>> SaveDynamicChecklistCompletionAsync(
        SaveDynamicChecklistCompletionLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SaveDynamicChecklistCompletionLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<DynamicChecklistCompletionItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            if (!TryValidateNonEmptyJsonArray(request.CompletedDataJson))
                return Result<DynamicChecklistCompletionItemLegacyDto>.Failure("Datos completados inválidos o vacíos.", "INVALID_COMPLETED_DATA");

            var template = await _dbContext.DynamicChecklistTemplateRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ChecklistTemplateId, ct);

            if (template == null)
                return Result<DynamicChecklistCompletionItemLegacyDto>.Failure("Plantilla de checklist no encontrada.", "NOT_FOUND");

            var nowUtc = DateTime.UtcNow;
            var actor = request.User.Trim();
            DynamicChecklistCompletionRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _dbContext.DynamicChecklistCompletionRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);
                if (entity == null)
                    return Result<DynamicChecklistCompletionItemLegacyDto>.Failure("Checklist completado no encontrado.", "NOT_FOUND");
            }
            else
            {
                entity = new DynamicChecklistCompletionRecord
                {
                    CompanyId = request.CompanyId,
                    CreatedAtUtc = nowUtc,
                    CreatedBy = actor
                };
                _dbContext.DynamicChecklistCompletionRecords.Add(entity);
            }

            entity.ChecklistTemplateId = template.Id;
            entity.Title = request.Title.Trim();
            entity.CompletedDataJson = request.CompletedDataJson.Trim();
            entity.RenderedHtml = RenderSafeChecklistHtml(entity.Title, request.CompletedDataJson);
            entity.CompletedByUser = actor;
            entity.Status = "COMPLETADO";
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(ct);
            return Result<DynamicChecklistCompletionItemLegacyDto>.Success(MapCompletionDto(entity));
        }
        catch (Exception ex)
        {
            return Result<DynamicChecklistCompletionItemLegacyDto>.Failure($"Error al guardar checklist completado: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> DeleteDynamicChecklistCompletionAsync(
        DeleteDynamicChecklistCompletionLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new DeleteDynamicChecklistCompletionLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var entity = await _dbContext.DynamicChecklistCompletionRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

            if (entity == null)
                return Result<bool>.Failure("Checklist completado no encontrado.", "NOT_FOUND");

            entity.IsDeleted = true;
            entity.Status = "ELIMINADO";
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = request.User.Trim();
            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al eliminar checklist completado: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    private static bool TryValidateNonEmptyJsonArray(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return false;
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.ValueKind == JsonValueKind.Array && doc.RootElement.GetArrayLength() > 0;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static string RenderSafeChecklistHtml(string title, string completedDataJson)
    {
        var sb = new StringBuilder();
        sb.Append("<section class=\"checklist-completed\"><h2>");
        sb.Append(WebUtility.HtmlEncode(title));
        sb.Append("</h2><ul>");
        using var doc = JsonDocument.Parse(completedDataJson);
        foreach (var el in doc.RootElement.EnumerateArray())
        {
            var label = el.TryGetProperty("text", out var tProp) ? tProp.GetString() ?? string.Empty : string.Empty;
            var val = el.TryGetProperty("textValue", out var vProp) ? vProp.GetString() ?? string.Empty : string.Empty;
            sb.Append("<li><strong>").Append(WebUtility.HtmlEncode(label)).Append("</strong>");
            if (!string.IsNullOrEmpty(val))
                sb.Append(": ").Append(WebUtility.HtmlEncode(val));
            sb.Append("</li>");
        }
        sb.Append("</ul></section>");
        return sb.ToString();
    }

    private static DynamicChecklistTemplateItemLegacyDto MapTemplateDto(DynamicChecklistTemplateRecord x) => new(
        x.Id, x.CompanyId, x.Name, x.Description, x.ElementsJson, x.VersionNumber, x.Status, x.CreatedAtUtc, x.CreatedBy);

    private static DynamicChecklistCompletionItemLegacyDto MapCompletionDto(DynamicChecklistCompletionRecord x) => new(
        x.Id, x.CompanyId, x.ChecklistTemplateId, x.Title, x.CompletedDataJson, x.RenderedHtml,
        x.CompletedByUser, x.Status, x.CreatedAtUtc, x.CreatedBy);
}
