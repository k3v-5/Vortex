using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<ApPaymentConfirmationsReportResultLegacyDto>> QueryApPaymentConfirmationsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? confirmationId = null,
        string? vendorName = null,
        string? paymentReference = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ApPaymentConfirmationsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default (brwReportePagosComprasConfirmacion.aspx.cs): 1st day of month .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.VendorPayablePaymentApplications
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(p => p.Invoice)
            .Where(p => !p.IsDeleted && p.CompanyId == companyId && p.PaymentDate >= start && p.PaymentDate <= end);

        if (confirmationId is > 0)
            query = query.Where(p => p.Id == confirmationId.Value || p.BankLayoutId == confirmationId.Value);

        if (!string.IsNullOrWhiteSpace(vendorName))
        {
            var term = vendorName.Trim();
            query = query.Where(p => p.Invoice != null && (p.Invoice.VendorName.Contains(term) || p.Invoice.VendorRfc.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(paymentReference))
        {
            var term = paymentReference.Trim();
            query = query.Where(p => p.PaymentReference.Contains(term) || (p.TreasuryTransactionFolio != null && p.TreasuryTransactionFolio.Contains(term)));
        }

        var items = await query
            .OrderByDescending(p => p.PaymentDate)
            .ThenByDescending(p => p.Id)
            .Select(p => new ApPaymentConfirmationItemLegacyDto(
                p.Id,
                p.VendorPayableInvoiceId,
                p.Invoice != null ? p.Invoice.InvoiceFolio : string.Empty,
                p.Invoice != null ? p.Invoice.VendorName : string.Empty,
                p.Invoice != null ? p.Invoice.VendorRfc : string.Empty,
                p.PaymentReference,
                p.TreasuryTransactionFolio ?? string.Empty,
                p.PaymentDate,
                p.AppliedAmountMxn,
                p.Status))
            .ToListAsync(ct);

        return Result<ApPaymentConfirmationsReportResultLegacyDto>.Success(
            new ApPaymentConfirmationsReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.AppliedAmountMxn),
                items));
    }
}
