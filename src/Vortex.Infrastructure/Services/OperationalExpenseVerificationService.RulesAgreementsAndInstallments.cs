using Vortex.Application.Features.OperationalExpenseVerification.Dtos;
using Vortex.Application.Features.OperationalExpenseVerification.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;


public partial class OperationalExpenseVerificationService
{
    public async Task<Result<CfdiAutoKeywordRuleDto>> UpdateKeywordRuleAsync(
        UpsertCfdiAutoKeywordRuleRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _upsertKeywordValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CfdiAutoKeywordRuleDto>.Failure(
                "VALIDATION_ERROR",
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }


        var code = request.RuleCode.Trim().ToUpperInvariant();
        var existing = await _dbContext.CfdiAutoKeywordRules
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(k => k.CompanyId == request.CompanyId && k.RuleCode == code && !k.IsDeleted, cancellationToken);

        if (existing is null)
        {
            existing = new CfdiAutoKeywordRule
            {
                Id = Guid.NewGuid(),
                CompanyId = request.CompanyId,
                RuleCode = code,
                KeywordPattern = request.KeywordPattern.Trim().ToUpperInvariant(),
                ExpenseTypeClassification = request.ExpenseTypeClassification.Trim().ToUpperInvariant(),
                LedgerAccountCode = request.LedgerAccountCode.Trim(),
                LedgerAccountName = request.LedgerAccountName.Trim(),
                DefaultVatRatePercent = request.DefaultVatRatePercent,
                MaxAutoApproveAmountMxn = decimal.Round(request.MaxAutoApproveAmountMxn, 2),
                RequiresXmlUuidMatch = request.RequiresXmlUuidMatch,
                MatchedReceiptsCount = 0,
                IsActive = request.IsActive,
                SystemComments = request.SystemComments,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "CONTRALORIA"
            };
            await _dbContext.CfdiAutoKeywordRules.AddAsync(existing, cancellationToken);
        }
        else
        {
            existing.KeywordPattern = request.KeywordPattern.Trim().ToUpperInvariant();
            existing.ExpenseTypeClassification = request.ExpenseTypeClassification.Trim().ToUpperInvariant();
            existing.LedgerAccountCode = request.LedgerAccountCode.Trim();
            existing.LedgerAccountName = request.LedgerAccountName.Trim();
            existing.DefaultVatRatePercent = request.DefaultVatRatePercent;
            existing.MaxAutoApproveAmountMxn = decimal.Round(request.MaxAutoApproveAmountMxn, 2);
            existing.RequiresXmlUuidMatch = request.RequiresXmlUuidMatch;
            existing.IsActive = request.IsActive;
            existing.SystemComments = request.SystemComments;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = "CONTRALORIA";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<CfdiAutoKeywordRuleDto>.Success(MapKeywordRule(existing));
    }


    public async Task<Result<YardMovementExpenseTypeDto>> CreateYardExpenseTypeAsync(
        CreateYardMovementExpenseTypeRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createYardTypeValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<YardMovementExpenseTypeDto>.Failure(
                "VALIDATION_ERROR",
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }


        var code = request.YardExpenseCode.Trim().ToUpperInvariant();
        var exists = await _dbContext.YardMovementExpenseTypes
            .IgnoreQueryFilters()
            .AnyAsync(y => y.CompanyId == request.CompanyId && y.YardExpenseCode == code && !y.IsDeleted, cancellationToken);

        if (exists)
            return Result<YardMovementExpenseTypeDto>.Failure("DUPLICATE_YARD_CODE", $"Ya existe el tipo de gasto de patio {code}.");

        var entity = new YardMovementExpenseType
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            YardExpenseCode = code,
            ExpenseName = request.ExpenseName.Trim(),
            YardLocationName = request.YardLocationName.Trim(),
            DefaultTariffAmount = decimal.Round(request.DefaultTariffAmount, 2),
            IsIncomeRecovery = request.IsIncomeRecovery,
            IsChargedToDriverAccount = request.IsChargedToDriverAccount,
            LedgerAccountCode = request.LedgerAccountCode.Trim(),
            AccountTypeClassification = request.AccountTypeClassification.Trim(),
            Status = "ACTIVO",
            SystemComments = request.SystemComments,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PATIOS"
        };

        await _dbContext.YardMovementExpenseTypes.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<YardMovementExpenseTypeDto>.Success(MapYardType(entity));
    }


    public async Task<Result<EmployeeExpenseBalanceAgreementDto>> ConvertPendingBalanceToAgreementAsync(
        ConvertPendingBalanceToAgreementRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _convertAgreementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<EmployeeExpenseBalanceAgreementDto>.Failure(
                "VALIDATION_ERROR",
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }


        var voucher = await _dbContext.ExpenseToVerifyVouchers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.Id == request.ExpenseToVerifyVoucherId && v.CompanyId == request.CompanyId && !v.IsDeleted, cancellationToken);

