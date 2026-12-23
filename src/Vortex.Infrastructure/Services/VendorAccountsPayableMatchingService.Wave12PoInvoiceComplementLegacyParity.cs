using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<string>> UnlinkOrRemoveVendorInvoiceWithReasonWave12Async(
        int companyId, VendorInvoiceUnlinkReasonWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var inv = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(v => v.Id == request.VendorPayableInvoiceId && v.CompanyId == companyId && !v.IsDeleted, ct);
        if (inv == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "INVOICE_NOT_FOUND");

        var now = DateTime.UtcNow;
        if (request.RemoveInvoice)
        {
            inv.IsDeleted = true;
            inv.DeletedAtUtc = now;
            inv.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            inv.Status = "CANCELLED";
        }
        else
        {
            inv.Status = "UNLINKED";
        }

        _dbContext.DigitalAttachmentRecords.Add(new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "MOTIVO_CXP_FACTURA",
            EntityId = inv.Id.ToString(),
            Folio = inv.InvoiceFolio,
            DocumentCategory = "ObservacionFacturaProveedor",
            DocumentTypeName = request.UnlinkReason.Trim(),
            FileName = "motivo.txt",
            FilePath = "/cxp-motivos",
            Notes = request.Observations,
            ValidationStatus = "Vigente",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        });

        inv.UpdatedAtUtc = now;
        inv.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Motivo registrado para factura {inv.InvoiceFolio}.");
    }

    public async Task<Result<string>> LinkPurchaseOrderInvoiceWave12Async(
        int companyId, LinkPurchaseOrderInvoiceWave12Request request, string user = "system", CancellationToken ct = default)
    {
        if (!request.AccountingPeriodIsOpen)
        {
            return Result<string>.Failure(
                "Ocurrió un error, Verifique que los periodos se encuentren abiertos, contacte a soporte.",
                "ACCOUNTING_PERIOD_CLOSED");
        }

        var po = await _dbContext.PurchaseOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.PurchaseOrderId && p.CompanyId == companyId && !p.IsDeleted, ct);
        var inv = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(v => v.Id == request.VendorPayableInvoiceId && v.CompanyId == companyId && !v.IsDeleted, ct);
        if (po == null || inv == null)
            return Result<string>.Failure("Ocurrrío un error al obtener datos de la factura.", "PO_OR_INVOICE_NOT_FOUND");

        inv.Status = $"OC_LIGADA:{po.Folio}";
        inv.UpdatedAtUtc = DateTime.UtcNow;
        inv.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Factura {inv.InvoiceFolio} ligada a orden de compra {po.Folio}.");
    }

    public async Task<Result<string>> ManagePurchasePaymentComplementWave12Async(
        int companyId, ManagePurchasePaymentComplementWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var inv = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(v => v.Id == request.VendorPayableInvoiceId && v.CompanyId == companyId && !v.IsDeleted, ct);
        if (inv == null)
            return Result<string>.Failure("Factura de compra no encontrada.", "INVOICE_NOT_FOUND");

        var now = DateTime.UtcNow;
        if (request.IsRemove)
        {
            inv.PaidAmount = Math.Max(0m, inv.PaidAmount - request.PaidAmount);
            inv.CurrentBalance = Math.Max(0m, inv.TotalAmount - inv.PaidAmount);
            inv.Status = "REGISTERED";
        }
        else
        {
            inv.PaidAmount += request.PaidAmount;
            inv.CurrentBalance = Math.Max(0m, inv.TotalAmount - inv.PaidAmount);
            inv.Status = inv.CurrentBalance <= 0m ? "PAID" : "PARTIALLY_PAID";
            inv.PaymentDate = now;
        }
        inv.UpdatedAtUtc = now;
        inv.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Complemento {request.PaymentComplementUuid} {(request.IsRemove ? "desligado" : "aplicado")} en {inv.InvoiceFolio}.");
    }
}
