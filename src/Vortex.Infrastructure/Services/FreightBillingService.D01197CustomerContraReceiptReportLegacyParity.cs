using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FreightBillingService
{
    public async Task<Result<IReadOnlyList<CustomerContraReceiptOptionLegacyDto>>> GetCustomerContraReceiptCustomerOptionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CustomerContraReceiptOptionLegacyDto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var rows = await _context.CustomerContraReceipts
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.CustomerId > 0)
            .Select(r => new { r.CustomerId, r.CustomerName })
            .Distinct()
            .OrderBy(r => r.CustomerName)
            .ToListAsync(ct);

        var options = rows
            .Select(r => new CustomerContraReceiptOptionLegacyDto(r.CustomerId, r.CustomerName))
            .ToList();

        return Result<IReadOnlyList<CustomerContraReceiptOptionLegacyDto>>.Success(options);
    }

    public async Task<Result<CustomerContraReceiptReportResultLegacyDto>> QueryCustomerContraReceiptsReportLegacyAsync(
        int companyId,
        int? contraReceiptId = null,
        int? customerId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        decimal? totalContraReceipt = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CustomerContraReceiptReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteContraReciboCliente.aspx.cs L29-30): Today-30d .. Today
        var endBase = (endDateUtc ?? DateTime.UtcNow).Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? endBase.AddDays(-30)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? endBase;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _context.CustomerContraReceipts
            .AsNoTracking()
            .Include(r => r.Invoices.Where(i => !i.IsDeleted))
            .Where(r => !r.IsDeleted
                && r.CompanyId == companyId
                && r.ReceiptDateUtc >= start
                && r.ReceiptDateUtc <= end);

        if (contraReceiptId is > 0)
            query = query.Where(r => r.Id == contraReceiptId.Value);

        if (customerId is > 0)
            query = query.Where(r => r.CustomerId == customerId.Value);

        var receipts = await query
            .OrderByDescending(r => r.ReceiptDateUtc)
            .ThenByDescending(r => r.Id)
            .ToListAsync(ct);

        var headers = receipts.Select(r => new CustomerContraReceiptReportHeaderLegacyDto(
            r.Id,
            r.ContraReceiptFolio,
            r.CustomerId,
            r.CustomerName,
            r.ReceiptDateUtc,
            r.ReceivedByName,
            r.Invoices.Count,
            r.Invoices.Sum(i => i.Subtotal),
            r.Invoices.Sum(i => i.VatAmount),
            r.Invoices.Sum(i => i.RetentionVatAmount),
            r.Invoices.Sum(i => i.TotalAmount),
            r.Status)).ToList();

        if (totalContraReceipt is > 0m)
            headers = headers.Where(h => Math.Abs(h.TotalAmount - totalContraReceipt.Value) < 0.01m).ToList();

        var filteredIds = headers.Select(h => h.ContraReceiptId).ToHashSet();
        var excelRows = receipts
            .Where(r => filteredIds.Contains(r.Id))
            .SelectMany(r => r.Invoices.DefaultIfEmpty().Select(inv => new CustomerContraReceiptExcelRowLegacyDto(
                r.Id,
                r.ContraReceiptFolio,
                inv != null ? $"{inv.InvoiceSeries}{inv.InvoiceFolio}" : string.Empty,
                r.CustomerName,
                inv?.Subtotal ?? 0m,
                inv?.VatAmount ?? 0m,
                inv?.RetentionVatAmount ?? 0m,
                inv?.TotalAmount ?? 0m,
                r.ReceiptDateUtc)))
            .ToList();

        return Result<CustomerContraReceiptReportResultLegacyDto>.Success(
            new CustomerContraReceiptReportResultLegacyDto(
                companyId,
                start,
                end,
                headers.Count,
                headers.Sum(h => h.TotalAmount),
                headers,
                excelRows));
    }

    public async Task<Result<DeleteCustomerContraReceiptResultLegacyDto>> DeleteCustomerContraReceiptReportLegacyAsync(
        int companyId,
        int contraReceiptId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || contraReceiptId <= 0)
            return Result<DeleteCustomerContraReceiptResultLegacyDto>.Failure("Contra-Recibo: error al eliminar.", "VALIDATION_ERROR");

        var receipt = await _context.CustomerContraReceipts
            .Include(r => r.Invoices)
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == contraReceiptId, ct);

        if (receipt == null)
            return Result<DeleteCustomerContraReceiptResultLegacyDto>.Failure("Contra-Recibo: error al eliminar.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        var nowUtc = DateTime.UtcNow;

        receipt.Status = "ELIMINADO";
        receipt.IsDeleted = true;
        receipt.DeletedAtUtc = nowUtc;
        receipt.DeletedBy = actor;
        receipt.UpdatedAtUtc = nowUtc;
        receipt.UpdatedBy = actor;

        foreach (var inv in receipt.Invoices.Where(i => !i.IsDeleted))
        {
            inv.Status = "ELIMINADO";
            inv.IsDeleted = true;
            inv.DeletedAtUtc = nowUtc;
            inv.DeletedBy = actor;
            inv.UpdatedAtUtc = nowUtc;
            inv.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);

        return Result<DeleteCustomerContraReceiptResultLegacyDto>.Success(
            new DeleteCustomerContraReceiptResultLegacyDto(
                receipt.Id,
                "Contra-Recibo eliminado exitosamente."));
    }
}
