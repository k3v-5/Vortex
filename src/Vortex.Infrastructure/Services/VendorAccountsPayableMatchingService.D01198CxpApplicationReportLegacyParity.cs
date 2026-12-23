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
    public async Task<Result<CxpPaymentApplicationReportResultLegacyDto>> QueryCxpPaymentApplicationsReportLegacyAsync(
        int companyId,
        int? bankLayoutOrVoucherId = null,
        int? beneficiaryId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CxpPaymentApplicationReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.VendorPayablePaymentApplications
            .AsNoTracking()
            .Include(a => a.Invoice)
            .Where(a => !a.IsDeleted && a.CompanyId == companyId && a.Status != "CANCELADA");

        if (bankLayoutOrVoucherId is > 0)
            query = query.Where(a => a.BankLayoutId == bankLayoutOrVoucherId.Value);

        if (beneficiaryId is > 0)
            query = query.Where(a => a.Invoice != null && a.Invoice.BeneficiaryId == beneficiaryId.Value);

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(a => a.PaymentDate >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(a => a.PaymentDate <= end);
        }

        var items = await query
            .OrderByDescending(a => a.PaymentDate)
            .ThenByDescending(a => a.Id)
            .Select(a => new CxpPaymentApplicationReportItemLegacyDto(
                a.Id,
                a.VendorPayableInvoiceId,
                a.Invoice != null ? a.Invoice.BeneficiaryId : 0,
                a.Invoice != null ? a.Invoice.VendorName : string.Empty,
                a.Invoice != null ? a.Invoice.InvoiceSeries + a.Invoice.InvoiceFolio : string.Empty,
                a.PaymentReference,
                a.PaymentDate,
                a.AppliedAmount,
                a.ExchangeRate,
                a.AppliedAmountMxn,
                a.PaymentType,
                a.BankLayoutId,
                a.TreasuryTransactionFolio,
                a.Status))
            .ToListAsync(ct);

        return Result<CxpPaymentApplicationReportResultLegacyDto>.Success(
            new CxpPaymentApplicationReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.AppliedAmount),
                items.Sum(i => i.AppliedAmountMxn),
                items));
    }
}
