using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OperatorCompensation.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class OperatorCompensationService
{
    public async Task<List<OperatorSuaAffiliationMovementDto>> GetSuaMovementsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {

        var query = _dbContext.OperatorSuaAffiliationMovements.Where(m => m.CompanyId == companyId);
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(m => m.Status == status);
        }

        return await query
            .OrderByDescending(m => m.MovementDate)
            .Select(m => new OperatorSuaAffiliationMovementDto(
                m.Id,
                m.CompanyId,
                m.EmployeeId,
                m.EmployeeNumber,
                m.FullName,
                m.SocialSecurityNumber,
                m.Curp,
                m.MovementType,
                m.PreviousContributionWageSbc,
                m.NewContributionWageSbc,
                m.MovementDate,
                m.IsExportedToSua,
                m.SuaExportDateUtc,
                m.SuaBatchIdentifier,
                m.IsAcknowledgedByImssIdse,
                m.ImssAcknowledgmentFolio,
                m.Status,
                m.Notes
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<OperatorSuaAffiliationMovementDto> RegisterSuaMovementAsync(RegisterSuaMovementRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IOperatorCompensationPolicy>(request.CompanyId);

        var entity = new OperatorSuaAffiliationMovement
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber.Trim(),
            FullName = request.FullName.Trim(),
            SocialSecurityNumber = request.SocialSecurityNumber.Trim(),
            Curp = request.Curp.Trim().ToUpperInvariant(),
            MovementType = request.MovementType,
            PreviousContributionWageSbc = request.PreviousContributionWageSbc,
            NewContributionWageSbc = request.NewContributionWageSbc,
            MovementDate = request.MovementDate,
            IsExportedToSua = false,
            Status = "REGISTERED",
            Notes = request.Notes
        };

        var (isValid, validationError) = policy.ValidateSuaMovement(entity);
        if (!isValid)
            throw new InvalidOperationException(validationError);

        _dbContext.OperatorSuaAffiliationMovements.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OperatorSuaAffiliationMovementDto(
            entity.Id,
            entity.CompanyId,
            entity.EmployeeId,
            entity.EmployeeNumber,
            entity.FullName,
            entity.SocialSecurityNumber,
            entity.Curp,
            entity.MovementType,
            entity.PreviousContributionWageSbc,
            entity.NewContributionWageSbc,
            entity.MovementDate,
            entity.IsExportedToSua,
            entity.SuaExportDateUtc,
            entity.SuaBatchIdentifier,
            entity.IsAcknowledgedByImssIdse,
            entity.ImssAcknowledgmentFolio,
            entity.Status,
            entity.Notes
        );
    }

    public async Task<string> ExportSuaBatchFileAsync(int companyId, List<int> movementIds, CancellationToken cancellationToken = default)
    {
        var movements = await _dbContext.OperatorSuaAffiliationMovements
            .Where(m => m.CompanyId == companyId && movementIds.Contains(m.Id))
            .ToListAsync(cancellationToken);

        if (!movements.Any())
            throw new InvalidOperationException("No se encontraron movimientos válidos para generar el lote SUA.");

        string batchId = $"SUA-LOT-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var sb = new StringBuilder();

        foreach (var mov in movements)
        {
            string tipoMovCode = mov.MovementType switch
            {
                "HIRE" => "08",
                "TERMINATION" => "02",
                _ => "07"
            };

            string sbcFormatted = ((int)(mov.NewContributionWageSbc * 100)).ToString("D7");
            string line = $"{mov.SocialSecurityNumber.PadRight(11)}{tipoMovCode}{mov.MovementDate:ddMMyyyy}{sbcFormatted}{mov.Curp.PadRight(18)}";
            sb.AppendLine(line);

            mov.IsExportedToSua = true;
            mov.SuaExportDateUtc = DateTime.UtcNow;
            mov.SuaBatchIdentifier = batchId;
            mov.Status = "EXPORTED_SUA";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return sb.ToString();
    }

    public async Task<List<OperatorDebtBalanceDto>> GetOperatorDebtsAsync(int companyId, int? employeeId = null, string? status = null, CancellationToken cancellationToken = default)
    {

        var query = _dbContext.OperatorDebtBalances.Where(d => d.CompanyId == companyId);
        if (employeeId.HasValue && employeeId.Value > 0)
        {
            query = query.Where(d => d.EmployeeId == employeeId.Value);
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(d => d.Status == status);
        }

        return await query
            .OrderByDescending(d => d.BalanceRemaining)
            .Select(d => new OperatorDebtBalanceDto(
                d.Id,
                d.CompanyId,
                d.EmployeeId,
                d.EmployeeNumber,
                d.DebtType,
                d.FolioReference,
                d.OriginalAmount,
                d.BalanceRemaining,
                d.MaxDeductionPerSettlement,
                d.IsRestructured,
                d.Status,
                d.SettlementHoldReason
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<OperatorDebtBalanceDto> RegisterOperatorDebtAsync(RegisterOperatorDebtRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new OperatorDebtBalance
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber.Trim(),
            DebtType = request.DebtType,
            FolioReference = request.FolioReference.Trim().ToUpperInvariant(),
            OriginalAmount = request.Amount,
            BalanceRemaining = request.Amount,
            MaxDeductionPerSettlement = request.MaxDeductionPerSettlement > 0 ? request.MaxDeductionPerSettlement : Math.Round(request.Amount * 0.30m, 2),
            IsRestructured = request.IsRestructured,
            Status = "ACTIVE",
            SettlementHoldReason = request.SettlementHoldReason
        };

        _dbContext.OperatorDebtBalances.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OperatorDebtBalanceDto(
            entity.Id,
            entity.CompanyId,
            entity.EmployeeId,
            entity.EmployeeNumber,
            entity.DebtType,
            entity.FolioReference,
            entity.OriginalAmount,
            entity.BalanceRemaining,
            entity.MaxDeductionPerSettlement,
            entity.IsRestructured,
            entity.Status,
            entity.SettlementHoldReason
        );
    }

    public async Task<OperatorDebtBalanceDto> ApplyDebtPaymentAsync(ApplyDebtPaymentRequest request, CancellationToken cancellationToken = default)
    {
        var debt = await _dbContext.OperatorDebtBalances.FindAsync(new object[] { request.DebtId }, cancellationToken);
        if (debt == null)
            throw new InvalidOperationException($"El adeudo con ID {request.DebtId} no existe.");

        debt.BalanceRemaining = Math.Max(0, debt.BalanceRemaining - request.PaymentAmount);
        if (debt.BalanceRemaining <= 0)
        {
            debt.Status = "FULLY_PAID";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OperatorDebtBalanceDto(
            debt.Id,
            debt.CompanyId,
            debt.EmployeeId,
            debt.EmployeeNumber,
            debt.DebtType,
            debt.FolioReference,
            debt.OriginalAmount,
            debt.BalanceRemaining,
            debt.MaxDeductionPerSettlement,
            debt.IsRestructured,
            debt.Status,
            debt.SettlementHoldReason
        );
    }

    public async Task<TripCompensationResultDto> CalculateOperatorTripPayAsync(CalculateOperatorTripPayRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IOperatorCompensationPolicy>(request.CompanyId);

        decimal totalKm = request.LoadedKilometers + request.EmptyKilometers;

        var rule = await _dbContext.OperatorWageMatrixRules
            .Where(r => r.CompanyId == request.CompanyId && r.WageScaleId == request.WageScaleId && r.IsActive)
            .Where(r => totalKm >= r.MinKilometers && totalKm <= r.MaxKilometers)
            .FirstOrDefaultAsync(cancellationToken);

        if (rule == null)
        {
            rule = await _dbContext.OperatorWageMatrixRules
                .Where(r => r.CompanyId == request.CompanyId && r.WageScaleId == request.WageScaleId && r.IsActive)
                .OrderBy(r => r.MinKilometers)
                .FirstOrDefaultAsync(cancellationToken);
        }

        if (rule == null)
        {
            throw new InvalidOperationException("No se encontraron reglas activas en el tabulador seleccionado.");
        }

        decimal totalPay = policy.CalculateTripCompensation(
            rule,
            request.LoadedKilometers,
            request.EmptyKilometers,
            request.IsHazMat,
            request.IsFullDouble,
            request.IsBorderTransfer,
            request.IsPrimaryOperator
        );

        bool hasDebtHold = false;
        string? debtMsg = null;

        if (request.EmployeeId.HasValue && request.EmployeeId.Value > 0)
        {
            var debts = await _dbContext.OperatorDebtBalances
                .Where(d => d.CompanyId == request.CompanyId && d.EmployeeId == request.EmployeeId.Value && d.Status == "ACTIVE")
                .ToListAsync(cancellationToken);

            if (debts.Any())
            {
                decimal totalDebt = debts.Sum(d => d.BalanceRemaining);
                bool anyRestructured = debts.All(d => d.IsRestructured);
                var (isAllowed, reason) = policy.ValidateDebtHoldForDispatch(totalDebt, anyRestructured);
                if (!isAllowed)
                {
                    hasDebtHold = true;
                    debtMsg = reason;
                }
            }
        }

        string auditDigest = policy.GenerateCompensationAuditDigest(
            request.EmployeeId ?? 0,
            totalPay,
            "TRIP_PAY_CALC",
            "VORTEX_KEY"
        );

        return new TripCompensationResultDto(
            TotalPay: totalPay,
            RatePerKmLoaded: request.IsPrimaryOperator ? rule.LoadedRatePerKmPrimaryOperator : rule.LoadedRatePerKmSecondaryOperator,
            RatePerKmEmpty: request.IsPrimaryOperator ? rule.EmptyRatePerKmPrimaryOperator : rule.EmptyRatePerKmSecondaryOperator,
            HazMatBonus: request.IsHazMat ? request.LoadedKilometers * rule.HazMatLoadedSurchargePerKm : 0,
            FullDoubleBonus: request.IsFullDouble ? totalKm * rule.FullDoubleTrailerSurchargePerKm : 0,
            BorderTransferBonus: request.IsBorderTransfer ? rule.BorderTransferFixedBonus : 0,
            HasDebtHold: hasDebtHold,
            DebtHoldMessage: debtMsg,
            AuditDigest: auditDigest
        );
    }
}
