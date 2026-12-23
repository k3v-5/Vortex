using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryReconciliationService
{
    public async Task<Result<List<ManualBankReconciliationBatchDto>>> GetReconciliationBatchesAsync(int companyId, int? accountId, int? fiscalYear, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.ManualBankReconciliationBatches
                .Include(b => b.CorporateBankAccount)
                .Include(b => b.Movements)
                .Where(b => b.CompanyId == companyId && !b.IsDeleted);

            if (accountId.HasValue && accountId.Value > 0)
                query = query.Where(b => b.CorporateBankAccountId == accountId.Value);

            if (fiscalYear.HasValue && fiscalYear.Value > 0)
                query = query.Where(b => b.FiscalYear == fiscalYear.Value);

            var batches = await query
                .OrderByDescending(b => b.FiscalYear)
                .ThenByDescending(b => b.MonthNumber)
                .Select(b => MapToBatchDto(b))
                .ToListAsync(ct);

            return Result<List<ManualBankReconciliationBatchDto>>.Success(batches);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar lotes de conciliación para empresa {CompanyId}", companyId);
            return Result<List<ManualBankReconciliationBatchDto>>.Failure("No fue posible consultar los lotes de conciliación bancaria.");
        }
    }

    public async Task<Result<ManualBankReconciliationBatchDto>> CreateReconciliationBatchAsync(int companyId, CreateReconciliationBatchRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITreasuryReconciliationPolicy>(companyId);
            var account = await _dbContext.CorporateBankAccounts
                .FirstOrDefaultAsync(a => a.Id == request.CorporateBankAccountId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (account == null)
                return Result<ManualBankReconciliationBatchDto>.Failure("La cuenta bancaria corporativa seleccionada no existe.");

            var calculatedBookBalance = request.BookLedgerClosingBalance + request.InTransitDepositsTotal - request.OutstandingChecksAndChargesTotal;
            var netDifference = Math.Abs(request.BankStatementClosingBalance - calculatedBookBalance);

            var tolerance = policy.GetMaxUnreconciledToleranceThreshold();
            var status = netDifference <= tolerance ? BankReconciliationStatus.Conciliado : BankReconciliationStatus.CerradoConDiferencias;

            var folio = $"CONC-{request.FiscalYear}-{request.MonthNumber:D2}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

            var batch = new ManualBankReconciliationBatch
            {
                CompanyId = companyId,
                CorporateBankAccountId = account.Id,
                BatchFolio = folio,
                FiscalYear = request.FiscalYear,
                MonthNumber = request.MonthNumber,
                CutoffDate = request.CutoffDate,
                BankStatementClosingBalance = request.BankStatementClosingBalance,
                BookLedgerClosingBalance = request.BookLedgerClosingBalance,
                InTransitDepositsTotal = request.InTransitDepositsTotal,
                OutstandingChecksAndChargesTotal = request.OutstandingChecksAndChargesTotal,
                NetReconciliationDifference = netDifference,
                Status = status,
                ReconciliationNotes = request.ReconciliationNotes?.Trim() ?? string.Empty,
                IsApproved = netDifference <= tolerance
            };

            _dbContext.ManualBankReconciliationBatches.Add(batch);
            await _dbContext.SaveChangesAsync(ct);

            batch.CorporateBankAccount = account;
            return Result<ManualBankReconciliationBatchDto>.Success(MapToBatchDto(batch));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar lote de conciliación bancaria para empresa {CompanyId}", companyId);
            return Result<ManualBankReconciliationBatchDto>.Failure("Ocurrió un error al crear el lote de conciliación bancaria.");
        }
    }

    public async Task<Result<ManualBankReconciliationBatchDto>> ApproveReconciliationBatchAsync(int companyId, ApproveReconciliationBatchRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITreasuryReconciliationPolicy>(companyId);
            var batch = await _dbContext.ManualBankReconciliationBatches
                .Include(b => b.CorporateBankAccount)
                .Include(b => b.Movements)
                .FirstOrDefaultAsync(b => b.Id == request.BatchId && b.CompanyId == companyId && !b.IsDeleted, ct);

            if (batch == null)
                return Result<ManualBankReconciliationBatchDto>.Failure($"El lote de conciliación {request.BatchId} no existe.");

            var maxTolerance = policy.GetMaxUnreconciledToleranceThreshold();
            if (batch.NetReconciliationDifference > maxTolerance)
            {
                return Result<ManualBankReconciliationBatchDto>.Failure($"No se puede aprobar la conciliación: La diferencia neta ({batch.NetReconciliationDifference:C2}) supera la tolerancia corporativa permitida ({maxTolerance:C2}).");
            }

            batch.IsApproved = true;
            batch.ApprovedBy = request.ApprovedBy.Trim();
            batch.ApprovedAtUtc = DateTime.UtcNow;
            batch.Status = BankReconciliationStatus.Conciliado;
            if (!string.IsNullOrWhiteSpace(request.ApproverNotes))
            {
                batch.ReconciliationNotes = string.IsNullOrWhiteSpace(batch.ReconciliationNotes)
                    ? request.ApproverNotes.Trim()
                    : $"{batch.ReconciliationNotes} | Aprobación: {request.ApproverNotes.Trim()}";
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<ManualBankReconciliationBatchDto>.Success(MapToBatchDto(batch));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al aprobar lote de conciliación {BatchId} para empresa {CompanyId}", request.BatchId, companyId);
            return Result<ManualBankReconciliationBatchDto>.Failure("Ocurrió un error al aprobar el lote de conciliación.");
        }
    }

    public async Task<Result<bool>> MatchBankMovementsAsync(int companyId, MatchBankMovementsRequest request, CancellationToken ct = default)
    {
        try
        {
            var movements = await _dbContext.BankMovementTransactions
                .Where(m => request.MovementIds.Contains(m.Id) && m.CompanyId == companyId && !m.IsDeleted)
                .ToListAsync(ct);

            foreach (var m in movements)
            {
                m.IsReconciled = request.IsMatched;
                m.ManualBankReconciliationBatchId = request.IsMatched ? request.BatchId : null;
                m.ReconciledAtUtc = request.IsMatched ? DateTime.UtcNow : null;
                m.ReconciledBy = request.IsMatched ? "SYSTEM" : null;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al marcar movimientos conciliados para empresa {CompanyId}", companyId);
            return Result<bool>.Failure("Ocurrió un error al actualizar los movimientos conciliados.");
        }
    }

    public async Task<Result<List<CashFlowCategoryBudgetDto>>> GetCashFlowBudgetsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var budgets = await _dbContext.CashFlowCategoryBudgets
                .Where(b => b.CompanyId == companyId && !b.IsDeleted)
                .OrderBy(b => b.IsIncome ? 0 : 1)
                .ThenBy(b => b.ConceptCode)
                .Select(b => MapToBudgetDto(b))
                .ToListAsync(ct);

            return Result<List<CashFlowCategoryBudgetDto>>.Success(budgets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar presupuestos de flujo de efectivo para empresa {CompanyId}", companyId);
            return Result<List<CashFlowCategoryBudgetDto>>.Failure("No fue posible consultar el flujo de efectivo.");
        }
    }

    public async Task<Result<CashFlowCategoryBudgetDto>> UpdateCashFlowBudgetAsync(int companyId, UpsertCashFlowBudgetRequest request, CancellationToken ct = default)
    {
        try
        {
            var budget = await _dbContext.CashFlowCategoryBudgets
                .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.ConceptCode == request.ConceptCode && !b.IsDeleted, ct);

            if (budget == null)
            {
                budget = new CashFlowCategoryBudget
                {
                    CompanyId = companyId,
                    ConceptCode = request.ConceptCode.Trim().ToUpperInvariant(),
                    ConceptName = request.ConceptName.Trim(),
                    IsIncome = request.IsIncome,
                    Classification = request.Classification,
                    ProjectedMonthlyBudget = request.ProjectedMonthlyBudget,
                    RealAccruedAmount = request.RealAccruedAmount,
                    AccountingLedgerGroup = request.AccountingLedgerGroup?.Trim() ?? string.Empty,
                    SatGroupCode = request.SatGroupCode?.Trim() ?? string.Empty,
                    IsActive = true
                };
                _dbContext.CashFlowCategoryBudgets.Add(budget);
            }
            else
            {
                budget.ConceptName = request.ConceptName.Trim();
                budget.IsIncome = request.IsIncome;
                budget.Classification = request.Classification;
                budget.ProjectedMonthlyBudget = request.ProjectedMonthlyBudget;
                budget.RealAccruedAmount = request.RealAccruedAmount;
                budget.AccountingLedgerGroup = request.AccountingLedgerGroup?.Trim() ?? string.Empty;
                budget.SatGroupCode = request.SatGroupCode?.Trim() ?? string.Empty;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<CashFlowCategoryBudgetDto>.Success(MapToBudgetDto(budget));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar rubro de flujo de efectivo para empresa {CompanyId}", companyId);
            return Result<CashFlowCategoryBudgetDto>.Failure("Ocurrió un error al registrar el rubro de flujo de efectivo.");
        }
    }

    private static ManualBankReconciliationBatchDto MapToBatchDto(ManualBankReconciliationBatch b) => new(
        b.Id,
        b.CompanyId,
        b.CorporateBankAccountId,
        b.CorporateBankAccount?.AccountNumber ?? string.Empty,
        b.BatchFolio,
        b.FiscalYear,
        b.MonthNumber,
        b.CutoffDate,
        b.BankStatementClosingBalance,
        b.BookLedgerClosingBalance,
        b.InTransitDepositsTotal,
        b.OutstandingChecksAndChargesTotal,
        b.NetReconciliationDifference,
        b.Status.ToString(),
        b.ReconciliationNotes,
        b.IsApproved,
        b.ApprovedAtUtc,
        b.ApprovedBy,
        b.Movements?.Count ?? 0
    );

    private static CashFlowCategoryBudgetDto MapToBudgetDto(CashFlowCategoryBudget b) => new(
        b.Id,
        b.CompanyId,
        b.ConceptCode,
        b.ConceptName,
        b.IsIncome,
        b.Classification.ToString(),
        b.ProjectedMonthlyBudget,
        b.RealAccruedAmount,
        b.VarianceDelta,
        b.AccountingLedgerGroup,
        b.SatGroupCode,
        b.IsActive
    );
}
