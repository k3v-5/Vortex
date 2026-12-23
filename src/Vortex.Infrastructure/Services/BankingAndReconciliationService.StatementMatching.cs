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

public partial class BankingAndReconciliationService
{
    public async Task<Result<List<BankStatementImportItemDto>>> GetStatementItemsAsync(int companyId, int periodId, CancellationToken ct = default)
    {

        var list = await _context.BankStatementImportItems
            .Where(s => s.CompanyId == companyId && s.ReconciliationPeriodId == periodId)
            .OrderBy(s => s.OperationDate)
            .Select(s => new BankStatementImportItemDto(
                s.Id,
                s.CompanyId,
                s.ReconciliationPeriodId,
                s.BankAccountId,
                s.OperationDate,
                s.ValueDate,
                s.Reference,
                s.TransactionCode,
                s.Description,
                s.DebitAmount,
                s.CreditAmount,
                s.Balance,
                s.MovementType,
                s.IsReconciled,
                s.MatchedMovementId,
                s.MatchScorePercent,
                s.MatchToken
            ))
            .ToListAsync(ct);

        return Result<List<BankStatementImportItemDto>>.Success(list);
    }

    public async Task<Result<int>> ImportBankStatementAsync(int companyId, ImportBankStatementRequestDto request, string user, CancellationToken ct = default)
    {

        var period = await _context.BankReconciliationPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == request.PeriodId, ct);
        if (period == null)
            return Result<int>.Failure("Periodo de conciliación no encontrado.");

        if (period.Status == "CERRADA_DEFINITIVA")
            return Result<int>.Failure("No se pueden importar partidas a un periodo cerrado.");

        var items = new List<BankStatementImportItem>();
        foreach (var row in request.Rows)
        {
            var movType = row.CreditAmount > 0 ? "ABONO" : "CARGO";
            items.Add(new BankStatementImportItem
            {
                CompanyId = companyId,
                ReconciliationPeriodId = request.PeriodId,
                BankAccountId = request.BankAccountId,
                OperationDate = row.OperationDate,
                Reference = row.Reference?.Trim() ?? string.Empty,
                TransactionCode = row.TransactionCode?.Trim() ?? string.Empty,
                Description = row.Description.Trim(),
                DebitAmount = row.DebitAmount,
                CreditAmount = row.CreditAmount,
                Balance = row.Balance,
                MovementType = movType,
                IsReconciled = false,
                CreatedBy = user
            });
        }

        _context.BankStatementImportItems.AddRange(items);
        await _context.SaveChangesAsync(ct);

        return Result<int>.Success(items.Count);
    }

    public async Task<Result<AutoReconciliationExecutionResultDto>> ProcessAutoReconciliationAsync(int companyId, int periodId, string user, CancellationToken ct = default)
    {

        var period = await _context.BankReconciliationPeriods
            .Include(p => p.BankAccount)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == periodId, ct);
        if (period == null)
            return Result<AutoReconciliationExecutionResultDto>.Failure("Periodo de conciliación no encontrado.");

        var statementItems = await _context.BankStatementImportItems
            .Where(s => s.CompanyId == companyId && s.ReconciliationPeriodId == periodId && !s.IsReconciled)
            .ToListAsync(ct);

        var bookMovements = await _context.TreasuryMovementRecords
            .Where(m => m.CompanyId == companyId && m.BankAccountId == period.BankAccountId && !m.IsReconciled)
            .ToListAsync(ct);

        int matchedCount = 0;
        decimal matchedVolume = 0m;

        foreach (var sItem in statementItems)
        {
            var sAmount = sItem.CreditAmount > 0 ? sItem.CreditAmount : sItem.DebitAmount;
            var isCredit = sItem.CreditAmount > 0;

            var match = bookMovements.FirstOrDefault(m =>
                !m.IsReconciled &&
                m.Amount == sAmount &&
                ((isCredit && (m.MovementType == "INGRESO" || m.MovementType == "TRASPASO_ENTRADA")) ||
                 (!isCredit && (m.MovementType == "EGRESO" || m.MovementType == "TRASPASO_SALIDA" || m.MovementType == "CHEQUE" || m.MovementType == "COMISION_BANCARIA")))
            );

            if (match != null)
            {
                sItem.IsReconciled = true;
                sItem.MatchedMovementId = match.Id;
                sItem.MatchScorePercent = 100m;
                sItem.MatchToken = $"AUTO-REC-{period.Year}{period.Month:D2}-{sItem.Id}-{match.Id}";

                match.IsReconciled = true;
                match.ReconciledAtUtc = DateTime.UtcNow;
                match.ReconciledBy = user;
                match.ReconciliationNotes = $"Conciliado automáticamente con partida bancaria #{sItem.Id}";
                match.Status = "APLICADO";

                matchedCount++;
                matchedVolume += sAmount;
            }
        }

        var remainingChecks = await _context.TreasuryMovementRecords
            .Where(m => m.CompanyId == companyId && m.BankAccountId == period.BankAccountId && !m.IsReconciled && m.MovementType == "CHEQUE")
            .SumAsync(m => (decimal?)m.Amount, ct) ?? 0m;

        var remainingDeposits = await _context.TreasuryMovementRecords
            .Where(m => m.CompanyId == companyId && m.BankAccountId == period.BankAccountId && !m.IsReconciled && m.MovementType == "INGRESO")
            .SumAsync(m => (decimal?)m.Amount, ct) ?? 0m;

        period.TotalOutstandingChecks = remainingChecks;
        period.TotalDepositsInTransit = remainingDeposits;
        period.ReconciliationDiscrepancy = Math.Round((period.StatementClosingBalance - period.LedgerClosingBalance) - (remainingDeposits - remainingChecks), 2);

        await _context.SaveChangesAsync(ct);

        var totalItems = statementItems.Count;
        var remaining = totalItems - matchedCount;

        var result = new AutoReconciliationExecutionResultDto(
            totalItems,
            matchedCount,
            remaining,
            matchedVolume,
            period.ReconciliationDiscrepancy,
            $"Motor de Conciliación: {matchedCount} partidas conciliadas automáticamente por un volumen de ${matchedVolume:N2} {period.BankAccount?.Currency}. Discrepancia resultante: ${period.ReconciliationDiscrepancy:N2}."
        );

        return Result<AutoReconciliationExecutionResultDto>.Success(result);
    }

    public async Task<Result<bool>> ManualMatchAsync(int companyId, ManualReconcileMatchDto matchDto, string user, CancellationToken ct = default)
    {

        var sItem = await _context.BankStatementImportItems
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == matchDto.StatementItemId, ct);
        if (sItem == null)
            return Result<bool>.Failure("Partida de estado de cuenta no encontrada.");

        var movement = await _context.TreasuryMovementRecords
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == matchDto.TreasuryMovementId, ct);
        if (movement == null)
            return Result<bool>.Failure("Movimiento de tesorería no encontrado.");

        sItem.IsReconciled = true;
        sItem.MatchedMovementId = movement.Id;
        sItem.MatchScorePercent = 95m;
        sItem.MatchToken = $"MANUAL-REC-{matchDto.PeriodId}-{sItem.Id}-{movement.Id}";

        movement.IsReconciled = true;
        movement.ReconciledAtUtc = DateTime.UtcNow;
        movement.ReconciledBy = user;
        movement.ReconciliationNotes = matchDto.Notes?.Trim() ?? $"Conciliación manual con partida bancaria #{sItem.Id}";

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
