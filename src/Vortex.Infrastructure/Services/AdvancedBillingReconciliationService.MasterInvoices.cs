using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AdvancedBillingReconciliation.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedBillingReconciliationService
{
    public async Task<Result<PagedResult<AdvancedBillingMasterInvoiceDto>>> GetMasterInvoicesAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        string? searchTerm = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.AdvancedBillingMasterInvoices
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToUpperInvariant();
            query = query.Where(i => i.Folio.Contains(term) ||
                                     i.SatUuid.Contains(term) ||
                                     i.ReceiverBusinessName.Contains(term) ||
                                     i.ReceiverRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(i => i.InvoiceStatus == st);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(i => i.InvoiceDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(i => new AdvancedBillingMasterInvoiceDto(
                i.Id,
                i.CompanyId,
                i.Folio,
                i.Series,
                i.SatUuid,
                i.IssuerRfc,
                i.ReceiverRfc,
                i.ReceiverBusinessName,
                i.InvoiceDateUtc,
                i.StampedAtUtc,
                i.CfdiType,
                i.PaymentMethod,
                i.PaymentForm,
                i.Currency,
                i.ExchangeRate,
                i.SubtotalAmount,
                i.TransferredIvaAmount,
                i.RetainedIvaAmount,
                i.RetainedIsrAmount,
                i.TotalAmount,
                i.OutstandingBalanceAmount,
                i.InvoiceStatus,
                i.CancellationReason,
                i.RelatedUuid,
                i.RelationType,
                i.BillingFrequency,
                i.InternalNotes,
                null
            ))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<AdvancedBillingMasterInvoiceDto>>.Success(
            new PagedResult<AdvancedBillingMasterInvoiceDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<AdvancedBillingMasterInvoiceDto>> GetMasterInvoiceByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.AdvancedBillingMasterInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (invoice == null)
            return Result<AdvancedBillingMasterInvoiceDto>.Failure($"Factura Master con ID {id} no encontrada.");

        var lineItems = await _dbContext.AdvancedBillingInvoiceLineItems
            .AsNoTracking()
            .Where(l => l.MasterInvoiceId == id)
            .Select(l => new AdvancedBillingInvoiceLineItemDto(
                l.Id,
                l.MasterInvoiceId,
                l.SatProductServiceCode,
                l.SatUnitCode,
                l.ItemDescription,
                l.Quantity,
                l.UnitPrice,
                l.DiscountAmount,
                l.SubtotalAmount,
                l.TransferredIvaRate,
                l.TransferredIvaAmount,
                l.RetainedIvaRate,
                l.RetainedIvaAmount,
                l.TotalAmount,
                l.TaxObjectCode
            ))
            .ToListAsync(cancellationToken);

        var dto = new AdvancedBillingMasterInvoiceDto(
            invoice.Id,
            invoice.CompanyId,
            invoice.Folio,
            invoice.Series,
            invoice.SatUuid,
            invoice.IssuerRfc,
            invoice.ReceiverRfc,
            invoice.ReceiverBusinessName,
            invoice.InvoiceDateUtc,
            invoice.StampedAtUtc,
            invoice.CfdiType,
            invoice.PaymentMethod,
            invoice.PaymentForm,
            invoice.Currency,
            invoice.ExchangeRate,
            invoice.SubtotalAmount,
            invoice.TransferredIvaAmount,
            invoice.RetainedIvaAmount,
            invoice.RetainedIsrAmount,
            invoice.TotalAmount,
            invoice.OutstandingBalanceAmount,
            invoice.InvoiceStatus,
            invoice.CancellationReason,
            invoice.RelatedUuid,
            invoice.RelationType,
            invoice.BillingFrequency,
            invoice.InternalNotes,
            lineItems
        );

        return Result<AdvancedBillingMasterInvoiceDto>.Success(dto);
    }

    public async Task<Result<AdvancedBillingMasterInvoiceDto>> CreateMasterInvoiceAsync(CreateMasterInvoiceCommand command, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedBillingReconciliationPolicy>(command.CompanyId);

        if (policy.RestrictBillingOnOverdueBalance)
        {
            var hasOverdue = await _dbContext.PendingDocumentAuditAlerts
                .AnyAsync(a => a.CompanyId == command.CompanyId &&
                               a.CustomerName == command.ReceiverBusinessName &&
                               !a.IsResolved &&
                               a.ElapsedDays > policy.MaxPendingDaysTolerated,
                          cancellationToken);

            if (hasOverdue)
            {
                return Result<AdvancedBillingMasterInvoiceDto>.Failure(
                    $"No es posible timbrar/crear facturas para '{command.ReceiverBusinessName}' debido a saldos vencidos pendientes bajo política de la empresa.");
            }
        }

        var invoice = new AdvancedBillingMasterInvoice
        {
            CompanyId = command.CompanyId,
            Folio = command.Folio,
            Series = command.Series,
            SatUuid = command.SatUuid,
            IssuerRfc = command.IssuerRfc,
            ReceiverRfc = command.ReceiverRfc,
            ReceiverBusinessName = command.ReceiverBusinessName,
            InvoiceDateUtc = command.InvoiceDateUtc == default ? DateTime.UtcNow : command.InvoiceDateUtc,
            CfdiType = command.CfdiType,
            PaymentMethod = command.PaymentMethod,
            PaymentForm = command.PaymentForm,
            Currency = command.Currency,
            ExchangeRate = command.ExchangeRate,
            SubtotalAmount = command.SubtotalAmount,
            TransferredIvaAmount = command.TransferredIvaAmount,
            RetainedIvaAmount = command.RetainedIvaAmount,
            RetainedIsrAmount = command.RetainedIsrAmount,
            TotalAmount = command.TotalAmount,
            OutstandingBalanceAmount = command.TotalAmount,
            InvoiceStatus = string.IsNullOrWhiteSpace(command.SatUuid) ? "BORRADOR" : "TIMBRADA",
            StampedAtUtc = string.IsNullOrWhiteSpace(command.SatUuid) ? null : DateTime.UtcNow,
            RelatedUuid = command.RelatedUuid,
            RelationType = command.RelationType,
            BillingFrequency = command.BillingFrequency ?? "POR_EVENTO",
            InternalNotes = command.InternalNotes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "ADVANCED_BILLING_SERVICE"
        };

        _dbContext.AdvancedBillingMasterInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetMasterInvoiceByIdAsync(invoice.Id, cancellationToken);
    }

    public async Task<Result<AdvancedBillingMasterInvoiceDto>> StampMasterInvoiceAsync(StampMasterInvoiceCommand command, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.AdvancedBillingMasterInvoices
            .FirstOrDefaultAsync(i => i.Id == command.Id, cancellationToken);

        if (invoice == null)
            return Result<AdvancedBillingMasterInvoiceDto>.Failure($"Factura Master ID {command.Id} no encontrada.");

        if (invoice.InvoiceStatus == "CANCELADA")
            return Result<AdvancedBillingMasterInvoiceDto>.Failure("No se puede timbrar una factura que ha sido cancelada.");

        invoice.SatUuid = command.SatUuid;
        invoice.StampedAtUtc = DateTime.UtcNow;
        invoice.InvoiceStatus = "TIMBRADA";
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = "SAT_PAC_CONNECTOR";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetMasterInvoiceByIdAsync(invoice.Id, cancellationToken);
    }

    public async Task<Result<AdvancedBillingMasterInvoiceDto>> CancelMasterInvoiceAsync(CancelMasterInvoiceCommand command, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.AdvancedBillingMasterInvoices
            .FirstOrDefaultAsync(i => i.Id == command.Id, cancellationToken);

        if (invoice == null)
            return Result<AdvancedBillingMasterInvoiceDto>.Failure($"Factura Master ID {command.Id} no encontrada.");

        invoice.InvoiceStatus = "CANCELADA";
        invoice.CancellationReason = command.CancellationReason;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = "BILLING_ADMIN";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetMasterInvoiceByIdAsync(invoice.Id, cancellationToken);
    }

    public async Task<Result<AdvancedBillingInvoiceLineItemDto>> CreateInvoiceLineItemAsync(CreateMasterInvoiceLineItemCommand command, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.AdvancedBillingMasterInvoices
            .FirstOrDefaultAsync(i => i.Id == command.MasterInvoiceId, cancellationToken);

        if (invoice == null)
            return Result<AdvancedBillingInvoiceLineItemDto>.Failure($"Factura Master ID {command.MasterInvoiceId} no encontrada.");

        var subtotal = (command.Quantity * command.UnitPrice) - command.DiscountAmount;
        var transIva = subtotal * command.TransferredIvaRate;
        var retIva = subtotal * command.RetainedIvaRate;
        var total = subtotal + transIva - retIva;

        var line = new AdvancedBillingInvoiceLineItem
        {
            CompanyId = command.CompanyId,
            MasterInvoiceId = command.MasterInvoiceId,
            SatProductServiceCode = command.SatProductServiceCode,
            SatUnitCode = command.SatUnitCode,
            ItemDescription = command.ItemDescription,
            Quantity = command.Quantity,
            UnitPrice = command.UnitPrice,
            DiscountAmount = command.DiscountAmount,
            SubtotalAmount = subtotal,
            TransferredIvaRate = command.TransferredIvaRate,
            TransferredIvaAmount = transIva,
            RetainedIvaRate = command.RetainedIvaRate,
            RetainedIvaAmount = retIva,
            TotalAmount = total,
            TaxObjectCode = command.TaxObjectCode,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "LINE_ITEM_BUILDER"
        };

        _dbContext.AdvancedBillingInvoiceLineItems.Add(line);

        invoice.SubtotalAmount += subtotal;
        invoice.TransferredIvaAmount += transIva;
        invoice.RetainedIvaAmount += retIva;
        invoice.TotalAmount += total;
        invoice.OutstandingBalanceAmount += total;
        invoice.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new AdvancedBillingInvoiceLineItemDto(
            line.Id,
            line.MasterInvoiceId,
            line.SatProductServiceCode,
            line.SatUnitCode,
            line.ItemDescription,
            line.Quantity,
            line.UnitPrice,
            line.DiscountAmount,
            line.SubtotalAmount,
            line.TransferredIvaRate,
            line.TransferredIvaAmount,
            line.RetainedIvaRate,
            line.RetainedIvaAmount,
            line.TotalAmount,
            line.TaxObjectCode
        );

        return Result<AdvancedBillingInvoiceLineItemDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<AdvancedBillingInvoiceLineItemDto>>> GetInvoiceLineItemsAsync(int masterInvoiceId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.AdvancedBillingInvoiceLineItems
            .AsNoTracking()
            .Where(l => l.MasterInvoiceId == masterInvoiceId)
            .OrderBy(l => l.Id)
            .Select(l => new AdvancedBillingInvoiceLineItemDto(
                l.Id,
                l.MasterInvoiceId,
                l.SatProductServiceCode,
                l.SatUnitCode,
                l.ItemDescription,
                l.Quantity,
                l.UnitPrice,
                l.DiscountAmount,
                l.SubtotalAmount,
                l.TransferredIvaRate,
                l.TransferredIvaAmount,
                l.RetainedIvaRate,
                l.RetainedIvaAmount,
                l.TotalAmount,
                l.TaxObjectCode
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<AdvancedBillingInvoiceLineItemDto>>.Success(items);
    }
}
