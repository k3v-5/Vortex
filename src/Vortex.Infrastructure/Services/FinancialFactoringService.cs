using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FinancialFactoringService : IFinancialFactoringService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public FinancialFactoringService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<FactoringSummaryMetricsDto>> GetSummaryMetricsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var contracts = await _dbContext.FinancialFactoringContracts
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .ToListAsync(cancellationToken);

            var deposits = await _dbContext.ClientBankDeposits
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && !d.IsDeleted)
                .ToListAsync(cancellationToken);

            var startOfMonthUtc = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var payments = await _dbContext.ClientPaymentApplications
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.ApplicationDateUtc >= startOfMonthUtc)
                .ToListAsync(cancellationToken);

            var totalActiveContracts = contracts.Count(c => c.ContractStatus == "AUTORIZADO" || c.ContractStatus == "CEDIDO");
            var totalFinancedPortfolio = contracts.Where(c => c.ContractStatus == "AUTORIZADO" || c.ContractStatus == "CEDIDO")
                .Sum(c => c.TotalFinancedAmount);
            var totalRetainedReserves = contracts.Where(c => c.ContractStatus == "AUTORIZADO" || c.ContractStatus == "CEDIDO")
                .Sum(c => c.TotalReserveAmount);

            var totalPendingDeposits = deposits.Count(d => d.ReconciliationStatus == "PENDIENTE" || d.ReconciliationStatus == "PARCIALMENTE_APLICADO");
            var totalUnallocatedBalance = deposits.Sum(d => d.AvailableBalance);

            var totalPaymentsCount = payments.Count;
            var totalCollectedMonth = payments.Sum(p => p.AmountPaid);

            var metrics = new FactoringSummaryMetricsDto(
                totalActiveContracts,
                totalFinancedPortfolio,
                totalRetainedReserves,
                totalPendingDeposits,
                totalUnallocatedBalance,
                totalPaymentsCount,
                totalCollectedMonth
            );

            return Result<FactoringSummaryMetricsDto>.Success(metrics);
        }
        catch (Exception ex)
        {
            return Result<FactoringSummaryMetricsDto>.Failure($"Error al obtener métricas de factoraje y conciliación: {ex.Message}");
        }
    }

    public async Task<Result<List<FactoringAuditLogDto>>> GetAuditLogsAsync(
        int companyId,
        int? contractId = null,
        int? depositId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.FactoringAuditLogs
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (contractId.HasValue && contractId.Value > 0)
                query = query.Where(a => a.FinancialFactoringContractId == contractId.Value);

            if (depositId.HasValue && depositId.Value > 0)
                query = query.Where(a => a.ClientBankDepositId == depositId.Value);

            var list = await query.OrderByDescending(a => a.EventTimestampUtc)
                .Select(a => new FactoringAuditLogDto(
                    a.Id,
                    a.CompanyId,
                    a.FinancialFactoringContractId,
                    a.ClientBankDepositId,
                    a.ClientPaymentApplicationId,
                    a.ActionType,
                    a.Description,
                    a.EventTimestampUtc,
                    a.IntegrityHash,
                    a.PerformedBy
                ))
                .ToListAsync(cancellationToken);

            return Result<List<FactoringAuditLogDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<FactoringAuditLogDto>>.Failure($"Error al consultar bitácora de auditoría: {ex.Message}");
        }
    }

    private static FinancialFactoringContractDto MapToContractDto(FinancialFactoringContract c)
    {
        return new FinancialFactoringContractDto(
            c.Id,
            c.CompanyId,
            c.Folio,
            c.FactoringInstitutionId,
            c.FactoringInstitutionName,
            c.FactoringInstitutionRfc,
            c.FactoringType,
            c.ContractNumber,
            c.DiscountRatePercentage,
            c.RetentionReservePercentage,
            c.BankCommissionPercentage,
            c.TotalAssignedInvoicesAmount,
            c.TotalFinancedAmount,
            c.TotalInterestAmount,
            c.TotalBankCommissionAmount,
            c.TotalReserveAmount,
            c.OwnBankAccountId,
            c.OwnBankAccountNumber,
            c.FactoringBankAccountId,
            c.FactoringBankAccountNumber,
            c.ContractStatus,
            c.ContractDateUtc,
            c.SettlementDateUtc,
            c.IsAuthorized,
            c.AuthorizedBy,
            c.AuthorizedAtUtc,
            c.AuditDigestSha256,
            c.AssignedInvoices?.Count ?? 0,
            c.CreatedAtUtc
        );
    }

    private static ClientBankDepositDto MapToDepositDto(ClientBankDeposit d)
    {
        return new ClientBankDepositDto(
            d.Id,
            d.CompanyId,
            d.DepositFolio,
            d.BankMovementReference,
            d.DepositDateUtc,
            d.BankAccountId,
            d.BankName,
            d.BankAccountNumber,
            d.CustomerId,
            d.CustomerName,
            d.CustomerRfc,
            d.TotalDepositAmount,
            d.AvailableBalance,
            d.AppliedAmount,
            d.DepositType,
            d.Currency,
            d.ExchangeRate,
            d.ReconciliationStatus,
            d.DigitalSignatureSha256,
            d.Token,
            d.Notes,
            d.PaymentApplications?.Count ?? 0,
            d.AttachedDocuments?.Count ?? 0,
            d.CreatedAtUtc
        );
    }
}
