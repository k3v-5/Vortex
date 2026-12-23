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

public partial class DirectDepositReimbursementService
{
    public async Task<Result<IReadOnlyList<DirectDepositBankAccountLookupDto>>> ListTreasuryBankAccountsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var accounts = await _dbContext.BankAccounts
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.IsActive)
            .OrderBy(b => b.BankName)
            .ThenBy(b => b.AccountNumber)
            .ToListAsync(ct);

        var profiles = await _dbContext.BankAccountTreasuryProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .ToDictionaryAsync(p => p.BankAccountId, ct);

        var result = accounts.Select(b =>
        {
            profiles.TryGetValue(b.Id, out var profile);
            return new DirectDepositBankAccountLookupDto(
                b.Id,
                b.BankName,
                b.AccountNumber,
                b.Clabe,
                b.Currency,
                b.Alias,
                profile?.SkipClientDepositPolicy ?? false,
                profile?.CheckFormatId);
        }).ToList();

        return Result<IReadOnlyList<DirectDepositBankAccountLookupDto>>.Success(result);
    }

    public async Task<Result<IReadOnlyList<CxpExpenseConceptLookupDto>>> ListCxpExpenseConceptsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var items = await _dbContext.VendorPayableExpenseConcepts
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.ConceptName)
            .Select(c => new CxpExpenseConceptLookupDto(c.Id, c.ConceptCode, c.ConceptName, c.AccountingAccountCode, c.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CxpExpenseConceptLookupDto>>.Success(items);
    }

    public async Task<Result<NextCheckNumberResultDto>> GetNextCheckNumberForBankAccountLegacyAsync(
        int bankAccountId,
        int companyId,
        CancellationToken ct = default)
    {
        var maxProfileCheck = await _dbContext.DirectDepositCompleteProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.WithdrawalBankAccountId == bankAccountId && p.CheckNumber.HasValue)
            .MaxAsync(p => (int?)p.CheckNumber, ct) ?? 0;

        var maxLabelCheck = await _dbContext.DirectDepositLabelPrintHistories
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId && !h.IsDeleted && h.BankAccountId == bankAccountId && h.CheckNumber.HasValue)
            .MaxAsync(h => (int?)h.CheckNumber, ct) ?? 0;

        var lastCheck = Math.Max(maxProfileCheck, maxLabelCheck);
        return Result<NextCheckNumberResultDto>.Success(new NextCheckNumberResultDto(bankAccountId, lastCheck, lastCheck + 1));
    }

    public async Task<Result<bool>> GetSkipPolicyFlagForBankAccountLegacyAsync(
        int bankAccountId,
        int companyId,
        CancellationToken ct = default)
    {
        var skip = await _dbContext.BankAccountTreasuryProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.BankAccountId == bankAccountId)
            .Select(p => p.SkipClientDepositPolicy)
            .FirstOrDefaultAsync(ct);

        return Result<bool>.Success(skip);
    }

    public async Task<Result<CompleteDirectDepositLegacyDto>> SaveCompleteDirectDepositLegacyAsync(
        SaveCompleteDirectDepositLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CompleteDirectDepositLegacyDto>.Failure("CompanyId inválido.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var depositDate = request.DepositDateUtc == default ? DateTime.UtcNow : request.DepositDateUtc;

        var (currencyOk, resolvedCurrency, resolvedFx, currencyErr) = await ResolveAndValidateCurrencyAsync(request, companyId, ct);
        if (!currencyOk)
            return Result<CompleteDirectDepositLegacyDto>.Failure(currencyErr!);

        var skipPolicyByAccount = request.WithdrawalBankAccountId is > 0 &&
            (await GetSkipPolicyFlagForBankAccountLegacyAsync(request.WithdrawalBankAccountId.Value, companyId, ct)).Value;

        if (request.GeneratePolicy || request.CreateVendorPayableCxp)
        {
            var conceptRequired = await _policyProvider.IsRuleActiveAsync(companyId, "PAGOS_DIRECTOS_CONCEPTO_GASTO_REQUERIDO", ct);
            if (conceptRequired && (request.ExpenseConceptId ?? 0) <= 0)
                return Result<CompleteDirectDepositLegacyDto>.Failure("La política activa requiere seleccionar un concepto de gasto CXP para el pago directo.");
        }

        if (request.OperatorAgreementId is > 0)
        {
            var (agrOk, agrErr) = await ValidateAgreementAmountAsync(request.OperatorAgreementId.Value, request.Amount, companyId, ct);
            if (!agrOk)
                return Result<CompleteDirectDepositLegacyDto>.Failure(agrErr!);
        }

        if (request.GeneratePolicy && !skipPolicyByAccount && !request.IsBalanceCompensation)
        {
            var (periodOk, periodErr) = await ValidateOpenAccountingPeriodAsync(companyId, depositDate, ct);
            if (!periodOk)
                return Result<CompleteDirectDepositLegacyDto>.Failure(periodErr!);
        }

        var (entity, profile) = await UpsertDirectDepositHeaderAndProfileAsync(
            request, companyId, normalizedUser, resolvedCurrency, resolvedFx, depositDate, skipPolicyByAccount, ct);

        if (request.GeneratePolicy && !skipPolicyByAccount && !request.IsBalanceCompensation)
            await GenerateJournalVoucherAndBankMovementAsync(entity, profile, companyId, normalizedUser, ct);

        if (request.CreateVendorPayableCxp && profile.LinkedVendorPayableId is null)
            await CreateLinkedVendorPayableAsync(entity, profile, companyId, normalizedUser, ct);

        await _dbContext.SaveChangesAsync(ct);
        return await BuildCompleteDtoAsync(entity, profile, companyId, ct);
    }

    public async Task<Result<CompleteDirectDepositLegacyDto>> GetCompleteDirectDepositByIdLegacyAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.DirectDepositRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<CompleteDirectDepositLegacyDto>.Failure("Solicitud completa de depósito directo no encontrada.");

        var profile = await _dbContext.DirectDepositCompleteProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.DirectDepositRequestId == entity.Id && p.CompanyId == companyId && !p.IsDeleted, ct);

        return await BuildCompleteDtoAsync(entity, profile, companyId, ct);
    }

    public async Task<Result<string>> DeleteCompleteDirectDepositLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.DirectDepositRequests
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Solicitud completa de depósito directo no encontrada.");

        var profile = await _dbContext.DirectDepositCompleteProfiles
            .FirstOrDefaultAsync(p => p.DirectDepositRequestId == entity.Id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if ((entity.BankAgreementId ?? profile?.OperatorAgreementId) is > 0)
            return Result<string>.Failure("-2: No es posible eliminar la solicitud porque está vinculada a un convenio activo.");

        if (profile?.LinkedJournalVoucherId is > 0)
        {
            var voucher = await _dbContext.JournalVouchers
                .FirstOrDefaultAsync(v => v.Id == profile.LinkedJournalVoucherId.Value && v.CompanyId == companyId, ct);
            if (voucher is not null)
            {
                var (periodOk, _) = await ValidateOpenAccountingPeriodAsync(companyId, voucher.VoucherDateUtc, ct);
                if (!periodOk)
                    return Result<string>.Failure("-1: No es posible eliminar la solicitud porque la póliza pertenece a un periodo contable cerrado.");

                voucher.Status = "CANCELADA";
                voucher.CancelledAtUtc = DateTime.UtcNow;
                voucher.CancelledBy = user;
                voucher.CancelReason = "Cancelado por eliminación de depósito directo";
            }
        }

        if (profile?.LinkedBankMovementId is > 0)
        {
            var movement = await _dbContext.BankMovements
                .FirstOrDefaultAsync(m => m.Id == profile.LinkedBankMovementId.Value && m.CompanyId == companyId, ct);
            if (movement is not null)
            {
                movement.Status = "CANCELADO";
                movement.UpdatedAtUtc = DateTime.UtcNow;
                movement.UpdatedBy = user;
            }
        }

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "CANCELADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = normalizedUser;

        if (profile is not null)
        {
            profile.Status = "CANCELADO";
            profile.IsDeleted = true;
            profile.DeletedAtUtc = DateTime.UtcNow;
            profile.DeletedBy = normalizedUser;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Solicitud completa de depósito directo eliminada correctamente.");
    }
}
