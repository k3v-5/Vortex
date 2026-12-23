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

public partial class FleetMasterService
{
    public async Task<Result<List<ExtraordinaryExpenseApprovalLegacyDto>>> ListExtraordinaryExpenseApprovalsLegacyAsync(
        int companyId,
        int? expenseConceptId = null,
        string? status = null,
        string? operatorName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ExtraordinaryExpenseApprovalLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.GcExtraordinaryExpenseApprovalRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (expenseConceptId is > 0)
            query = query.Where(x => x.ExpenseConceptId == expenseConceptId.Value);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName.Contains(operatorName.Trim()));

        if (startDateUtc.HasValue)
            query = query.Where(x => x.ExpenseDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.ExpenseDateUtc <= endDateUtc.Value);

        var rows = await query
            .OrderByDescending(x => x.ExpenseDateUtc)
            .ThenBy(x => x.OperatorName)
            .ToListAsync(ct);

        return Result<List<ExtraordinaryExpenseApprovalLegacyDto>>.Success(rows.Select(MapExtraordinaryExpenseDto).ToList());
    }

    public async Task<Result<ExtraordinaryExpenseApprovalLegacyDto>> UpsertExtraordinaryExpenseApprovalLegacyAsync(
        UpsertExtraordinaryExpenseApprovalLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertExtraordinaryExpenseApprovalLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ExtraordinaryExpenseApprovalLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        GcExtraordinaryExpenseApprovalRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.GcExtraordinaryExpenseApprovalRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<ExtraordinaryExpenseApprovalLegacyDto>.Failure($"Gasto extraordinario #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new GcExtraordinaryExpenseApprovalRecord
            {
                CompanyId = request.CompanyId,
                Status = "PENDIENTE",
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.GcExtraordinaryExpenseApprovalRecords.Add(entity);
        }

        entity.ExpenseConceptId = request.ExpenseConceptId;
        entity.ExpenseConceptName = request.ExpenseConceptName.Trim();
        entity.OriginCode = request.OriginCode.Trim().ToUpperInvariant();
        entity.OperatorName = request.OperatorName.Trim();
        entity.TripFolio = request.TripFolio.Trim();
        entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
        entity.ExpenseDateUtc = request.ExpenseDateUtc;
        entity.RequestedAmount = decimal.Round(request.RequestedAmount, 4);
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<ExtraordinaryExpenseApprovalLegacyDto>.Success(MapExtraordinaryExpenseDto(entity));
    }

    public async Task<Result<AuthorizeExtraordinaryExpensesBatchLegacyResultDto>> AuthorizeExtraordinaryExpensesLegacyAsync(
        AuthorizeExtraordinaryExpensesBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AuthorizeExtraordinaryExpensesBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AuthorizeExtraordinaryExpensesBatchLegacyResultDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctIds = request.ExpenseIds.Distinct().ToList();
        var records = await _context.GcExtraordinaryExpenseApprovalRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        var eligible = records.Where(r => r.OriginCode == "GC" && r.Status == "PENDIENTE").ToList();
        var skippedNonGc = records.Count(r => r.OriginCode != "GC");

        if (eligible.Count == 0)
            return Result<AuthorizeExtraordinaryExpensesBatchLegacyResultDto>.Failure("No se autorizó ningún gasto (se requiere origen GC y estatus PENDIENTE).", "NONE_AUTHORIZED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        foreach (var item in eligible)
        {
            item.Status = "AUTORIZADO";
            item.AuthorizedBy = actor;
            item.AuthorizedAtUtc = now;
            item.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<AuthorizeExtraordinaryExpensesBatchLegacyResultDto>.Success(new AuthorizeExtraordinaryExpensesBatchLegacyResultDto(
            eligible.Count,
            skippedNonGc,
            eligible.Sum(e => e.RequestedAmount)));
    }

    private static ExtraordinaryExpenseApprovalLegacyDto MapExtraordinaryExpenseDto(GcExtraordinaryExpenseApprovalRecord r) => new(
        r.Id, r.CompanyId, r.ExpenseConceptId, r.ExpenseConceptName, r.OriginCode, r.OperatorName,
        r.TripFolio, r.UnitNumber, r.ExpenseDateUtc, r.RequestedAmount, r.Status, r.AuthorizedBy, r.AuthorizedAtUtc);
}
