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

public partial class OperationalExpenseVerificationService : IOperationalExpenseVerificationService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateExpenseToVerifyVoucherRequest> _createVoucherValidator;
    private readonly IValidator<RegisterVerifiedExpenseReceiptRequest> _registerReceiptValidator;
    private readonly IValidator<UpsertCfdiAutoKeywordRuleRequest> _upsertKeywordValidator;
    private readonly IValidator<CreateYardMovementExpenseTypeRequest> _createYardTypeValidator;
    private readonly IValidator<ConvertPendingBalanceToAgreementRequest> _convertAgreementValidator;

    public OperationalExpenseVerificationService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateExpenseToVerifyVoucherRequest> createVoucherValidator,
        IValidator<RegisterVerifiedExpenseReceiptRequest> registerReceiptValidator,
        IValidator<UpsertCfdiAutoKeywordRuleRequest> upsertKeywordValidator,
        IValidator<CreateYardMovementExpenseTypeRequest> createYardTypeValidator,
        IValidator<ConvertPendingBalanceToAgreementRequest> convertAgreementValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _createVoucherValidator = createVoucherValidator;
        _registerReceiptValidator = registerReceiptValidator;
        _upsertKeywordValidator = upsertKeywordValidator;
        _createYardTypeValidator = createYardTypeValidator;
        _convertAgreementValidator = convertAgreementValidator;
    }


    public async Task<Result<OperationalExpenseVerificationSummaryDto>> GetSummaryAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<OperationalExpenseVerificationSummaryDto>.Failure("INVALID_COMPANY", "El identificador de empresa debe ser mayor a cero.");


        var policy = _policyProvider.GetPolicy<IOperationalExpenseVerificationPolicy>(companyId);

        var vouchers = await _dbContext.ExpenseToVerifyVouchers
            .IgnoreQueryFilters()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted)
            .ToListAsync(cancellationToken);

        var receipts = await _dbContext.VerifiedExpenseReceipts
            .IgnoreQueryFilters()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .ToListAsync(cancellationToken);

        var keywordsCount = await _dbContext.CfdiAutoKeywordRules
            .IgnoreQueryFilters()
            .CountAsync(k => k.CompanyId == companyId && !k.IsDeleted && k.IsActive, cancellationToken);

        var yardTypesCount = await _dbContext.YardMovementExpenseTypes
            .IgnoreQueryFilters()
            .CountAsync(y => y.CompanyId == companyId && !y.IsDeleted && y.Status == "ACTIVO", cancellationToken);

        var agreements = await _dbContext.EmployeeExpenseBalanceAgreements
            .IgnoreQueryFilters()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.Status == "VIGENTE")
            .ToListAsync(cancellationToken);

        var summary = new OperationalExpenseVerificationSummaryDto(
            CompanyId: companyId,
            ActivePolicyCode: policy.PolicyCode,
            ActivePolicyName: policy.PolicyName,
            MaxDaysToVerifyExpense: policy.MaxDaysToVerifyExpense,
            MaxNonDeductibleCashAllowanceMxn: policy.MaxNonDeductibleCashAllowanceMxn,
            AmountThresholdRequiringSoxHmacMxn: policy.AmountThresholdRequiringSoxHmacMxn,
            TotalVouchersCount: vouchers.Count,
            PendingVerificationCount: vouchers.Count(v => v.PendingBalanceAmount > 0m && v.Status != "EN_CONVENIO_DESCUENTO"),
            TotalAdvancedAmountMxn: vouchers.Sum(v => v.AdvancedAmount),
            TotalVerifiedAmountMxn: vouchers.Sum(v => v.VerifiedAmount),
            TotalPendingBalanceMxn: vouchers.Sum(v => v.PendingBalanceAmount),
            TotalReceiptsCount: receipts.Count,
            AutoClassifiedByKeywordCount: receipts.Count(r => r.GeneratedByAutoKeyword),
            ActiveKeywordsCount: keywordsCount,
            YardExpenseTypesCount: yardTypesCount,
            ActiveBalanceAgreementsCount: agreements.Count,
            TotalAgreedBalanceMxn: agreements.Sum(a => a.RemainingBalanceAmount));

        return Result<OperationalExpenseVerificationSummaryDto>.Success(summary);
    }


    public async Task<Result<IReadOnlyList<ExpenseToVerifyVoucherDto>>> GetVouchersAsync(
        int companyId,
        string? categoryFilter = null,
        string? statusFilter = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ExpenseToVerifyVoucherDto>>.Failure("INVALID_COMPANY", "Empresa inválida.");


        var query = _dbContext.ExpenseToVerifyVouchers
            .IgnoreQueryFilters()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(categoryFilter))
            query = query.Where(v => v.ExpenseCategory == categoryFilter);

        if (!string.IsNullOrWhiteSpace(statusFilter))
            query = query.Where(v => v.Status == statusFilter);

        var items = await query
            .OrderByDescending(v => v.DisbursementDateUtc)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ExpenseToVerifyVoucherDto>>.Success(items.Select(MapVoucher).ToList());
    }


    public async Task<Result<IReadOnlyList<VerifiedExpenseReceiptDto>>> GetVerifiedReceiptsAsync(
        int companyId,
        Guid? voucherId = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<VerifiedExpenseReceiptDto>>.Failure("INVALID_COMPANY", "Empresa inválida.");


        var query = _dbContext.VerifiedExpenseReceipts
            .IgnoreQueryFilters()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (voucherId.HasValue && voucherId.Value != Guid.Empty)
            query = query.Where(r => r.ExpenseToVerifyVoucherId == voucherId.Value);

        var items = await query
            .OrderByDescending(r => r.ExpenseDateUtc)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<VerifiedExpenseReceiptDto>>.Success(items.Select(MapReceipt).ToList());
    }


    public async Task<Result<IReadOnlyList<CfdiAutoKeywordRuleDto>>> GetKeywordRulesAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CfdiAutoKeywordRuleDto>>.Failure("INVALID_COMPANY", "Empresa inválida.");


        var rules = await _dbContext.CfdiAutoKeywordRules
            .IgnoreQueryFilters()
            .Where(k => k.CompanyId == companyId && !k.IsDeleted)
            .OrderBy(k => k.RuleCode)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CfdiAutoKeywordRuleDto>>.Success(rules.Select(MapKeywordRule).ToList());
    }


    public async Task<Result<IReadOnlyList<YardMovementExpenseTypeDto>>> GetYardExpenseTypesAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<YardMovementExpenseTypeDto>>.Failure("INVALID_COMPANY", "Empresa inválida.");


        var items = await _dbContext.YardMovementExpenseTypes
            .IgnoreQueryFilters()
            .Where(y => y.CompanyId == companyId && !y.IsDeleted)
            .OrderBy(y => y.YardExpenseCode)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<YardMovementExpenseTypeDto>>.Success(items.Select(MapYardType).ToList());
    }


    public async Task<Result<IReadOnlyList<EmployeeExpenseBalanceAgreementDto>>> GetBalanceAgreementsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<EmployeeExpenseBalanceAgreementDto>>.Failure("INVALID_COMPANY", "Empresa inválida.");


        var items = await _dbContext.EmployeeExpenseBalanceAgreements
            .IgnoreQueryFilters()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .OrderByDescending(a => a.StartDateUtc)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EmployeeExpenseBalanceAgreementDto>>.Success(items.Select(MapAgreement).ToList());
    }


    private static ExpenseToVerifyVoucherDto MapVoucher(ExpenseToVerifyVoucher v) => new(
        v.Id,
        v.CompanyId,
        v.VoucherFolio,
        v.EmployeeId,
        v.EmployeeCode,
        v.EmployeeName,
        v.DriverClassificationB1,
        v.AssignmentOrderId,
        v.AssignmentOrderFolio,
        v.UnitId,
        v.UnitEcoNumber,
        v.SettlementReceiptFolio,
        v.DepositReferenceFolio,
        v.DisbursementDateUtc,
        v.ExpenseCategory,
        v.IsHighwayExpenseB1,
        v.IsYardExpense,
        v.IsTransferB1,
        v.CurrencyCodeB1,
        v.PaymentMethodB1,
        v.AdvancedAmount,
        v.VerifiedAmount,
        v.PendingBalanceAmount,
        v.RequiresFiscalCfdi,
        v.EfsInvoiceNumber,
        v.ConvertedToAgreement,
        v.AgreementFrequencyB1,
        v.AgreementPromissoryNotesB1,
        v.Status,
        v.Observations);

    private static VerifiedExpenseReceiptDto MapReceipt(VerifiedExpenseReceipt r) => new(
        r.Id,
        r.CompanyId,
        r.ReceiptFolio,
        r.ExpenseToVerifyVoucherId,
        r.VoucherFolio,
        r.EmployeeId,
        r.EmployeeName,
        r.AssignmentOrderFolio,
        r.UnitEcoNumber,
        r.VendorRfc,
        r.VendorName,
        r.DocumentType,
        r.DocumentFolio,
        r.CfdiUuid,
        r.ExpenseDateUtc,
        r.SubtotalAmount,
        r.VatRatePercent,
        r.VatAmount,
        r.RetainedVatAmount,
        r.IepsOrOtherTaxAmount,
        r.NetVerifiedAmount,
        r.IsTaxExempt,
        r.IsFiscalDeductible,
        r.CurrencyCodeB1,
        r.GeneratedByAutoKeyword,
        r.MatchedKeywordRuleId,
        r.MatchedKeywordCategory,
        r.TollBoothTicketNumber,
        r.SubmittedFromMobileApp,
        r.AuthorizedByUser,
        r.AuthorizedAtUtc,
        r.AuthorizationTokenHmac,
        r.Status,
        r.Observations);

    private static CfdiAutoKeywordRuleDto MapKeywordRule(CfdiAutoKeywordRule k) => new(
        k.Id,
        k.CompanyId,
        k.RuleCode,
        k.KeywordPattern,
        k.ExpenseTypeClassification,
        k.LedgerAccountCode,
        k.LedgerAccountName,
        k.DefaultVatRatePercent,
        k.MaxAutoApproveAmountMxn,
        k.RequiresXmlUuidMatch,
        k.MatchedReceiptsCount,
        k.IsActive,
        k.SystemComments);

    private static YardMovementExpenseTypeDto MapYardType(YardMovementExpenseType y) => new(
        y.Id,
        y.CompanyId,
        y.YardExpenseCode,
        y.ExpenseName,
        y.YardLocationName,
        y.DefaultTariffAmount,
        y.IsIncomeRecovery,
        y.IsChargedToDriverAccount,
        y.LedgerAccountCode,
        y.AccountTypeClassification,
        y.Status,
        y.SystemComments);

    private static EmployeeExpenseBalanceAgreementDto MapAgreement(EmployeeExpenseBalanceAgreement a) => new(
        a.Id,
        a.CompanyId,
        a.AgreementFolio,
        a.ExpenseToVerifyVoucherId,
        a.VoucherFolio,
        a.EmployeeId,
        a.EmployeeCode,
        a.EmployeeName,
        a.OriginalUnverifiedBalance,
        a.AgreedPrincipalAmount,
        a.VatAmount,
        a.TotalAgreementAmount,
        a.RemainingBalanceAmount,
        a.DeductionFrequency,
        a.TotalInstallmentsCount,
        a.PaidInstallmentsCount,
        a.InstallmentAmount,
        a.StartDateUtc,
        a.ChargeToDriverFlag,
        a.AuthorizedByUser,
        a.AuthorizationTokenHmac,
        a.Status,
        a.Comments);
}
