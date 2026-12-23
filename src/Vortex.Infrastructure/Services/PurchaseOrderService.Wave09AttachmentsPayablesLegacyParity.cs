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

public partial class PurchaseOrderService
{
    public async Task<Result<int>> AttachPurchaseOrderDocumentWave09Async(
        int companyId, ManagePurchaseOrderAttachmentWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var po = await _dbContext.PurchaseOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.PurchaseOrderId && p.CompanyId == companyId && !p.IsDeleted, ct);
        if (po == null)
            return Result<int>.Failure("Orden de compra no encontrada.", "PO_NOT_FOUND");

        var now = DateTime.UtcNow;
        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "ORDEN_COMPRA",
            EntityId = po.Id.ToString(),
            Folio = po.Folio,
            DocumentCategory = request.VisibleInPayables ? "CXP_OC_VISIBLE" : "OC_INTERNA",
            DocumentTypeName = "OrdenCompraAdjunto",
            FileName = request.FileName.Trim(),
            FilePath = request.StorageUrl.Trim(),
            ValidationStatus = "Vigente",
            ValidatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user,
            ValidationDate = now,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.DigitalAttachmentRecords.Add(doc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }

    public async Task<Result<IReadOnlyList<string>>> GetVendorPaymentAuditSummaryWave09Async(
        int companyId, CancellationToken ct = default)
    {
        var items = await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted)
            .OrderByDescending(v => v.CreatedAtUtc)
            .Take(50)
            .Select(v => $"{v.InvoiceFolio}|{v.VendorName}|{v.Status}")
            .ToListAsync(ct);

        return Result<IReadOnlyList<string>>.Success(items);
    }
}
