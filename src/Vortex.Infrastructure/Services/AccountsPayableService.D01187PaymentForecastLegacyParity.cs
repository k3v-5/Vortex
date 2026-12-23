using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AccountsPayableService
{
    public async Task<Result<VendorPaymentForecastResultLegacyDto>> QueryVendorPaymentForecastLegacyAsync(
        int companyId,
        string? vendorSearch = null,
        bool? onlyWithContraRecibo = null,
        bool includeSupplier = true,
        bool includeCreditor = true,
        bool includeDetail = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VendorPaymentForecastResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        bool defaultContraRecibo = await IsPayRuleActiveAsync(companyId, "MOSTRAR_FACTURAS_CONTRARECIBO_DEFAULT", ct);
        bool effectiveContraRecibo = defaultContraRecibo || (onlyWithContraRecibo ?? false);

        var query = _dbContext.VendorInvoices
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && i.CurrentBalance > 0m);

        if (effectiveContraRecibo)
            query = query.Where(i => i.ContraReciboId.HasValue || (i.ContraReciboFolio != null && i.ContraReciboFolio != string.Empty));
        if (!string.IsNullOrWhiteSpace(vendorSearch))
        {
            var term = vendorSearch.Trim().ToUpperInvariant();
            query = query.Where(i => i.VendorLegalName.ToUpper().Contains(term) || i.VendorRfc.ToUpper().Contains(term));
        }

        var invoices = await query.OrderBy(i => i.VendorLegalName).ThenBy(i => i.DueDateUtc).ToListAsync(ct);

        var vendorIds = invoices.Select(i => i.VendorId).Distinct().ToList();
        var creditorMap = await _dbContext.BeneficiaryMasters
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && vendorIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, b => (b.IsVendor, b.IsCreditor), ct);

        var today = DateTime.UtcNow.Date;
        var filteredInvoices = invoices.Where(i =>
        {
            var (isVendor, isCreditor) = creditorMap.TryGetValue(i.VendorId, out var flags) ? flags : (true, false);
            return (includeSupplier && isVendor) || (includeCreditor && isCreditor);
        }).ToList();

        var groups = new Dictionary<int, (string Name, bool IsCred, decimal Mxn, decimal Usd, decimal PorVencer, decimal R1, decimal R2, decimal R3, decimal R4)>();
        var details = new List<VendorPaymentForecastDetailLegacyDto>();

        foreach (var inv in filteredInvoices)
        {
            var daysPastDue = (today - inv.DueDateUtc.Date).Days;
            var (_, isCreditor) = creditorMap.TryGetValue(inv.VendorId, out var f) ? f : (true, false);
            if (!groups.TryGetValue(inv.VendorId, out var g))
                g = (inv.VendorLegalName, isCreditor, 0m, 0m, 0m, 0m, 0m, 0m, 0m);

            if (string.Equals(inv.Currency, "USD", StringComparison.OrdinalIgnoreCase))
                g.Usd += inv.CurrentBalance;
            else
                g.Mxn += inv.CurrentBalance;

            if (daysPastDue <= 0) g.PorVencer += inv.CurrentBalance;
            else if (daysPastDue <= 30) g.R1 += inv.CurrentBalance;
            else if (daysPastDue <= 60) g.R2 += inv.CurrentBalance;
            else if (daysPastDue <= 90) g.R3 += inv.CurrentBalance;
            else g.R4 += inv.CurrentBalance;

            groups[inv.VendorId] = g;
            if (includeDetail)
            {
                details.Add(new VendorPaymentForecastDetailLegacyDto(
                    inv.Id, inv.VendorId, inv.VendorLegalName, inv.InvoiceNumber, inv.Currency,
                    inv.DueDateUtc, daysPastDue, inv.ContraReciboId.HasValue || !string.IsNullOrWhiteSpace(inv.ContraReciboFolio),
                    inv.TotalAmount, inv.CurrentBalance));
            }
        }

        var rows = groups.Select(kv => new VendorPaymentForecastRowLegacyDto(
            kv.Key, kv.Value.Name, kv.Value.IsCred, kv.Value.Mxn, kv.Value.Usd,
            kv.Value.PorVencer, kv.Value.R1, kv.Value.R2, kv.Value.R3, kv.Value.R4))
            .OrderByDescending(r => r.TotalMxn + r.TotalUsd).ToList();

        return Result<VendorPaymentForecastResultLegacyDto>.Success(new VendorPaymentForecastResultLegacyDto(
            effectiveContraRecibo, defaultContraRecibo,
            rows.Sum(r => r.TotalMxn), rows.Sum(r => r.TotalUsd),
            rows.Sum(r => r.PorVencer), rows.Sum(r => r.Rango1),
            rows.Sum(r => r.Rango2), rows.Sum(r => r.Rango3), rows.Sum(r => r.Rango4),
            rows, details));
    }
}
