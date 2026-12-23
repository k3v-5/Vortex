using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<CollectionVsPayableComparisonResultLegacyDto>> GetCollectionVsPayableComparisonAsync(
        CollectionVsPayableComparisonFilterLegacyRequest filter,
        CancellationToken cancellationToken = default)
    {
        var val = await new CollectionVsPayableComparisonFilterLegacyRequestValidator().ValidateAsync(filter, cancellationToken);
        if (!val.IsValid)
            return Result<CollectionVsPayableComparisonResultLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var cutoff = filter.CutoffDateUtc.Date;
        var interval = filter.IntervalDays;

        // 1. Pronóstico Dinámico de Cobranza por Intervalos (Cuentas por Cobrar)
        var arQuery = _dbContext.AccountsReceivableInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId && x.OutstandingBalance > 0m);

        if (filter.CustomerId is > 0)
            arQuery = arQuery.Where(x => x.CustomerId == filter.CustomerId.Value);

        var arInvoices = await arQuery.ToListAsync(cancellationToken);
        var arBuckets = BuildArIntervalBuckets(arInvoices, cutoff, interval);

        var totalOverdue = arBuckets.First(b => b.BucketKey == "-").TotalAmount;
        var totalPortfolio = arBuckets.First(b => b.BucketKey == "TOTAL").TotalAmount;
        var totalProjected = totalPortfolio - totalOverdue;

        // 2. Programación de Pagos a Proveedores (Cuentas por Pagar)
        var apQuery = _dbContext.VendorInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId && x.Status != "CANCELADA");

        if (filter.OnlyPending)
            apQuery = apQuery.Where(x => x.CurrentBalance > 0m);

        if (filter.VendorId is > 0)
            apQuery = apQuery.Where(x => x.VendorId == filter.VendorId.Value);

        if (!string.IsNullOrWhiteSpace(filter.PurchaseOrderFolio))
        {
            var poTerm = filter.PurchaseOrderFolio.Trim().ToLowerInvariant();
            apQuery = apQuery.Where(x => x.PurchaseOrderFolio.ToLower().Contains(poTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Series))
        {
            var sTerm = filter.Series.Trim().ToLowerInvariant();
            apQuery = apQuery.Where(x => x.Series.ToLower().Contains(sTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.InvoiceFolio))
        {
            var fTerm = filter.InvoiceFolio.Trim().ToLowerInvariant();
            apQuery = apQuery.Where(x => x.Folio.ToLower().Contains(fTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.FiscalUuid))
        {
            var uTerm = filter.FiscalUuid.Trim().ToLowerInvariant();
            apQuery = apQuery.Where(x => x.Uuid.ToLower().Contains(uTerm));
        }

        var apInvoices = await apQuery.OrderBy(x => x.DueDateUtc).ThenBy(x => x.Id).ToListAsync(cancellationToken);

        var apRows = apInvoices.Select(x =>
        {
            var paidAmount = Math.Max(0m, x.TotalAmount - x.CurrentBalance);
            var validity = x.DueDateUtc.Date >= cutoff ? "VIGENTE" : "VENCIDA";
            return new PayableComparisonRowLegacyDto(
                x.Id,
                x.VendorId,
                x.VendorLegalName,
                x.Series,
                x.Folio,
                x.InvoiceNumber,
                x.PurchaseOrderFolio,
                x.Uuid,
                x.IssueDateUtc,
                x.DueDateUtc,
                x.TotalAmount,
                paidAmount,
                x.CurrentBalance,
                validity);
        }).ToList();

        if (!string.IsNullOrWhiteSpace(filter.ValidityStatus) &&
            !string.Equals(filter.ValidityStatus.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var targetValidity = filter.ValidityStatus.Trim().ToUpperInvariant();
            apRows = apRows.Where(r => r.ValidityStatus == targetValidity).ToList();
        }

        var totalApBalance = apRows.Sum(r => r.CurrentBalance);
        var netPosition = totalProjected - totalApBalance;

        return Result<CollectionVsPayableComparisonResultLegacyDto>.Success(
            new CollectionVsPayableComparisonResultLegacyDto(
                cutoff,
                interval,
                totalOverdue,
                totalProjected,
                totalPortfolio,
                totalApBalance,
                netPosition,
                arBuckets,
                apRows));
    }

    public async Task<Result<ValidatePayablePaymentSelectionResultLegacyDto>> ValidatePayablePaymentSelectionAsync(
        ValidatePayablePaymentSelectionLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var val = await new ValidatePayablePaymentSelectionLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!val.IsValid)
            return Result<ValidatePayablePaymentSelectionResultLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _dbContext.VendorInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.VendorInvoiceId, cancellationToken);

        if (invoice == null)
            return Result<ValidatePayablePaymentSelectionResultLegacyDto>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var hasActiveBankAccount = await HasActiveVendorBankAccountAsync(request.CompanyId, invoice.VendorId, cancellationToken);
        if (!hasActiveBankAccount)
        {
            return Result<ValidatePayablePaymentSelectionResultLegacyDto>.Failure(
                "El Beneficiario no tiene una cuenta de banco activa",
                "MISSING_ACTIVE_BANK_ACCOUNT");
        }

        if (request.ProposedPaymentAmount > invoice.TotalAmount || request.ProposedPaymentAmount > invoice.CurrentBalance)
        {
            return Result<ValidatePayablePaymentSelectionResultLegacyDto>.Failure(
                "El pago es mayor al total de la factura",
                "PAYMENT_EXCEEDS_INVOICE_BALANCE");
        }

        return Result<ValidatePayablePaymentSelectionResultLegacyDto>.Success(
            new ValidatePayablePaymentSelectionResultLegacyDto(
                true,
                "Validación correcta.",
                invoice.TotalAmount,
                invoice.CurrentBalance,
                true));
    }

    private async Task<bool> HasActiveVendorBankAccountAsync(int companyId, int vendorId, CancellationToken ct)
    {
        var hasLegacyAccount = await _dbContext.BeneficiaryBankAccounts
            .AsNoTracking()
            .AnyAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.BeneficiaryId == vendorId && a.Status == "ACTIVA", ct);

        if (hasLegacyAccount)
            return true;

        return await _dbContext.BeneficiaryDisbursementAccounts
            .AsNoTracking()
            .AnyAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.BeneficiaryId == vendorId && a.VerificationStatus == "VERIFICADA", ct);
    }

    private static IReadOnlyList<CollectionIntervalBucketLegacyDto> BuildArIntervalBuckets(
        IReadOnlyList<Domain.Entities.AccountsReceivableInvoice> invoices,
        DateTime cutoffDate,
        int intervalDays)
    {
        decimal overdue = 0m;
        decimal b1 = 0m;
        decimal b2 = 0m;
        decimal b3 = 0m;
        decimal b4 = 0m;
        decimal futurePlus = 0m;

        foreach (var inv in invoices)
        {
            var daysToDue = (inv.DueDateUtc.Date - cutoffDate).Days;
            if (daysToDue <= 0)
                overdue += inv.OutstandingBalance;
            else if (daysToDue <= intervalDays)
                b1 += inv.OutstandingBalance;
            else if (daysToDue <= intervalDays * 2)
                b2 += inv.OutstandingBalance;
            else if (daysToDue <= intervalDays * 3)
                b3 += inv.OutstandingBalance;
            else if (daysToDue <= intervalDays * 4)
                b4 += inv.OutstandingBalance;
            else
                futurePlus += inv.OutstandingBalance;
        }

        var total = overdue + b1 + b2 + b3 + b4 + futurePlus;
        return
        [
            new("-", "VENCIDO", int.MinValue, 0, overdue),
            new("B1", $"1 - {intervalDays} DÍAS", 1, intervalDays, b1),
            new("B2", $"{intervalDays + 1} - {intervalDays * 2} DÍAS", intervalDays + 1, intervalDays * 2, b2),
            new("B3", $"{intervalDays * 2 + 1} - {intervalDays * 3} DÍAS", intervalDays * 2 + 1, intervalDays * 3, b3),
            new("B4", $"{intervalDays * 3 + 1} - {intervalDays * 4} DÍAS", intervalDays * 3 + 1, intervalDays * 4, b4),
            new("+", $"MÁS DE {intervalDays * 4} DÍAS", intervalDays * 4 + 1, int.MaxValue, futurePlus),
            new("TOTAL", "TOTAL", int.MinValue, int.MaxValue, total)
        ];
    }
}
