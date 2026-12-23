using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<bool>> UnreconcileLegacyBankMatchAsync(
        UnreconcileBankMatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnreconcileBankMatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<bool>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _context.BankReconciliationRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.BankReconciliationRecordId, ct);
        if (record == null)
            return Result<bool>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        if (record.Status == "CERRADA")
            return Result<bool>.Failure("la conciliación se encuentra cerrada.", "CONCILIACION_CERRADA");

        var stmtItem = await _context.BankStatementItems
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == request.CompanyId &&
                s.BankReconciliationRecordId == record.Id && s.Id == request.BankStatementItemId, ct);
        if (stmtItem == null)
            return Result<bool>.Failure("Movimiento bancario del estado de cuenta no encontrado.", "NOT_FOUND");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        if (stmtItem.MatchedBankMovementId.HasValue)
        {
            var mov = await _context.BankMovements
                .FirstOrDefaultAsync(m => m.Id == stmtItem.MatchedBankMovementId.Value && m.CompanyId == request.CompanyId, ct);
            if (mov != null)
            {
                mov.Status = "REGISTRADO";
                mov.UpdatedAtUtc = nowUtc;
                mov.UpdatedBy = actor;
            }
        }

        var matches = await _context.BankReconciliationMatches
            .Where(m => !m.IsDeleted && m.BankReconciliationRecordId == record.Id && m.BankStatementItemId == stmtItem.Id)
            .ToListAsync(ct);
        foreach (var match in matches)
        {
            match.IsDeleted = true;
            match.DeletedAtUtc = nowUtc;
            match.DeletedBy = actor;
        }

        stmtItem.Status = "PENDIENTE";
        stmtItem.MatchedBankMovementId = null;
        stmtItem.MatchedAtUtc = null;
        stmtItem.MatchedBy = string.Empty;
        stmtItem.UpdatedAtUtc = nowUtc;
        stmtItem.UpdatedBy = actor;

        await RecalculateRecordCountersAsync(record, ct);
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<int>> DeleteLegacyBankReconciliationDayAsync(
        DeleteBankReconciliationStatementDayRequest request,
        CancellationToken ct = default)
    {
        var val = await new DeleteBankReconciliationStatementDayRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _context.BankReconciliationRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.BankReconciliationRecordId, ct);
        if (record == null)
            return Result<int>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        if (record.Status == "CERRADA")
            return Result<int>.Failure("la conciliación se encuentra cerrada.", "CONCILIACION_CERRADA");

        var targetDate = request.TargetDateUtc.Date;
        var items = await _context.BankStatementItems
            .Where(s => !s.IsDeleted && s.CompanyId == request.CompanyId &&
                s.BankReconciliationRecordId == record.Id &&
                s.OperationDateUtc.Date == targetDate)
            .ToListAsync(ct);

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        foreach (var item in items)
        {
            if (item.MatchedBankMovementId.HasValue)
            {
                var mov = await _context.BankMovements.FirstOrDefaultAsync(m => m.Id == item.MatchedBankMovementId.Value, ct);
                if (mov != null)
                {
                    mov.Status = "REGISTRADO";
                    mov.UpdatedAtUtc = nowUtc;
                    mov.UpdatedBy = actor;
                }
            }
            item.IsDeleted = true;
            item.DeletedAtUtc = nowUtc;
            item.DeletedBy = actor;
        }

        await RecalculateRecordCountersAsync(record, ct);
        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(items.Count);
    }

    public async Task<Result<int>> AutoMatchLegacyBankReconciliationAsync(
        BankReconciliationActionByIdRequest request,
        CancellationToken ct = default)
    {
        var val = await new BankReconciliationActionByIdRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _context.BankReconciliationRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.BankReconciliationRecordId, ct);
        if (record == null)
            return Result<int>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        if (record.Status == "CERRADA")
            return Result<int>.Failure("la conciliación se encuentra cerrada.", "CONCILIACION_CERRADA");

        var tolerance = await ResolveAutoReconcileToleranceAsync(request.CompanyId, ct);

        var stmtItems = await _context.BankStatementItems
            .Where(s => !s.IsDeleted && s.CompanyId == request.CompanyId &&
                s.BankReconciliationRecordId == record.Id && s.Status == "PENDIENTE")
            .ToListAsync(ct);

        var bookMovements = await _context.BankMovements
            .Where(m => !m.IsDeleted && m.CompanyId == request.CompanyId &&
                m.BankAccountId == record.BankAccountId && m.Status != "CONCILIADO" &&
                m.MovementDateUtc >= record.PeriodStartDateUtc.AddDays(-5) &&
                m.MovementDateUtc <= record.PeriodEndDateUtc.AddDays(5))
            .ToListAsync(ct);

        var matchedMovIds = new HashSet<int>();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        var matchedCount = 0;

        // Paridad Stp_ConciliacionBancaria_AutomaticoConciliacion_buena_V2 (normalización referencia TR- + variación permitida)
        foreach (var stmt in stmtItems)
        {
            var expectedBookType = string.Equals(stmt.MovementType, "CARGO", StringComparison.OrdinalIgnoreCase) ? "EGRESO" : "INGRESO";
            var stmtRefNorm = NormalizeLegacyBankReference(stmt.BankReference);
            var stmtSpeiNorm = NormalizeLegacyBankReference(stmt.SpeiTrackingKey);

            var candidate = bookMovements.FirstOrDefault(m =>
                !matchedMovIds.Contains(m.Id) &&
                string.Equals(m.MovementType, expectedBookType, StringComparison.OrdinalIgnoreCase) &&
                Math.Abs(m.Amount - stmt.Amount) <= tolerance &&
                (
                    (!string.IsNullOrEmpty(stmtSpeiNorm) && NormalizeLegacyBankReference(m.ReferenceNumber) == stmtSpeiNorm) ||
                    (!string.IsNullOrEmpty(stmtRefNorm) && NormalizeLegacyBankReference(m.ReferenceNumber) == stmtRefNorm) ||
                    Math.Abs((m.MovementDateUtc.Date - stmt.OperationDateUtc.Date).TotalDays) <= 2
                ));

            if (candidate == null)
                continue;

            matchedMovIds.Add(candidate.Id);
            matchedCount++;

            stmt.Status = "CONCILIADO_AUTOMATICO";
            stmt.MatchedBankMovementId = candidate.Id;
            stmt.MatchedAtUtc = nowUtc;
            stmt.MatchedBy = actor;
            stmt.UpdatedAtUtc = nowUtc;
            stmt.UpdatedBy = actor;

            candidate.Status = "CONCILIADO";
            candidate.UpdatedAtUtc = nowUtc;
            candidate.UpdatedBy = actor;

            _context.BankReconciliationMatches.Add(new BankReconciliationMatch
            {
                BankReconciliationRecordId = record.Id,
                BankStatementItemId = stmt.Id,
                BankMovementId = candidate.Id,
                StatementAmount = stmt.Amount,
                BookAmount = candidate.Amount,
                VarianceAmount = Math.Abs(candidate.Amount - stmt.Amount),
                MatchType = "AUTOMATICO_LEGACY_V2",
                Status = "CONCILIADO",
                MatchReason = $"Conciliación automática con variación permitida <= {tolerance:N2}",
                AuthorizedBy = actor,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            });
        }

        await RecalculateRecordCountersAsync(record, ct);
        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(matchedCount);
    }

    public async Task<Result<List<LegacyBankReconciliationStatementLineDto>>> QueryLegacyBankReconciliationStatementsAsync(
        LegacyBankReconciliationFilterRequest filter,
        CancellationToken ct = default)
    {
        var val = await new LegacyBankReconciliationFilterRequestValidator().ValidateAsync(filter, ct);
        if (!val.IsValid)
            return Result<List<LegacyBankReconciliationStatementLineDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var query = _context.BankStatementItems
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == filter.CompanyId);

        if (filter.BankReconciliationRecordId is > 0)
            query = query.Where(s => s.BankReconciliationRecordId == filter.BankReconciliationRecordId.Value);

        if (filter.BankAccountId is > 0)
            query = query.Where(s => s.BankAccountId == filter.BankAccountId.Value);

        if (filter.PendingOnly)
            query = query.Where(s => s.Status == "PENDIENTE");

        if (filter.StartDateUtc.HasValue)
            query = query.Where(s => s.OperationDateUtc >= filter.StartDateUtc.Value);

        if (filter.EndDateUtc.HasValue)
            query = query.Where(s => s.OperationDateUtc <= filter.EndDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(filter.MovementType) && !string.Equals(filter.MovementType.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var movNorm = filter.MovementType.Trim().ToUpperInvariant();
            query = query.Where(s => s.MovementType.ToUpper() == movNorm);
        }

        if (filter.Amount.HasValue && filter.Amount.Value > 0m)
            query = query.Where(s => s.Amount == filter.Amount.Value);

        if (!string.IsNullOrWhiteSpace(filter.Reference))
        {
            var refTerm = filter.Reference.Trim().ToLowerInvariant();
            query = query.Where(s => s.BankReference.ToLower().Contains(refTerm) || s.Concept.ToLower().Contains(refTerm));
        }

        var rows = await query.OrderBy(s => s.OperationDateUtc).ThenBy(s => s.Id).ToListAsync(ct);

        return Result<List<LegacyBankReconciliationStatementLineDto>>.Success(rows.Select(s =>
            new LegacyBankReconciliationStatementLineDto(
                s.Id,
                s.CompanyId,
                s.BankReconciliationRecordId,
                s.MatchedBankMovementId,
                s.OperationDateUtc,
                s.BankReference,
                s.Concept,
                s.Amount,
                s.MovementType,
                s.RunningBalance,
                s.Status,
                s.Status == "PENDIENTE" ? "No" : "Si")).ToList());
    }

    public async Task<Result<List<LegacyBankReconciliationSummaryRowDto>>> GetLegacyBankReconciliationMovementsSummaryAsync(
        int companyId,
        int bankReconciliationRecordId,
        CancellationToken ct = default)
    {
        var record = await _context.BankReconciliationRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == bankReconciliationRecordId, ct);
        if (record == null)
            return Result<List<LegacyBankReconciliationSummaryRowDto>>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        var pendingMovements = await _context.BankMovements
            .AsNoTracking()
            .Where(m => !m.IsDeleted && m.CompanyId == companyId && m.BankAccountId == record.BankAccountId && m.Status != "CONCILIADO")
            .ToListAsync(ct);

        var debits = pendingMovements.Where(m => string.Equals(m.MovementType, "EGRESO", StringComparison.OrdinalIgnoreCase)).ToList();
        var credits = pendingMovements.Where(m => string.Equals(m.MovementType, "INGRESO", StringComparison.OrdinalIgnoreCase)).ToList();

        var stmtPending = await _context.BankStatementItems
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId && s.BankReconciliationRecordId == record.Id && s.Status == "PENDIENTE")
            .ToListAsync(ct);

        var stmtDebits = stmtPending.Where(s => string.Equals(s.MovementType, "CARGO", StringComparison.OrdinalIgnoreCase)).ToList();
        var stmtCredits = stmtPending.Where(s => string.Equals(s.MovementType, "ABONO", StringComparison.OrdinalIgnoreCase)).ToList();

        return Result<List<LegacyBankReconciliationSummaryRowDto>>.Success(
        [
            new("Tesoreria Sin Conciliar", pendingMovements.Count, debits.Count, debits.Sum(d => d.Amount), credits.Count, credits.Sum(c => c.Amount)),
            new("Banco Estado Cuenta Sin Conciliar", stmtPending.Count, stmtDebits.Count, stmtDebits.Sum(d => d.Amount), stmtCredits.Count, stmtCredits.Sum(c => c.Amount))
        ]);
    }

    private async Task<Result<LegacyBankReconciliationHeaderStateDto>> BuildHeaderStateDtoAsync(BankReconciliationRecord record, CancellationToken ct)
    {
        var stmts = await _context.BankStatementItems
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == record.CompanyId && s.BankReconciliationRecordId == record.Id)
            .ToListAsync(ct);

        var totalDeposits = stmts.Where(s => string.Equals(s.MovementType, "ABONO", StringComparison.OrdinalIgnoreCase)).Sum(s => s.Amount);
        var totalWithdrawals = stmts.Where(s => string.Equals(s.MovementType, "CARGO", StringComparison.OrdinalIgnoreCase)).Sum(s => s.Amount);
        var conciliationType = record.Folio.Contains("-TEM-", StringComparison.OrdinalIgnoreCase) ? "TEMPORAL" : "DEFINITIVA";
        var canClose = record.Status != "CERRADA";
        var canReopen = record.Status == "CERRADA";
        var canEditBalances = record.Status != "CERRADA";

        var prevRecord = await _context.BankReconciliationRecords
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == record.CompanyId && r.BankAccountId == record.BankAccountId &&
                r.PeriodEndDateUtc < record.PeriodStartDateUtc)
            .OrderByDescending(r => r.PeriodEndDateUtc)
            .FirstOrDefaultAsync(ct);

        return Result<LegacyBankReconciliationHeaderStateDto>.Success(
            new LegacyBankReconciliationHeaderStateDto(
                record.Id,
                record.CompanyId,
                record.Folio,
                record.BankAccountId,
                record.BankAccountAlias,
                record.PeriodYear,
                record.PeriodMonth,
                record.PeriodStartDateUtc,
                record.PeriodEndDateUtc,
                stmts.Count > 0 ? stmts.Count : record.TotalStatementItemsCount,
                stmts.Count(s => s.Status != "PENDIENTE"),
                stmts.Count(s => s.Status == "PENDIENTE"),
                record.FinalStatementBalance,
                record.FinalBookBalance,
                totalDeposits,
                totalWithdrawals,
                conciliationType,
                record.Status,
                prevRecord?.Status,
                canClose,
                canReopen,
                canEditBalances));
    }

    private async Task RecalculateRecordCountersAsync(BankReconciliationRecord record, CancellationToken ct)
    {
        var activeStmts = await _context.BankStatementItems
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == record.CompanyId && s.BankReconciliationRecordId == record.Id)
            .ToListAsync(ct);

        record.TotalStatementItemsCount = activeStmts.Count;
        record.ReconciledItemsCount = activeStmts.Count(s => s.Status != "PENDIENTE");
        record.PendingItemsCount = activeStmts.Count(s => s.Status == "PENDIENTE");
        record.ReconciledCreditsAmount = activeStmts.Where(s => s.Status != "PENDIENTE" && s.MovementType == "ABONO").Sum(s => s.Amount);
        record.ReconciledDebitsAmount = activeStmts.Where(s => s.Status != "PENDIENTE" && s.MovementType == "CARGO").Sum(s => s.Amount);
    }

    private async Task<decimal> ResolveAutoReconcileToleranceAsync(int companyId, CancellationToken ct)
    {
        var setting = await _context.CompanyParameterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId &&
                p.ParameterKey == "CONCILIACION_BANCARIA_VARIACION_AUTOMATICA", ct);

        if (setting != null && decimal.TryParse(setting.ParameterValue?.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var tolerance) && tolerance >= 0m)
            return tolerance;

        return 0m;
    }

    private static string NormalizeLegacyBankReference(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : value.Replace(" ", string.Empty).Replace("TR-", string.Empty, StringComparison.OrdinalIgnoreCase).Trim().ToUpperInvariant();
}
