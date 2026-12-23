using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<IReadOnlyList<VendorInvoiceRowWave10Dto>>> SearchVendorInvoicesWithGuardsWave10Async(
        int companyId, SearchVendorInvoicesWave10Request request, CancellationToken ct = default)
    {
        var hasRfc = !string.IsNullOrWhiteSpace(request.VendorRfc);
        var hasUuid = !string.IsNullOrWhiteSpace(request.UuidFiscal);
        var hasFolio = !string.IsNullOrWhiteSpace(request.InvoiceFolio);

        if (!hasRfc && !hasUuid && !hasFolio)
            return Result<IReadOnlyList<VendorInvoiceRowWave10Dto>>.Failure("Proporciona al Menos un Criterio de Busqueda.", "SEARCH_CRITERIA_REQUIRED");

        if (!hasRfc)
            return Result<IReadOnlyList<VendorInvoiceRowWave10Dto>>.Failure("El RFC del Emisor es Requerido.", "VENDOR_RFC_REQUIRED");

        var q = _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted && v.VendorRfc.Contains(request.VendorRfc!.Trim()));

        if (hasUuid)
            q = q.Where(v => v.UuidFiscal != null && v.UuidFiscal.Contains(request.UuidFiscal!.Trim()));
        if (hasFolio)
            q = q.Where(v => v.InvoiceFolio.Contains(request.InvoiceFolio!.Trim()));

        var rows = await q
            .OrderByDescending(v => v.IssueDate)
            .Take(100)
            .Select(v => new VendorInvoiceRowWave10Dto(
                v.Id, v.VendorRfc, v.VendorName, v.InvoiceFolio, v.UuidFiscal, v.Subtotal, v.TaxIva, v.TotalAmount, v.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<VendorInvoiceRowWave10Dto>>.Success(rows);
    }

    public async Task<Result<ComputeVendorInvoiceTaxesWave10Response>> ComputeVendorInvoiceTaxesWave10Async(
        int companyId, ComputeVendorInvoiceTaxesWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var inv = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(v => v.Id == request.VendorPayableInvoiceId && v.CompanyId == companyId && !v.IsDeleted, ct);
        if (inv == null)
            return Result<ComputeVendorInvoiceTaxesWave10Response>.Failure("Factura de compra no encontrada.", "INVOICE_NOT_FOUND");

        var iva = decimal.Round(request.Subtotal * request.IvaRate, 2);
        var retIva = decimal.Round(request.Subtotal * request.RetIvaRate, 2);
        var retIsr = decimal.Round(request.Subtotal * request.RetIsrRate, 2);
        inv.Subtotal = request.Subtotal;
        inv.TaxIva = iva;
        inv.TaxRetIva = retIva;
        inv.TaxRetIsr = retIsr;
        inv.TotalAmount = request.Subtotal + iva - retIva - retIsr;
        inv.CurrentBalance = inv.TotalAmount - inv.PaidAmount;
        inv.UpdatedAtUtc = DateTime.UtcNow;
        inv.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ComputeVendorInvoiceTaxesWave10Response>.Success(
            new ComputeVendorInvoiceTaxesWave10Response(inv.Id, inv.Subtotal, inv.TaxIva, inv.TaxRetIva, inv.TaxRetIsr, inv.TotalAmount, "Impuestos generados"));
    }

    public async Task<Result<string>> AddInvoicesToCounterReceiptWave10Async(
        int companyId, AddInvoicesToCounterReceiptWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var cr = await _dbContext.VendorContraRecibos
            .FirstOrDefaultAsync(c => c.Id == request.CounterReceiptId && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (cr == null)
            return Result<string>.Failure("Contra recibo no encontrado.", "COUNTER_RECEIPT_NOT_FOUND");

        var invs = await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && request.VendorInvoiceIds.Contains(v.Id) && !v.IsDeleted)
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        foreach (var inv in invs)
        {
            _dbContext.VendorContraReciboItems.Add(new VendorContraReciboItem
            {
                VendorContraReciboId = cr.Id,
                VendorInvoiceId = inv.Id,
                InvoiceSeries = inv.InvoiceSeries,
                InvoiceFolio = inv.InvoiceFolio,
                InvoiceUuid = inv.UuidFiscal ?? string.Empty,
                OriginalInvoiceAmount = inv.TotalAmount,
                AmountToPay = inv.CurrentBalance > 0m ? inv.CurrentBalance : inv.TotalAmount,
                RemainingBalance = 0m,
                InvoiceIssueDateUtc = inv.IssueDate,
                InvoiceDueDateUtc = inv.DueDate,
                CreatedAtUtc = now,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
            });
            cr.TotalInvoicesCount++;
            cr.TotalAmount += inv.TotalAmount;
            cr.OutstandingAmount += inv.TotalAmount;
        }
        cr.UpdatedAtUtc = now;
        cr.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Facturas Agregadas a Contra Recibo.");
    }

    public async Task<Result<string>> UpdateCounterReceiptReviewDateWave10Async(
        int companyId, UpdateCounterReceiptReviewDateWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var cr = await _dbContext.VendorContraRecibos
            .FirstOrDefaultAsync(c => c.Id == request.CounterReceiptId && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (cr == null)
            return Result<string>.Failure("Contra recibo no encontrado.", "COUNTER_RECEIPT_NOT_FOUND");

        var now = DateTime.UtcNow;
        if (request.RemoveInvoiceItemId.HasValue && request.RemoveInvoiceItemId.Value > 0)
        {
            var item = await _dbContext.VendorContraReciboItems
                .FirstOrDefaultAsync(i => i.Id == request.RemoveInvoiceItemId.Value && i.VendorContraReciboId == cr.Id && !i.IsDeleted, ct);
            if (item != null)
            {
                item.IsDeleted = true;
                item.DeletedAtUtc = now;
                item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
                cr.TotalInvoicesCount = Math.Max(0, cr.TotalInvoicesCount - 1);
            }
        }

        cr.ScheduledPaymentDateUtc = request.NewScheduledPaymentDateUtc;
        cr.UpdatedAtUtc = now;
        cr.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("La fecha de Revisión fue actualizada correctamente.");
    }

    public async Task<Result<string>> ApplyInvoicesToFactoringWave10Async(
        int companyId, ApplyInvoicesToFactoringWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var invs = await _dbContext.FreightInvoices
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && request.InvoiceIds.Contains(i.Id) && !i.IsDeleted)
            .ToListAsync(ct);
        if (invs.Count == 0)
            return Result<string>.Failure("No se encontraron facturas para aplicar factoraje.", "INVOICES_NOT_FOUND");

        var now = DateTime.UtcNow;
        foreach (var inv in invs)
        {
            var fin = decimal.Round(inv.TotalAmount * request.AdvancePercentage, 2);
            _dbContext.FactoringInvoiceAssignments.Add(new FactoringInvoiceAssignment
            {
                CompanyId = companyId,
                FinancialFactoringContractId = request.FactoringContractId,
                InvoiceId = inv.Id,
                InvoiceSeries = inv.Serie,
                InvoiceFolio = inv.Folio,
                InvoiceUuid = inv.FiscalUuid ?? string.Empty,
                CustomerId = inv.CustomerId,
                CustomerName = inv.CustomerName,
                CustomerRfc = inv.CustomerRfc,
                InvoiceTotal = inv.TotalAmount,
                FinancedAmount = fin,
                ReserveAmount = inv.TotalAmount - fin,
                AssignmentDateUtc = now,
                Status = "CEDIDA",
                CreatedAtUtc = now,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
            });
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se aplicaron todas las facturas");
    }

    public async Task<Result<IReadOnlyList<CustomerVendorNettingWave10Dto>>> GetClientVendorNettingsWave10Async(
        int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.VendorPayableCustomerNettings
            .AsNoTracking()
            .Where(n => n.CompanyId == companyId && !n.IsDeleted)
            .OrderByDescending(n => n.NettingDate)
            .Select(n => new CustomerVendorNettingWave10Dto(
                n.Id, n.NettingFolio, n.CustomerName, n.CustomerRfc, n.NettingAmount, n.NettingDate))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CustomerVendorNettingWave10Dto>>.Success(list);
    }

    public async Task<Result<int>> ManagePayablesOrPdfAttachmentWave10Async(
        int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var att = await _dbContext.DigitalAttachmentRecords
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (att == null)
                return Result<int>.Failure("Adjunto CXP no encontrado.", "ATTACHMENT_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = now;
            att.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(att.Id);
        }

        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = string.IsNullOrWhiteSpace(request.EntityType) ? "CXP_PROVEEDOR" : request.EntityType.Trim(),
            EntityId = request.EntityId,
            Folio = $"CXP-{request.EntityId}",
            DocumentCategory = "EvidenciaCXP",
            DocumentTypeName = request.DocumentTypeName,
            FileName = request.FileName,
            FilePath = request.FilePath,
            ValidationStatus = "Vigente",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.DigitalAttachmentRecords.Add(doc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }
}
