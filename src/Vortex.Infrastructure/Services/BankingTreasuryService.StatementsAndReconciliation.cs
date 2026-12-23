using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BankingTreasuryService
{
    public async Task<Result<BankElectronicStatementBatchDto>> ImportBankStatementAsync(ImportBankStatementRequest request, CancellationToken cancellationToken = default)
    {
        var valResult = await _importValidator.ValidateAsync(request, cancellationToken);
        if (!valResult.IsValid)
        {
            return Result<BankElectronicStatementBatchDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        var account = await _dbContext.BankAccounts.FirstOrDefaultAsync(a => a.Id == request.BankAccountId, cancellationToken);
        if (account == null)
        {
            return Result<BankElectronicStatementBatchDto>.Failure($"La cuenta bancaria con ID {request.BankAccountId} no existe.");
        }

        var nextBatchId = (await _dbContext.BankElectronicStatementBatches.CountAsync(cancellationToken)) + 1;
        var batchFolio = $"BATCH-{account.BankName}-{request.PeriodYear}{request.PeriodMonth:D2}-{nextBatchId:D4}";

        var totalDebits = request.Items.Where(i => i.MovementType == "CARGO").Sum(i => i.Amount);
        var totalCredits = request.Items.Where(i => i.MovementType == "ABONO").Sum(i => i.Amount);

        var checksum = SecurityHelper.ComputeSha256Hash($"{batchFolio}|{request.SourceFileName}|{request.Items.Count}|{totalDebits}|{totalCredits}");

        var batch = new BankElectronicStatementBatch
        {
            CompanyId = request.CompanyId,
            BatchFolio = batchFolio,
            BankAccountId = account.Id,
            BankAccountAlias = account.Alias,
            BankName = account.BankName,
            AccountNumber = account.AccountNumber,
            PeriodYear = request.PeriodYear,
            PeriodMonth = request.PeriodMonth,
            CutoffDateUtc = request.CutoffDateUtc,
            SourceFileName = request.SourceFileName,
            FileFormat = request.FileFormat,
            FileChecksumSha256 = checksum,
            StatementOpeningBalance = request.StatementOpeningBalance,
            TotalDebitsAmount = totalDebits,
            TotalCreditsAmount = totalCredits,
            StatementClosingBalance = request.StatementClosingBalance,
            TotalItemsCount = request.Items.Count,
            AutomaticallyReconciledCount = 0,
            ManuallyReconciledCount = 0,
            UnreconciledItemsCount = request.Items.Count,
            Status = "PROCESADO",
            ProcessingSummary = $"Importadas {request.Items.Count} partidas con ${totalCredits:N2} en abonos y ${totalDebits:N2} en cargos.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "tesoreria"
        };

        _dbContext.BankElectronicStatementBatches.Add(batch);
        await _dbContext.SaveChangesAsync(cancellationToken);

        foreach (var item in request.Items)
        {
            var stmtItem = new BankStatementItem
            {
                CompanyId = request.CompanyId,
                BankAccountId = account.Id,
                BankAccountAlias = account.Alias,
                OperationDateUtc = item.OperationDateUtc,
                ValueDateUtc = item.ValueDateUtc,
                BankReference = item.BankReference,
                SpeiTrackingKey = item.SpeiTrackingKey,
                MovementType = item.MovementType,
                Concept = item.Concept,
                CounterpartyName = item.CounterpartyName,
                CounterpartyRfc = item.CounterpartyRfc,
                Amount = item.Amount,
                RunningBalance = item.RunningBalance,
                Currency = account.Currency,
                Status = "PENDIENTE",
                BankReconciliationRecordId = batch.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "importador_banco"
            };
            _dbContext.BankStatementItems.Add(stmtItem);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new BankElectronicStatementBatchDto(
            batch.Id,
            batch.CompanyId,
            batch.BatchFolio,
            batch.BankAccountId,
            batch.BankAccountAlias,
            batch.BankName,
            batch.AccountNumber,
            batch.PeriodYear,
            batch.PeriodMonth,
            batch.CutoffDateUtc,
            batch.SourceFileName,
            batch.FileFormat,
            batch.StatementOpeningBalance,
            batch.TotalDebitsAmount,
            batch.TotalCreditsAmount,
            batch.StatementClosingBalance,
            batch.TotalItemsCount,
            batch.AutomaticallyReconciledCount,
            batch.ManuallyReconciledCount,
            batch.UnreconciledItemsCount,
            batch.Status,
            batch.ProcessingSummary,
            batch.CreatedAtUtc
        );

        return Result<BankElectronicStatementBatchDto>.Success(dto);
    }

    public async Task<Result<AutoReconcileResultDto>> AutoReconcileStatementAsync(AutoReconcileStatementRequest request, CancellationToken cancellationToken = default)
    {
        var batch = await _dbContext.BankElectronicStatementBatches.FirstOrDefaultAsync(b => b.Id == request.StatementBatchId, cancellationToken);
        if (batch == null)
        {
            return Result<AutoReconcileResultDto>.Failure($"El lote de extracto bancario con ID {request.StatementBatchId} no existe.");
        }

        var stmtItems = await _dbContext.BankStatementItems
            .Where(i => i.BankReconciliationRecordId == batch.Id && i.Status == "PENDIENTE")
            .ToListAsync(cancellationToken);

        var candidateMovements = await _dbContext.BankMovements
            .Include(m => m.Reconciliation)
            .Where(m => m.BankAccountId == request.BankAccountId && m.Status != "CONCILIADO")
            .ToListAsync(cancellationToken);

        int matchedCount = 0;
        decimal matchedTotal = 0m;
        var matchedRefs = new List<string>();

        foreach (var stmtItem in stmtItems)
        {
            var match = candidateMovements.FirstOrDefault(m =>
                !string.IsNullOrWhiteSpace(stmtItem.SpeiTrackingKey) &&
                m.ReferenceNumber.Equals(stmtItem.SpeiTrackingKey, StringComparison.OrdinalIgnoreCase) &&
                m.Amount == stmtItem.Amount);

            if (match == null)
            {
                var stmtDate = stmtItem.OperationDateUtc.Date;
                var movementTypeNorm = stmtItem.MovementType == "CARGO" ? "EGRESO" : "INGRESO";

                match = candidateMovements.FirstOrDefault(m =>
                    m.Status != "CONCILIADO" &&
                    m.MovementType == movementTypeNorm &&
                    m.Amount == stmtItem.Amount &&
                    Math.Abs((m.MovementDateUtc.Date - stmtDate).TotalDays) <= 2);
            }

            if (match != null)
            {
                stmtItem.Status = "CONCILIADO_AUTOMATICO";
                stmtItem.MatchedBankMovementId = match.Id;
                stmtItem.MatchedAtUtc = DateTime.UtcNow;
                stmtItem.MatchedBy = "motor_conciliacion_ia";

                match.Status = "CONCILIADO";
                if (match.Reconciliation == null)
                {
                    match.Reconciliation = new BankMovementReconciliation
                    {
                        BankMovementId = match.Id,
                        IsReconciled = true,
                        ReconciledAtUtc = DateTime.UtcNow,
                        ReconciledBy = "motor_conciliacion_ia",
                        BankStatementFolio = batch.BatchFolio,
                        ReconciliationNotes = $"Conciliado automáticamente con partida de extracto {stmtItem.BankReference}"
                    };
                }
                else
                {
                    match.Reconciliation.IsReconciled = true;
                    match.Reconciliation.ReconciledAtUtc = DateTime.UtcNow;
                    match.Reconciliation.ReconciledBy = "motor_conciliacion_ia";
                    match.Reconciliation.BankStatementFolio = batch.BatchFolio;
                }

                matchedCount++;
                matchedTotal += stmtItem.Amount;
                matchedRefs.Add(stmtItem.BankReference);
            }
        }

        batch.AutomaticallyReconciledCount += matchedCount;
        batch.UnreconciledItemsCount = Math.Max(0, batch.TotalItemsCount - batch.AutomaticallyReconciledCount - batch.ManuallyReconciledCount);
        batch.ProcessingSummary = $"Conciliación automática ejecutada: {matchedCount} partidas conciliadas exitosamente (${matchedTotal:N2} MXN).";

        await _dbContext.SaveChangesAsync(cancellationToken);

        var result = new AutoReconcileResultDto(
            StatementBatchId: batch.Id,
            TotalProcessed: stmtItems.Count,
            SuccessfullyMatchedCount: matchedCount,
            RemainingUnmatchedCount: batch.UnreconciledItemsCount,
            ReconciledTotalAmount: matchedTotal,
            ReconciledReferences: matchedRefs
        );

        return Result<AutoReconcileResultDto>.Success(result);
    }
}
