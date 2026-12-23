using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.PettyCash.Dtos;
using Vortex.Application.Features.PettyCash.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashAndExpensesService : IPettyCashAndExpensesService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateOrUpdatePettyCashFundPayload> _fundValidator;
    private readonly IValidator<CreatePettyCashMovementPayload> _movementValidator;
    private readonly IValidator<AddVoucherDetailPayload> _voucherValidator;
    private readonly IValidator<RegisterExtraordinaryExpensePayload> _expenseValidator;
    private readonly IValidator<AuthorizeMovementOrExpensePayload> _authValidator;
    private readonly ILogger<PettyCashAndExpensesService> _logger;

    public PettyCashAndExpensesService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateOrUpdatePettyCashFundPayload> fundValidator,
        IValidator<CreatePettyCashMovementPayload> movementValidator,
        IValidator<AddVoucherDetailPayload> voucherValidator,
        IValidator<RegisterExtraordinaryExpensePayload> expenseValidator,
        IValidator<AuthorizeMovementOrExpensePayload> authValidator,
        ILogger<PettyCashAndExpensesService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _fundValidator = fundValidator;
        _movementValidator = movementValidator;
        _voucherValidator = voucherValidator;
        _expenseValidator = expenseValidator;
        _authValidator = authValidator;
        _logger = logger;
    }

    private int GetCurrentCompanyId() => _tenantContext.CurrentCompanyId <= 0 ? 1 : _tenantContext.CurrentCompanyId;
    private string GetCurrentUser() => string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? "SYSTEM" : _tenantContext.CurrentUser;

    public async Task<Result<PettyCashFundDto>> CreateOrUpdateFundAsync(
        int? id,
        CreateOrUpdatePettyCashFundPayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _fundValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<PettyCashFundDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            OperationalCashFund? fund;
            if (id.HasValue && id.Value > 0)
            {
                fund = await _dbContext.OperationalCashFunds
                    .FirstOrDefaultAsync(f => f.Id == id.Value && f.CompanyId == companyId, cancellationToken);
                if (fund == null)
                    return Result<PettyCashFundDto>.Failure("El fondo de caja chica especificado no existe.");

                fund.FundCode = payload.FundCode.Trim().ToUpperInvariant();
                fund.FundName = payload.FundName.Trim();
                fund.TerminalOrHub = payload.TerminalOrHub.Trim();
                fund.CustodianEmployeeId = payload.CustodianEmployeeId;
                fund.CustodianEmployeeName = payload.CustodianEmployeeName.Trim();
                fund.AssignedAmount = payload.AssignedAmount;
                fund.Currency = payload.Currency.Trim().ToUpperInvariant();
                fund.BankAccountCode = payload.BankAccountCode?.Trim() ?? string.Empty;
                fund.AccountingAccountCode = payload.AccountingAccountCode?.Trim() ?? string.Empty;
                fund.UpdatedAtUtc = DateTime.UtcNow;
                fund.UpdatedBy = user;
            }
            else
            {
                bool exists = await _dbContext.OperationalCashFunds
                    .AnyAsync(f => f.CompanyId == companyId && f.FundCode == payload.FundCode.Trim().ToUpperInvariant(), cancellationToken);
                if (exists)
                    return Result<PettyCashFundDto>.Failure($"Ya existe un fondo de caja chica con código '{payload.FundCode}'.");

                fund = new OperationalCashFund
                {
                    CompanyId = companyId,
                    FundCode = payload.FundCode.Trim().ToUpperInvariant(),
                    FundName = payload.FundName.Trim(),
                    TerminalOrHub = payload.TerminalOrHub.Trim(),
                    CustodianEmployeeId = payload.CustodianEmployeeId,
                    CustodianEmployeeName = payload.CustodianEmployeeName.Trim(),
                    AssignedAmount = payload.AssignedAmount,
                    CurrentBalance = payload.AssignedAmount,
                    Currency = payload.Currency.Trim().ToUpperInvariant(),
                    BankAccountCode = payload.BankAccountCode?.Trim() ?? string.Empty,
                    AccountingAccountCode = payload.AccountingAccountCode?.Trim() ?? string.Empty,
                    Status = OperationalCashFundStatus.ACTIVO,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _dbContext.OperationalCashFunds.Add(fund);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new PettyCashFundDto(
                fund.Id,
                fund.CompanyId,
                fund.FundCode,
                fund.FundName,
                fund.TerminalOrHub,
                fund.CustodianEmployeeId,
                fund.CustodianEmployeeName,
                fund.AssignedAmount,
                fund.CurrentBalance,
                fund.Currency,
                fund.BankAccountCode,
                fund.AccountingAccountCode,
                fund.Status.ToString(),
                fund.IsActive,
                fund.CreatedAtUtc
            );

            return Result<PettyCashFundDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error guardando fondo de caja chica {FundCode}", payload.FundCode);
            return Result<PettyCashFundDto>.Failure($"Error al guardar el fondo de caja chica: {ex.Message}");
        }
    }

    public async Task<List<PettyCashFundDto>> GetFundsAsync(CancellationToken cancellationToken = default)
    {
        int companyId = GetCurrentCompanyId();
        return await _dbContext.OperationalCashFunds
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && !f.IsDeleted)
            .OrderBy(f => f.FundName)
            .Select(f => new PettyCashFundDto(
                f.Id,
                f.CompanyId,
                f.FundCode,
                f.FundName,
                f.TerminalOrHub,
                f.CustodianEmployeeId,
                f.CustodianEmployeeName,
                f.AssignedAmount,
                f.CurrentBalance,
                f.Currency,
                f.BankAccountCode,
                f.AccountingAccountCode,
                f.Status.ToString(),
                f.IsActive,
                f.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<PettyCashFundDetailDto>> GetFundDetailAsync(int fundId, CancellationToken cancellationToken = default)
    {
        int companyId = GetCurrentCompanyId();
        var fund = await _dbContext.OperationalCashFunds
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == fundId && f.CompanyId == companyId && !f.IsDeleted, cancellationToken);

        if (fund == null)
            return Result<PettyCashFundDetailDto>.Failure("El fondo de caja chica especificado no existe.");

        var policy = _policyProvider.GetPolicy<IPettyCashAndExpensesPolicy>(companyId);

        var recentMovements = await _dbContext.OperationalCashMovements
            .AsNoTracking()
            .Where(m => m.FundId == fundId && m.CompanyId == companyId && !m.IsDeleted)
            .OrderByDescending(m => m.MovementDate)
            .Take(10)
            .Select(m => new PettyCashMovementDto(
                m.Id,
                m.CompanyId,
                m.FundId,
                fund.FundName,
                m.MovementFolio,
                m.MovementType.ToString(),
                m.MovementDate,
                m.RequestingEmployeeId,
                m.RequestingEmployeeName,
                m.SubtotalAmount,
                m.TaxesAmount,
                m.TotalAmount,
                m.BeneficiaryOrPayee,
                m.ConceptReason,
                m.ReferenceFolio,
                m.ApprovalStatus.ToString(),
                m.ApprovedBy,
                m.ApprovedAtUtc,
                m.Notes,
                m.VoucherDetails.Count,
                m.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        bool needsReplenishment = policy.RequiresFundReplenishment(fund.CurrentBalance, fund.AssignedAmount);
        decimal maxCashLimit = policy.GetMaxCashVoucherLimitMxn();

        var fundDto = new PettyCashFundDto(
            fund.Id,
            fund.CompanyId,
            fund.FundCode,
            fund.FundName,
            fund.TerminalOrHub,
            fund.CustodianEmployeeId,
            fund.CustodianEmployeeName,
            fund.AssignedAmount,
            fund.CurrentBalance,
            fund.Currency,
            fund.BankAccountCode,
            fund.AccountingAccountCode,
            fund.Status.ToString(),
            fund.IsActive,
            fund.CreatedAtUtc
        );

        return Result<PettyCashFundDetailDto>.Success(new PettyCashFundDetailDto(
            fundDto,
            recentMovements,
            needsReplenishment,
            maxCashLimit
        ));
    }
}