        if (voucher is null)
            return Result<EmployeeExpenseBalanceAgreementDto>.Failure("VOUCHER_NOT_FOUND", "No se encontró el vale de gasto por comprobar.");

        if (voucher.PendingBalanceAmount <= 0m)
            return Result<EmployeeExpenseBalanceAgreementDto>.Failure("NO_PENDING_BALANCE", "El vale seleccionado no tiene saldo pendiente por comprobar.");

        var policy = _policyProvider.GetPolicy<IOperationalExpenseVerificationPolicy>(request.CompanyId);
        var policyValidation = policy.ValidateBalanceToAgreementConversion(
            voucher.PendingBalanceAmount,
            request.TotalInstallmentsCount,
            request.AuthorizationTokenHmac);

        if (policyValidation.IsFailure)
            return Result<EmployeeExpenseBalanceAgreementDto>.Failure(policyValidation.Error!, policyValidation.ErrorCode!);

        var principal = voucher.PendingBalanceAmount;
        var vat = request.ApplyVat ? decimal.Round(principal * 0.16m, 2) : 0m;
        var totalAgreement = decimal.Round(principal + vat, 2);
        var installmentAmount = decimal.Round(totalAgreement / request.TotalInstallmentsCount, 2);

        var count = await _dbContext.EmployeeExpenseBalanceAgreements
            .IgnoreQueryFilters()
            .CountAsync(a => a.CompanyId == request.CompanyId, cancellationToken);

        var prefix = policy.PolicyCode.Contains("SPEC") ? "SPEC" : "STD";
        var agreement = new EmployeeExpenseBalanceAgreement
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            AgreementFolio = $"CONV-VIAT-{prefix}-{(count + 1):D3}",
            ExpenseToVerifyVoucherId = voucher.Id,
            VoucherFolio = voucher.VoucherFolio,
            EmployeeId = voucher.EmployeeId,
            EmployeeCode = voucher.EmployeeCode,
            EmployeeName = voucher.EmployeeName,
            OriginalUnverifiedBalance = principal,
            AgreedPrincipalAmount = principal,
            VatAmount = vat,
            TotalAgreementAmount = totalAgreement,
            RemainingBalanceAmount = totalAgreement,
            DeductionFrequency = request.DeductionFrequency.Trim().ToUpperInvariant(),
            TotalInstallmentsCount = request.TotalInstallmentsCount,
            PaidInstallmentsCount = 0,
            InstallmentAmount = installmentAmount,
            StartDateUtc = DateTime.UtcNow,
            ChargeToDriverFlag = request.ChargeToDriverFlag,
            AuthorizedByUser = request.AuthorizedByUser.Trim(),
            AuthorizationTokenHmac = request.AuthorizationTokenHmac,
            Status = "VIGENTE",
            Comments = request.Comments,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.AuthorizedByUser.Trim()
        };

        voucher.ConvertedToAgreement = true;
        voucher.AgreementFrequencyB1 = agreement.DeductionFrequency;
        voucher.AgreementPromissoryNotesB1 = agreement.TotalInstallmentsCount;
        voucher.Status = "EN_CONVENIO_DESCUENTO";

        await _dbContext.EmployeeExpenseBalanceAgreements.AddAsync(agreement, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeExpenseBalanceAgreementDto>.Success(MapAgreement(agreement));
    }

    public async Task<Result<EmployeeExpenseBalanceAgreementDto>> CreateAgreementInstallmentPaymentAsync(
        Guid agreementId,
        int companyId,
        string processedByUser,
        CancellationToken cancellationToken = default)
    {
        var agreement = await _dbContext.EmployeeExpenseBalanceAgreements
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.Id == agreementId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);

        if (agreement is null)
            return Result<EmployeeExpenseBalanceAgreementDto>.Failure("AGREEMENT_NOT_FOUND", "No se encontró el convenio de viáticos.");

        if (agreement.Status == "LIQUIDADO" || agreement.RemainingBalanceAmount <= 0m)
            return Result<EmployeeExpenseBalanceAgreementDto>.Failure("AGREEMENT_ALREADY_PAID", "El convenio ya se encuentra liquidado en su totalidad.");

        agreement.PaidInstallmentsCount += 1;
        agreement.RemainingBalanceAmount = Math.Max(0m, decimal.Round(agreement.RemainingBalanceAmount - agreement.InstallmentAmount, 2));
        if (agreement.PaidInstallmentsCount >= agreement.TotalInstallmentsCount || agreement.RemainingBalanceAmount == 0m)
        {
            agreement.RemainingBalanceAmount = 0m;
            agreement.Status = "LIQUIDADO";
        }

        agreement.UpdatedAtUtc = DateTime.UtcNow;
        agreement.UpdatedBy = string.IsNullOrWhiteSpace(processedByUser) ? "NOMINA" : processedByUser.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<EmployeeExpenseBalanceAgreementDto>.Success(MapAgreement(agreement));
    }

}
