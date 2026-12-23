using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopExternalServicesService
{
    public async Task<Result<ExternalMaintenanceInvoiceLegacyDto>> GetExternalMaintenanceInvoiceLegacyAsync(
        int companyId,
        int invoiceId,
        CancellationToken ct = default)
    {
        var invoice = await _context.VendorPayableInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == invoiceId && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure($"Factura de mantenimiento externo #{invoiceId} no encontrada.");

        return Result<ExternalMaintenanceInvoiceLegacyDto>.Success(
            await BuildExternalInvoiceDtoAsync(invoice, null, string.Empty, ct));
    }

    public async Task<Result<ExternalMaintenanceInvoiceLegacyDto>> SaveExternalMaintenanceInvoiceLegacyAsync(
        SaveExternalMaintenanceInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.ExternalRepairWorkOrderId <= 0)
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("Debe seleccionar una orden de mantenimiento externo válida.");

        var workOrder = await _context.ExternalRepairWorkOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.CompanyId == request.CompanyId && w.Id == request.ExternalRepairWorkOrderId && !w.IsDeleted, ct);
        if (workOrder == null)
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("No se encontró la orden de mantenimiento externo.");

        var periodClosed = await _context.ErpAccountingPeriods.AnyAsync(
            p => p.CompanyId == request.CompanyId
                 && p.FiscalYear == request.PolicyDateUtc.Year
                 && p.PeriodMonth == request.PolicyDateUtc.Month
                 && p.IsClosed
                 && !p.IsDeleted,
            ct);
        if (periodClosed)
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("No existe periodo abierto para la fecha de la poliza.");

        var series = (request.Series ?? string.Empty).Trim().ToUpperInvariant();
        var folio = (request.Folio ?? string.Empty).Trim();

        var duplicateExists = await _context.VendorPayableInvoices.AnyAsync(
            i => i.CompanyId == request.CompanyId
                 && i.BeneficiaryId == request.BeneficiaryId
                 && i.InvoiceSeries == series
                 && i.InvoiceFolio == folio
                 && i.Id != request.Id
                 && !i.IsDeleted,
            ct);
        if (duplicateExists)
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("Serie y Factura del Proveedor ya Existe.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        VendorPayableInvoice? invoice;
        if (request.Id > 0)
        {
            invoice = await _context.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == request.Id && !i.IsDeleted, ct);
            if (invoice == null)
                return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("El registro no fue Actualizado! intente mas tarde o llame a soporte por favor.");
        }
        else
        {
            invoice = new VendorPayableInvoice
            {
                CompanyId = request.CompanyId,
                BeneficiaryId = request.BeneficiaryId,
                VendorRfc = (request.VendorRfc ?? string.Empty).Trim().ToUpperInvariant(),
                VendorName = request.VendorName.Trim().ToUpperInvariant(),
                InvoiceSeries = series,
                InvoiceFolio = folio,
                UuidFiscal = request.FolioFiscal?.Trim().ToUpperInvariant(),
                IssueDate = request.DocumentDateUtc,
                DueDate = request.DocumentDateUtc.AddDays(30),
                ReceptionDate = DateTime.UtcNow,
                IsExternalMaintenance = true,
                Status = "REGISTERED",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.VendorPayableInvoices.Add(invoice);
        }

        invoice.HasXml = (request.XmlDocumentId ?? 0) > 0 || !string.IsNullOrWhiteSpace(request.FolioFiscal);
        invoice.PaymentFormSat = request.PaymentFormSat;
        invoice.Notes = request.Observations?.Trim().ToUpperInvariant();
        invoice.Subtotal = request.Subtotal;
        invoice.TaxIva = request.TaxIva;
        invoice.TaxRetIva = request.TaxRetIva;
        invoice.TaxRetIsr = request.TaxRetIsr;
        invoice.TotalAmount = request.TotalAmount;
        invoice.CurrentBalance = Math.Max(0m, request.TotalAmount - invoice.PaidAmount);
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var ext = await GetOrCreateExternalExtensionAsync(invoice, workOrder, actor, ct);
        ext.AccountingConceptAccountId = request.AccountingConceptAccountId;
        ext.ConceptAccountType = request.ConceptAccountType?.Trim().ToUpperInvariant();
        ext.CashBoxId = request.CashBoxId;
        ext.XmlDocumentId = request.XmlDocumentId;
        ext.PdfDocumentId = request.PdfDocumentId;
        ext.InternalNotes = request.InternalNotes?.Trim().ToUpperInvariant();
        ext.DocumentDateUtc = request.DocumentDateUtc;
        ext.PolicyDateUtc = request.PolicyDateUtc;
        await _context.SaveChangesAsync(ct);

        string? xmlWarning = null;
        if (request.XmlTotal.HasValue && Math.Round(request.TotalAmount, 2) != request.XmlTotal.Value)
            xmlWarning = "El total de la Factura no corresponde con el XML";
        else if (request.XmlSubtotal.HasValue && Math.Round(request.Subtotal, 2) != request.XmlSubtotal.Value)
            xmlWarning = "El SubTotal de la Factura no corresponde con el XML";

        return Result<ExternalMaintenanceInvoiceLegacyDto>.Success(
            await BuildExternalInvoiceDtoAsync(invoice, xmlWarning, "Datos de Factura Guardado", ct));
    }

    public async Task<Result<ExternalMaintenanceInvoiceLegacyDto>> RemoveExternalMaintenanceTaxLegacyAsync(
        int invoiceId,
        RemovePurchaseInvoiceTaxLegacyRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _context.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == invoiceId && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        switch ((request.TaxType ?? string.Empty).Trim().ToUpperInvariant())
        {
            case "IVA": invoice.TaxIva = 0m; break;
            case "RET_IVA": invoice.TaxRetIva = 0m; break;
            case "RET_ISR": invoice.TaxRetIsr = 0m; break;
            default: return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        invoice.TotalAmount = Math.Round(invoice.Subtotal + invoice.TaxIva - invoice.TaxRetIva - invoice.TaxRetIsr, 2);
        invoice.CurrentBalance = Math.Max(0m, invoice.TotalAmount - invoice.PaidAmount);
        await _context.SaveChangesAsync(ct);

        return Result<ExternalMaintenanceInvoiceLegacyDto>.Success(
            await BuildExternalInvoiceDtoAsync(invoice, null, "Impuesto Eliminado.", ct));
    }

    public async Task<Result<ExternalMaintenanceInvoiceLegacyDto>> SaveExternalMaintenancePolicyLineLegacyAsync(
        SaveExternalMaintenancePolicyLineRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _context.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == request.ExternalInvoiceId && !i.IsDeleted, ct);
        var ext = invoice == null ? null : await _context.ExternalMaintenanceInvoiceExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.VendorPayableInvoiceId == invoice.Id && !e.IsDeleted, ct);
        if (invoice == null || ext == null || ext.PolicyStatus == "APLICADA")
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("Ocurrio un Problema al Intentar Guardar, Favor de Reportar a su Proveedor.");

        var account = await _context.AccountingAccounts.AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId && a.AccountNumber == request.AccountCode.Trim(), ct);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        AccountingJournalEntry? entry = ext.PolicyId.HasValue
            ? await _context.AccountingJournalEntries.Include(e => e.Items).FirstOrDefaultAsync(e => e.Id == ext.PolicyId.Value && !e.IsDeleted, ct)
            : null;
        if (entry == null)
        {
            var folio = $"POL-MTTO-{invoice.Id:D6}";
            entry = new AccountingJournalEntry
            {
                CompanyId = invoice.CompanyId,
                Folio = folio,
                Series = "EGR",
                EntryType = JournalEntryType.Egreso,
                EntryDateUtc = ext.PolicyDateUtc,
                FiscalYear = ext.PolicyDateUtc.Year,
                FiscalMonth = ext.PolicyDateUtc.Month,
                Concept = invoice.Notes ?? "MTTO EXTERNO",
                Status = JournalEntryStatus.Draft,
                SourceModule = "ExternalMaintenance",
                SourceEntityId = invoice.Id,
                BeneficiaryName = invoice.VendorName,
                CryptographicHash = SecurityHelper.ComputeSha256Hash($"{invoice.CompanyId}|{folio}"),
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.AccountingJournalEntries.Add(entry);
            await _context.SaveChangesAsync(ct);
            ext.PolicyId = entry.Id;
            ext.PolicyFolio = folio;
        }

        var line = entry.Items.FirstOrDefault(i => request.Id > 0 && i.Id == request.Id && !i.IsDeleted);
        if (line == null)
        {
            line = new AccountingJournalEntryItem
            {
                AccountingJournalEntryId = entry.Id,
                LineNumber = entry.Items.Count(i => !i.IsDeleted) + 1,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            entry.Items.Add(line);
        }

        line.AccountCode = request.AccountCode.Trim();
        line.AccountName = account?.AccountName ?? request.AccountCode.Trim();
        line.Debit = request.Debit;
        line.Credit = request.Credit;
        line.Reference = request.Reference?.Trim() ?? string.Empty;
        line.LineConcept = request.LineConcept?.Trim() ?? invoice.Notes ?? string.Empty;
        entry.TotalDebits = entry.Items.Where(i => !i.IsDeleted).Sum(i => i.Debit);
        entry.TotalCredits = entry.Items.Where(i => !i.IsDeleted).Sum(i => i.Credit);
        await _context.SaveChangesAsync(ct);

        return Result<ExternalMaintenanceInvoiceLegacyDto>.Success(
            await BuildExternalInvoiceDtoAsync(invoice, null, "Detalle Guardado!", ct));
    }

    public async Task<Result<ExternalMaintenanceInvoiceLegacyDto>> DeleteExternalMaintenancePolicyLineLegacyAsync(
        int companyId,
        int invoiceId,
        int lineId,
        string? user,
        CancellationToken ct = default)
    {
        var invoice = await _context.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == invoiceId && !i.IsDeleted, ct);
        var ext = invoice == null ? null : await _context.ExternalMaintenanceInvoiceExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.VendorPayableInvoiceId == invoiceId && !e.IsDeleted, ct);
        if (invoice == null || ext == null || !ext.PolicyId.HasValue || ext.PolicyStatus == "APLICADA")
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("Ocurrio un Problema al Intentar Eliminar, Favor de Reportar a su Proveedor.");

        var entry = await _context.AccountingJournalEntries.Include(e => e.Items)
            .FirstOrDefaultAsync(e => e.Id == ext.PolicyId.Value && !e.IsDeleted, ct);
        var line = entry?.Items.FirstOrDefault(i => i.Id == lineId && !i.IsDeleted);
        if (entry == null || line == null)
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("Ocurrio un Problema al Intentar Eliminar, Favor de Reportar a su Proveedor.");

        line.IsDeleted = true;
        line.DeletedAtUtc = DateTime.UtcNow;
        line.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entry.TotalDebits = entry.Items.Where(i => !i.IsDeleted).Sum(i => i.Debit);
        entry.TotalCredits = entry.Items.Where(i => !i.IsDeleted).Sum(i => i.Credit);
        await _context.SaveChangesAsync(ct);

        return Result<ExternalMaintenanceInvoiceLegacyDto>.Success(
            await BuildExternalInvoiceDtoAsync(invoice, null, "Detalle Eliminado!", ct));
    }

    private async Task<ExternalMaintenanceInvoiceExtension> GetOrCreateExternalExtensionAsync(VendorPayableInvoice invoice, ExternalRepairWorkOrder workOrder, string actor, CancellationToken ct)
    {
        var ext = await _context.ExternalMaintenanceInvoiceExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == invoice.CompanyId && e.VendorPayableInvoiceId == invoice.Id && !e.IsDeleted, ct);
        if (ext != null) return ext;

        ext = new ExternalMaintenanceInvoiceExtension
        {
            CompanyId = invoice.CompanyId,
            VendorPayableInvoiceId = invoice.Id,
            ExternalRepairWorkOrderId = workOrder.Id,
            UnitEconomicNumber = workOrder.TractorEconomicNumber,
            WorkOrderType = workOrder.ServiceCategory,
            WorkOrderVendorName = workOrder.VendorName,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        _context.ExternalMaintenanceInvoiceExtensions.Add(ext);
        return ext;
    }

    private async Task<ExternalMaintenanceInvoiceLegacyDto> BuildExternalInvoiceDtoAsync(VendorPayableInvoice invoice, string? xmlWarning, string message, CancellationToken ct)
    {
        var ext = await _context.ExternalMaintenanceInvoiceExtensions.AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == invoice.CompanyId && e.VendorPayableInvoiceId == invoice.Id && !e.IsDeleted, ct);
        var lines = ext?.PolicyId is > 0
            ? await _context.AccountingJournalEntries.AsNoTracking()
                .Where(e => e.Id == ext.PolicyId.Value && !e.IsDeleted)
                .SelectMany(e => e.Items.Where(i => !i.IsDeleted))
                .OrderBy(i => i.LineNumber)
                .Select(i => new ExternalMaintenancePolicyLineDto(i.Id, i.LineNumber, i.AccountCode, i.AccountName, i.Debit, i.Credit, i.Reference, i.LineConcept))
                .ToListAsync(ct)
            : new List<ExternalMaintenancePolicyLineDto>();

        return new ExternalMaintenanceInvoiceLegacyDto(
            invoice.Id, invoice.CompanyId, ext?.ExternalRepairWorkOrderId ?? 0,
            ext?.UnitEconomicNumber ?? string.Empty, ext?.WorkOrderType ?? string.Empty,
            invoice.InvoiceSeries, invoice.InvoiceFolio, invoice.BeneficiaryId, invoice.VendorName,
            invoice.Subtotal, invoice.TaxIva, invoice.TaxRetIva, invoice.TaxRetIsr, invoice.TotalAmount,
            ext?.PolicyId, ext?.PolicyFolio, ext?.PolicyStatus ?? "PENDIENTE", invoice.Status,
            xmlWarning, lines, message);
    }
}
