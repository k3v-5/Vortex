using Vortex.Application.Features.Credit.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CustomerCreditService
{
    public async Task<Result<IReadOnlyList<CustomerAgingReport>>> GetAgingReportAsync(
        int companyId,
        DateTime? asOfDateUtc = null,
        CancellationToken cancellationToken = default)
    {
        var asOf = asOfDateUtc ?? DateTime.UtcNow;
        var policy = _policyProvider.GetPolicy<ICustomerCreditPolicy>(companyId);

        var customers = await _dbContext.Customers
            .Include(c => c.CreditProfile)
            .Include(c => c.TaxProfile)
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.LegalName)
            .ToListAsync(cancellationToken);

        var allInvoices = await _dbContext.Invoices
            .Include(i => i.Totals)
            .Where(i => i.CompanyId == companyId && i.Status == "TIMBRADO")
            .ToListAsync(cancellationToken);

        var invoicesByClient = allInvoices.GroupBy(i => i.ClientId).ToDictionary(g => g.Key, g => g.ToList());

        var reports = new List<CustomerAgingReport>();
        foreach (var customer in customers)
        {
            invoicesByClient.TryGetValue(customer.Id, out var invoices);
            invoices ??= new List<Invoice>();

            var report = policy.CalculateAgingReport(customer, invoices, asOf);
            reports.Add(report);
        }

        return Result<IReadOnlyList<CustomerAgingReport>>.Success(reports);
    }

    public async Task<Result<AgingSummaryKpiDto>> GetAgingKpisAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var agingResult = await GetAgingReportAsync(companyId, DateTime.UtcNow, cancellationToken);
        if (!agingResult.IsSuccess)
        {
            return Result<AgingSummaryKpiDto>.Failure(agingResult.Error ?? "Error al calcular KPIs");
        }

        var reports = agingResult.Value;
        var customers = await _dbContext.Customers
            .Include(c => c.CreditProfile)
            .Where(c => c.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        var kpi = new AgingSummaryKpiDto(
            TotalPortfolioBalance: reports.Sum(r => r.TotalBalance),
            TotalCurrentAmount: reports.Sum(r => r.CurrentAmount),
            TotalOverdueAmount: reports.Sum(r => r.Amount1To30 + r.Amount31To60 + r.Amount61To90 + r.AmountOver90),
            Total1To30: reports.Sum(r => r.Amount1To30),
            Total31To60: reports.Sum(r => r.Amount31To60),
            Total61To90: reports.Sum(r => r.Amount61To90),
            TotalOver90: reports.Sum(r => r.AmountOver90),
            TotalCustomersCount: customers.Count,
            BlockedCustomersCount: customers.Count(c => c.CreditProfile != null && c.CreditProfile.IsCreditBlocked),
            TotalOverdueInvoicesCount: reports.Sum(r => r.OverdueInvoicesCount));

        return Result<AgingSummaryKpiDto>.Success(kpi);
    }

    public async Task<Result<IReadOnlyList<PendingCustomerInvoiceDto>>> GetPendingInvoicesAsync(
        int companyId,
        int customerId,
        CancellationToken cancellationToken = default)
    {
        var invoices = await _dbContext.Invoices
            .Include(i => i.Totals)
            .Where(i => i.CompanyId == companyId && i.ClientId == customerId && i.Status == "TIMBRADO")
            .OrderByDescending(i => i.IssueDateUtc)
            .ToListAsync(cancellationToken);

        var invoiceIds = invoices.Select(i => i.Id).ToList();
        var applications = await _dbContext.CustomerPaymentApplications
            .Where(a => invoiceIds.Contains(a.InvoiceId) && a.Status == "APLICADO")
            .ToListAsync(cancellationToken);

        var appsByInvoice = applications.GroupBy(a => a.InvoiceId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.AmountApplied));

        var customer = await _dbContext.Customers
            .Include(c => c.CreditProfile)
            .FirstOrDefaultAsync(c => c.Id == customerId, cancellationToken);

        var creditDays = customer?.CreditProfile?.CreditDays ?? 30;
        var now = DateTime.UtcNow;

        var result = new List<PendingCustomerInvoiceDto>();
        foreach (var inv in invoices)
        {
            var total = inv.Totals?.Total ?? 0m;
            appsByInvoice.TryGetValue(inv.Id, out var applied);
            var pending = Math.Max(0, total - applied);

            if (pending > 0.01m)
            {
                var daysElapsed = (int)(now - inv.IssueDateUtc).TotalDays;
                var daysOverdue = Math.Max(0, daysElapsed - creditDays);
                var isOverdue = daysOverdue > 0;

                result.Add(new PendingCustomerInvoiceDto(
                    InvoiceId: inv.Id,
                    Folio: $"{inv.Serie}-{inv.Folio}",
                    Serie: inv.Serie,
                    IssueDateUtc: inv.IssueDateUtc,
                    Total: total,
                    PendingBalance: pending,
                    DaysElapsed: daysElapsed,
                    DaysOverdue: daysOverdue,
                    IsOverdue: isOverdue,
                    Status: inv.Status));
            }
        }

        return Result<IReadOnlyList<PendingCustomerInvoiceDto>>.Success(result);
    }

    public async Task<Result<CustomerPaymentApplicationDto>> ApplyPaymentAsync(
        ApplyCustomerPaymentRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _applyCustomerPaymentValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<CustomerPaymentApplicationDto>.Failure(errors);
        }

        var customer = await _dbContext.Customers
            .Include(c => c.CreditProfile)
            .Include(c => c.TaxProfile)
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId && c.CompanyId == request.CompanyId, cancellationToken);

        if (customer == null)
        {
            return Result<CustomerPaymentApplicationDto>.Failure($"No se encontró el cliente {request.CustomerId}.");
        }

        var invoice = await _dbContext.Invoices
            .Include(i => i.Totals)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && i.CompanyId == request.CompanyId, cancellationToken);

        if (invoice == null)
        {
            return Result<CustomerPaymentApplicationDto>.Failure($"No se encontró la factura con ID {request.InvoiceId}.");
        }

        var previousApps = await _dbContext.CustomerPaymentApplications
            .Where(a => a.InvoiceId == request.InvoiceId && a.Status == "APLICADO")
            .ToListAsync(cancellationToken);

        var invoiceTotal = invoice.Totals?.Total ?? 0m;
        var alreadyApplied = previousApps.Sum(a => a.AmountApplied);
        var previousBalance = Math.Max(0, invoiceTotal - alreadyApplied);

        var policy = _policyProvider.GetPolicy<ICustomerCreditPolicy>(request.CompanyId);
        var policyValidation = policy.ValidatePaymentApplication(customer, invoice, request.AmountToApply, previousBalance);
        if (!policyValidation.IsSuccess)
        {
            return Result<CustomerPaymentApplicationDto>.Failure(policyValidation.Error ?? "Error en validación de aplicación de cobro");
        }

        var installmentNumber = previousApps.Count + 1;
        var appCountToday = await _dbContext.CustomerPaymentApplications.CountAsync(cancellationToken);
        var applicationFolio = $"REC-{DateTime.UtcNow:yyyyMMdd}-{(appCountToday + 1):D4}";

        var application = new CustomerPaymentApplication(
            id: 0,
            companyId: request.CompanyId,
            customerId: request.CustomerId,
            invoiceId: request.InvoiceId,
            invoiceFolio: $"{invoice.Serie}-{invoice.Folio}",
            applicationFolio: applicationFolio,
            paymentDateUtc: request.PaymentDateUtc,
            previousBalance: previousBalance,
            amountApplied: request.AmountToApply,
            installmentNumber: installmentNumber,
            paymentMethodSat: request.PaymentMethodSat,
            referenceOrTrackingKey: request.ReferenceOrTrackingKey,
            bankMovementId: request.BankMovementId,
            exchangeRate: request.ExchangeRate,
            notes: request.Notes);

        _dbContext.CustomerPaymentApplications.Add(application);

        if (customer.CreditProfile != null)
        {
            customer.CreditProfile.CurrentBalance = Math.Max(0, customer.CreditProfile.CurrentBalance - request.AmountToApply);
            customer.CreditProfile.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new CustomerPaymentApplicationDto(
            Id: application.Id,
            CompanyId: application.CompanyId,
            CustomerId: application.CustomerId,
            CustomerName: customer.LegalName,
            InvoiceId: application.InvoiceId,
            InvoiceFolio: application.InvoiceFolio,
            ApplicationFolio: application.ApplicationFolio,
            PaymentDateUtc: application.PaymentDateUtc,
            PreviousBalance: application.PreviousBalance,
            AmountApplied: application.AmountApplied,
            RemainingBalance: application.RemainingBalance,
            InstallmentNumber: application.InstallmentNumber,
            PaymentMethodSat: application.PaymentMethodSat,
            ReferenceOrTrackingKey: application.ReferenceOrTrackingKey,
            Status: application.Status,
            Notes: application.Notes);

        return Result<CustomerPaymentApplicationDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CustomerPaymentApplicationDto>>> GetPaymentApplicationsAsync(
        int companyId,
        int? customerId = null,
        int? invoiceId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CustomerPaymentApplications
            .Include(a => a.Customer)
            .Where(a => a.CompanyId == companyId);

        if (customerId.HasValue && customerId.Value > 0)
        {
            query = query.Where(a => a.CustomerId == customerId.Value);
        }

        if (invoiceId.HasValue && invoiceId.Value > 0)
        {
            query = query.Where(a => a.InvoiceId == invoiceId.Value);
        }

        var apps = await query
            .OrderByDescending(a => a.PaymentDateUtc)
            .ToListAsync(cancellationToken);

        var dtos = apps.Select(a => new CustomerPaymentApplicationDto(
            Id: a.Id,
            CompanyId: a.CompanyId,
            CustomerId: a.CustomerId,
            CustomerName: a.Customer?.LegalName ?? "Cliente",
            InvoiceId: a.InvoiceId,
            InvoiceFolio: a.InvoiceFolio,
            ApplicationFolio: a.ApplicationFolio,
            PaymentDateUtc: a.PaymentDateUtc,
            PreviousBalance: a.PreviousBalance,
            AmountApplied: a.AmountApplied,
            RemainingBalance: a.RemainingBalance,
            InstallmentNumber: a.InstallmentNumber,
            PaymentMethodSat: a.PaymentMethodSat,
            ReferenceOrTrackingKey: a.ReferenceOrTrackingKey,
            Status: a.Status,
            Notes: a.Notes)).ToList();

        return Result<IReadOnlyList<CustomerPaymentApplicationDto>>.Success(dtos);
    }
}
