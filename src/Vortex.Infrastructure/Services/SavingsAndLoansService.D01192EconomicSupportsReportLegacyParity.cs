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

public partial class SavingsAndLoansService
{
    public async Task<Result<OperatorEconomicSupportReportResultLegacyDto>> QueryEconomicSupportsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        bool onlyWithRecoveredAmount = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperatorEconomicSupportReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.OperatorEconomicSupports
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted);

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(s => s.ApprovalDate >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(s => s.ApprovalDate <= end);
        }

        if (onlyWithRecoveredAmount)
            query = query.Where(s => s.RecoveredAmount > 0m);

        var rows = await query
            .OrderByDescending(s => s.ApprovalDate)
            .ThenByDescending(s => s.Id)
            .Select(s => new OperatorEconomicSupportReportItemLegacyDto(
                s.Id,
                s.SupportCode,
                s.WorkerId,
                s.WorkerFullName,
                s.SupportType,
                s.TotalAmountApproved,
                s.MonthlyRecoveryAmount,
                s.RecoveredAmount,
                s.BalanceDue,
                s.IsNonRefundable,
                s.ApprovalDate,
                s.ApprovedBy,
                s.Status))
            .ToListAsync(ct);

        return Result<OperatorEconomicSupportReportResultLegacyDto>.Success(
            new OperatorEconomicSupportReportResultLegacyDto(
                companyId,
                onlyWithRecoveredAmount,
                rows.Sum(x => x.TotalAmountApproved),
                rows.Sum(x => x.MonthlyRecoveryAmount),
                rows.Sum(x => x.RecoveredAmount),
                rows.Sum(x => x.BalanceDue),
                rows.Count,
                rows));
    }

    public async Task<Result<GenerateEconomicSupportDirectDepositsResultLegacyDto>> GenerateEconomicSupportDirectDepositsLegacyAsync(
        GenerateEconomicSupportDirectDepositsLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new GenerateEconomicSupportDirectDepositsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<GenerateEconomicSupportDirectDepositsResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "EMPTY_SELECTION");

        var distinctIds = request.SupportIds.Where(id => id > 0).Distinct().ToList();
        if (distinctIds.Count == 0)
            return Result<GenerateEconomicSupportDirectDepositsResultLegacyDto>.Failure("No se ha elegido ningún registro.", "EMPTY_SELECTION");

        var supports = await _dbContext.OperatorEconomicSupports
            .Where(s => s.CompanyId == request.CompanyId && !s.IsDeleted && distinctIds.Contains(s.Id))
            .ToListAsync(ct);

        if (supports.Count != distinctIds.Count)
            return Result<GenerateEconomicSupportDirectDepositsResultLegacyDto>.Failure("Uno o más apoyos seleccionados no existen.", "NOT_FOUND");

        var zeroRecovered = supports.FirstOrDefault(s => s.RecoveredAmount <= 0m);
        if (zeroRecovered != null)
            return Result<GenerateEconomicSupportDirectDepositsResultLegacyDto>.Failure(
                $"El apoyo '{zeroRecovered.SupportCode}' no tiene monto recaudado positivo para programar depósito directo.",
                "NO_RECOVERED_AMOUNT");

        var alreadyScheduled = supports.FirstOrDefault(s => s.Status == "PROGRAMADO_DEPOSITO");
        if (alreadyScheduled != null)
            return Result<GenerateEconomicSupportDirectDepositsResultLegacyDto>.Failure(
                $"El apoyo '{alreadyScheduled.SupportCode}' ya cuenta con solicitud de depósito directo programada.",
                "ALREADY_SCHEDULED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var ownBank = string.IsNullOrWhiteSpace(request.OwnBankAccount) ? null : request.OwnBankAccount.Trim();
        var nowUtc = DateTime.UtcNow;

        var pendingEntries = new List<(OperatorEconomicSupport Support, TreasuryDirectDepositRequestRecord Deposit)>();
        foreach (var s in supports)
        {
            var token = $"DD-APY-{s.Id}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
            var deposit = new TreasuryDirectDepositRequestRecord
            {
                CompanyId = request.CompanyId,
                DepositToken = token,
                BeneficiaryName = s.WorkerFullName,
                BeneficiaryBankAccount = $"OP-{s.WorkerId}",
                OwnBankAccount = ownBank,
                RequesterName = actor,
                PaymentType = "TRANSFERENCIA",
                ReferenceFolio = s.SupportCode,
                RequestedDateUtc = nowUtc,
                Amount = s.RecoveredAmount,
                Status = "PENDIENTE",
                IsReconciled = false,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.TreasuryDirectDepositRequestRecords.Add(deposit);

            s.Status = "PROGRAMADO_DEPOSITO";
            s.UpdatedAtUtc = nowUtc;
            s.UpdatedBy = actor;
            pendingEntries.Add((s, deposit));
        }

        await _dbContext.SaveChangesAsync(ct);

        var items = pendingEntries
            .Select(e => new GeneratedEconomicSupportDepositItemLegacyDto(
                e.Support.Id,
                e.Support.SupportCode,
                e.Deposit.Id,
                e.Deposit.DepositToken,
                e.Deposit.BeneficiaryName,
                e.Deposit.Amount))
            .ToList();

        return Result<GenerateEconomicSupportDirectDepositsResultLegacyDto>.Success(
            new GenerateEconomicSupportDirectDepositsResultLegacyDto(
                items.Count,
                items.Sum(i => i.Amount),
                "Programado Correctamente.",
                items));
    }
}
