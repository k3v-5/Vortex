using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<DiotSatReportResultLegacyDto>> QueryDiotSatReportLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        int? fiscalMonth = null,
        string? vendorRfc = null,
        string? vendorName = null,
        string? thirdPartyType = null,
        string? operationType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DiotSatReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var year = fiscalYear ?? nowUtc.Year;
        var month = fiscalMonth ?? nowUtc.Month;

        var query = _dbContext.DiotVendorOperationRecords
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.FiscalYear == year && r.FiscalMonth == month);

        if (!string.IsNullOrWhiteSpace(vendorRfc))
        {
            var term = vendorRfc.Trim().ToUpperInvariant();
            query = query.Where(r => r.VendorRfc.ToUpper().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(vendorName))
        {
            var term = vendorName.Trim();
            query = query.Where(r => r.VendorName.Contains(term));
        }

        var rows = await query
            .OrderBy(r => r.VendorName)
            .ThenBy(r => r.VendorRfc)
            .ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(thirdPartyType))
        {
            var tp = thirdPartyType.Trim();
            rows = rows.Where(r => r.ThirdPartyType.ToString().Contains(tp, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(operationType))
        {
            var op = operationType.Trim();
            rows = rows.Where(r => r.OperationType.ToString().Contains(op, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var items = rows.Select(r =>
        {
            var line = string.Join("|",
                "04",
                "85",
                r.VendorRfc,
                string.Empty,
                r.VendorName,
                r.BasePaidAt16Vat.ToString("0", CultureInfo.InvariantCulture),
                r.BasePaidAt8VatBorder.ToString("0", CultureInfo.InvariantCulture),
                r.BasePaidAt0Vat.ToString("0", CultureInfo.InvariantCulture),
                r.ExemptAmount.ToString("0", CultureInfo.InvariantCulture),
                r.RetainedVatAmount.ToString("0", CultureInfo.InvariantCulture));

            return new DiotSatReportItemLegacyDto(
                r.Id,
                r.FiscalYear,
                r.FiscalMonth,
                r.VendorId,
                r.VendorName,
                r.VendorRfc,
                r.ThirdPartyType.ToString(),
                r.OperationType.ToString(),
                r.BasePaidAt16Vat,
                r.BasePaidAt8VatBorder,
                r.BasePaidAt0Vat,
                r.ExemptAmount,
                r.RetainedVatAmount,
                r.TotalPaidAmount,
                r.FiscalUuid,
                line);
        }).ToList();

        return Result<DiotSatReportResultLegacyDto>.Success(
            new DiotSatReportResultLegacyDto(
                companyId,
                year,
                month,
                items.Count,
                items.Sum(i => i.BasePaidAt16Vat),
                items.Sum(i => i.BasePaidAt8VatBorder),
                items.Sum(i => i.BasePaidAt0Vat),
                items.Sum(i => i.ExemptAmount),
                items.Sum(i => i.RetainedVatAmount),
                items.Sum(i => i.TotalPaidAmount),
                items));
    }
}
