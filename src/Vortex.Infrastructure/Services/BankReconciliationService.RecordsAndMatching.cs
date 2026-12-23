using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BankReconciliation.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class BankReconciliationService
{
    public async Task<Result<List<BankReconciliationRecordDto>>> GetReconciliationRecordsAsync(
        int companyId,
        int? year,
        CancellationToken ct = default)
    {
        var query = _dbContext.BankReconciliationRecords
            .Include(x => x.Matches)
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (year.HasValue)
            query = query.Where(x => x.PeriodYear == year.Value);

        var list = await query
            .OrderByDescending(x => x.PeriodYear)
            .ThenByDescending(x => x.PeriodMonth)
            .Select(x => MapReconciliationToDto(x))
            .ToListAsync(ct);

        return Result<List<BankReconciliationRecordDto>>.Success(list);
    }

    public async Task<Result<BankReconciliationRecordDto>> GetReconciliationRecordByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.BankReconciliationRecords
            .Include(x => x.Matches)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (record == null)
            return Result<BankReconciliationRecordDto>.Failure($"Expediente de conciliación con ID {id} no encontrado.", "NOT_FOUND");

        return Result<BankReconciliationRecordDto>.Success(MapReconciliationToDto(record));
    }

    public async Task<Result<BankReconciliationRecordDto>> CreateReconciliationRecordAsync(
        int companyId,
        CreateBankReconciliationRecordRequest request,
        CancellationToken ct = default)
    {
        var startDate = new DateTime(request.PeriodYear, request.PeriodMonth, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var folio = $"CONC-{request.PeriodYear}-{request.PeriodMonth:D2}-B{request.BankAccountId}";

        var statementItems = await _dbContext.BankStatementItems
            .Where(x => x.CompanyId == companyId && x.BankAccountId == request.BankAccountId &&
                        x.ValueDateUtc >= startDate && x.ValueDateUtc <= endDate)
            .ToListAsync(ct);

        var totalItems = statementItems.Count;
        var diff = request.FinalStatementBalance - request.FinalBookBalance;

        var entity = new BankReconciliationRecord
        {
            CompanyId = companyId,
            Folio = folio,
            BankAccountId = request.BankAccountId,
            BankAccountAlias = request.BankAccountAlias,
            PeriodYear = request.PeriodYear,
            PeriodMonth = request.PeriodMonth,
            PeriodStartDateUtc = startDate,
            PeriodEndDateUtc = endDate,
            InitialBookBalance = request.InitialBookBalance,
            FinalBookBalance = request.FinalBookBalance,
            InitialStatementBalance = request.InitialStatementBalance,
            FinalStatementBalance = request.FinalStatementBalance,
            TotalStatementItemsCount = totalItems,
            ReconciledItemsCount = 0,
            PendingItemsCount = totalItems,
            DifferenceAmount = diff,
            Status = "BORRADOR",
            AuditNotes = request.AuditNotes
        };

        _dbContext.BankReconciliationRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<BankReconciliationRecordDto>.Success(MapReconciliationToDto(entity));
    }

    public async Task<Result<AutoMatchReconciliationResultDto>> ProcessAutoMatchingAsync(
        int companyId,
        int recordId,
        CancellationToken ct = default)
    {
        var record = await _dbContext.BankReconciliationRecords
            .Include(x => x.Matches)
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == recordId, ct);

        if (record == null)
            return Result<AutoMatchReconciliationResultDto>.Failure($"Expediente {recordId} no encontrado.", "NOT_FOUND");

        var policy = _policyProvider.GetPolicy<IBankReconciliationAndCashFlowPolicy>(companyId);

        var statementItems = await _dbContext.BankStatementItems
            .Where(x => x.CompanyId == companyId && x.BankAccountId == record.BankAccountId &&
                        x.Status == "PENDIENTE" &&
                        x.ValueDateUtc >= record.PeriodStartDateUtc.AddDays(-5) &&
                        x.ValueDateUtc <= record.PeriodEndDateUtc.AddDays(5))
            .ToListAsync(ct);

        var bookMovements = await _dbContext.BankMovements
            .Where(x => x.CompanyId == companyId && x.BankAccountId == record.BankAccountId &&
                        x.Status != "CONCILIADO" &&
                        x.MovementDateUtc >= record.PeriodStartDateUtc.AddDays(-5) &&
                        x.MovementDateUtc <= record.PeriodEndDateUtc.AddDays(5))
            .ToListAsync(ct);

        var matchedList = new List<BankReconciliationMatch>();
        var matchedBookIds = new HashSet<int>();

        foreach (var stmt in statementItems)
        {
            foreach (var bmov in bookMovements)
            {
                if (matchedBookIds.Contains(bmov.Id))
                    continue;

                var eval = policy.EvaluateMovementMatch(
                    stmt.Amount,
                    bmov.Amount,
                    stmt.ValueDateUtc,
                    bmov.MovementDateUtc,
                    stmt.BankReference,
                    bmov.ReferenceNumber,
                    stmt.SpeiTrackingKey
                );

                if (eval.IsMatch)
                {
                    var match = new BankReconciliationMatch
                    {
                        BankReconciliationRecordId = record.Id,
                        BankStatementItemId = stmt.Id,
                        BankMovementId = bmov.Id,
                        StatementAmount = stmt.Amount,
                        BookAmount = bmov.Amount,
                        VarianceAmount = eval.VarianceAmount,
                        MatchType = eval.MatchType,
                        Status = "CONCILIADO",
                        MatchReason = eval.Reason,
                        AuthorizedBy = "SISTEMA_AUTO_MATCH"
                    };

                    matchedList.Add(match);
                    matchedBookIds.Add(bmov.Id);

                    stmt.Status = "CONCILIADO_AUTOMATICO";
                    stmt.BankReconciliationRecordId = record.Id;
                    stmt.MatchedBankMovementId = bmov.Id;
                    stmt.MatchedAtUtc = DateTime.UtcNow;
                    stmt.MatchedBy = "SISTEMA_AUTO_MATCH";

                    bmov.Status = "CONCILIADO";
                    break;
                }
            }
        }

        if (matchedList.Any())
        {
            _dbContext.BankReconciliationMatches.AddRange(matchedList);

            record.ReconciledItemsCount += matchedList.Count;
            record.PendingItemsCount = Math.Max(0, record.TotalStatementItemsCount - record.ReconciledItemsCount);
            record.ReconciledDebitsAmount += matchedList.Where(m => m.StatementAmount < 0).Sum(m => Math.Abs(m.StatementAmount));
            record.ReconciledCreditsAmount += matchedList.Where(m => m.StatementAmount > 0).Sum(m => m.StatementAmount);

            record.DifferenceAmount = Math.Round(record.DifferenceAmount - matchedList.Sum(m => m.VarianceAmount), 2);

            record.Status = record.PendingItemsCount == 0 && Math.Abs(record.DifferenceAmount) <= 100m
                ? "CONCILIADO_TOTAL"
                : "CONCILIADO_PARCIAL";

            await _dbContext.SaveChangesAsync(ct);
        }

        var resultDto = new AutoMatchReconciliationResultDto(
            TotalProcessedCount: statementItems.Count,
            MatchedCount: matchedList.Count,
            UnmatchedCount: statementItems.Count - matchedList.Count,
            TotalMatchedAmountMxn: matchedList.Sum(x => x.StatementAmount),
            Matches: matchedList.Select(MapMatchToDto).ToList(),
            PolicyApplied: policy.PolicyName
        );

        return Result<AutoMatchReconciliationResultDto>.Success(resultDto);
    }

    public async Task<Result<BankReconciliationMatchDto>> ProcessManualMatchAsync(
        int companyId,
        int recordId,
        ManualMatchReconciliationRequest request,
        CancellationToken ct = default)
    {
        var record = await _dbContext.BankReconciliationRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == recordId, ct);

        if (record == null)
            return Result<BankReconciliationMatchDto>.Failure($"Expediente {recordId} no encontrado.", "NOT_FOUND");

        var stmt = await _dbContext.BankStatementItems
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.BankStatementItemId, ct);

        if (stmt == null)
            return Result<BankReconciliationMatchDto>.Failure("Partida de extracto no encontrada.", "NOT_FOUND");

        var bmov = await _dbContext.BankMovements
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.BankMovementId, ct);

        if (bmov == null)
            return Result<BankReconciliationMatchDto>.Failure("Movimiento en libros no encontrado.", "NOT_FOUND");

        var variance = stmt.Amount - bmov.Amount;

        var match = new BankReconciliationMatch
        {
            BankReconciliationRecordId = recordId,
            BankStatementItemId = stmt.Id,
            BankMovementId = bmov.Id,
            StatementAmount = stmt.Amount,
            BookAmount = bmov.Amount,
            VarianceAmount = variance,
            MatchType = "MANUAL_AUDITADO",
            Status = "CONCILIADO",
            MatchReason = string.IsNullOrWhiteSpace(request.MatchReason) ? "Conciliación manual auditada por usuario" : request.MatchReason,
            AuthorizedBy = string.IsNullOrWhiteSpace(request.AuthorizedBy) ? "AUDITOR_TESORERIA" : request.AuthorizedBy
        };

        stmt.Status = "CONCILIADO_MANUAL";
        stmt.BankReconciliationRecordId = recordId;
        stmt.MatchedBankMovementId = bmov.Id;
        stmt.MatchedAtUtc = DateTime.UtcNow;
        stmt.MatchedBy = match.AuthorizedBy;

        bmov.Status = "CONCILIADO";

        record.ReconciledItemsCount += 1;
        record.PendingItemsCount = Math.Max(0, record.PendingItemsCount - 1);
        record.DifferenceAmount = Math.Round(record.DifferenceAmount - variance, 2);

        _dbContext.BankReconciliationMatches.Add(match);
        await _dbContext.SaveChangesAsync(ct);

        return Result<BankReconciliationMatchDto>.Success(MapMatchToDto(match));
    }

    public async Task<Result<BankReconciliationRecordDto>> CloseReconciliationRecordAsync(
        int companyId,
        int recordId,
        CloseBankReconciliationRequest request,
        CancellationToken ct = default)
    {
        var record = await _dbContext.BankReconciliationRecords
            .Include(x => x.Matches)
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == recordId, ct);

        if (record == null)
            return Result<BankReconciliationRecordDto>.Failure($"Expediente {recordId} no encontrado.", "NOT_FOUND");

        var policy = _policyProvider.GetPolicy<IBankReconciliationAndCashFlowPolicy>(companyId);
        var readiness = policy.EvaluateReconciliationCloseReadiness(record.DifferenceAmount, record.PendingItemsCount);

        if (!readiness.CanClose)
        {
            return Result<BankReconciliationRecordDto>.Failure(readiness.Message, "VALIDATION_ERROR");
        }

        record.Status = "CERRADO_AUDITADO";
        record.ClosedAtUtc = DateTime.UtcNow;
        record.ClosedBy = string.IsNullOrWhiteSpace(request.ClosedBy) ? "AUDITOR_OFICIAL" : request.ClosedBy;
        record.AuditNotes = string.IsNullOrWhiteSpace(request.AuditNotes) ? readiness.Message : $"{request.AuditNotes} | {readiness.Message}";

        await _dbContext.SaveChangesAsync(ct);

        return Result<BankReconciliationRecordDto>.Success(MapReconciliationToDto(record));
    }
}
