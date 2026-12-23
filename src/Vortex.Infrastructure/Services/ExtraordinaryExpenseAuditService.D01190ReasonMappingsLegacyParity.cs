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

public partial class ExtraordinaryExpenseAuditService
{
    public async Task<Result<ReasonConceptUniverseResultLegacyDto>> QueryReasonConceptUniverseLegacyAsync(
        int companyId,
        int expenseConceptId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || expenseConceptId <= 0)
            return Result<ReasonConceptUniverseResultLegacyDto>.Failure("CompanyId y ExpenseConceptId son obligatorios.", "VALIDATION_ERROR");

        var mappings = await _dbContext.ReasonToExpenseConceptMappings
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && m.ExpenseConceptId == expenseConceptId && !m.IsDeleted)
            .OrderBy(m => m.ReasonCode)
            .ToListAsync(ct);

        var assignedIds = mappings.Select(m => m.CancellationReasonId).ToHashSet();
        var reasonsQuery = _dbContext.OperationCancellationReasons
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.IsActive && !r.IsDeleted && !assignedIds.Contains(r.Id));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            reasonsQuery = reasonsQuery.Where(r => r.Code.ToUpper().Contains(term) || r.Name.ToUpper().Contains(term));
        }

        var unassigned = await reasonsQuery
            .OrderBy(r => r.Code)
            .Select(r => new ConceptReasonOptionLegacyDto(r.Id, r.Code, r.Name, r.ModuleCategory))
            .ToListAsync(ct);

        var linked = mappings.Select(m => new ConceptLinkedReasonMappingLegacyDto(
            m.Id, m.ExpenseConceptId, m.CancellationReasonId, m.ReasonCode,
            m.ReasonName, m.ConceptCode, m.ConceptName, m.IsDeductible)).ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            linked = linked.Where(m => m.ReasonCode.ToUpperInvariant().Contains(term)
                                       || m.ReasonName.ToUpperInvariant().Contains(term)).ToList();
        }

        return Result<ReasonConceptUniverseResultLegacyDto>.Success(
            new ReasonConceptUniverseResultLegacyDto(expenseConceptId, unassigned, linked));
    }

    public async Task<Result<IReadOnlyList<ConceptLinkedReasonMappingLegacyDto>>> BatchAssignReasonsToConceptLegacyAsync(
        int companyId,
        BatchAssignReasonsConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.ExpenseConceptId <= 0)
            return Result<IReadOnlyList<ConceptLinkedReasonMappingLegacyDto>>.Failure("Debe seleccionar primero un Concepto.", "MISSING_CONCEPT");
        if (request.CancellationReasonIds is null || request.CancellationReasonIds.Count == 0)
            return Result<IReadOnlyList<ConceptLinkedReasonMappingLegacyDto>>.Failure("Debe seleccionar al menos un motivo.", "EMPTY_SELECTION");

        var reasonIds = request.CancellationReasonIds.Distinct().ToList();
        var reasons = await _dbContext.OperationCancellationReasons
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted && reasonIds.Contains(r.Id))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var created = new List<ReasonToExpenseConceptMapping>();
        foreach (var reason in reasons)
        {
            bool exists = await _dbContext.ReasonToExpenseConceptMappings.AnyAsync(
                m => m.CompanyId == companyId && m.ExpenseConceptId == request.ExpenseConceptId && m.CancellationReasonId == reason.Id && !m.IsDeleted, ct);
            if (exists)
                return Result<IReadOnlyList<ConceptLinkedReasonMappingLegacyDto>>.Failure(
                    "Este Motivo ya esta relacionado a un concepto fiscal.",
                    "DUPLICATE_MAPPING");

            var entity = new ReasonToExpenseConceptMapping
            {
                CompanyId = companyId,
                CancellationReasonId = reason.Id,
                ReasonCode = reason.Code,
                ReasonName = reason.Name,
                ExpenseConceptId = request.ExpenseConceptId,
                ConceptCode = string.IsNullOrWhiteSpace(request.ConceptCode) ? $"CON-{request.ExpenseConceptId}" : request.ConceptCode.Trim(),
                ConceptName = string.IsNullOrWhiteSpace(request.ConceptName) ? reason.Name : request.ConceptName.Trim(),
                IsDeductible = true,
                CreatedBy = actor
            };
            _dbContext.ReasonToExpenseConceptMappings.Add(entity);
            created.Add(entity);
        }

        if (created.Count > 0)
            await _dbContext.SaveChangesAsync(ct);

        return Result<IReadOnlyList<ConceptLinkedReasonMappingLegacyDto>>.Success(
            created.Select(m => new ConceptLinkedReasonMappingLegacyDto(
                m.Id, m.ExpenseConceptId, m.CancellationReasonId, m.ReasonCode,
                m.ReasonName, m.ConceptCode, m.ConceptName, m.IsDeductible)).ToList());
    }

    public async Task<Result<string>> BatchRemoveReasonConceptMappingsLegacyAsync(
        int companyId,
        BatchRemoveReasonMappingsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.MappingIds is null || request.MappingIds.Count == 0)
            return Result<string>.Failure("Debe seleccionar al menos un motivo.", "EMPTY_SELECTION");

        var ids = request.MappingIds.Distinct().ToList();
        var mappings = await _dbContext.ReasonToExpenseConceptMappings
            .Where(m => m.CompanyId == companyId && !m.IsDeleted && ids.Contains(m.Id))
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var m in mappings)
        {
            m.IsDeleted = true;
            m.DeletedAtUtc = now;
            m.DeletedBy = actor;
        }

        if (mappings.Count > 0)
            await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Todos los motivos seleccionados fueron quitados.");
    }
}
