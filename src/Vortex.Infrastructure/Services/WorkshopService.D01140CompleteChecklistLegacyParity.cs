using System;
using System.Linq;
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
    public async Task<Result<InteractiveChecklistFormLegacyDto>> GetInteractiveChecklistForCompletionAsync(
        int companyId,
        int templateId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || templateId <= 0)
            return Result<InteractiveChecklistFormLegacyDto>.Failure("Identificador de empresa o plantilla inválido.", "VALIDATION_ERROR");

        var template = await _dbContext.DynamicChecklistTemplateRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == templateId, ct);

        if (template == null)
            return Result<InteractiveChecklistFormLegacyDto>.Failure("Plantilla de checklist no encontrada.", "NOT_FOUND");

        var progress = await _dbContext.DynamicChecklistProgressRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.ChecklistTemplateId == templateId && x.Status == "EN PROCESO")
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);

        return Result<InteractiveChecklistFormLegacyDto>.Success(
            new InteractiveChecklistFormLegacyDto(
                MapTemplateDto(template),
                progress?.Id,
                progress?.FormDataJson,
                progress?.Status,
                progress?.UpdatedAtUtc ?? progress?.CreatedAtUtc));
    }

    public async Task<Result<DynamicChecklistProgressItemLegacyDto>> SaveChecklistDraftProgressAsync(
        SaveChecklistDraftProgressLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveChecklistDraftProgressLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<DynamicChecklistProgressItemLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        if (!TryValidateNonEmptyJsonPayload(request.FormDataJson))
            return Result<DynamicChecklistProgressItemLegacyDto>.Failure("FormDataJson debe ser un JSON válido con respuestas del checklist.", "VALIDATION_ERROR");

        var templateExists = await _dbContext.DynamicChecklistTemplateRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ChecklistTemplateId, ct);
        if (!templateExists)
            return Result<DynamicChecklistProgressItemLegacyDto>.Failure("La plantilla de checklist especificada no existe.", "NOT_FOUND");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var existing = await _dbContext.DynamicChecklistProgressRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ChecklistTemplateId == request.ChecklistTemplateId && x.Status == "EN PROCESO")
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);

        if (existing == null)
        {
            existing = new DynamicChecklistProgressRecord
            {
                CompanyId = request.CompanyId,
                ChecklistTemplateId = request.ChecklistTemplateId,
                FormDataJson = request.FormDataJson.Trim(),
                Status = "EN PROCESO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.DynamicChecklistProgressRecords.Add(existing);
        }
        else
        {
            existing.FormDataJson = request.FormDataJson.Trim();
            existing.UpdatedAtUtc = nowUtc;
            existing.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<DynamicChecklistProgressItemLegacyDto>.Success(MapProgressDto(existing));
    }

    public async Task<Result<DynamicChecklistCompletionItemLegacyDto>> CompleteChecklistInteractiveAsync(
        CompleteChecklistInteractiveLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CompleteChecklistInteractiveLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<DynamicChecklistCompletionItemLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        if (!TryValidateNonEmptyJsonArray(request.CompletedDataJson))
            return Result<DynamicChecklistCompletionItemLegacyDto>.Failure("CompletedDataJson debe contener un arreglo JSON válido con elementos del checklist.", "VALIDATION_ERROR");

        var templateExists = await _dbContext.DynamicChecklistTemplateRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ChecklistTemplateId, ct);
        if (!templateExists)
            return Result<DynamicChecklistCompletionItemLegacyDto>.Failure("La plantilla de checklist especificada no existe.", "NOT_FOUND");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        DynamicChecklistCompletionRecord completion;

        if (request.ExistingCompletionId is > 0)
        {
            var found = await _dbContext.DynamicChecklistCompletionRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ExistingCompletionId.Value, ct);
            if (found == null)
                return Result<DynamicChecklistCompletionItemLegacyDto>.Failure("Checklist completado no encontrado para actualización.", "NOT_FOUND");

            completion = found;
            completion.UpdatedAtUtc = nowUtc;
            completion.UpdatedBy = actor;
        }
        else
        {
            completion = new DynamicChecklistCompletionRecord
            {
                CompanyId = request.CompanyId,
                ChecklistTemplateId = request.ChecklistTemplateId,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.DynamicChecklistCompletionRecords.Add(completion);
        }

        completion.Title = request.Title.Trim();
        completion.CompletedDataJson = request.CompletedDataJson.Trim();
        completion.RenderedHtml = RenderSafeChecklistHtml(completion.Title, completion.CompletedDataJson);
        completion.CompletedByUser = actor;
        completion.Status = "COMPLETADO";

        var openDrafts = await _dbContext.DynamicChecklistProgressRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ChecklistTemplateId == request.ChecklistTemplateId && x.Status == "EN PROCESO")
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

    private static DynamicChecklistProgressItemLegacyDto MapProgressDto(DynamicChecklistProgressRecord x)
        => new(x.Id, x.CompanyId, x.ChecklistTemplateId, x.FormDataJson, x.Status, x.CreatedAtUtc, x.UpdatedAtUtc, x.CreatedBy);

    private static bool TryValidateNonEmptyJsonPayload(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.ValueKind switch
            {
                JsonValueKind.Array => doc.RootElement.GetArrayLength() > 0,
                JsonValueKind.Object => doc.RootElement.EnumerateObject().Any(),
                _ => false
            };
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
