using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<SupplierPaymentConfirmationRowLegacyDto>> UpsertSupplierPaymentConfirmationLegacyAsync(
        UpsertSupplierPaymentConfirmationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSupplierPaymentConfirmationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SupplierPaymentConfirmationRowLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoiceNumber = request.InvoiceNumber.Trim();
        var series = request.Series?.Trim() ?? string.Empty;
        var balance = Math.Max(0m, request.TotalAmount - request.PaidAmount);
        var serializedTaxes = request.DynamicTaxes is { Count: > 0 }
            ? JsonSerializer.Serialize(request.DynamicTaxes)
            : null;
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.SupplierPaymentConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.Series == series
                && x.InvoiceNumber == invoiceNumber, ct);

        if (entity == null)
        {
            entity = new SupplierPaymentConfirmationRecord
            {
                CompanyId = request.CompanyId,
                PurchaseOrderNumber = request.PurchaseOrderNumber?.Trim() ?? string.Empty,
                SupplierName = request.SupplierName.Trim(),
                FiscalUuid = request.FiscalUuid?.Trim() ?? string.Empty,
                Series = series,
                InvoiceNumber = invoiceNumber,
                InvoiceDateUtc = request.InvoiceDateUtc,
                PaymentDateUtc = request.PaymentDateUtc,
                Status = string.IsNullOrWhiteSpace(request.Status) ? (balance <= 0m ? "PAGADA" : "PENDIENTE") : request.Status.Trim().ToUpperInvariant(),
                CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim().ToUpperInvariant(),
                Subtotal = request.Subtotal,
                TransferredTaxAmount = request.TransferredTaxAmount,
                WithheldTaxAmount = request.WithheldTaxAmount,
                TotalAmount = request.TotalAmount,
                PaidAmount = request.PaidAmount,
                BalanceAmount = balance,
                ExpensePolicyNumber = request.ExpensePolicyNumber,
                Reference = string.IsNullOrWhiteSpace(request.Reference) ? null : request.Reference.Trim(),
                ExpenseConcept = string.IsNullOrWhiteSpace(request.ExpenseConcept) ? null : request.ExpenseConcept.Trim(),
                DynamicTaxesJson = serializedTaxes,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.SupplierPaymentConfirmationRecords.Add(entity);
        }
        else
        {
            entity.PurchaseOrderNumber = request.PurchaseOrderNumber?.Trim() ?? string.Empty;
            entity.SupplierName = request.SupplierName.Trim();
            entity.FiscalUuid = request.FiscalUuid?.Trim() ?? string.Empty;
            entity.InvoiceDateUtc = request.InvoiceDateUtc;
            entity.PaymentDateUtc = request.PaymentDateUtc;
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? (balance <= 0m ? "PAGADA" : "PENDIENTE") : request.Status.Trim().ToUpperInvariant();
            entity.CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? entity.CurrencyCode : request.CurrencyCode.Trim().ToUpperInvariant();
            entity.Subtotal = request.Subtotal;
            entity.TransferredTaxAmount = request.TransferredTaxAmount;
            entity.WithheldTaxAmount = request.WithheldTaxAmount;
            entity.TotalAmount = request.TotalAmount;
            entity.PaidAmount = request.PaidAmount;
            entity.BalanceAmount = balance;
            entity.ExpensePolicyNumber = request.ExpensePolicyNumber;
            entity.Reference = string.IsNullOrWhiteSpace(request.Reference) ? null : request.Reference.Trim();
            entity.ExpenseConcept = string.IsNullOrWhiteSpace(request.ExpenseConcept) ? null : request.ExpenseConcept.Trim();
            entity.DynamicTaxesJson = serializedTaxes;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<SupplierPaymentConfirmationRowLegacyDto>.Success(MapSupplierPaymentConfirmationRow(entity));
    }

    public async Task<Result<SupplierPaymentConfirmationSummaryLegacyDto>> QuerySupplierPaymentConfirmationsLegacyAsync(
        SupplierPaymentConfirmationFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<SupplierPaymentConfirmationSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.SupplierPaymentConfirmationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

        if (!string.IsNullOrWhiteSpace(filter.PurchaseOrderNumber))
            query = query.Where(x => x.PurchaseOrderNumber.Contains(filter.PurchaseOrderNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.SupplierName))
            query = query.Where(x => x.SupplierName.Contains(filter.SupplierName.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.Series))
            query = query.Where(x => x.Series.Contains(filter.Series.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.InvoiceNumber))
            query = query.Where(x => x.InvoiceNumber.Contains(filter.InvoiceNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.FiscalUuid))
            query = query.Where(x => x.FiscalUuid.Contains(filter.FiscalUuid.Trim()));

        // Legacy RdioSaldo parity: 0 = pending balance (>0), 1 = paid (<=0), 2 = all
        if (filter.BalanceMode == 0)
            query = query.Where(x => x.BalanceAmount > 0m);
        else if (filter.BalanceMode == 1)
            query = query.Where(x => x.BalanceAmount <= 0m);

        if (filter.StartDateUtc.HasValue)
            query = query.Where(x => x.InvoiceDateUtc >= filter.StartDateUtc.Value);

        if (filter.EndDateUtc.HasValue)
            query = query.Where(x => x.InvoiceDateUtc <= filter.EndDateUtc.Value);

        if (filter.ExpensePolicyNumber is > 0)
            query = query.Where(x => x.ExpensePolicyNumber == filter.ExpensePolicyNumber.Value);

        if (!string.IsNullOrWhiteSpace(filter.Reference))
            query = query.Where(x => x.Reference != null && x.Reference.Contains(filter.Reference.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.ExpenseConcept))
            query = query.Where(x => x.ExpenseConcept != null && x.ExpenseConcept.Contains(filter.ExpenseConcept.Trim()));

        var entities = await query.OrderByDescending(x => x.InvoiceDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var rows = entities.Select(MapSupplierPaymentConfirmationRow).ToList();

        var transferredCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var withheldCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var dynamicTotals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        foreach (var row in rows)
        {
            foreach (var kvp in row.DynamicTaxes)
            {
                if (IsLegacyTransferredTaxColumn(kvp.Key))
                    transferredCols.Add(kvp.Key);
                else if (IsLegacyWithheldTaxColumn(kvp.Key))
                    withheldCols.Add(kvp.Key);

                dynamicTotals[kvp.Key] = dynamicTotals.TryGetValue(kvp.Key, out var cur) ? cur + kvp.Value : kvp.Value;
            }
        }

        // Legacy VisibilidadPDF parity (brwConfirmarPagos.aspx.cs L336): btnPDFFacturaDeposito.Visible = RdioSaldo.SelectedIndex != 0
        return Result<SupplierPaymentConfirmationSummaryLegacyDto>.Success(new SupplierPaymentConfirmationSummaryLegacyDto(
            rows,
            filter.BalanceMode != 0,
            rows.Sum(x => x.TransferredTaxAmount),
            rows.Sum(x => x.WithheldTaxAmount),
            rows.Sum(x => x.TotalAmount),
            rows.Sum(x => x.PaidAmount),
            rows.Sum(x => x.BalanceAmount),
            transferredCols.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),
            withheldCols.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),
            dynamicTotals));
    }

    private static bool IsLegacyTransferredTaxColumn(string colName) =>
        colName.Contains("Traslado", StringComparison.OrdinalIgnoreCase)
        || colName.Contains("IVA 16%", StringComparison.OrdinalIgnoreCase);

    private static bool IsLegacyWithheldTaxColumn(string colName) =>
        colName.Contains("Retencion", StringComparison.OrdinalIgnoreCase)
        || colName.Contains("ISR", StringComparison.OrdinalIgnoreCase)
        || colName.Contains("10%", StringComparison.OrdinalIgnoreCase);

    private static SupplierPaymentConfirmationRowLegacyDto MapSupplierPaymentConfirmationRow(SupplierPaymentConfirmationRecord x)
    {
        var dynamicTaxes = string.IsNullOrWhiteSpace(x.DynamicTaxesJson)
            ? new Dictionary<string, decimal>()
            : JsonSerializer.Deserialize<Dictionary<string, decimal>>(x.DynamicTaxesJson) ?? new Dictionary<string, decimal>();

        return new SupplierPaymentConfirmationRowLegacyDto(
            x.Id,
            x.CompanyId,
            x.PurchaseOrderNumber,
            x.SupplierName,
            x.FiscalUuid,
            x.Series,
            x.InvoiceNumber,
            x.InvoiceDateUtc,
            x.PaymentDateUtc,
            x.Status,
            x.CurrencyCode,
            x.Subtotal,
            x.TransferredTaxAmount,
            x.WithheldTaxAmount,
            x.TotalAmount,
            x.PaidAmount,
            x.BalanceAmount,
            x.ExpensePolicyNumber,
            x.Reference,
            x.ExpenseConcept,
            dynamicTaxes);
    }
}
