using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class BankingTreasuryService : IBankingTreasuryService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateBankInternalTransferRequest> _transferValidator;
    private readonly IValidator<ImportBankStatementRequest> _importValidator;
    private readonly IValidator<RegisterBankBeneficiaryAccountRequest> _beneficiaryValidator;
    private readonly IValidator<GenerateDisbursementLayoutRequest> _layoutValidator;
    private readonly IValidator<CloseBankConciliationRequest> _conciliationValidator;
    private readonly IBankingIntegrationClient? _bankingClient;

    public BankingTreasuryService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ITenantContext tenantContext,
        IValidator<CreateBankInternalTransferRequest> transferValidator,
        IValidator<ImportBankStatementRequest> importValidator,
        IValidator<RegisterBankBeneficiaryAccountRequest> beneficiaryValidator,
        IValidator<GenerateDisbursementLayoutRequest> layoutValidator,
        IValidator<CloseBankConciliationRequest> conciliationValidator,
        IBankingIntegrationClient? bankingClient = null)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _tenantContext = tenantContext;
        _transferValidator = transferValidator;
        _importValidator = importValidator;
        _beneficiaryValidator = beneficiaryValidator;
        _layoutValidator = layoutValidator;
        _conciliationValidator = conciliationValidator;
        _bankingClient = bankingClient;
    }

    public async Task<Result<BankingTreasuryDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        var accounts = await _dbContext.BankAccounts
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var movements = await _dbContext.BankMovements
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var transfers = await _dbContext.BankInternalTransfers
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var batches = await _dbContext.BankElectronicStatementBatches
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var beneficiaries = await _dbContext.BankBeneficiaryAccounts
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var layouts = await _dbContext.BankDisbursementLayouts
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var totalBookBalance = accounts.Where(a => a.IsActive).Sum(a => a.CurrentBalance);
        var totalStatementBalance = batches.Count > 0 ? batches.Sum(b => b.StatementClosingBalance) : totalBookBalance;

        var pendingMovements = movements.Where(m => m.Status != "CONCILIADO" && m.Status != "CANCELADO").ToList();
        var pendingMovementsCount = pendingMovements.Count;
        var pendingMovementsAmount = pendingMovements.Sum(m => m.Amount);

        var pendingTransfersCount = transfers.Count(t => t.Status == "PENDIENTE_AUTORIZACION" || t.Status == "BORRADOR");
        var activeBeneficiariesCount = beneficiaries.Count(b => b.IsActive);
        var generatedLayoutsCount = layouts.Count;

        var conciliations = await _dbContext.BankConciliationAuditRecords
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var unbalancedCount = conciliations.Count(c => !c.IsBalancedSquare);

        var summary = new BankingTreasuryDashboardSummaryDto(
            TotalActiveBankAccounts: accounts.Count(a => a.IsActive),
            TotalBookBalanceMxn: totalBookBalance,
            TotalStatementBalanceMxn: totalStatementBalance,
            PendingMovementsToReconcileCount: pendingMovementsCount,
            PendingMovementsAmount: pendingMovementsAmount,
            PendingTransfersCount: pendingTransfersCount,
            UnbalancedConciliationsCount: unbalancedCount,
            ActiveBeneficiaryAccountsCount: activeBeneficiariesCount,
            GeneratedLayoutsCount: generatedLayoutsCount);

        return Result<BankingTreasuryDashboardSummaryDto>.Success(summary);
    }

    public async Task<Result<List<CompanyBankAccountDto>>> GetCompanyBankAccountsAsync(int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? _tenantContext.CurrentCompanyId;
        var query = _dbContext.BankAccounts
            .Include(a => a.Accounting)
            .AsNoTracking();

        if (targetCompanyId > 0)
        {
            query = query.Where(a => a.CompanyId == targetCompanyId);
        }

        var list = await query
            .OrderBy(a => a.BankName)
            .ThenBy(a => a.AccountNumber)
            .Select(a => new CompanyBankAccountDto(
                a.Id,
                a.CompanyId,
                a.BankName,
                a.AccountNumber,
                a.Clabe,
                a.Currency,
                a.Alias,
                a.AccountType,
                a.CurrentBalance,
                a.Accounting != null ? a.Accounting.AccountingAccountCode : "1120-001-0001",
                a.IsActive))
            .ToListAsync(cancellationToken);

        return Result<List<CompanyBankAccountDto>>.Success(list);
    }
}
