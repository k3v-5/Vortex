using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AdvancedBilling.DTOs;
using Vortex.Application.Features.AdvancedBilling.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedBillingService : IAdvancedBillingService
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public AdvancedBillingService(
        VortexDbContext context,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId;

    public async Task<AdvancedBillingSummaryKpisDto> GetSummaryKpisAsync(CancellationToken cancellationToken = default)
    {
        var prefacturas = await _context.BillingInvoiceMasters
            .Where(i => i.Status == "PREFACTURA")
            .ToListAsync(cancellationToken);

        var stampedInvoices = await _context.BillingInvoiceMasters
            .Where(i => i.Status == "TIMBRADA")
            .ToListAsync(cancellationToken);

        var totalPrefacturasCount = prefacturas.Count;
        var totalPrefacturasAmount = prefacturas.Sum(p => p.TotalAmount);

        var stampedInvoicesCount = stampedInvoices.Count;
        var stampedInvoicesAmount = stampedInvoices.Sum(s => s.TotalAmount);
        var outstandingBalanceAmount = stampedInvoices.Sum(s => s.PendingBalance);

        var cancellationsSatCount = await _context.BillingCancellationRecords
            .CountAsync(cancellationToken);

        var vaultDocumentsCount = await _context.BillingVaultDocuments
            .CountAsync(cancellationToken);

        return new AdvancedBillingSummaryKpisDto(
            totalPrefacturasCount,
            totalPrefacturasAmount,
            stampedInvoicesCount,
            stampedInvoicesAmount,
            outstandingBalanceAmount,
            cancellationsSatCount,
            vaultDocumentsCount
        );
    }

    private static BillingInvoiceMasterDto MapToMasterDto(BillingInvoiceMaster entity)
    {
        var items = entity.Items.Select(i => new BillingInvoiceItemDto(
            i.Id,
            i.InvoiceMasterId,
            i.SatProductCode,
            i.SatUnitCode,
            i.Description,
            i.Quantity,
            i.UnitPrice,
            i.SubtotalAmount,
            i.VatAmount,
            i.RetentionVatAmount,
            i.RetentionIsrAmount,
            i.TotalAmount
        )).ToList();

        var links = entity.OrderLinks.Select(l => new BillingOrderLinkDto(
            l.Id,
            l.InvoiceMasterId,
            l.ShippingOrderId,
            l.OrderFolio,
            l.TripFolio,
            l.OriginLocation,
            l.DestinationLocation,
            l.BilledOrderAmount,
            l.LinkedAtUtc
        )).ToList();

        return new BillingInvoiceMasterDto(
            entity.Id,
            entity.CompanyId,
            entity.Series,
            entity.Folio,
            entity.FiscalUuid,
            entity.ClientId,
            entity.ClientRfc,
            entity.ClientBusinessName,
            entity.PaymentMethod,
            entity.PaymentForm,
            entity.CfdiUse,
            entity.Currency,
            entity.ExchangeRate,
            entity.SubtotalAmount,
            entity.VatPercentage,
            entity.VatAmount,
            entity.RetentionVatPercentage,
            entity.RetentionVatAmount,
            entity.RetentionIsrPercentage,
            entity.RetentionIsrAmount,
            entity.TotalAmount,
            entity.PendingBalance,
            entity.Status,
            entity.IsRetained,
            entity.RetainedUntilUtc,
            entity.RetentionReason,
            entity.StampedAtUtc,
            entity.PacAuthorizationNumber,
            entity.DigitalStampSat,
            entity.OriginalStringSat,
            entity.Notes,
            entity.CreatedAtUtc,
            items,
            links
        );
    }
}
