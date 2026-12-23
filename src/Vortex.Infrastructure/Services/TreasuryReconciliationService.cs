using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryReconciliationService : ITreasuryReconciliationService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<TreasuryReconciliationService> _logger;

    public TreasuryReconciliationService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<TreasuryReconciliationService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<List<CorporateBankAccountDto>>> GetBankAccountsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var accounts = await _dbContext.CorporateBankAccounts
                .Where(a => a.CompanyId == companyId && !a.IsDeleted)
                .OrderBy(a => a.BankName)
                .ThenBy(a => a.AccountNumber)
                .Select(a => MapToAccountDto(a))
                .ToListAsync(ct);

            return Result<List<CorporateBankAccountDto>>.Success(accounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cuentas bancarias corporativas para empresa {CompanyId}", companyId);
            return Result<List<CorporateBankAccountDto>>.Failure("No fue posible consultar las cuentas bancarias corporativas.");
        }
    }

    public async Task<Result<CorporateBankAccountDto>> CreateBankAccountAsync(int companyId, CreateCorporateBankAccountRequest request, CancellationToken ct = default)
    {
        try
        {
            var exists = await _dbContext.CorporateBankAccounts
                .AnyAsync(a => a.CompanyId == companyId && a.AccountNumber == request.AccountNumber && !a.IsDeleted, ct);

            if (exists)
            {
                return Result<CorporateBankAccountDto>.Failure($"Ya existe una cuenta bancaria registrada con el número {request.AccountNumber}.");
            }

            var account = new CorporateBankAccount
            {
                CompanyId = companyId,
                AccountNumber = request.AccountNumber.Trim(),
                ClabeNumber = request.ClabeNumber.Trim(),
                BankKey = request.BankKey.Trim(),
                BankName = request.BankName.Trim(),
                BranchName = request.BranchName?.Trim() ?? string.Empty,
                Currency = request.Currency.ToUpperInvariant(),
                AccountType = request.AccountType,
                InitialBalance = request.InitialBalance,
                CurrentBalance = request.InitialBalance,
                AccountingLedgerCode = request.AccountingLedgerCode?.Trim() ?? string.Empty,
                SatBankCode = request.SatBankCode?.Trim() ?? string.Empty,
                RequiresDualAuthorization = request.RequiresDualAuthorization,
                IsActive = true
            };

            _dbContext.CorporateBankAccounts.Add(account);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CorporateBankAccountDto>.Success(MapToAccountDto(account));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear cuenta bancaria corporativa para empresa {CompanyId}", companyId);
            return Result<CorporateBankAccountDto>.Failure("Ocurrió un error al registrar la cuenta bancaria.");
        }
    }

    public async Task<Result<CorporateBankAccountDto>> UpdateBankAccountAsync(int companyId, UpdateCorporateBankAccountRequest request, CancellationToken ct = default)
    {
        try
        {
            var account = await _dbContext.CorporateBankAccounts
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (account == null)
            {
                return Result<CorporateBankAccountDto>.Failure($"La cuenta bancaria con ID {request.Id} no existe.");
            }

            account.BranchName = request.BranchName?.Trim() ?? string.Empty;
            account.AccountingLedgerCode = request.AccountingLedgerCode?.Trim() ?? string.Empty;
            account.RequiresDualAuthorization = request.RequiresDualAuthorization;
            account.IsActive = request.IsActive;

            await _dbContext.SaveChangesAsync(ct);
            return Result<CorporateBankAccountDto>.Success(MapToAccountDto(account));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar cuenta bancaria {AccountId} para empresa {CompanyId}", request.Id, companyId);
            return Result<CorporateBankAccountDto>.Failure("Ocurrió un error al actualizar la cuenta bancaria.");
        }
    }

    public async Task<Result<TreasurySummaryKpiDto>> GetTreasurySummaryKpisAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var accountsCount = await _dbContext.CorporateBankAccounts
                .CountAsync(a => a.CompanyId == companyId && a.IsActive && !a.IsDeleted, ct);

            var totalBalance = await _dbContext.CorporateBankAccounts
                .Where(a => a.CompanyId == companyId && a.IsActive && !a.IsDeleted)
                .SumAsync(a => a.CurrentBalance, ct);

            var pendingReconciliations = await _dbContext.ManualBankReconciliationBatches
                .CountAsync(b => b.CompanyId == companyId && !b.IsApproved && !b.IsDeleted, ct);

            var currentYear = DateTime.UtcNow.Year;
            var currentMonth = DateTime.UtcNow.Month;
            var startOfMonth = new DateTime(currentYear, currentMonth, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddTicks(-1);

            var movements = await _dbContext.BankMovementTransactions
                .Where(m => m.CompanyId == companyId && !m.IsDeleted && m.ValueDate >= startOfMonth && m.ValueDate <= endOfMonth)
                .ToListAsync(ct);

            var income = movements
                .Where(m => m.MovementType == BankMovementType.DepositoCliente || m.MovementType == BankMovementType.InteresGanado)
                .Sum(m => m.Amount);

            var expense = movements
                .Where(m => m.MovementType != BankMovementType.DepositoCliente && m.MovementType != BankMovementType.InteresGanado)
                .Sum(m => m.Amount);

            var activeDisabilities = await _dbContext.WorkerMedicalDisabilities
                .CountAsync(d => d.CompanyId == companyId && !d.IsDeleted && d.EndDate >= DateTime.UtcNow.Date, ct);

            var kpis = new TreasurySummaryKpiDto(
                TotalBankAccounts: accountsCount,
                TotalCorporateBalanceMxn: totalBalance,
                PendingReconciliationCount: pendingReconciliations,
                CurrentMonthIncome: income,
                CurrentMonthExpense: expense,
                ActiveDisabilitiesCount: activeDisabilities
            );

            return Result<TreasurySummaryKpiDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de tesorería para empresa {CompanyId}", companyId);
            return Result<TreasurySummaryKpiDto>.Failure("No fue posible calcular los indicadores de tesorería.");
        }
    }

    private static CorporateBankAccountDto MapToAccountDto(CorporateBankAccount a) => new(
        a.Id,
        a.CompanyId,
        a.AccountNumber,
        a.ClabeNumber,
        a.BankKey,
        a.BankName,
        a.BranchName,
        a.Currency,
        a.AccountType.ToString(),
        a.InitialBalance,
        a.CurrentBalance,
        a.AccountingLedgerCode,
        a.SatBankCode,
        a.RequiresDualAuthorization,
        a.IsActive
    );
}
