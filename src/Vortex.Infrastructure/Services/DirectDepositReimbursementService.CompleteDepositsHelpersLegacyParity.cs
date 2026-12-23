using System;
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
    private async Task<(bool Ok, string Currency, decimal Fx, string? Error)> ResolveAndValidateCurrencyAsync(
        SaveCompleteDirectDepositLegacyRequest request,
        int companyId,
        CancellationToken ct)
    {
        var currency = string.IsNullOrWhiteSpace(request.Currency) ? "PESOS" : request.Currency.Trim().ToUpperInvariant();
        if (request.WithdrawalBankAccountId is > 0)
        {
            var bank = await _dbContext.BankAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == request.WithdrawalBankAccountId.Value && b.CompanyId == companyId && !b.IsDeleted, ct);
            if (bank is null)
                return (false, currency, request.ExchangeRate, "La cuenta bancaria de retiro especificada no existe o pertenece a otra empresa.");
            currency = bank.Currency.ToUpperInvariant();
        }

        var isUsd = currency is "DOLARES" or "USD" or "DLS";
        if (isUsd)
        {
            if (request.ExchangeRate <= 0 || request.ExchangeRate == 1.0m)
                return (false, currency, request.ExchangeRate, "Para cuentas en dólares debe capturar un tipo de cambio válido mayor a cero y distinto de 1.");
            return (true, currency, request.ExchangeRate, null);
        }

        return (true, currency, 1.0m, null);
    }

    private async Task<(bool Ok, string? Error)> ValidateAgreementAmountAsync(
        int agreementId,
        decimal depositAmount,
        int companyId,
        CancellationToken ct)
    {
        var agreement = await _dbContext.OperatorLoanAgreements
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == agreementId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (agreement is null)
            return (false, "El convenio de operador indicado no existe.");

        var remaining = agreement.TotalAmount - agreement.PaidOrBackedAmount;
        if (depositAmount > remaining)
            return (false, $"El importe ${depositAmount:N2} supera el saldo disponible del convenio (${remaining:N2}).");

        return (true, null);
    }

    private async Task<(bool Ok, string? Error)> ValidateOpenAccountingPeriodAsync(
        int companyId,
        DateTime voucherDate,
        CancellationToken ct)
    {
        var period = await _dbContext.AccountingPeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.CompanyId == companyId &&
                p.FiscalYear == voucherDate.Year &&
                p.PeriodNumber == voucherDate.Month, ct);

        if (period is null || !string.Equals(period.Status, "ABIERTO", StringComparison.OrdinalIgnoreCase))
            return (false, $"-1: El periodo contable {voucherDate:yyyy-MM} se encuentra cerrado o no ha sido aperturado.");

        var control = await _dbContext.AccountingPeriodLegacyControls
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.AccountingPeriodId == period.Id && !c.IsDeleted, ct);

        if (control is not null && !control.AllowExpenseVouchers)
            return (false, $"-1: El periodo contable {voucherDate:yyyy-MM} tiene bloqueadas las pólizas de egresos.");

        return (true, null);
    }

    private async Task<(DirectDepositRequest Entity, DirectDepositCompleteProfile Profile)> UpsertDirectDepositHeaderAndProfileAsync(
        SaveCompleteDirectDepositLegacyRequest request,
        int companyId,
        string user,
        string currency,
        decimal fx,
        DateTime depositDate,
        bool skipPolicy,
        CancellationToken ct)
    {
        DirectDepositRequest? entity = request.Id > 0
            ? await _dbContext.DirectDepositRequests.FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct)
            : null;

        if (entity is null)
        {
            entity = new DirectDepositRequest
            {
                CompanyId = companyId,
                Folio = $"DDC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                RequestDateUtc = DateTime.UtcNow,
                ApplicantUserId = request.RequesterId,
                ApplicantName = string.IsNullOrWhiteSpace(request.RequesterName) ? user : request.RequesterName.Trim(),
                BeneficiaryId = request.BeneficiaryId,
                BeneficiaryCategory = string.IsNullOrWhiteSpace(request.BeneficiaryTable) ? "OPERADOR" : request.BeneficiaryTable.Trim(),
                BeneficiaryName = request.BeneficiaryName.Trim(),
                BeneficiaryAccountNumber = request.BeneficiaryBankAccount.Trim(),
                BeneficiaryBankName = request.BeneficiaryBankName.Trim(),
                BeneficiaryAccountingAccount = request.BeneficiaryAccountingAccount?.Trim() ?? string.Empty,
                BeneficiaryRfc = request.BeneficiaryRfc?.Trim() ?? string.Empty,
                Amount = request.Amount,
                Currency = currency,
                Concept = request.Concept?.Trim() ?? string.Empty,
                ExpenseConceptId = request.ExpenseConceptId,
                DirectPaymentConceptId = request.DirectPaymentConceptId,
                PaymentType = string.IsNullOrWhiteSpace(request.PaymentType) ? "TRANSFERENCIA" : request.PaymentType.Trim(),
                BankAgreementId = request.OperatorAgreementId,
                Status = request.IsBalanceCompensation ? "COMPENSADO" : (request.GeneratePolicy ? "DISPERSADO" : "SOLICITADO"),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            entity.SecurityHash = ComputeSimpleDepositHash(entity);
            _dbContext.DirectDepositRequests.Add(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
        else
        {
            entity.BeneficiaryName = request.BeneficiaryName.Trim();
            entity.Amount = request.Amount;
            entity.Currency = currency;
            entity.Concept = request.Concept?.Trim() ?? string.Empty;
            entity.ExpenseConceptId = request.ExpenseConceptId;
            entity.DirectPaymentConceptId = request.DirectPaymentConceptId;
            entity.BankAgreementId = request.OperatorAgreementId;
            if (request.IsBalanceCompensation) entity.Status = "COMPENSADO";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;
        }

        var profile = await _dbContext.DirectDepositCompleteProfiles
            .FirstOrDefaultAsync(p => p.DirectDepositRequestId == entity.Id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (profile is null)
        {
            profile = new DirectDepositCompleteProfile
            {
                CompanyId = companyId,
                DirectDepositRequestId = entity.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.DirectDepositCompleteProfiles.Add(profile);
        }

        profile.WithdrawalBankAccountId = request.WithdrawalBankAccountId;
        profile.Currency = currency;
        profile.ExchangeRate = fx;
        profile.CheckNumber = request.CheckNumber;
        profile.CheckFormatCode = string.IsNullOrWhiteSpace(request.CheckFormatCode) ? "FORMATO-STD" : request.CheckFormatCode.Trim();
        profile.DepositDateUtc = depositDate;
        profile.ExpenseConceptId = request.ExpenseConceptId;
        profile.OperatorAgreementId = request.OperatorAgreementId;
        profile.DepositReference = request.DepositReference?.Trim();
        profile.IsBalanceCompensation = request.IsBalanceCompensation;
        profile.CompensationAmount = request.IsBalanceCompensation ? (request.CompensationAmount > 0 ? request.CompensationAmount : request.Amount) : 0m;
        profile.CompensationNotes = request.CompensationNotes?.Trim() ?? string.Empty;
        profile.CreateVendorPayableCxp = request.CreateVendorPayableCxp;
        profile.SkipPolicyByBankAccount = skipPolicy;
        profile.AccountingFiscalYear = depositDate.Year;
        profile.AccountingPeriodNumber = depositDate.Month;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        profile.UpdatedBy = user;

        return (entity, profile);
    }

    private async Task GenerateJournalVoucherAndBankMovementAsync(
        DirectDepositRequest entity,
        DirectDepositCompleteProfile profile,
        int companyId,
        string user,
        CancellationToken ct)
    {
        var bankAccountId = profile.WithdrawalBankAccountId ?? 0;
        if (bankAccountId > 0 && profile.LinkedBankMovementId is null)
        {
            var movement = new BankMovement
            {
                CompanyId = companyId,
                BankAccountId = bankAccountId,
                MovementFolio = $"BM-{DateTime.UtcNow:yyyyMMdd}-{entity.Id}",
                MovementType = "EGRESO",
                Category = "PAGOS_DIRECTOS",
                Amount = entity.Amount,
                Currency = profile.Currency,
                ExchangeRate = profile.ExchangeRate,
                MovementDateUtc = profile.DepositDateUtc,
                Status = "REGISTRADO",
                Concept = entity.Concept,
                ReferenceNumber = profile.DepositReference ?? entity.Folio,
                BeneficiaryOrClientName = entity.BeneficiaryName,
                BeneficiaryRfc = entity.BeneficiaryRfc,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.BankMovements.Add(movement);
            await _dbContext.SaveChangesAsync(ct);
            profile.LinkedBankMovementId = movement.Id;
            profile.TreasuryDepositId = movement.Id;
            entity.DispersalDateUtc = profile.DepositDateUtc;
            entity.DispersedByUser = user;
            entity.BankReference = movement.MovementFolio;
            entity.Status = "DISPERSADO";
        }

        if (profile.LinkedJournalVoucherId is null)
        {
            var amountMxn = decimal.Round(entity.Amount * profile.ExchangeRate, 2);
            var maxFolio = await _dbContext.JournalVouchers
                .Where(v => v.CompanyId == companyId && v.FiscalYear == profile.DepositDateUtc.Year && v.PeriodNumber == profile.DepositDateUtc.Month)
                .MaxAsync(v => (int?)v.Folio, ct) ?? 0;

            var voucher = new JournalVoucher
            {
                CompanyId = companyId,
                FiscalYear = profile.DepositDateUtc.Year,
                PeriodNumber = profile.DepositDateUtc.Month,
                VoucherType = "EGRESO",
                Series = "PD",
                Folio = maxFolio + 1,
                Concept = $"PAGO DIRECTO {entity.Folio} - {entity.BeneficiaryName}",
                VoucherDateUtc = profile.DepositDateUtc,
                TotalDebits = amountMxn,
                TotalCredits = amountMxn,
                IsBalanced = true,
                Status = "APLICADA",
                Beneficiary = entity.BeneficiaryName,
                BeneficiaryType = entity.BeneficiaryCategory,
                SourceModule = "PAGOS_DIRECTOS",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            voucher.Items.Add(new JournalVoucherItem
            {
                LineNumber = 1,
                AccountId = entity.ExpenseConceptId ?? 1,
                AccountNumber = string.IsNullOrWhiteSpace(entity.BeneficiaryAccountingAccount) ? "2100-001-0001" : entity.BeneficiaryAccountingAccount,
                AccountName = entity.BeneficiaryName,
                MovementType = "CARGO",
                DebitAmount = amountMxn,
                CreditAmount = 0m,
                Concept = entity.Concept,
                Reference = entity.Folio
            });
            voucher.Items.Add(new JournalVoucherItem
            {
                LineNumber = 2,
                AccountId = bankAccountId > 0 ? bankAccountId : 1,
                AccountNumber = "1120-001-0001",
                AccountName = "Bancos",
                MovementType = "ABONO",
                DebitAmount = 0m,
                CreditAmount = amountMxn,
                Concept = entity.Concept,
                Reference = entity.Folio
            });

            _dbContext.JournalVouchers.Add(voucher);
            await _dbContext.SaveChangesAsync(ct);
            profile.LinkedJournalVoucherId = voucher.Id;
            entity.AccountingPolicyId = voucher.Id;
        }
    }

    private async Task CreateLinkedVendorPayableAsync(
        DirectDepositRequest entity,
        DirectDepositCompleteProfile profile,
        int companyId,
        string user,
        CancellationToken ct)
    {
        var amountMxn = decimal.Round(entity.Amount * profile.ExchangeRate, 2);
        var cxp = new VendorPayableInvoice
        {
            CompanyId = companyId,
            BeneficiaryId = entity.BeneficiaryId,
            VendorRfc = entity.BeneficiaryRfc,
            VendorName = entity.BeneficiaryName,
            InvoiceSeries = "PD",
            InvoiceFolio = entity.Folio,
            IssueDate = profile.DepositDateUtc,
            DueDate = profile.DepositDateUtc,
            ReceptionDate = profile.DepositDateUtc,
            Currency = profile.Currency,
            ExchangeRate = profile.ExchangeRate,
            Subtotal = amountMxn,
            TotalAmount = amountMxn,
            CurrentBalance = 0m,
            PaidAmount = amountMxn,
            Status = "PAID",
            ExpenseConceptId = profile.ExpenseConceptId,
            Notes = $"Generado desde depósito directo {entity.Folio}",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.VendorPayableInvoices.Add(cxp);
        await _dbContext.SaveChangesAsync(ct);
        profile.LinkedVendorPayableId = cxp.Id;
    }

    private async Task<Result<CompleteDirectDepositLegacyDto>> BuildCompleteDtoAsync(
        DirectDepositRequest entity,
        DirectDepositCompleteProfile? profile,
        int companyId,
        CancellationToken ct)
    {
        var evidenceCount = await _dbContext.DirectDepositEvidenceFiles
            .CountAsync(e => e.CompanyId == companyId && e.DirectDepositRequestId == entity.Id && !e.IsDeleted, ct);
        var labelCount = await _dbContext.DirectDepositLabelPrintHistories
            .CountAsync(h => h.CompanyId == companyId && h.DirectDepositRequestId == entity.Id && !h.IsDeleted, ct);

        return Result<CompleteDirectDepositLegacyDto>.Success(new CompleteDirectDepositLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Folio,
            entity.Status,
            entity.Amount,
            profile?.Currency ?? entity.Currency,
            profile?.ExchangeRate ?? 1.0m,
            profile?.WithdrawalBankAccountId,
            profile?.CheckNumber,
            profile?.CheckFormatCode ?? "FORMATO-STD",
            profile?.DepositDateUtc ?? entity.RequestDateUtc,
            profile?.ExpenseConceptId ?? entity.ExpenseConceptId,
            profile?.OperatorAgreementId ?? entity.BankAgreementId,
            profile?.DepositReference ?? entity.BankReference,
            profile?.TreasuryDepositId,
            profile?.LinkedJournalVoucherId ?? entity.AccountingPolicyId,
            profile?.LinkedBankMovementId,
            profile?.LinkedVendorPayableId,
            profile?.IsBalanceCompensation ?? false,
            profile?.CompensationAmount ?? 0m,
            profile?.SkipPolicyByBankAccount ?? false,
            evidenceCount,
            labelCount));
    }
}
