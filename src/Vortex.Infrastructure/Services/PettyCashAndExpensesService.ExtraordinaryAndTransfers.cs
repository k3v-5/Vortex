using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.PettyCash.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashAndExpensesService
{
    public async Task<Result<ExtraordinaryTripExpenseDto>> CreateExtraordinaryExpenseAsync(
        RegisterExtraordinaryExpensePayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _expenseValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<ExtraordinaryTripExpenseDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();
            var policy = _policyProvider.GetPolicy<IPettyCashAndExpensesPolicy>(companyId);

            bool canAutoApprove = policy.CanAutoApproveExtraordinaryExpense(payload.Amount, payload.ExpenseCategory);
            var initialStatus = canAutoApprove ? ExtraordinaryRouteExpenseStatus.APROBADO : ExtraordinaryRouteExpenseStatus.REGISTRADO;

            var expense = new ExtraordinaryRouteExpense
            {
                CompanyId = companyId,
                TripAssignmentId = payload.TripAssignmentId,
                TripFolio = payload.TripFolio ?? string.Empty,
                DriverEmployeeId = payload.DriverEmployeeId,
                DriverName = payload.DriverName.Trim(),
                VehicleEconomicNumber = payload.VehicleEconomicNumber.Trim(),
                ExpenseDate = payload.ExpenseDate,
                ExpenseCategory = payload.ExpenseCategory.Trim().ToUpperInvariant(),
                Amount = payload.Amount,
                Currency = payload.Currency?.Trim().ToUpperInvariant() ?? "MXN",
                ExchangeRate = payload.ExchangeRate <= 0 ? 1.0m : payload.ExchangeRate,
                Justification = payload.Justification.Trim(),
                HighwayLocationOrZone = payload.HighwayLocationOrZone ?? string.Empty,
                IsMassiveLoad = payload.IsMassiveLoad,
                FiscalUuid = payload.FiscalUuid ?? string.Empty,
                ReceiptFolio = payload.ReceiptFolio ?? string.Empty,
                Status = initialStatus,
                ApprovedBy = canAutoApprove ? "AUTO_POLICY" : null,
                ApprovedAtUtc = canAutoApprove ? DateTime.UtcNow : null,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.ExtraordinaryRouteExpenses.Add(expense);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new ExtraordinaryTripExpenseDto(
                expense.Id,
                expense.CompanyId,
                expense.TripAssignmentId,
                expense.TripFolio,
                expense.DriverEmployeeId,
                expense.DriverName,
                expense.VehicleEconomicNumber,
                expense.ExpenseDate,
                expense.ExpenseCategory,
                expense.Amount,
                expense.Currency,
                expense.ExchangeRate,
                expense.Justification,
                expense.HighwayLocationOrZone,
                expense.IsMassiveLoad,
                expense.FiscalUuid,
                expense.ReceiptFolio,
                expense.Status.ToString(),
                expense.ApprovedBy,
                expense.ApprovedAtUtc,
                expense.RejectionReason,
                expense.CreatedAtUtc
            );

            return Result<ExtraordinaryTripExpenseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registrando gasto extraordinario de viaje");
            return Result<ExtraordinaryTripExpenseDto>.Failure($"Error al registrar el gasto extraordinario: {ex.Message}");
        }
    }

    public async Task<List<ExtraordinaryTripExpenseDto>> GetExtraordinaryExpensesAsync(string? status = null, CancellationToken cancellationToken = default)
    {
        int companyId = GetCurrentCompanyId();
        var query = _dbContext.ExtraordinaryRouteExpenses
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ExtraordinaryRouteExpenseStatus>(status, true, out var filterStatus))
        {
            query = query.Where(e => e.Status == filterStatus);
        }

        return await query
            .OrderByDescending(e => e.ExpenseDate)
            .Select(e => new ExtraordinaryTripExpenseDto(
                e.Id,
                e.CompanyId,
                e.TripAssignmentId,
                e.TripFolio,
                e.DriverEmployeeId,
                e.DriverName,
                e.VehicleEconomicNumber,
                e.ExpenseDate,
                e.ExpenseCategory,
                e.Amount,
                e.Currency,
                e.ExchangeRate,
                e.Justification,
                e.HighwayLocationOrZone,
                e.IsMassiveLoad,
                e.FiscalUuid,
                e.ReceiptFolio,
                e.Status.ToString(),
                e.ApprovedBy,
                e.ApprovedAtUtc,
                e.RejectionReason,
                e.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<bool>> AuthorizeTransactionAsync(
        AuthorizeMovementOrExpensePayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _authValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<bool>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            if (payload.TargetType == "MOVEMENT")
            {
                var movement = await _dbContext.OperationalCashMovements
                    .FirstOrDefaultAsync(m => m.Id == payload.TargetId && m.CompanyId == companyId, cancellationToken);
                if (movement == null)
                    return Result<bool>.Failure("El movimiento de caja chica no existe.");

                movement.ApprovalStatus = payload.IsApproved ? OperationalCashApprovalStatus.AUTORIZADO : OperationalCashApprovalStatus.RECHAZADO;
                movement.ApprovedBy = user;
                movement.ApprovedAtUtc = DateTime.UtcNow;
                if (!payload.IsApproved && !string.IsNullOrWhiteSpace(payload.ReasonOrNotes))
                {
                    movement.Notes = (movement.Notes + " | Rechazo: " + payload.ReasonOrNotes).Trim();
                }
            }
            else if (payload.TargetType == "EXTRAORDINARY_EXPENSE")
            {
                var expense = await _dbContext.ExtraordinaryRouteExpenses
                    .FirstOrDefaultAsync(e => e.Id == payload.TargetId && e.CompanyId == companyId, cancellationToken);
                if (expense == null)
                    return Result<bool>.Failure("El gasto extraordinario no existe.");

                expense.Status = payload.IsApproved ? ExtraordinaryRouteExpenseStatus.APROBADO : ExtraordinaryRouteExpenseStatus.RECHAZADO;
                expense.ApprovedBy = user;
                expense.ApprovedAtUtc = DateTime.UtcNow;
                if (!payload.IsApproved)
                {
                    expense.RejectionReason = payload.ReasonOrNotes;
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error dictaminando transacción {TargetType} {TargetId}", payload.TargetType, payload.TargetId);
            return Result<bool>.Failure($"Error al autorizar transacción: {ex.Message}");
        }
    }

    public async Task<Result<bool>> ProcessInterFundTransferAsync(
        InterFundTransferPayload payload,
        CancellationToken cancellationToken = default)
    {
        if (payload.SourceFundId == payload.TargetFundId)
            return Result<bool>.Failure("El fondo de origen y destino deben ser diferentes.");

        if (payload.TransferAmount <= 0)
            return Result<bool>.Failure("El importe de transferencia debe ser mayor a cero.");

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();
            var policy = _policyProvider.GetPolicy<IPettyCashAndExpensesPolicy>(companyId);

            if (!policy.AllowInterFundTransfer())
            {
                return Result<bool>.Failure(
                    "La política empresarial corporativa no permite transferencias directas entre cajas chicas. Los fondeos deben realizarse por reposición formal.");
            }

            var sourceFund = await _dbContext.OperationalCashFunds
                .FirstOrDefaultAsync(f => f.Id == payload.SourceFundId && f.CompanyId == companyId, cancellationToken);
            if (sourceFund == null)
                return Result<bool>.Failure("El fondo origen no existe.");

            var targetFund = await _dbContext.OperationalCashFunds
                .FirstOrDefaultAsync(f => f.Id == payload.TargetFundId && f.CompanyId == companyId, cancellationToken);
            if (targetFund == null)
                return Result<bool>.Failure("El fondo destino no existe.");

            if (sourceFund.CurrentBalance < payload.TransferAmount)
                return Result<bool>.Failure($"Saldo insuficiente en fondo origen. Saldo actual: ${sourceFund.CurrentBalance:N2} MXN.");

            sourceFund.CurrentBalance -= payload.TransferAmount;
            targetFund.CurrentBalance += payload.TransferAmount;

            var sourceMov = new OperationalCashMovement
            {
                CompanyId = companyId,
                FundId = sourceFund.Id,
                MovementFolio = $"TRF-OUT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
                MovementType = OperationalCashMovementType.EGRESO_GASTO,
                MovementDate = DateTime.UtcNow,
                TotalAmount = payload.TransferAmount,
                SubtotalAmount = payload.TransferAmount,
                ConceptReason = $"Traspaso inter-caja a {targetFund.FundName}: {payload.Reason}",
                BeneficiaryOrPayee = targetFund.CustodianEmployeeName,
                ApprovalStatus = OperationalCashApprovalStatus.AUTORIZADO,
                ApprovedBy = user,
                ApprovedAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            var targetMov = new OperationalCashMovement
            {
                CompanyId = companyId,
                FundId = targetFund.Id,
                MovementFolio = $"TRF-IN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
                MovementType = OperationalCashMovementType.INGRESO_REEMBOLSO,
                MovementDate = DateTime.UtcNow,
                TotalAmount = payload.TransferAmount,
                SubtotalAmount = payload.TransferAmount,
                ConceptReason = $"Recepción de traspaso desde {sourceFund.FundName}: {payload.Reason}",
                BeneficiaryOrPayee = sourceFund.CustodianEmployeeName,
                ApprovalStatus = OperationalCashApprovalStatus.AUTORIZADO,
                ApprovedBy = user,
                ApprovedAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.OperationalCashMovements.AddRange(sourceMov, targetMov);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ejecutando traspaso inter-fondos");
            return Result<bool>.Failure($"Error al ejecutar la transferencia entre cajas: {ex.Message}");
        }
    }

    public async Task<PettyCashSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        int companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<IPettyCashAndExpensesPolicy>(companyId);

        var funds = await _dbContext.OperationalCashFunds
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && !f.IsDeleted)
            .ToListAsync(cancellationToken);

        int totalActiveFunds = funds.Count(f => f.IsActive);
        decimal totalAssignedCapital = funds.Sum(f => f.AssignedAmount);
        decimal totalAvailableBalance = funds.Sum(f => f.CurrentBalance);
        int pendingReplenishments = funds.Count(f => policy.RequiresFundReplenishment(f.CurrentBalance, f.AssignedAmount));

        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var movementsThisMonth = await _dbContext.OperationalCashMovements
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted && m.MovementDate >= startOfMonth)
            .ToListAsync(cancellationToken);

        int monthlyMovementsCount = movementsThisMonth.Count;
        decimal monthlyDisbursements = movementsThisMonth
            .Where(m => m.MovementType == OperationalCashMovementType.EGRESO_GASTO)
            .Sum(m => m.TotalAmount);

        var extraordinaryExpensesThisMonth = await _dbContext.ExtraordinaryRouteExpenses
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && e.ExpenseDate >= startOfMonth)
            .ToListAsync(cancellationToken);

        int extraordinaryCount = extraordinaryExpensesThisMonth.Count;
        decimal extraordinaryTotal = extraordinaryExpensesThisMonth.Sum(e => e.Amount);

        var allVouchers = await _dbContext.OperationalCashVouchers
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted)
            .ToListAsync(cancellationToken);

        decimal complianceRate = 100.0m;
        if (allVouchers.Count > 0)
        {
            int withUuid = allVouchers.Count(v => !string.IsNullOrWhiteSpace(v.FiscalUuid));
            complianceRate = Math.Round((decimal)withUuid / allVouchers.Count * 100m, 1);
        }

        return new PettyCashSummaryDto(
            totalActiveFunds,
            totalAssignedCapital,
            totalAvailableBalance,
            pendingReplenishments,
            monthlyMovementsCount,
            monthlyDisbursements,
            extraordinaryCount,
            extraordinaryTotal,
            complianceRate
        );
    }
}
