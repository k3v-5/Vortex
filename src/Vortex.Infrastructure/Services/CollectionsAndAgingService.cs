using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class CollectionsAndAgingService : ICollectionsAndAgingService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<CollectionsAndAgingService> _logger;

    public CollectionsAndAgingService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<CollectionsAndAgingService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    private int EffectiveCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;
    private ICollectionsAndAgingPolicy CurrentPolicy => _policyProvider.GetPolicy<ICollectionsAndAgingPolicy>(EffectiveCompanyId);

    public async Task<Result<AccountsReceivableInvoiceDto>> GetInvoiceByIdAsync(int id, CancellationToken ct = default)
    {
        var inv = await _dbContext.AccountsReceivableInvoices
            .Include(i => i.Addendas)
                .ThenInclude(a => a.Fields)
            .FirstOrDefaultAsync(i => i.Id == id, ct);

        if (inv == null)
            return Result<AccountsReceivableInvoiceDto>.Failure($"Factura con ID {id} no encontrada en cartera.");

        return Result<AccountsReceivableInvoiceDto>.Success(MapToDto(inv));
    }

    public async Task<Result<AccountsReceivableInvoiceDto>> GetInvoiceByFolioAsync(string invoiceFolio, CancellationToken ct = default)
    {
        var inv = await _dbContext.AccountsReceivableInvoices
            .Include(i => i.Addendas)
                .ThenInclude(a => a.Fields)
            .FirstOrDefaultAsync(i => i.InvoiceFolio == invoiceFolio, ct);

        if (inv == null)
            return Result<AccountsReceivableInvoiceDto>.Failure($"Factura {invoiceFolio} no encontrada en cartera.");

        return Result<AccountsReceivableInvoiceDto>.Success(MapToDto(inv));
    }

    public async Task<Result<List<AccountsReceivableInvoiceDto>>> GetInvoicesAsync(int? customerId = null, bool? isOverdue = null, CancellationToken ct = default)
    {
        var query = _dbContext.AccountsReceivableInvoices
            .Include(i => i.Addendas)
                .ThenInclude(a => a.Fields)
            .AsNoTracking();

        if (customerId.HasValue)
            query = query.Where(i => i.CustomerId == customerId.Value);

        if (isOverdue.HasValue)
        {
            if (isOverdue.Value)
                query = query.Where(i => i.OverdueDays > 0 && i.OutstandingBalance > 0);
            else
                query = query.Where(i => i.OverdueDays == 0 || i.OutstandingBalance == 0);
        }

        var list = await query.OrderByDescending(i => i.IssuedAtUtc).ToListAsync(ct);
        return Result<List<AccountsReceivableInvoiceDto>>.Success(list.Select(MapToDto).ToList());
    }

    public async Task<Result<int>> RecalculateInvoicesAgingAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var unpaid = await _dbContext.AccountsReceivableInvoices
            .Where(i => i.OutstandingBalance > 0)
            .ToListAsync(ct);

        int updated = 0;
        var policy = CurrentPolicy;
        foreach (var inv in unpaid)
        {
            var bucket = policy.DetermineBucket(inv.DueDateUtc, now, out int overdueDays);
            if (inv.CurrentBucket != bucket || inv.OverdueDays != overdueDays)
            {
                inv.CurrentBucket = bucket;
                inv.OverdueDays = overdueDays;
                updated++;
            }
        }

        if (updated > 0)
        {
            await _dbContext.SaveChangesAsync(ct);
        }

        return Result<int>.Success(unpaid.Count);
    }

    public async Task<Result<AgingReportSummaryDto>> GetAgingReportSummaryAsync(DateTime? asOfDate = null, CancellationToken ct = default)
    {
        var targetDate = asOfDate ?? DateTime.UtcNow;
        var unpaid = await _dbContext.AccountsReceivableInvoices
            .AsNoTracking()
            .Where(i => i.OutstandingBalance > 0)
            .Select(i => new { i.DueDateUtc, i.OutstandingBalance, i.IsCreditBlocked })
            .ToListAsync(ct);

        decimal current0To15 = 0;
        decimal current16To30 = 0;
        decimal overdue1To30 = 0;
        decimal overdue31To60 = 0;
        decimal overdue61To90 = 0;
        decimal overdueMoreThan90 = 0;
        int blockedCount = 0;

        foreach (var inv in unpaid)
        {
            var bucket = CurrentPolicy.DetermineBucket(inv.DueDateUtc, targetDate, out _);

            switch (bucket)
            {
                case AgingBucketRange.Corriente0a15:
                    current0To15 += inv.OutstandingBalance;
                    break;
                case AgingBucketRange.Corriente16a30:
                    current16To30 += inv.OutstandingBalance;
                    break;
                case AgingBucketRange.Vencido1a30:
                    overdue1To30 += inv.OutstandingBalance;
                    break;
                case AgingBucketRange.Vencido31a60:
                    overdue31To60 += inv.OutstandingBalance;
                    break;
                case AgingBucketRange.Vencido61a90:
                    overdue61To90 += inv.OutstandingBalance;
                    break;
                case AgingBucketRange.VencidoMasDe90:
                    overdueMoreThan90 += inv.OutstandingBalance;
                    break;
            }

            if (inv.IsCreditBlocked)
                blockedCount++;
        }

        decimal totalPortfolio = current0To15 + current16To30 + overdue1To30 + overdue31To60 + overdue61To90 + overdueMoreThan90;
        decimal totalOverdue = overdue1To30 + overdue31To60 + overdue61To90 + overdueMoreThan90;
        decimal ratio = totalPortfolio > 0 ? Math.Round((totalOverdue / totalPortfolio) * 100m, 2) : 0m;

        var summary = new AgingReportSummaryDto(
            current0To15,
            current16To30,
            overdue1To30,
            overdue31To60,
            overdue61To90,
            overdueMoreThan90,
            totalPortfolio,
            totalOverdue,
            ratio,
            unpaid.Count,
            blockedCount
        );

        return Result<AgingReportSummaryDto>.Success(summary);
    }

    public async Task<Result<AccountsReceivableInvoiceDto>> CreateInvoiceAsync(CreateAccountsReceivableInvoiceRequest request, CancellationToken ct = default)
    {
        var validator = new CreateAccountsReceivableInvoiceRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<AccountsReceivableInvoiceDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = CurrentPolicy;
        var creditDays = request.CreditDaysAllowed > 0 ? request.CreditDaysAllowed : policy.StandardCreditDays;
        var dueDate = request.IssuedAtUtc.AddDays(creditDays);

        var bucket = policy.DetermineBucket(dueDate, DateTime.UtcNow, out int overdueDays);

        var existingOverdue = await _dbContext.AccountsReceivableInvoices
            .Where(i => i.CustomerId == request.CustomerId && i.OutstandingBalance > 0 && i.OverdueDays > 0)
            .SumAsync(i => i.OutstandingBalance, ct);

        var existingTotal = await _dbContext.AccountsReceivableInvoices
            .Where(i => i.CustomerId == request.CustomerId && i.OutstandingBalance > 0)
            .SumAsync(i => i.OutstandingBalance, ct);

        var creditStanding = policy.EvaluateCustomerCreditStanding(existingTotal + request.TotalAmount, existingOverdue, overdueDays, 1000000m);

        var invoice = new AccountsReceivableInvoice
        {
            CompanyId = request.CompanyId > 0 ? request.CompanyId : EffectiveCompanyId,
            InvoiceFolio = request.InvoiceFolio,
            FiscalUuid = request.FiscalUuid,
            CustomerId = request.CustomerId,
            CustomerCode = request.CustomerCode,
            CustomerName = request.CustomerName,
            AssignmentOrderFolio = request.AssignmentOrderFolio,
            PodFolio = request.PodFolio,
            IssuedAtUtc = request.IssuedAtUtc,
            DueDateUtc = dueDate,
            CreditDaysAllowed = creditDays,
            TotalAmount = request.TotalAmount,
            PaidAmount = 0m,
            OutstandingBalance = request.TotalAmount,
            CurrencyCode = request.CurrencyCode,
            CurrentBucket = bucket,
            OverdueDays = overdueDays,
            IsCreditBlocked = creditStanding.IsBlocked,
            HasRetailAddenda = false,
            Notes = request.Notes
        };

        _dbContext.AccountsReceivableInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Factura de flete {InvoiceFolio} registrada en cartera por ${Amount:N2} MXN", invoice.InvoiceFolio, invoice.TotalAmount);
        return Result<AccountsReceivableInvoiceDto>.Success(MapToDto(invoice));
    }

    public async Task<Result<CollectionsDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        var agingResult = await GetAgingReportSummaryAsync(DateTime.UtcNow, ct);
        var aging = agingResult.Value;

        var weeklyForecast = await _dbContext.CashFlowCollectionForecasts
            .Where(f => !f.IsClosed)
            .OrderByDescending(f => f.CutoffDateUtc)
            .FirstOrDefaultAsync(ct);

        decimal projected = weeklyForecast?.TotalProjectedAmount ?? 485000.0m;
        decimal collected = weeklyForecast?.TotalCollectedAmount ?? 412500.0m;
        decimal compliance = projected > 0 ? Math.Round((collected / projected) * 100m, 2) : 85.0m;

        int pendingAddendas = await _dbContext.RetailInvoiceAddendas.CountAsync(a => !a.IsInjectedToXml, ct);
        int blockedCusts = await _dbContext.AccountsReceivableInvoices.Where(i => i.IsCreditBlocked).Select(i => i.CustomerId).Distinct().CountAsync(ct);

        var dto = new CollectionsDashboardSummaryDto(
            aging.TotalPortfolioBalance,
            aging.TotalOverdueBalance,
            projected,
            collected,
            compliance,
            pendingAddendas,
            blockedCusts,
            aging
        );

        return Result<CollectionsDashboardSummaryDto>.Success(dto);
    }
}
