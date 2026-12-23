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

public partial class VendorInvoicingService
{
    public async Task<Result<IReadOnlyList<PendingVendorInvoiceProcessItemLegacyDto>>> QueryVendorInvoicesToProcessLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? fiscalUuid = null,
        string? invoiceFolio = null,
        string? series = null,
        string? vendorRfc = null,
        string? vendorName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PendingVendorInvoiceProcessItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var today = DateTime.UtcNow.Date;
        var from = startDateUtc?.Date ?? today.AddDays(-7);
        var to = endDateUtc?.Date ?? today;
        if (from > to)
            return Result<IReadOnlyList<PendingVendorInvoiceProcessItemLegacyDto>>.Failure("La fecha inicial no puede ser mayor a la fecha final.", "INVALID_DATE_RANGE");

        var query = _dbContext.VendorTaxInvoices
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && i.IssuedAtUtc >= from && i.IssuedAtUtc < to.AddDays(1));

        if (!string.IsNullOrWhiteSpace(fiscalUuid))
            query = query.Where(i => i.FiscalUuid.ToUpper().Contains(fiscalUuid.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(invoiceFolio))
            query = query.Where(i => i.InvoiceFolio.ToUpper().Contains(invoiceFolio.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(series))
            query = query.Where(i => i.Series.ToUpper().Contains(series.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(vendorRfc))
            query = query.Where(i => i.VendorRfc.ToUpper().Contains(vendorRfc.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(vendorName))
            query = query.Where(i => i.VendorLegalName.ToUpper().Contains(vendorName.Trim().ToUpperInvariant()));

        var invoices = await query.OrderByDescending(i => i.IssuedAtUtc).ThenByDescending(i => i.Id).ToListAsync(ct);

        var processedUuids = await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.UuidFiscal != null && c.UuidFiscal != string.Empty)
            .Select(c => c.UuidFiscal!.ToUpper())
            .ToListAsync(ct);
        var uuidSet = processedUuids.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var result = invoices.Select(i => new PendingVendorInvoiceProcessItemLegacyDto(
            i.Id, i.CompanyId, i.VendorId, i.VendorRfc, i.VendorLegalName,
            i.Series, i.InvoiceFolio, i.FiscalUuid, i.IssuedAtUtc,
            i.SubtotalAmount, i.IvaAmount, i.TotalAmount, i.ApprovalStatus.ToString(),
            uuidSet.Contains(i.FiscalUuid) || i.ApprovalStatus == VendorInvoiceApprovalStatus.Contabilizada)).ToList();

        return Result<IReadOnlyList<PendingVendorInvoiceProcessItemLegacyDto>>.Success(result);
    }

    public async Task<Result<ProcessVendorInvoicesBatchResultLegacyDto>> ProcessVendorInvoicesBatchLegacyAsync(
        ProcessVendorInvoicesBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ProcessVendorInvoicesBatchResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.VendorTaxInvoiceIds is null || request.VendorTaxInvoiceIds.Count == 0)
            return Result<ProcessVendorInvoicesBatchResultLegacyDto>.Failure("No se seleccionó ninguna factura para procesar.", "NO_INVOICES_SELECTED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var distinctIds = request.VendorTaxInvoiceIds.Distinct().ToList();

        var existingCxpUuids = (await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(c => c.CompanyId == request.CompanyId && !c.IsDeleted && c.UuidFiscal != null && c.UuidFiscal != string.Empty)
            .Select(c => c.UuidFiscal!.ToUpper())
            .ToListAsync(ct)).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var nextVoucherFolio = (await _dbContext.JournalVouchers
            .AsNoTracking()
            .Where(v => v.CompanyId == request.CompanyId)
            .Select(v => (int?)v.Folio)
            .MaxAsync(ct) ?? 0) + 1;

        var invoices = await _dbContext.VendorTaxInvoices
            .Where(i => i.CompanyId == request.CompanyId && !i.IsDeleted && distinctIds.Contains(i.Id))
            .ToDictionaryAsync(i => i.Id, ct);

        var rowResults = new List<ProcessVendorInvoiceRowResultLegacyDto>();
        int succeeded = 0;

        foreach (var id in distinctIds)
        {
            if (!invoices.TryGetValue(id, out var inv) || inv.ApprovalStatus == VendorInvoiceApprovalStatus.Rechazada || inv.TotalAmount <= 0m)
            {
                rowResults.Add(new(id, inv?.FiscalUuid ?? string.Empty, null, null, null, "Error", -2,
                    "No se pudo crear la CXP. Código de error: La factura no es válida para crear una CXP."));
                continue;
            }
            if (inv.VendorId <= 0 && string.IsNullOrWhiteSpace(inv.VendorRfc))
            {
                rowResults.Add(new(id, inv.FiscalUuid, null, null, null, "Error", -3,
                    "No se pudo crear la CXP. Código de error: No se encontró el proveedor asociado a la factura."));
                continue;
            }
            if ((!string.IsNullOrWhiteSpace(inv.FiscalUuid) && existingCxpUuids.Contains(inv.FiscalUuid))
                || inv.ApprovalStatus == VendorInvoiceApprovalStatus.Contabilizada)
            {
                rowResults.Add(new(id, inv.FiscalUuid, null, null, null, "Error", -1,
                    "No se pudo crear la CXP. Código de error: La factura ya fue procesada previamente."));
                continue;
            }

            var cxp = new VendorPayableInvoice
            {
                CompanyId = request.CompanyId,
                BeneficiaryId = inv.VendorId,
                VendorRfc = inv.VendorRfc,
                VendorName = inv.VendorLegalName,
                InvoiceSeries = inv.Series,
                InvoiceFolio = inv.InvoiceFolio,
                UuidFiscal = inv.FiscalUuid,
                IssueDate = inv.IssuedAtUtc,
                DueDate = inv.IssuedAtUtc.AddDays(30),
                ReceptionDate = now,
                ApprovalDate = now,
                Currency = string.IsNullOrWhiteSpace(inv.CurrencyCode) ? "MXN" : inv.CurrencyCode,
                ExchangeRate = inv.ExchangeRate > 0m ? inv.ExchangeRate : 1m,
                Subtotal = inv.SubtotalAmount,
                TaxIva = inv.IvaAmount,
                TaxRetIva = inv.IvaWithholdingAmount,
                TaxRetIsr = inv.IsrWithholdingAmount,
                TotalAmount = inv.TotalAmount,
                CurrentBalance = inv.TotalAmount,
                PaidAmount = 0m,
                Status = "REGISTERED",
                ExpenseConceptId = 2,
                ExpenseConceptName = "COMPRA DE ARTICULOS Y SERVICIOS",
                PaymentMethodSat = inv.PaymentMethod.ToString(),
                PaymentFormSat = inv.PaymentFormCode,
                Notes = "GENERADO MASIVAMENTE DESDE brwProcesarFacturasProveedor",
                AuthorizedBy = actor,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.VendorPayableInvoices.Add(cxp);
            await _dbContext.SaveChangesAsync(ct);

            if (!string.IsNullOrWhiteSpace(inv.FiscalUuid))
                existingCxpUuids.Add(inv.FiscalUuid);

            if (request.AccountingEnabled)
            {
                var voucher = new JournalVoucher
                {
                    CompanyId = request.CompanyId,
                    FiscalYear = now.Year,
                    PeriodNumber = now.Month,
                    VoucherType = "DIARIO",
                    Series = "PLZ",
                    Folio = nextVoucherFolio++,
                    Concept = $"PROVISION FACTURA PROVEEDOR {inv.Series}{inv.InvoiceFolio}",
                    VoucherDateUtc = now,
                    TotalDebits = inv.TotalAmount,
                    TotalCredits = inv.TotalAmount,
                    IsBalanced = true,
                    Status = "APLICADA",
                    Beneficiary = inv.VendorLegalName,
                    BeneficiaryType = "PROVEEDOR",
                    SourceModule = "CXP",
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                _dbContext.JournalVouchers.Add(voucher);
                await _dbContext.SaveChangesAsync(ct);

                var voucherFolio = $"{voucher.Series}-{voucher.Folio}";
                inv.ApprovalStatus = VendorInvoiceApprovalStatus.Contabilizada;
                inv.AccountingJournalEntryId = voucher.Id;
                inv.AccountingJournalEntryFolio = voucherFolio;
                inv.UpdatedAtUtc = now;
                inv.UpdatedBy = actor;
                await _dbContext.SaveChangesAsync(ct);

                succeeded++;
                rowResults.Add(new(inv.Id, inv.FiscalUuid, cxp.Id, voucher.Id, voucherFolio, "Procesado", null,
                    "CXP y Póliza generadas y aplicadas correctamente."));
            }
            else
            {
                inv.ApprovalStatus = VendorInvoiceApprovalStatus.Aprobada;
                inv.UpdatedAtUtc = now;
                inv.UpdatedBy = actor;
                await _dbContext.SaveChangesAsync(ct);

                succeeded++;
                rowResults.Add(new(inv.Id, inv.FiscalUuid, cxp.Id, null, null, "Procesado", null,
                    "CXP generada correctamente (Contabilidad no habilitada)."));
            }
        }

        return Result<ProcessVendorInvoicesBatchResultLegacyDto>.Success(new ProcessVendorInvoicesBatchResultLegacyDto(
            distinctIds.Count, succeeded, distinctIds.Count - succeeded,
            $"Procesamiento finalizado. {succeeded} de {distinctIds.Count} facturas procesadas con éxito.",
            rowResults));
    }
}
