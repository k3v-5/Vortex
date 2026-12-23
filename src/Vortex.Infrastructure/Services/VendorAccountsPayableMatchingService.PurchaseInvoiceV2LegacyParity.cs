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

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<VendorPurchaseInvoiceV2LegacyDto>> GetPurchaseInvoiceV2LegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var invoice = await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == id && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure($"Factura de compra #{id} no encontrada.");

        return Result<VendorPurchaseInvoiceV2LegacyDto>.Success(
            await BuildV2LegacyDtoAsync(invoice, null, string.Empty, ct));
    }

    public async Task<Result<VendorPurchaseInvoiceV2LegacyDto>> SavePurchaseInvoiceV2LegacyAsync(
        SavePurchaseInvoiceV2LegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("Debe especificar una empresa válida.");

        if (string.IsNullOrWhiteSpace(request.ConceptNotes))
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("Concepto de la CXP es requerido!");

        var policyClosed = await _dbContext.ErpAccountingPeriods.AnyAsync(
            p => p.CompanyId == request.CompanyId
                 && p.FiscalYear == request.PolicyDateUtc.Year
                 && p.PeriodMonth == request.PolicyDateUtc.Month
                 && p.IsClosed
                 && !p.IsDeleted,
            ct);
        if (policyClosed)
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("No existe periodo abierto para la fecha de la poliza.");

        var series = (request.Series ?? string.Empty).Trim().ToUpperInvariant();
        var folio = (request.Folio ?? string.Empty).Trim();
        var rfc = (request.VendorRfc ?? string.Empty).Trim().ToUpperInvariant();

        var duplicateExists = await _dbContext.VendorPayableInvoices.AnyAsync(
            i => i.CompanyId == request.CompanyId
                 && i.BeneficiaryId == request.BeneficiaryId
                 && i.InvoiceSeries == series
                 && i.InvoiceFolio == folio
                 && i.Id != request.Id
                 && !i.IsDeleted,
            ct);
        if (duplicateExists)
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("Existe otra CxP que hace referencia a la misma factura.");

        if (!request.IsWithoutXml && !request.HasXml && !request.IsVendorExemptFromXml)
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("La CxP requiere de un CFDI .");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var currencyRaw = (request.Currency ?? "MXN").Trim().ToUpperInvariant();
        var currency = currencyRaw == "MNX" ? "MXN" : currencyRaw;
        var fxRate = request.ExchangeRate <= 0m && currency == "MXN" ? 1.0m : (request.ExchangeRate > 0m ? request.ExchangeRate : 1.0m);

        VendorPayableInvoice? invoice;
        if (request.Id > 0)
        {
            invoice = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == request.Id && !i.IsDeleted, ct);
            if (invoice == null)
                return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure($"Factura de compra #{request.Id} no encontrada.");
        }
        else
        {
            invoice = new VendorPayableInvoice
            {
                CompanyId = request.CompanyId,
                BeneficiaryId = request.BeneficiaryId,
                VendorRfc = rfc,
                VendorName = request.VendorName.Trim().ToUpperInvariant(),
                InvoiceSeries = series,
                InvoiceFolio = folio,
                UuidFiscal = request.UuidFiscal?.Trim().ToUpperInvariant(),
                IssueDate = request.DocumentDateUtc ?? request.PolicyDateUtc,
                DueDate = (request.DocumentDateUtc ?? request.PolicyDateUtc).AddDays(30),
                ReceptionDate = DateTime.UtcNow,
                Status = "REGISTERED",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.VendorPayableInvoices.Add(invoice);
        }

        invoice.Currency = currency;
        invoice.ExchangeRate = fxRate;
        invoice.Subtotal = request.Subtotal;
        invoice.TaxIva = request.TaxIva;
        invoice.TaxRetIva = request.TaxRetIva;
        invoice.TaxRetIsr = request.TaxRetIsr;
        invoice.TotalAmount = request.TotalAmount;
        invoice.CurrentBalance = Math.Max(0m, request.TotalAmount - invoice.PaidAmount);
        invoice.ExpenseConceptId = request.ExpenseConceptId;
        invoice.HasXml = request.HasXml;
        invoice.IsWithoutXml = request.IsWithoutXml;
        invoice.PaymentMethodSat = request.PaymentMethodSat;
        invoice.PaymentFormSat = request.PaymentFormSat;
        invoice.Notes = request.ConceptNotes.Trim().ToUpperInvariant();
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var legacyExt = await GetOrCreateLegacyExtensionAsync(invoice, actor, ct);
        legacyExt.PurchaseOrderId = request.PurchaseOrderId;
        legacyExt.MaintenanceWorkOrderId = request.ExternalMaintenanceOrderId;
        legacyExt.PolicyDateUtc = request.PolicyDateUtc;
        legacyExt.DocumentDateUtc = request.DocumentDateUtc ?? request.PolicyDateUtc;
        legacyExt.VendorAccountType = request.VendorAccountType?.Trim().ToUpperInvariant();
        legacyExt.BeneficiaryBankAccountId = request.BeneficiaryBankAccountId;
        legacyExt.SubtotalModified = request.SubtotalModified;
        legacyExt.CfdiAdjustmentAmount = request.CfdiAdjustmentAmount;
        legacyExt.IsPaidWithPettyCash = request.IsPaidWithPettyCash;
        legacyExt.XmlReadMode = (request.XmlReadMode ?? string.Empty).Trim().ToUpperInvariant();
        legacyExt.ConceptNotes = request.ConceptNotes.Trim().ToUpperInvariant();

        var v2Link = await GetOrCreateV2LinkExtensionAsync(invoice.CompanyId, invoice.Id, actor, ct);
        v2Link.WarehouseReceiptId = request.WarehouseReceiptId;
        v2Link.ExternalMaintenanceOrderId = request.ExternalMaintenanceOrderId;
        v2Link.XmlDocumentId = request.XmlDocumentId;
        v2Link.PdfDocumentId = request.PdfDocumentId;
        v2Link.AccountingConceptAccountId = request.AccountingConceptAccountId;
        await _dbContext.SaveChangesAsync(ct);

        var warning = EvaluateXmlMismatchWarning(new SaveVendorPurchaseInvoiceLegacyRequest(
            request.Id, request.CompanyId, series, folio, request.BeneficiaryId,
            rfc, request.VendorName, request.DocumentDateUtc, request.PolicyDateUtc, null,
            request.PurchaseOrderId, request.ExternalMaintenanceOrderId, request.ExpenseConceptId, request.ConceptNotes,
            request.VendorAccountType, request.BeneficiaryBankAccountId, request.Subtotal, request.TaxIva, request.TaxRetIva,
            request.TaxRetIsr, request.TotalAmount, request.SubtotalModified, request.CfdiAdjustmentAmount, currency,
            fxRate, request.PaymentMethodSat, request.PaymentFormSat, request.UuidFiscal, request.HasXml,
            request.IsWithoutXml, request.IsVendorExemptFromXml, request.IsPaidWithPettyCash, legacyExt.XmlReadMode,
            request.XmlSubtotal, request.XmlTotal, request.FuelSupplementSubtotal, request.FuelSupplementTotal, request.User));

        return Result<VendorPurchaseInvoiceV2LegacyDto>.Success(
            await BuildV2LegacyDtoAsync(invoice, warning, "Datos de Factura Guardado", ct));
    }

    public async Task<Result<VendorPurchaseInvoiceV2LegacyDto>> RemovePurchaseInvoiceTaxLegacyAsync(
        int invoiceId,
        RemovePurchaseInvoiceTaxLegacyRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == invoiceId && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        switch ((request.TaxType ?? string.Empty).Trim().ToUpperInvariant())
        {
            case "IVA":
                invoice.TaxIva = 0m;
                break;
            case "RET_IVA":
                invoice.TaxRetIva = 0m;
                break;
            case "RET_ISR":
                invoice.TaxRetIsr = 0m;
                break;
            default:
                return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        invoice.TotalAmount = Math.Round(invoice.Subtotal + invoice.TaxIva - invoice.TaxRetIva - invoice.TaxRetIsr, 2);
        invoice.CurrentBalance = Math.Max(0m, invoice.TotalAmount - invoice.PaidAmount);
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorPurchaseInvoiceV2LegacyDto>.Success(
            await BuildV2LegacyDtoAsync(invoice, null, "Impuesto Eliminado.", ct));
    }

    public async Task<Result<string>> DeletePurchaseInvoiceV2LegacyAsync(
        int companyId,
        int invoiceId,
        string? user,
        CancellationToken ct = default)
    {
        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == invoiceId && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<string>.Failure("El registro no fue Cancelado! intente mas tarde o llame a soporte por favor.");

        var v2Link = await _dbContext.PurchaseInvoiceV2LinkExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.VendorPayableInvoiceId == invoiceId && !e.IsDeleted, ct);

        var hasWarehouseEntry = (v2Link?.WarehouseReceiptId ?? 0) > 0
            || await _dbContext.WarehouseReceiptAdjustmentRecords.AnyAsync(
                w => w.CompanyId == companyId
                     && !w.IsDeleted
                     && w.Status != "CANCELADO"
                     && w.InvoiceSeries == invoice.InvoiceSeries
                     && w.InvoiceFolio == invoice.InvoiceFolio
                     && (!w.SupplierId.HasValue || w.SupplierId == invoice.BeneficiaryId), ct);
        if (hasWarehouseEntry)
            return Result<string>.Failure("No es posible cancelar CXP ya que tiene una entrada a almacen activa");

        var hasScheduledPayment = await _dbContext.PaymentSchedulingItems.AnyAsync(
            p => p.CompanyId == companyId && p.SupplierInvoiceId == invoiceId && p.PaymentStatus != "CANCELADO" && !p.IsDeleted, ct);
        if (hasScheduledPayment)
            return Result<string>.Failure("No se puede cancelar, ya que tiene pago(s) programado(s)");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        invoice.IsDeleted = true;
        invoice.DeletedAtUtc = DateTime.UtcNow;
        invoice.DeletedBy = actor;
        if (v2Link != null)
        {
            v2Link.IsDeleted = true;
            v2Link.DeletedAtUtc = DateTime.UtcNow;
            v2Link.DeletedBy = actor;
        }
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{invoiceId}</b> fue Cancelado!.");
    }

    public async Task<Result<VendorPurchaseInvoiceV2LegacyDto>> RegeneratePurchaseInvoicePolicyDetailV2Async(
        int invoiceId,
        RegeneratePayablePolicyLegacyRequest request,
        CancellationToken ct = default)
    {
        if (invoiceId <= 0)
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("Debe guardar primero la CXP con CFDI seleccionado!");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == invoiceId && !i.IsDeleted, ct);
        if (invoice == null || (!invoice.HasXml && string.IsNullOrWhiteSpace(invoice.UuidFiscal)))
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("Ocurrio un Problema al intentar regenerar, asegurese de que la CxP tiene un CFDI asignado.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var obs = string.IsNullOrWhiteSpace(request.Observations) ? invoice.Notes ?? "CXP" : request.Observations.Trim().ToUpperInvariant();
        var legacyExt = await GetOrCreateLegacyExtensionAsync(invoice, actor, ct);
        var v2Link = await GetOrCreateV2LinkExtensionAsync(invoice.CompanyId, invoice.Id, actor, ct);

        var entryDate = legacyExt.PolicyDateUtc;
        var folio = $"POL-CXP2-{invoice.Id:D6}";
        var entry = new AccountingJournalEntry
        {
            CompanyId = invoice.CompanyId,
            Folio = folio,
            Series = "EGR",
            EntryType = JournalEntryType.Egreso,
            EntryDateUtc = entryDate,
            FiscalYear = entryDate.Year,
            FiscalMonth = entryDate.Month,
            Concept = obs,
            TotalDebits = invoice.Subtotal + invoice.TaxIva,
            TotalCredits = invoice.TotalAmount + invoice.TaxRetIva + invoice.TaxRetIsr,
            Status = JournalEntryStatus.Draft,
            SourceModule = "VendorPayableV2",
            SourceEntityId = invoice.Id,
            BeneficiaryName = invoice.VendorName,
            CryptographicHash = SecurityHelper.ComputeSha256Hash($"{invoice.CompanyId}|{folio}|{invoice.TotalAmount}"),
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow,
            Items = new List<AccountingJournalEntryItem>
            {
                new() { LineNumber = 1, AccountCode = request.AccountTypeCode ?? "501-01", AccountName = "GASTO / COMPRA", Debit = invoice.Subtotal, Credit = 0m, Reference = $"{invoice.InvoiceSeries}-{invoice.InvoiceFolio}", LineConcept = obs, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow },
                new() { LineNumber = 2, AccountCode = "119-01", AccountName = "IVA ACREDITABLE", Debit = invoice.TaxIva, Credit = 0m, Reference = $"{invoice.InvoiceSeries}-{invoice.InvoiceFolio}", LineConcept = obs, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow },
                new() { LineNumber = 3, AccountCode = "201-01", AccountName = invoice.VendorName, Debit = 0m, Credit = invoice.TotalAmount + invoice.TaxRetIva + invoice.TaxRetIsr, Reference = $"{invoice.InvoiceSeries}-{invoice.InvoiceFolio}", LineConcept = obs, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow }
            }
        };
        _dbContext.AccountingJournalEntries.Add(entry);
        await _dbContext.SaveChangesAsync(ct);

        v2Link.PolicyId = entry.Id;
        v2Link.PolicyFolio = folio;
        v2Link.PolicyStatus = "BORRADOR";
        legacyExt.PolicyId = entry.Id;
        legacyExt.PolicyFolio = folio;
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorPurchaseInvoiceV2LegacyDto>.Success(
            await BuildV2LegacyDtoAsync(invoice, null, "Detalle Regenerado!", ct));
    }

    public async Task<Result<VendorPurchaseInvoiceV2LegacyDto>> PostPurchaseInvoiceV2PolicyAsync(
        int invoiceId,
        PostVendorPayablePolicyRequest request,
        CancellationToken ct = default)
    {
        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == invoiceId && !i.IsDeleted, ct);
        if (invoice == null)
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure($"Factura de compra #{invoiceId} no encontrada.");
        if (string.IsNullOrWhiteSpace(invoice.Notes))
            return Result<VendorPurchaseInvoiceV2LegacyDto>.Failure("Concepto de la CXP es requerido!");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var legacyExt = await GetOrCreateLegacyExtensionAsync(invoice, actor, ct);
        var v2Link = await GetOrCreateV2LinkExtensionAsync(invoice.CompanyId, invoice.Id, actor, ct);
        v2Link.PolicyFolio ??= $"POL-CXP2-{invoice.Id:D6}";
        v2Link.PolicyStatus = "APLICADA";
        legacyExt.PolicyFolio = v2Link.PolicyFolio;
        legacyExt.AccountingStatus = "POLIZA_APLICADA";
        invoice.Status = "AUTHORIZED";
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorPurchaseInvoiceV2LegacyDto>.Success(
            await BuildV2LegacyDtoAsync(invoice, null, "Poliza Aplicada.", ct));
    }

    private async Task<PurchaseInvoiceV2LinkExtension> GetOrCreateV2LinkExtensionAsync(int companyId, int invoiceId, string actor, CancellationToken ct)
    {
        var link = await _dbContext.PurchaseInvoiceV2LinkExtensions
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.VendorPayableInvoiceId == invoiceId && !x.IsDeleted, ct);
        if (link != null) return link;

        link = new PurchaseInvoiceV2LinkExtension { CompanyId = companyId, VendorPayableInvoiceId = invoiceId, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow };
        _dbContext.PurchaseInvoiceV2LinkExtensions.Add(link);
        return link;
    }

    private async Task<VendorPurchaseInvoiceV2LegacyDto> BuildV2LegacyDtoAsync(VendorPayableInvoice invoice, string? xmlWarning, string message, CancellationToken ct)
    {
        var link = await _dbContext.PurchaseInvoiceV2LinkExtensions.AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == invoice.CompanyId && x.VendorPayableInvoiceId == invoice.Id && !x.IsDeleted, ct);
        return new VendorPurchaseInvoiceV2LegacyDto(
            invoice.Id, invoice.CompanyId, invoice.InvoiceSeries, invoice.InvoiceFolio, invoice.BeneficiaryId,
            invoice.VendorRfc, invoice.VendorName, link?.WarehouseReceiptId, link?.ExternalMaintenanceOrderId,
            invoice.Subtotal, invoice.TaxIva, invoice.TaxRetIva, invoice.TaxRetIsr, invoice.TotalAmount,
            invoice.Currency, invoice.ExchangeRate, link?.PolicyId, link?.PolicyFolio, link?.PolicyStatus ?? "PENDIENTE",
            invoice.Status, xmlWarning, message);
    }
}
