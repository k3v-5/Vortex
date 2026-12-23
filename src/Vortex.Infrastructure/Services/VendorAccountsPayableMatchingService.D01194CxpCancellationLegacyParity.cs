using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<PayableInvoiceCancellationReportResultLegacyDto>> QueryPayableInvoicesForCancellationReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? supplierSearch = null,
        int? payableInvoiceId = null,
        string? invoiceFolio = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayableInvoiceCancellationReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteCancelaCXP.aspx.cs L26-27): Month-start .. Today+1
        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today.AddDays(1);
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.ReceptionDate >= start && x.ReceptionDate <= end);

        if (payableInvoiceId is > 0)
            query = query.Where(x => x.Id == payableInvoiceId.Value);

        if (!string.IsNullOrWhiteSpace(supplierSearch))
        {
            var term = supplierSearch.Trim();
            query = query.Where(x => x.VendorName.Contains(term) || x.VendorRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(invoiceFolio))
        {
            var term = invoiceFolio.Trim();
            query = query.Where(x => x.InvoiceFolio.Contains(term) || (x.InvoiceSeries + x.InvoiceFolio).Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var normStatus = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == normStatus);
        }

        var items = await query
            .OrderByDescending(x => x.ReceptionDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new PayableInvoiceCancellationReportItemLegacyDto(
                x.Id,
                x.BeneficiaryId,
                x.VendorRfc,
                x.VendorName,
                x.InvoiceSeries,
                x.InvoiceFolio,
                x.Subtotal,
                x.TotalAmount,
                x.PaidAmount,
                x.CurrentBalance,
                x.Status,
                x.IssueDate,
                x.ReceptionDate))
            .ToListAsync(ct);

        return Result<PayableInvoiceCancellationReportResultLegacyDto>.Success(
            new PayableInvoiceCancellationReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Sum(i => i.TotalAmount),
                items.Count(i => i.Status == "CANCELADA"),
                items.Count,
                items));
    }

    public async Task<Result<CancelPayableInvoiceResultLegacyDto>> CancelPayableInvoiceWithDateLegacyAsync(
        CancelPayableInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new CancelPayableInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CancelPayableInvoiceResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "MISSING_DATE");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.PayableInvoiceId, ct);

        if (invoice == null)
            return Result<CancelPayableInvoiceResultLegacyDto>.Failure($"CXP #{request.PayableInvoiceId} no encontrada.", "NOT_FOUND");

        if (invoice.PaidAmount > 0m)
            return Result<CancelPayableInvoiceResultLegacyDto>.Failure(
                "No es posible cancelar una CXP que ya tiene pagos aplicados.",
                "CANNOT_CANCEL");

        if (invoice.Status == "CANCELADA")
            return Result<CancelPayableInvoiceResultLegacyDto>.Failure(
                "La CXP ya se encuentra cancelada.",
                "ALREADY_CANCELLED");

        var cancelUtc = DateTime.SpecifyKind(request.CancellationDateUtc!.Value, DateTimeKind.Utc);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        invoice.Status = "CANCELADA";
        invoice.CurrentBalance = 0m;
        invoice.Notes = string.IsNullOrWhiteSpace(invoice.Notes)
            ? $"Cancelada el {cancelUtc:yyyy-MM-dd} por {actor}"
            : $"{invoice.Notes} | Cancelada el {cancelUtc:yyyy-MM-dd} por {actor}";
        invoice.UpdatedAtUtc = cancelUtc;
        invoice.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<CancelPayableInvoiceResultLegacyDto>.Success(
            new CancelPayableInvoiceResultLegacyDto(
                invoice.Id,
                invoice.Status,
                cancelUtc,
                "¡CXP Cancelada correctamente!."));
    }
}
