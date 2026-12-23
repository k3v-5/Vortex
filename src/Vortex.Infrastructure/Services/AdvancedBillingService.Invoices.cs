using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.AdvancedBilling.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedBillingService
{
    public async Task<List<BillingInvoiceMasterDto>> GetInvoicesAsync(
        string? search = null,
        string? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.BillingInvoiceMasters
            .Include(i => i.Items)
            .Include(i => i.OrderLinks)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(i =>
                i.Folio.ToLower().Contains(term) ||
                i.ClientBusinessName.ToLower().Contains(term) ||
                i.ClientRfc.ToLower().Contains(term) ||
                i.FiscalUuid.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(i => i.Status == status);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(i => i.CreatedAtUtc >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(i => i.CreatedAtUtc <= toDate.Value);
        }

        var list = await query
            .OrderByDescending(i => i.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return list.Select(MapToMasterDto).ToList();
    }

    public async Task<BillingInvoiceMasterDto?> GetInvoiceByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var invoice = await _context.BillingInvoiceMasters
            .Include(i => i.Items)
            .Include(i => i.OrderLinks)
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        return invoice == null ? null : MapToMasterDto(invoice);
    }

    public async Task<Result<BillingInvoiceMasterDto>> CreateInvoiceAsync(
        CreateBillingInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IAdvancedBillingPolicy>(CurrentCompanyId);

        var retentionCheck = policy.ValidateTaxRetention("GENERAL", request.SubtotalAmount, request.RetentionVatAmount, request.RetentionIsrAmount);
        if (!retentionCheck.IsValid)
        {
            return Result<BillingInvoiceMasterDto>.Failure(retentionCheck.Reason);
        }

        if (request.ShippingOrderIds != null && request.ShippingOrderIds.Count > 0)
        {
            var batchCheck = policy.ValidateBatchInvoicingThreshold(request.ShippingOrderIds.Count, request.TotalAmount);
            if (!batchCheck.IsValid)
            {
                return Result<BillingInvoiceMasterDto>.Failure(batchCheck.Reason);
            }
        }

        var master = new BillingInvoiceMaster
        {
            CompanyId = CurrentCompanyId,
            Series = request.Series.Trim().ToUpperInvariant(),
            Folio = request.Folio.Trim(),
            FiscalUuid = string.Empty,
            ClientId = request.ClientId,
            ClientRfc = request.ClientRfc.Trim().ToUpperInvariant(),
            ClientBusinessName = request.ClientBusinessName.Trim(),
            PaymentMethod = request.PaymentMethod.Trim().ToUpperInvariant(),
            PaymentForm = request.PaymentForm.Trim(),
            CfdiUse = request.CfdiUse.Trim().ToUpperInvariant(),
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            ExchangeRate = request.ExchangeRate <= 0 ? 1.0m : request.ExchangeRate,
            SubtotalAmount = request.SubtotalAmount,
            VatPercentage = 16.0m,
            VatAmount = request.VatAmount,
            RetentionVatPercentage = request.SubtotalAmount > 0 ? Math.Round((request.RetentionVatAmount / request.SubtotalAmount) * 100m, 2) : 4.0m,
            RetentionVatAmount = request.RetentionVatAmount,
            RetentionIsrPercentage = request.SubtotalAmount > 0 ? Math.Round((request.RetentionIsrAmount / request.SubtotalAmount) * 100m, 2) : 0.0m,
            RetentionIsrAmount = request.RetentionIsrAmount,
            TotalAmount = request.TotalAmount,
            PendingBalance = request.TotalAmount,
            Status = "PREFACTURA",
            IsRetained = false,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        if (request.Items != null && request.Items.Count > 0)
        {
            foreach (var itemReq in request.Items)
            {
                master.Items.Add(new BillingInvoiceItem
                {
                    CompanyId = CurrentCompanyId,
                    SatProductCode = itemReq.SatProductCode,
                    SatUnitCode = itemReq.SatUnitCode,
                    Description = itemReq.Description,
                    Quantity = itemReq.Quantity,
                    UnitPrice = itemReq.UnitPrice,
                    SubtotalAmount = Math.Round(itemReq.Quantity * itemReq.UnitPrice, 2),
                    VatAmount = itemReq.VatAmount,
                    RetentionVatAmount = itemReq.RetentionVatAmount,
                    RetentionIsrAmount = itemReq.RetentionIsrAmount,
                    TotalAmount = Math.Round(itemReq.Quantity * itemReq.UnitPrice + itemReq.VatAmount - itemReq.RetentionVatAmount - itemReq.RetentionIsrAmount, 2),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                });
            }
        }

        if (request.ShippingOrderIds != null && request.ShippingOrderIds.Count > 0)
        {
            int orderIndex = 1;
            foreach (var orderId in request.ShippingOrderIds)
            {
                master.OrderLinks.Add(new BillingOrderLink
                {
                    CompanyId = CurrentCompanyId,
                    ShippingOrderId = orderId,
                    OrderFolio = $"ORD-{orderId:D6}",
                    TripFolio = $"VIA-{orderId:D5}",
                    OriginLocation = "CDMX",
                    DestinationLocation = "MTY",
                    BilledOrderAmount = Math.Round(request.TotalAmount / request.ShippingOrderIds.Count, 2),
                    LinkedAtUtc = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                });
                orderIndex++;
            }
        }

        _context.BillingInvoiceMasters.Add(master);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<BillingInvoiceMasterDto>.Success(MapToMasterDto(master));
    }

    public async Task<Result<BillingInvoiceMasterDto>> StampInvoiceAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        var invoice = await _context.BillingInvoiceMasters
            .Include(i => i.Items)
            .Include(i => i.OrderLinks)
            .FirstOrDefaultAsync(i => i.Id == invoiceId, cancellationToken);

        if (invoice == null)
        {
            return Result<BillingInvoiceMasterDto>.Failure($"La factura con ID {invoiceId} no fue encontrada.");
        }

        if (invoice.Status == "TIMBRADA")
        {
            return Result<BillingInvoiceMasterDto>.Failure("La factura ya ha sido timbrada previamente ante el SAT.");
        }

        if (invoice.Status == "CANCELADA")
        {
            return Result<BillingInvoiceMasterDto>.Failure("No se puede timbrar una factura que se encuentra cancelada.");
        }

        if (invoice.IsRetained)
        {
            return Result<BillingInvoiceMasterDto>.Failure($"La factura está retenida y no puede timbrarse: {invoice.RetentionReason}");
        }

        var newUuid = Guid.NewGuid().ToString().ToUpperInvariant();
        invoice.FiscalUuid = newUuid;
        invoice.Status = "TIMBRADA";
        invoice.StampedAtUtc = DateTime.UtcNow;
        invoice.PacAuthorizationNumber = $"PAC-{DateTime.UtcNow.Ticks.ToString()[^8..]}";
        invoice.DigitalStampSat = $"SAT_SIG_{Guid.NewGuid().ToString()[..12]}";
        invoice.OriginalStringSat = $"||4.0|{invoice.Series}|{invoice.Folio}|{DateTime.UtcNow:s}|01|{invoice.SubtotalAmount}|{invoice.TotalAmount}|{invoice.ClientRfc}||";
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = "SYSTEM";

        _context.BillingVaultDocuments.Add(new BillingVaultDocument
        {
            CompanyId = CurrentCompanyId,
            DocumentType = "INGRESO",
            FiscalUuid = newUuid,
            IssuerRfc = "VTX010101ABC",
            ReceiverRfc = invoice.ClientRfc,
            TotalAmount = invoice.TotalAmount,
            FileName = $"{invoice.Series}-{invoice.Folio}_{newUuid}.xml",
            StoragePath = $"/vault/cfdi40/incomes/{DateTime.UtcNow:yyyy-MM}/{newUuid}.xml",
            HashSha256 = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"),
            IsValidXmlStructure = true,
            IssueDateUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        });

        await _context.SaveChangesAsync(cancellationToken);

        return Result<BillingInvoiceMasterDto>.Success(MapToMasterDto(invoice));
    }

    public async Task<Result<BillingInvoiceMasterDto>> CreateOrdersToInvoiceAsync(
        AddOrdersToInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _context.BillingInvoiceMasters
            .Include(i => i.Items)
            .Include(i => i.OrderLinks)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

        if (invoice == null)
        {
            return Result<BillingInvoiceMasterDto>.Failure($"La factura {request.InvoiceId} no existe.");
        }

        if (invoice.Status != "PREFACTURA")
        {
            return Result<BillingInvoiceMasterDto>.Failure("Solo se pueden agregar pedidos a facturas en estatus PREFACTURA.");
        }

        var policy = _policyProvider.GetPolicy<IAdvancedBillingPolicy>(CurrentCompanyId);
        var totalOrders = invoice.OrderLinks.Count + request.ShippingOrderIds.Count;
        var batchCheck = policy.ValidateBatchInvoicingThreshold(totalOrders, invoice.TotalAmount);
        if (!batchCheck.IsValid)
        {
            return Result<BillingInvoiceMasterDto>.Failure(batchCheck.Reason);
        }

        foreach (var orderId in request.ShippingOrderIds)
        {
            if (!invoice.OrderLinks.Any(l => l.ShippingOrderId == orderId))
            {
                invoice.OrderLinks.Add(new BillingOrderLink
                {
                    CompanyId = CurrentCompanyId,
                    InvoiceMasterId = invoice.Id,
                    ShippingOrderId = orderId,
                    OrderFolio = $"ORD-{orderId:D6}",
                    TripFolio = $"VIA-{orderId:D5}",
                    OriginLocation = "CDMX",
                    DestinationLocation = "GDL",
                    BilledOrderAmount = 15000.0m,
                    LinkedAtUtc = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                });
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<BillingInvoiceMasterDto>.Success(MapToMasterDto(invoice));
    }

    public async Task<Result<BillingInvoiceMasterDto>> ReleaseRetainedInvoiceAsync(
        ReleaseRetainedInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _context.BillingInvoiceMasters
            .Include(i => i.Items)
            .Include(i => i.OrderLinks)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);

        if (invoice == null)
        {
            return Result<BillingInvoiceMasterDto>.Failure($"Factura {request.InvoiceId} no encontrada.");
        }

        invoice.IsRetained = false;
        invoice.RetainedUntilUtc = null;
        invoice.RetentionReason = $"Liberada por {request.ReleasedBy}: {request.Notes}";
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = request.ReleasedBy;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<BillingInvoiceMasterDto>.Success(MapToMasterDto(invoice));
    }

    public async Task<List<BillingOrderLinkDto>> GetPendingOrdersToInvoiceAsync(
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.BillingOrderLinks.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(o =>
                o.OrderFolio.ToLower().Contains(term) ||
                o.TripFolio.ToLower().Contains(term) ||
                o.OriginLocation.ToLower().Contains(term) ||
                o.DestinationLocation.ToLower().Contains(term));
        }

        var list = await query
            .OrderByDescending(o => o.LinkedAtUtc)
            .ToListAsync(cancellationToken);

        return list.Select(o => new BillingOrderLinkDto(
            o.Id,
            o.InvoiceMasterId,
            o.ShippingOrderId,
            o.OrderFolio,
            o.TripFolio,
            o.OriginLocation,
            o.DestinationLocation,
            o.BilledOrderAmount,
            o.LinkedAtUtc
        )).ToList();
    }
}
