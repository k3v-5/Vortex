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

public partial class ExecutiveBiService
{
    public async Task<Result<List<ExtraordinaryExpenseReceiptMasterLegacyDto>>> ListExtraordinaryExpenseForReceiptLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? expenseTypeId = null,
        string? workerName = null,
        string? loadTag = null,
        bool onlyUnreceipted = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ExtraordinaryExpenseReceiptMasterLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.ExtraordinaryExpenseReceiptMasterRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (onlyUnreceipted)
            query = query.Where(x => x.ReceiptFolio == null);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.ExpenseDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.ExpenseDateUtc <= endDateUtc.Value);

        if (expenseTypeId is > 0)
            query = query.Where(x => x.ExpenseTypeId == expenseTypeId.Value);

        if (!string.IsNullOrWhiteSpace(workerName))
            query = query.Where(x => x.WorkerName.Contains(workerName.Trim()));

        if (!string.IsNullOrWhiteSpace(loadTag))
            query = query.Where(x => x.LoadTag.Contains(loadTag.Trim()));

        var rows = await query
            .OrderByDescending(x => x.ExpenseDateUtc)
            .ThenBy(x => x.WorkerName)
            .ToListAsync(ct);

        return Result<List<ExtraordinaryExpenseReceiptMasterLegacyDto>>.Success(rows.Select(MapExpenseReceiptDto).ToList());
    }

    public async Task<Result<ExtraordinaryExpenseReceiptMasterLegacyDto>> UpsertExtraordinaryExpenseForReceiptLegacyAsync(
        UpsertExtraordinaryExpenseForReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertExtraordinaryExpenseForReceiptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ExtraordinaryExpenseReceiptMasterLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        ExtraordinaryExpenseReceiptMasterRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.ExtraordinaryExpenseReceiptMasterRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<ExtraordinaryExpenseReceiptMasterLegacyDto>.Failure($"Gasto extraordinario #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new ExtraordinaryExpenseReceiptMasterRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = "SYSTEM"
            };
            _dbContext.ExtraordinaryExpenseReceiptMasterRecords.Add(entity);
        }

        entity.ExpenseTypeId = request.ExpenseTypeId;
        entity.ExpenseTypeName = request.ExpenseTypeName.Trim();
        entity.WorkerName = request.WorkerName.Trim();
        entity.LoadTag = request.LoadTag.Trim();
        entity.ExpenseDateUtc = request.ExpenseDateUtc;
        entity.Amount = decimal.Round(request.Amount, 4);
        entity.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExtraordinaryExpenseReceiptMasterLegacyDto>.Success(MapExpenseReceiptDto(entity));
    }

    public async Task<Result<GenerateExtraordinaryExpenseReceiptLegacyResultDto>> GenerateExtraordinaryExpenseReceiptLegacyAsync(
        GenerateExtraordinaryExpenseReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new GenerateExtraordinaryExpenseReceiptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<GenerateExtraordinaryExpenseReceiptLegacyResultDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctIds = request.ExpenseIds.Distinct().ToList();
        var items = await _dbContext.ExtraordinaryExpenseReceiptMasterRecords
            .Where(x => x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id) && x.ReceiptFolio == null && !x.IsDeleted)
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<GenerateExtraordinaryExpenseReceiptLegacyResultDto>.Failure(
                "¡Favor de seleccionar por lo menos un Registro!",
                "NO_ELIGIBLE_ITEMS");

        var receiptNumber = await _dbContext.ExtraordinaryExpenseReceiptMasterRecords
            .Where(x => x.CompanyId == request.CompanyId && x.ReceiptFolio != null && !x.IsDeleted)
            .CountAsync(ct) + 1;

        var folio = $"REC-GE-{receiptNumber:D5}";
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        foreach (var item in items)
        {
            item.ReceiptFolio = folio;
            item.GeneratedBy = actor;
            item.GeneratedAtUtc = now;
            item.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<GenerateExtraordinaryExpenseReceiptLegacyResultDto>.Success(new GenerateExtraordinaryExpenseReceiptLegacyResultDto(
            folio,
            items.Count,
            items.Sum(i => i.Amount)));
    }

    private static ExtraordinaryExpenseReceiptMasterLegacyDto MapExpenseReceiptDto(ExtraordinaryExpenseReceiptMasterRecord r) => new(
        r.Id, r.CompanyId, r.ExpenseTypeId, r.ExpenseTypeName, r.WorkerName, r.LoadTag,
        r.ExpenseDateUtc, r.Amount, r.ReceiptFolio, r.GeneratedBy, r.GeneratedAtUtc);
}
