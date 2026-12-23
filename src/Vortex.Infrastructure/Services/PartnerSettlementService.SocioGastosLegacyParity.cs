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

public partial class PartnerSettlementService
{
    public async Task<Result<List<PartnerSettlementExpenseConceptDto>>> ListPartnerSettlementExpenseConceptsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PartnerSettlementExpenseConceptDto>>.Failure("Empresa requerida.");

        var query = _dbContext.PartnerSettlementExpenseConcepts
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        var list = await query
            .OrderBy(c => c.ConceptName)
            .ToListAsync(ct);

        var dtos = list.Select(c => new PartnerSettlementExpenseConceptDto(
            c.Id,
            c.CompanyId,
            c.ConceptName,
            c.IsPerception,
            c.IsDeduction,
            c.IsActive
        )).ToList();

        return Result<List<PartnerSettlementExpenseConceptDto>>.Success(dtos);
    }

    public async Task<Result<PartnerSettlementExpenseConceptDto>> GetPartnerSettlementExpenseConceptByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PartnerSettlementExpenseConceptDto>.Failure("Empresa requerida.");

        var c = await _dbContext.PartnerSettlementExpenseConcepts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (c == null)
            return Result<PartnerSettlementExpenseConceptDto>.Failure("Concepto de liquidación socio no encontrado.");

        var dto = new PartnerSettlementExpenseConceptDto(
            c.Id,
            c.CompanyId,
            c.ConceptName,
            c.IsPerception,
            c.IsDeduction,
            c.IsActive
        );

        return Result<PartnerSettlementExpenseConceptDto>.Success(dto);
    }

    public async Task<Result<PartnerSettlementExpenseConceptDto>> SavePartnerSettlementExpenseConceptLegacyAsync(
        int companyId,
        SavePartnerSettlementExpenseConceptRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PartnerSettlementExpenseConceptDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.ConceptName))
            return Result<PartnerSettlementExpenseConceptDto>.Failure("Favor de capturar el nombre del concepto.");

        string normalizedName = request.ConceptName.Trim().ToUpperInvariant();

        PartnerSettlementExpenseConcept entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.PartnerSettlementExpenseConcepts
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.Id.Value && !x.IsDeleted, ct);

            if (existing == null)
                return Result<PartnerSettlementExpenseConceptDto>.Failure("Concepto no encontrado para actualizar.");

            existing.ConceptName = normalizedName;
            existing.IsPerception = request.IsPerception;
            existing.IsDeduction = request.IsDeduction;
            existing.IsActive = request.IsActive ?? existing.IsActive;
            existing.UpdatedBy = user;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            entity = existing;
        }
        else
        {
            entity = new PartnerSettlementExpenseConcept
            {
                CompanyId = companyId,
                ConceptName = normalizedName,
                IsPerception = request.IsPerception,
                IsDeduction = request.IsDeduction,
                IsActive = request.IsActive ?? true,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.PartnerSettlementExpenseConcepts.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new PartnerSettlementExpenseConceptDto(
            entity.Id,
            entity.CompanyId,
            entity.ConceptName,
            entity.IsPerception,
            entity.IsDeduction,
            entity.IsActive
        );

        return Result<PartnerSettlementExpenseConceptDto>.Success(dto);
    }

    public async Task<Result<bool>> DeletePartnerSettlementExpenseConceptLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<bool>.Failure("Empresa requerida.");

        var existing = await _dbContext.PartnerSettlementExpenseConcepts
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, ct);

        if (existing == null)
            return Result<bool>.Failure("Concepto no encontrado para eliminar.");

        bool isUsed = await _dbContext.SpecializedPartnerExpenseItems
            .AnyAsync(e => e.CompanyId == companyId && e.ExpenseConceptCode == existing.ConceptName && !e.IsDeleted, ct);

        if (isUsed)
            return Result<bool>.Failure("No se puede eliminar el concepto ya que tiene registros relacionados");

        existing.IsDeleted = true;
        existing.DeletedBy = user;
        existing.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
