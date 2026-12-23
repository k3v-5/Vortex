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
    public async Task<Result<VendorInvoicesComplianceReportResultLegacyDto>> QueryVendorInvoicesComplianceReportLegacyAsync(
        int companyId,
        string? fiscalUuid = null,
        string? folio = null,
        string? serie = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? vendorRfc = null,
        string? vendorName = null,
        string? status = null,
        bool? hasPdf = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VendorInvoicesComplianceReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default range (brwReporteFacturasProveedor.aspx.cs L35-36): Today-1d .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? nowUtc.AddDays(-1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var query = _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.ReceptionDate >= start
                && x.ReceptionDate <= end);

        if (!string.IsNullOrWhiteSpace(fiscalUuid))
        {
            var term = fiscalUuid.Trim();
            query = query.Where(x => x.UuidFiscal != null && x.UuidFiscal.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(x => x.InvoiceFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(x => x.InvoiceSeries.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(vendorRfc))
        {
            var term = vendorRfc.Trim();
            query = query.Where(x => x.VendorRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(vendorName))
        {
            var term = vendorName.Trim();
            query = query.Where(x => x.VendorName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status.ToUpper() == st);
        }

        if (hasPdf.HasValue)
            query = query.Where(x => x.HasPdf == hasPdf.Value);

        var items = await query
            .OrderByDescending(x => x.ReceptionDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new VendorInvoiceComplianceItemLegacyDto(
                x.Id,
                x.InvoiceSeries,
                x.InvoiceFolio,
                x.UuidFiscal ?? string.Empty,
                x.VendorRfc,
                x.VendorName,
                x.ReceptionDate,
                x.Subtotal,
                x.TaxIva,
                x.TotalAmount,
                x.Status,
                x.HasPdf,
                x.HasXml))
            .ToListAsync(ct);

        return Result<VendorInvoicesComplianceReportResultLegacyDto>.Success(
            new VendorInvoicesComplianceReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.TotalAmount),
                items));
    }

    public async Task<Result<VendorInvoiceComplianceActionResultLegacyDto>> ToggleVendorInvoiceApplicableStatusLegacyAsync(
        ToggleVendorInvoiceApplicableLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new ToggleVendorInvoiceApplicableLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VendorInvoiceComplianceActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.InvoiceId, ct);
        if (invoice == null)
            return Result<VendorInvoiceComplianceActionResultLegacyDto>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        // Legacy messages (brwReporteFacturasProveedor.aspx.cs L86 & L111)
        if (request.MarkAsNotApplicable)
        {
            invoice.Status = "NO_APLICA";
        }
        else
        {
            invoice.Status = "REGISTERED";
        }
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var msg = request.MarkAsNotApplicable ? "La Factura No Aplica" : "El Registro fue activado";
        return Result<VendorInvoiceComplianceActionResultLegacyDto>.Success(
            new VendorInvoiceComplianceActionResultLegacyDto(invoice.Id, invoice.Status, msg));
    }
}
