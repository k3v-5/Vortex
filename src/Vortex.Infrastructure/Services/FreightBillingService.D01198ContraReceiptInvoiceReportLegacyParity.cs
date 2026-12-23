using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FreightBillingService
{
    public async Task<Result<ContraReceiptInvoiceReportResultLegacyDto>> QueryContraReceiptInvoicesReportLegacyAsync(
        int companyId,
        string? beneficiaryName = null,
        string? contraReceiptFolio = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ContraReceiptInvoiceReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.CustomerContraReceiptInvoices
            .AsNoTracking()
            .Include(i => i.CustomerContraReceipt)
            .Where(i => !i.IsDeleted
                && i.CompanyId == companyId
                && i.CustomerContraReceipt != null
                && !i.CustomerContraReceipt.IsDeleted);

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(i => i.CustomerContraReceipt!.ReceiptDateUtc >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(i => i.CustomerContraReceipt!.ReceiptDateUtc <= end);
        }

        if (!string.IsNullOrWhiteSpace(beneficiaryName))
        {
            var term = beneficiaryName.Trim();
            query = query.Where(i => i.CustomerContraReceipt!.CustomerName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(contraReceiptFolio))
        {
            var term = contraReceiptFolio.Trim();
            query = query.Where(i =>
                i.CustomerContraReceipt!.ContraReceiptFolio.Contains(term) ||
                i.CustomerContraReceiptId.ToString() == term);
        }

        var items = await query
            .OrderByDescending(i => i.CustomerContraReceipt!.ReceiptDateUtc)
            .ThenByDescending(i => i.Id)
            .Select(i => new ContraReceiptInvoiceReportItemLegacyDto(
                i.CustomerContraReceiptId,
                i.CustomerContraReceipt!.ContraReceiptFolio,
                i.CustomerContraReceipt.CustomerId,
                i.CustomerContraReceipt.CustomerName,
                i.CustomerContraReceipt.ReceiptDateUtc,
                i.FreightInvoiceId,
                i.InvoiceSeries,
                i.InvoiceFolio,
                i.Subtotal,
                i.VatAmount,
                i.RetentionVatAmount,
                i.TotalAmount,
                i.Status))
            .ToListAsync(ct);

        return Result<ContraReceiptInvoiceReportResultLegacyDto>.Success(
            new ContraReceiptInvoiceReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalAmount),
                items));
    }
}
