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
    public async Task<Result<List<BankReconciliationPeriodDto>>> GetReconciliationPeriodsAsync(int companyId, int? bankAccountId = null, int? year = null, CancellationToken ct = default)
    {

        var query = _context.BankReconciliationPeriods
            .Include(p => p.BankAccount)
            .Where(p => p.CompanyId == companyId);

        if (bankAccountId.HasValue && bankAccountId.Value > 0)
            query = query.Where(p => p.BankAccountId == bankAccountId.Value);

        if (year.HasValue && year.Value > 0)
            query = query.Where(p => p.Year == year.Value);

        var list = await query
            .OrderByDescending(p => p.Year)
            .ThenByDescending(p => p.Month)
            .Select(p => new BankReconciliationPeriodDto(
                p.Id,
                p.CompanyId,
                p.BankAccountId,
                p.BankAccount != null ? p.BankAccount.Alias : string.Empty,
                p.BankAccount != null ? p.BankAccount.AccountNumber : string.Empty,
                p.Year,
                p.Month,
                p.PeriodStartDate,
                p.PeriodEndDate,
                p.StatementOpeningBalance,
                p.StatementClosingBalance,
                p.LedgerOpeningBalance,
                p.LedgerClosingBalance,
                p.TotalDepositsInTransit,
                p.TotalOutstandingChecks,
                p.TotalBankFees,
                p.ReconciliationDiscrepancy,
                p.ReconciliationType,
                p.Status,
                p.ClosedBy,
                p.ClosedAtUtc,
                p.SupervisorApprovalToken
            ))
            .ToListAsync(ct);

        return Result<List<BankReconciliationPeriodDto>>.Success(list);
    }

    public async Task<Result<BankReconciliationPeriodDto>> OpenReconciliationPeriodAsync(int companyId, OpenBankReconciliationPeriodDto dto, string user, CancellationToken ct = default)
    {

        var account = await _context.CompanyBankAccounts
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == dto.BankAccountId, ct);
        if (account == null)
            return Result<BankReconciliationPeriodDto>.Failure("Cuenta bancaria corporativa no encontrada.");

        var exists = await _context.BankReconciliationPeriods
            .AnyAsync(p => p.CompanyId == companyId && p.BankAccountId == dto.BankAccountId && p.Year == dto.Year && p.Month == dto.Month, ct);
        if (exists)
            return Result<BankReconciliationPeriodDto>.Failure($"Ya existe un periodo de conciliación bancaria para el ejercicio {dto.Year} mes {dto.Month:D2} en '{account.Alias}'.");

        var startDate = new DateTime(dto.Year, dto.Month, 1);
        var endDate = new DateTime(dto.Year, dto.Month, DateTime.DaysInMonth(dto.Year, dto.Month));

        var period = new BankReconciliationPeriod
        {
            CompanyId = companyId,
            BankAccountId = dto.BankAccountId,
            Year = dto.Year,
            Month = dto.Month,
            PeriodStartDate = startDate,
            PeriodEndDate = endDate,
            StatementOpeningBalance = dto.StatementOpeningBalance,
            StatementClosingBalance = dto.StatementClosingBalance,
            LedgerOpeningBalance = dto.LedgerOpeningBalance,
            LedgerClosingBalance = dto.LedgerClosingBalance,
            ReconciliationDiscrepancy = Math.Round(dto.StatementClosingBalance - dto.LedgerClosingBalance, 2),
            ReconciliationType = "AUTOMATICA",
            Status = "ABIERTA",
            CreatedBy = user
        };

        _context.BankReconciliationPeriods.Add(period);
        await _context.SaveChangesAsync(ct);

        var resultDto = new BankReconciliationPeriodDto(
            period.Id,
            period.CompanyId,
            period.BankAccountId,
            account.Alias,
            account.AccountNumber,
            period.Year,
            period.Month,
            period.PeriodStartDate,
            period.PeriodEndDate,
            period.StatementOpeningBalance,
            period.StatementClosingBalance,
            period.LedgerOpeningBalance,
            period.LedgerClosingBalance,
            period.TotalDepositsInTransit,
            period.TotalOutstandingChecks,
            period.TotalBankFees,
            period.ReconciliationDiscrepancy,
            period.ReconciliationType,
            period.Status,
            period.ClosedBy,
            period.ClosedAtUtc,
            period.SupervisorApprovalToken
        );

        return Result<BankReconciliationPeriodDto>.Success(resultDto);
    }

    public async Task<Result<BankReconciliationPeriodDto>> CloseReconciliationPeriodAsync(int companyId, CloseBankReconciliationPeriodDto dto, string user, CancellationToken ct = default)
    {
        var policy = GetPolicy(companyId);

        var period = await _context.BankReconciliationPeriods
            .Include(p => p.BankAccount)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == dto.PeriodId, ct);
        if (period == null)
            return Result<BankReconciliationPeriodDto>.Failure($"Periodo de conciliación con ID {dto.PeriodId} no encontrado.");

        if (period.Status == "CERRADA_DEFINITIVA")
            return Result<BankReconciliationPeriodDto>.Failure("El periodo ya se encuentra cerrado de manera definitiva.");

        if (Math.Abs(period.ReconciliationDiscrepancy) > policy.MaximumAllowedReconciliationDiscrepancy)
        {
            return Result<BankReconciliationPeriodDto>.Failure(
                $"No se puede cerrar la conciliación: discrepancia calculada (${period.ReconciliationDiscrepancy:N2}) supera el umbral permitido por la política ({policy.PolicyName}: ${policy.MaximumAllowedReconciliationDiscrepancy:N2}).");
        }

        if (policy.RequireSupervisorTokenForReconciliationClose)
        {
            if (string.IsNullOrWhiteSpace(dto.SupervisorToken))
            {
                return Result<BankReconciliationPeriodDto>.Failure(
                    $"Bajo política Control Interno ({policy.PolicyName}), es obligatorio proporcionar el token criptográfico de aprobación de supervisor para el cierre definitivo.");
            }

            var isValid = policy.ValidateApprovalToken(companyId, period.Id, period.StatementClosingBalance, user, dto.SupervisorToken);
            if (!isValid)
            {
                return Result<BankReconciliationPeriodDto>.Failure("El token criptográfico de aprobación de supervisor es inválido o no coincide con los saldos.");
            }
        }

        period.Status = "CERRADA_DEFINITIVA";
        period.ClosedBy = user;
        period.ClosedAtUtc = DateTime.UtcNow;
        period.SupervisorApprovalToken = dto.SupervisorToken ?? policy.GenerateApprovalToken(companyId, period.Id, period.StatementClosingBalance, user);

        var audit = new BankingAuditLog
        {
            CompanyId = companyId,
            EventType = "CONCILIACION_CERRADA",
            EntityName = nameof(BankReconciliationPeriod),
            RecordId = period.Id,
            ActionDescription = $"Cierre definitivo de conciliación {period.Year}/{period.Month:D2} para {period.BankAccount?.Alias} por usuario {user}",
            PerformedBy = user,
            SecurityHash = ComputeSha256($"{companyId}-{period.Id}-{period.StatementClosingBalance}-{user}")
        };
        _context.BankingAuditLogs.Add(audit);

        await _context.SaveChangesAsync(ct);

        var resultDto = new BankReconciliationPeriodDto(
            period.Id,
            period.CompanyId,
            period.BankAccountId,
            period.BankAccount?.Alias ?? string.Empty,
            period.BankAccount?.AccountNumber ?? string.Empty,
            period.Year,
            period.Month,
            period.PeriodStartDate,
            period.PeriodEndDate,
            period.StatementOpeningBalance,
            period.StatementClosingBalance,
            period.LedgerOpeningBalance,
            period.LedgerClosingBalance,
            period.TotalDepositsInTransit,
            period.TotalOutstandingChecks,
            period.TotalBankFees,
            period.ReconciliationDiscrepancy,
            period.ReconciliationType,
            period.Status,
            period.ClosedBy,
            period.ClosedAtUtc,
            period.SupervisorApprovalToken
        );

        return Result<BankReconciliationPeriodDto>.Success(resultDto);
    }

    public async Task<Result<BankReconciliationPeriodDto>> ReopenReconciliationPeriodAsync(int companyId, int periodId, string user, CancellationToken ct = default)
    {

        var period = await _context.BankReconciliationPeriods
            .Include(p => p.BankAccount)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == periodId, ct);
        if (period == null)
            return Result<BankReconciliationPeriodDto>.Failure($"Periodo con ID {periodId} no encontrado.");

        period.Status = "REABIERTA";
        period.ReopenedBy = user;
        period.ReopenedAtUtc = DateTime.UtcNow;

        var audit = new BankingAuditLog
        {
            CompanyId = companyId,
            EventType = "CONCILIACION_REABIERTA",
            EntityName = nameof(BankReconciliationPeriod),
            RecordId = period.Id,
            ActionDescription = $"Reapertura de conciliación {period.Year}/{period.Month:D2} por {user}",
            PerformedBy = user,
            SecurityHash = ComputeSha256($"{companyId}-{period.Id}-REOPEN-{user}")
        };
        _context.BankingAuditLogs.Add(audit);

        await _context.SaveChangesAsync(ct);

        var resultDto = new BankReconciliationPeriodDto(
            period.Id,
            period.CompanyId,
            period.BankAccountId,
            period.BankAccount?.Alias ?? string.Empty,
            period.BankAccount?.AccountNumber ?? string.Empty,
            period.Year,
            period.Month,
            period.PeriodStartDate,
            period.PeriodEndDate,
            period.StatementOpeningBalance,
            period.StatementClosingBalance,
            period.LedgerOpeningBalance,
            period.LedgerClosingBalance,
            period.TotalDepositsInTransit,
            period.TotalOutstandingChecks,
            period.TotalBankFees,
            period.ReconciliationDiscrepancy,
            period.ReconciliationType,
            period.Status,
            period.ClosedBy,
            period.ClosedAtUtc,
            period.SupervisorApprovalToken
        );

        return Result<BankReconciliationPeriodDto>.Success(resultDto);
    }
}
