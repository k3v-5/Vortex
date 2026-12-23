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
    public async Task<Result<ExpenseToVerifyVoucherDto>> CreateVoucherAsync(
        CreateExpenseToVerifyVoucherRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createVoucherValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ExpenseToVerifyVoucherDto>.Failure(
                "VALIDATION_ERROR",
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }


        var count = await _dbContext.ExpenseToVerifyVouchers
            .IgnoreQueryFilters()
            .CountAsync(v => v.CompanyId == request.CompanyId, cancellationToken);

        var policy = _policyProvider.GetPolicy<IOperationalExpenseVerificationPolicy>(request.CompanyId);
        var prefix = policy.PolicyCode.Contains("SPEC") ? "SPEC" : "STD";
        var voucher = new ExpenseToVerifyVoucher
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            VoucherFolio = $"GC-{prefix}-2026-{(count + 101):D4}",
            EmployeeId = request.EmployeeId == Guid.Empty ? Guid.NewGuid() : request.EmployeeId,
            EmployeeCode = request.EmployeeCode.Trim(),
            EmployeeName = request.EmployeeName.Trim(),
            DriverClassificationB1 = string.IsNullOrWhiteSpace(request.DriverClassificationB1) ? "NACIONAL_TRACTO" : request.DriverClassificationB1.Trim(),
            AssignmentOrderFolio = request.AssignmentOrderFolio,
            UnitEcoNumber = request.UnitEcoNumber,
            SettlementReceiptFolio = request.SettlementReceiptFolio,
            DepositReferenceFolio = request.DepositReferenceFolio.Trim(),
            DisbursementDateUtc = DateTime.UtcNow,
            ExpenseCategory = request.ExpenseCategory.Trim().ToUpperInvariant(),
            IsHighwayExpenseB1 = request.IsHighwayExpenseB1,
            IsYardExpense = request.IsYardExpense,
            IsTransferB1 = request.IsTransferB1,
            CurrencyCodeB1 = request.CurrencyCodeB1.Trim().ToUpperInvariant(),
            PaymentMethodB1 = request.PaymentMethodB1.Trim(),
            AdvancedAmount = decimal.Round(request.AdvancedAmount, 2),
            VerifiedAmount = 0m,
            PendingBalanceAmount = decimal.Round(request.AdvancedAmount, 2),
            RequiresFiscalCfdi = request.RequiresFiscalCfdi,
            EfsInvoiceNumber = request.EfsInvoiceNumber,
            ConvertedToAgreement = false,
            AgreementPromissoryNotesB1 = 0,
            Status = "PENDIENTE_COMPROBAR",
            Observations = request.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "OPERACIONES"
        };

        await _dbContext.ExpenseToVerifyVouchers.AddAsync(voucher, cancellationToken);
        await _dbContext.ExpenseVerificationAuditLogs.AddAsync(new ExpenseVerificationAuditLog
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            EntityName = nameof(ExpenseToVerifyVoucher),
            EntityId = voucher.Id,
            ActionType = "CREATE_VOUCHER",
            PerformedBy = "OPERACIONES",
            PerformedAtUtc = DateTime.UtcNow,
            Details = $"Vale {voucher.VoucherFolio} creado para {voucher.EmployeeName} por ${voucher.AdvancedAmount:N2} {voucher.CurrencyCodeB1}"
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ExpenseToVerifyVoucherDto>.Success(MapVoucher(voucher));
    }

    public async Task<Result<IReadOnlyList<ExpenseToVerifyVoucherDto>>> BatchGenerateVouchersAsync(
        BatchGenerateExpenseVouchersRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.Items == null || request.Items.Count == 0)
        {
            return Result<IReadOnlyList<ExpenseToVerifyVoucherDto>>.Failure(
                "BATCH_EMPTY",
                "La carga masiva de gastos por comprobar debe incluir al menos una partida válida.");
        }


        var createdList = new List<ExpenseToVerifyVoucherDto>();
        foreach (var item in request.Items)
        {
            var res = await CreateVoucherAsync(item with { CompanyId = request.CompanyId }, cancellationToken);
            if (res.IsFailure)
                return Result<IReadOnlyList<ExpenseToVerifyVoucherDto>>.Failure(res.Error!, res.ErrorCode!);

            createdList.Add(res.Value!);
        }

        return Result<IReadOnlyList<ExpenseToVerifyVoucherDto>>.Success(createdList);
    }


    public async Task<Result<VerifiedExpenseReceiptDto>> CreateVerifiedReceiptAsync(
        RegisterVerifiedExpenseReceiptRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _registerReceiptValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<VerifiedExpenseReceiptDto>.Failure(
                "VALIDATION_ERROR",
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }


        var voucher = await _dbContext.ExpenseToVerifyVouchers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.Id == request.ExpenseToVerifyVoucherId && v.CompanyId == request.CompanyId && !v.IsDeleted, cancellationToken);

        if (voucher is null)
            return Result<VerifiedExpenseReceiptDto>.Failure("VOUCHER_NOT_FOUND", "No se encontró el vale de gasto por comprobar especificado.");

        var vatAmount = request.IsTaxExempt
            ? 0m
            : decimal.Round(request.SubtotalAmount * (request.VatRatePercent / 100m), 2);

        var netVerified = decimal.Round(
            request.SubtotalAmount + vatAmount - request.RetainedVatAmount + request.IepsOrOtherTaxAmount,
            2);

        var policy = _policyProvider.GetPolicy<IOperationalExpenseVerificationPolicy>(request.CompanyId);
        var policyResult = policy.ValidateExpenseReceiptVerification(
            request.DocumentType.Trim().ToUpperInvariant(),
            netVerified,
            request.IsFiscalDeductible,
            request.CfdiUuid,
            request.AuthorizationTokenHmac);

        if (policyResult.IsFailure)
            return Result<VerifiedExpenseReceiptDto>.Failure(policyResult.Error!, policyResult.ErrorCode!);

        var activeRules = await _dbContext.CfdiAutoKeywordRules
            .IgnoreQueryFilters()
            .Where(k => k.CompanyId == request.CompanyId && !k.IsDeleted && k.IsActive)
            .ToListAsync(cancellationToken);

        CfdiAutoKeywordRule? matchedRule = null;
        var textToInspect = $"{request.ConceptDescription} {request.VendorName} {request.Observations}".ToUpperInvariant();
        foreach (var rule in activeRules)
        {
            var tokens = rule.KeywordPattern
                .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (tokens.Any(t => textToInspect.Contains(t.ToUpperInvariant())))
            {
                matchedRule = rule;
                rule.MatchedReceiptsCount += 1;
                break;
            }
        }

        var count = await _dbContext.VerifiedExpenseReceipts
            .IgnoreQueryFilters()
            .CountAsync(r => r.CompanyId == request.CompanyId, cancellationToken);

        var prefix = policy.PolicyCode.Contains("SPEC") ? "SPEC" : "STD";
        var autoApproved = matchedRule is not null &&
                           netVerified <= matchedRule.MaxAutoApproveAmountMxn &&
                           (!matchedRule.RequiresXmlUuidMatch || !string.IsNullOrWhiteSpace(request.CfdiUuid));

        var receipt = new VerifiedExpenseReceipt
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            ReceiptFolio = $"COMP-{prefix}-2026-{(count + 501):D4}",
            ExpenseToVerifyVoucherId = voucher.Id,
            VoucherFolio = voucher.VoucherFolio,
            EmployeeId = voucher.EmployeeId,
            EmployeeName = voucher.EmployeeName,
            AssignmentOrderFolio = voucher.AssignmentOrderFolio,
            UnitEcoNumber = voucher.UnitEcoNumber,
            VendorRfc = request.VendorRfc.Trim().ToUpperInvariant(),
            VendorName = request.VendorName.Trim(),
            DocumentType = request.DocumentType.Trim().ToUpperInvariant(),
            DocumentFolio = request.DocumentFolio.Trim(),
            CfdiUuid = string.IsNullOrWhiteSpace(request.CfdiUuid) ? null : request.CfdiUuid.Trim().ToUpperInvariant(),
            ExpenseDateUtc = DateTime.UtcNow,
            SubtotalAmount = decimal.Round(request.SubtotalAmount, 2),
            VatRatePercent = request.VatRatePercent,
            VatAmount = vatAmount,
            RetainedVatAmount = decimal.Round(request.RetainedVatAmount, 2),
            IepsOrOtherTaxAmount = decimal.Round(request.IepsOrOtherTaxAmount, 2),
            NetVerifiedAmount = netVerified,
            IsTaxExempt = request.IsTaxExempt,
            IsFiscalDeductible = request.IsFiscalDeductible,
            CurrencyCodeB1 = request.CurrencyCodeB1.Trim().ToUpperInvariant(),
            GeneratedByAutoKeyword = matchedRule is not null,
            MatchedKeywordRuleId = matchedRule?.Id,
            MatchedKeywordCategory = matchedRule?.ExpenseTypeClassification,
            TollBoothTicketNumber = request.TollBoothTicketNumber,
            SubmittedFromMobileApp = request.SubmittedFromMobileApp,
            AuthorizedByUser = autoApproved ? "MOTOR_PALABRAS_CLAVE_CFDI" : null,
            AuthorizedAtUtc = autoApproved ? DateTime.UtcNow : null,
            AuthorizationTokenHmac = request.AuthorizationTokenHmac,
            Status = autoApproved
                ? "AUTORIZADO_CONTABLE"
                : matchedRule is not null
                    ? "CLASIFICADO_AUTO"
                    : "CAPTURADO",
            Observations = request.Observations ?? request.ConceptDescription,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "OPERACIONES"
        };

        voucher.VerifiedAmount = decimal.Round(voucher.VerifiedAmount + netVerified, 2);
        voucher.PendingBalanceAmount = Math.Max(0m, decimal.Round(voucher.AdvancedAmount - voucher.VerifiedAmount, 2));
        voucher.Status = voucher.PendingBalanceAmount == 0m
            ? "COMPROBADO_TOTAL"
            : "COMPROBACION_PARCIAL";

        await _dbContext.VerifiedExpenseReceipts.AddAsync(receipt, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<VerifiedExpenseReceiptDto>.Success(MapReceipt(receipt));
    }

    public async Task<Result<VerifiedExpenseReceiptDto>> AuthorizeVerifiedReceiptAsync(
        Guid receiptId,
        AuthorizeVerifiedExpenseReceiptRequest request,
        CancellationToken cancellationToken = default)
    {
        var receipt = await _dbContext.VerifiedExpenseReceipts
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == receiptId && r.CompanyId == request.CompanyId && !r.IsDeleted, cancellationToken);

        if (receipt is null)
            return Result<VerifiedExpenseReceiptDto>.Failure("RECEIPT_NOT_FOUND", "No se encontró el comprobante de gasto.");

        var policy = _policyProvider.GetPolicy<IOperationalExpenseVerificationPolicy>(request.CompanyId);
        if (request.Approved &&
            receipt.NetVerifiedAmount >= policy.AmountThresholdRequiringSoxHmacMxn &&
            string.IsNullOrWhiteSpace(request.AuthorizationTokenHmac) &&
            string.IsNullOrWhiteSpace(receipt.AuthorizationTokenHmac))
        {
            return Result<VerifiedExpenseReceiptDto>.Failure(
                "AUTHORIZATION_HMAC_REQUIRED",
                $"La política activa ({policy.PolicyCode}) exige token criptográfico HMAC para autorizar comprobantes de ${receipt.NetVerifiedAmount:N2} MXN.");
        }

        receipt.Status = request.Approved ? "AUTORIZADO_CONTABLE" : "RECHAZADO_FISCAL";
        receipt.AuthorizedByUser = request.AuthorizedByUser.Trim();
        receipt.AuthorizedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.AuthorizationTokenHmac))
            receipt.AuthorizationTokenHmac = request.AuthorizationTokenHmac.Trim();
        if (!string.IsNullOrWhiteSpace(request.Comments))
            receipt.Observations = request.Comments.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<VerifiedExpenseReceiptDto>.Success(MapReceipt(receipt));
    }

}
