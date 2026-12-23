using System;
using System.Collections.Generic;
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
    public async Task<Result<ExternalMaintenanceInvoiceLegacyDto>> RegenerateExternalMaintenancePolicyLegacyAsync(
        int invoiceId,
        RegeneratePayablePolicyLegacyRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _context.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == invoiceId && !i.IsDeleted, ct);
        var ext = invoice == null ? null : await _context.ExternalMaintenanceInvoiceExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.VendorPayableInvoiceId == invoiceId && !e.IsDeleted, ct);
        if (invoice == null || ext == null || (!invoice.HasXml && string.IsNullOrWhiteSpace(invoice.UuidFiscal)))
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("Ocurrio un Problema al intentar regenerar, asegurese de que la CxP tiene un CFDI asignado.");

        if (ext.PolicyStatus == "APLICADA")
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("No es posible regenerar el detalle porque la poliza ya esta APLICADA.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var obs = string.IsNullOrWhiteSpace(request.Observations) ? invoice.Notes ?? "MTTO EXTERNO" : request.Observations.Trim().ToUpperInvariant();
        var folio = $"POL-MTTO-{invoice.Id:D6}";
        var entry = new AccountingJournalEntry
        {
            CompanyId = invoice.CompanyId,
            Folio = folio,
            Series = "EGR",
            EntryType = JournalEntryType.Egreso,
            EntryDateUtc = ext.PolicyDateUtc,
            FiscalYear = ext.PolicyDateUtc.Year,
            FiscalMonth = ext.PolicyDateUtc.Month,
            Concept = obs,
            TotalDebits = invoice.Subtotal + invoice.TaxIva,
            TotalCredits = invoice.TotalAmount + invoice.TaxRetIva + invoice.TaxRetIsr,
            Status = JournalEntryStatus.Draft,
            SourceModule = "ExternalMaintenance",
            SourceEntityId = invoice.Id,
            BeneficiaryName = invoice.VendorName,
            CryptographicHash = SecurityHelper.ComputeSha256Hash($"{invoice.CompanyId}|{folio}|{invoice.TotalAmount}"),
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow,
            Items = new List<AccountingJournalEntryItem>
            {
                new() { LineNumber = 1, AccountCode = "501-MTTO", AccountName = "MANTENIMIENTO EXTERNO", Debit = invoice.Subtotal, Credit = 0m, Reference = $"{invoice.InvoiceSeries}-{invoice.InvoiceFolio}", LineConcept = obs, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow },
                new() { LineNumber = 2, AccountCode = "119-01", AccountName = "IVA ACREDITABLE", Debit = invoice.TaxIva, Credit = 0m, Reference = $"{invoice.InvoiceSeries}-{invoice.InvoiceFolio}", LineConcept = obs, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow },
                new() { LineNumber = 3, AccountCode = "201-01", AccountName = invoice.VendorName, Debit = 0m, Credit = invoice.TotalAmount + invoice.TaxRetIva + invoice.TaxRetIsr, Reference = $"{invoice.InvoiceSeries}-{invoice.InvoiceFolio}", LineConcept = obs, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow }
            }
        };
        _context.AccountingJournalEntries.Add(entry);
        await _context.SaveChangesAsync(ct);

        ext.PolicyId = entry.Id;
        ext.PolicyFolio = folio;
        ext.PolicyStatus = "PENDIENTE";
        await _context.SaveChangesAsync(ct);

        return Result<ExternalMaintenanceInvoiceLegacyDto>.Success(
            await BuildExternalInvoiceDtoAsync(invoice, null, "Detalle Regenerado!", ct));
    }

    public async Task<Result<ExternalMaintenanceInvoiceLegacyDto>> PostAndApplyExternalMaintenancePolicyLegacyAsync(
        int invoiceId,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        var invoice = await _context.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == invoiceId && !i.IsDeleted, ct);
        var ext = invoice == null ? null : await _context.ExternalMaintenanceInvoiceExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.VendorPayableInvoiceId == invoiceId && !e.IsDeleted, ct);
        if (invoice == null || ext == null)
            return Result<ExternalMaintenanceInvoiceLegacyDto>.Failure("El registro no fue Actualizado! intente mas tarde o llame a soporte por favor.");

        ext.PolicyFolio ??= $"POL-MTTO-{invoice.Id:D6}";
        ext.PolicyStatus = "APLICADA";
        ext.AuthorizerUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        invoice.Status = "AUTHORIZED";
        if (ext.PolicyId.HasValue)
        {
            var entry = await _context.AccountingJournalEntries.FirstOrDefaultAsync(e => e.Id == ext.PolicyId.Value && !e.IsDeleted, ct);
            if (entry != null) entry.Status = JournalEntryStatus.Applied;
        }
        await _context.SaveChangesAsync(ct);

        return Result<ExternalMaintenanceInvoiceLegacyDto>.Success(
            await BuildExternalInvoiceDtoAsync(invoice, null, "Poliza Aplicada.", ct));
    }

    public async Task<Result<string>> DeleteExternalMaintenanceInvoiceLegacyAsync(
        int companyId,
        int invoiceId,
        string? user,
        CancellationToken ct = default)
    {
        var invoice = await _context.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == invoiceId && !i.IsDeleted, ct);
        var ext = invoice == null ? null : await _context.ExternalMaintenanceInvoiceExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.VendorPayableInvoiceId == invoiceId && !e.IsDeleted, ct);
        if (invoice == null || (ext != null && ext.PolicyStatus == "APLICADA"))
            return Result<string>.Failure("El registro no fue Cancelado! intente mas tarde o llame a soporte por favor.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        invoice.IsDeleted = true;
        invoice.DeletedAtUtc = DateTime.UtcNow;
        invoice.DeletedBy = actor;
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
        }
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{invoiceId}</b> fue Cancelado!.");
    }
}
