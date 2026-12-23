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

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<IReadOnlyList<PricingCatalogTypeLegacyDto>>> ListPricingCatalogTypesLegacyAsync(
        int companyId,
        string? name = null,
        bool? isDropDown = null,
        bool? isCheckList = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PricingCatalogTypeLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.PricingCatalogTypeRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.StatusReg == 1);

        if (!string.IsNullOrWhiteSpace(name))
        {
            string trimmedName = name.Trim();
            query = query.Where(t => t.Name.Contains(trimmedName));
        }

        if (isDropDown.HasValue && isDropDown.Value)
            query = query.Where(t => t.IsDropDown);

        if (isCheckList.HasValue && isCheckList.Value)
            query = query.Where(t => t.IsCheckList);

        var types = await query.OrderBy(t => t.Id).ToListAsync(cancellationToken);
        var typeIds = types.Select(t => t.Id).ToList();

        var answers = await _dbContext.PricingCatalogTypeAnswerRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.StatusReg == 1 && typeIds.Contains(a.PricingCatalogTypeId))
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken);

        var answerLookup = answers
            .GroupBy(a => a.PricingCatalogTypeId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<PricingCatalogTypeAnswerLegacyDto>)g
                    .Select(a => new PricingCatalogTypeAnswerLegacyDto(a.Id, a.PricingCatalogTypeId, a.AnswerText, a.StatusReg))
                    .ToList());

        var result = types.Select(t =>
        {
            answerLookup.TryGetValue(t.Id, out var typeAnswers);
            return new PricingCatalogTypeLegacyDto(
                t.Id,
                t.CompanyId,
                t.Name,
                t.IsDropDown,
                t.IsCheckList,
                t.IsEditable,
                t.StatusReg,
                typeAnswers ?? Array.Empty<PricingCatalogTypeAnswerLegacyDto>(),
                string.Empty);
        }).ToList();

        return Result<IReadOnlyList<PricingCatalogTypeLegacyDto>>.Success(result);
    }

    public async Task<Result<IReadOnlyList<PricingCatalogTypeAnswerLegacyDto>>> GetPricingCatalogTypeAnswersLegacyAsync(
        int companyId,
        int catalogTypeId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || catalogTypeId <= 0)
            return Result<IReadOnlyList<PricingCatalogTypeAnswerLegacyDto>>.Failure("Identificador y empresa son requeridos.", "VALIDATION_ERROR");

        bool typeExists = await _dbContext.PricingCatalogTypeRecords
            .AsNoTracking()
            .AnyAsync(t => t.CompanyId == companyId && t.Id == catalogTypeId && !t.IsDeleted && t.StatusReg == 1, cancellationToken);

        if (!typeExists)
            return Result<IReadOnlyList<PricingCatalogTypeAnswerLegacyDto>>.Failure("Tipo de catálogo no encontrado.", "NOT_FOUND");

        var answers = await _dbContext.PricingCatalogTypeAnswerRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.PricingCatalogTypeId == catalogTypeId && !a.IsDeleted && a.StatusReg == 1)
            .OrderBy(a => a.Id)
            .Select(a => new PricingCatalogTypeAnswerLegacyDto(a.Id, a.PricingCatalogTypeId, a.AnswerText, a.StatusReg))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PricingCatalogTypeAnswerLegacyDto>>.Success(answers);
    }

    public async Task<Result<PricingCatalogTypeLegacyDto>> SavePricingCatalogTypeLegacyAsync(
        int companyId,
        SavePricingCatalogTypeLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var effectiveRequest = request with
        {
            CompanyId = companyId > 0 ? companyId : request.CompanyId,
            User = string.IsNullOrWhiteSpace(user) ? request.User : user.Trim()
        };

        var validation = await new SavePricingCatalogTypeLegacyRequestValidator().ValidateAsync(effectiveRequest, cancellationToken);
        if (!validation.IsValid)
            return Result<PricingCatalogTypeLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        string trimmedName = effectiveRequest.Name.Trim();
        var now = DateTime.UtcNow;
        var actor = effectiveRequest.User.Trim();
        PricingCatalogTypeRecord entity;

        if (effectiveRequest.Id > 0)
        {
            var existing = await _dbContext.PricingCatalogTypeRecords
                .FirstOrDefaultAsync(t => t.CompanyId == effectiveRequest.CompanyId && t.Id == effectiveRequest.Id && !t.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<PricingCatalogTypeLegacyDto>.Failure("Tipo de catálogo no encontrado.", "NOT_FOUND");

            if (!existing.IsEditable)
                return Result<PricingCatalogTypeLegacyDto>.Failure("El tipo de catálogo no es editable.", "BUSINESS_RULE");

            existing.Name = trimmedName;
            existing.IsDropDown = effectiveRequest.IsDropDown;
            existing.IsCheckList = effectiveRequest.IsCheckList;
            existing.StatusReg = 1;
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = now;
            entity = existing;
        }
        else
        {
            entity = new PricingCatalogTypeRecord
            {
                CompanyId = effectiveRequest.CompanyId,
                Name = trimmedName,
                IsDropDown = effectiveRequest.IsDropDown,
                IsCheckList = effectiveRequest.IsCheckList,
                IsEditable = true,
                StatusReg = 1,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.PricingCatalogTypeRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        await SyncCatalogTypeAnswersAsync(entity.Id, effectiveRequest.CompanyId, effectiveRequest.Answers, actor, now, cancellationToken);

        var activeAnswers = await _dbContext.PricingCatalogTypeAnswerRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == effectiveRequest.CompanyId && a.PricingCatalogTypeId == entity.Id && !a.IsDeleted && a.StatusReg == 1)
            .OrderBy(a => a.Id)
            .Select(a => new PricingCatalogTypeAnswerLegacyDto(a.Id, a.PricingCatalogTypeId, a.AnswerText, a.StatusReg))
            .ToListAsync(cancellationToken);

        return Result<PricingCatalogTypeLegacyDto>.Success(new PricingCatalogTypeLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.IsDropDown,
            entity.IsCheckList,
            entity.IsEditable,
            entity.StatusReg,
            activeAnswers,
            "Guardado con exito"));
    }

    public async Task<Result<string>> DeletePricingCatalogTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador y empresa son requeridos.", "VALIDATION_ERROR");

        var entity = await _dbContext.PricingCatalogTypeRecords
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == id && !t.IsDeleted && t.StatusReg == 1, cancellationToken);

        if (entity == null)
            return Result<string>.Failure("Tipo de catálogo no encontrado.", "NOT_FOUND");

        if (!entity.IsEditable)
            return Result<string>.Failure("El tipo de catálogo no es editable y no puede eliminarse.", "BUSINESS_RULE");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.StatusReg = 4;
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        var childAnswers = await _dbContext.PricingCatalogTypeAnswerRecords
            .Where(a => a.CompanyId == companyId && a.PricingCatalogTypeId == entity.Id && !a.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var ans in childAnswers)
        {
            ans.StatusReg = 4;
            ans.IsDeleted = true;
            ans.DeletedBy = actor;
            ans.DeletedAtUtc = now;
            ans.UpdatedBy = actor;
            ans.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado con exito");
    }

    private async Task SyncCatalogTypeAnswersAsync(
        int catalogTypeId,
        int companyId,
        IReadOnlyList<SavePricingCatalogAnswerItemRequest> requestedAnswers,
        string actor,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var existingAnswers = await _dbContext.PricingCatalogTypeAnswerRecords
            .Where(a => a.CompanyId == companyId && a.PricingCatalogTypeId == catalogTypeId && !a.IsDeleted)
            .ToListAsync(cancellationToken);

        var keepIds = requestedAnswers.Where(r => r.Id > 0).Select(r => r.Id).ToHashSet();

        foreach (var existing in existingAnswers)
        {
            if (!keepIds.Contains(existing.Id))
            {
                existing.StatusReg = 4;
                existing.IsDeleted = true;
                existing.DeletedBy = actor;
                existing.DeletedAtUtc = now;
                existing.UpdatedBy = actor;
                existing.UpdatedAtUtc = now;
            }
        }

        foreach (var item in requestedAnswers)
        {
            string trimmedAnswer = item.AnswerText.Trim();
            if (item.Id > 0)
            {
                var matched = existingAnswers.FirstOrDefault(a => a.Id == item.Id);
                if (matched != null)
                {
                    matched.AnswerText = trimmedAnswer;
                    matched.StatusReg = 1;
                    matched.UpdatedBy = actor;
                    matched.UpdatedAtUtc = now;
                    continue;
                }
            }

            _dbContext.PricingCatalogTypeAnswerRecords.Add(new PricingCatalogTypeAnswerRecord
            {
                CompanyId = companyId,
                PricingCatalogTypeId = catalogTypeId,
                AnswerText = trimmedAnswer,
                StatusReg = 1,
                CreatedBy = actor,
                CreatedAtUtc = now
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
