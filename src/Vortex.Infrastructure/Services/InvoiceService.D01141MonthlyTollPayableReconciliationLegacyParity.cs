using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<List<MonthlyTollPayableReconciliationItemLegacyDto>>> BrowseMonthlyTollPayableReconciliationsAsync(
        MonthlyTollPayableReconciliationFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        var val = await new MonthlyTollPayableReconciliationFilterLegacyRequestValidator().ValidateAsync(filter, ct);
        if (!val.IsValid)
            return Result<List<MonthlyTollPayableReconciliationItemLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var query = _context.MonthlyTollPayableReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

        if (!string.IsNullOrWhiteSpace(filter.TagProvider) && !string.Equals(filter.TagProvider.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var providerNorm = filter.TagProvider.Trim().ToUpperInvariant();
            query = query.Where(x => x.TagProvider.ToUpper() == providerNorm);
        }

        if (!string.IsNullOrWhiteSpace(filter.ReconciliationStatus) && !string.Equals(filter.ReconciliationStatus.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var statusNorm = filter.ReconciliationStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.ReconciliationStatus.ToUpper() == statusNorm);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.ReconciliationFolio.ToLower().Contains(term) ||
                x.TagProvider.ToLower().Contains(term) ||
                x.InvoiceUuid.ToLower().Contains(term) ||
                x.Notes.ToLower().Contains(term));
        }

        var rows = await query
            .OrderByDescending(x => x.PeriodEndDateUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<MonthlyTollPayableReconciliationItemLegacyDto>>.Success(
            rows.Select(MapMonthlyTollReconciliationDto).ToList());
    }

    public async Task<Result<MonthlyTollPayableReconciliationItemLegacyDto>> CreateOrRecalculateMonthlyTollPayableReconciliationAsync(
        CreateOrRecalculateMonthlyTollPayableReconciliationRequest request,
        CancellationToken ct = default)
    {
        var val = await new CreateOrRecalculateMonthlyTollPayableReconciliationRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<MonthlyTollPayableReconciliationItemLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        VendorInvoice? vendorInvoice = null;
        if (request.VendorInvoiceId is > 0)
        {
            vendorInvoice = await _context.VendorInvoices
                .AsNoTracking()
                .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId.Value, ct);
            if (vendorInvoice == null)
                return Result<MonthlyTollPayableReconciliationItemLegacyDto>.Failure("Factura CxP del proveedor de telepeaje no encontrada.", "NOT_FOUND");
        }
        else if (!string.IsNullOrWhiteSpace(request.InvoiceUuid))
        {
            var uuidNorm = request.InvoiceUuid.Trim().ToUpperInvariant();
            vendorInvoice = await _context.VendorInvoices
                .AsNoTracking()
                .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Uuid.ToUpper() == uuidNorm, ct);
        }

        var providerNorm = request.TagProvider.Trim().ToUpperInvariant();
        var crossings = await _context.IaveTagTransactions
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == request.CompanyId &&
                t.CrossingDateTimeUtc >= request.PeriodStartDateUtc &&
                t.CrossingDateTimeUtc <= request.PeriodEndDateUtc)
            .ToListAsync(ct);

        var calculatedAmount = crossings.Sum(c => c.DebitedAmount);
        var invoicedAmount = vendorInvoice?.TotalAmount ?? 0m;
        var discrepancy = invoicedAmount - calculatedAmount;
        var status = Math.Abs(discrepancy) <= 0.01m && vendorInvoice != null
            ? "CONCILIADO"
            : (vendorInvoice == null ? "PENDIENTE" : "DIFERENCIA");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        var nextIndex = await _context.MonthlyTollPayableReconciliationRecords.CountAsync(ct) + 1;

        var entity = new MonthlyTollPayableReconciliationRecord
        {
            CompanyId = request.CompanyId,
            ReconciliationFolio = $"PEAJE-{providerNorm}-{nowUtc:yyyyMM}-{nextIndex:D4}",
            TagProvider = providerNorm,
            VendorInvoiceId = vendorInvoice?.Id,
            InvoiceUuid = vendorInvoice?.Uuid ?? request.InvoiceUuid?.Trim() ?? string.Empty,
            PeriodStartDateUtc = request.PeriodStartDateUtc,
            PeriodEndDateUtc = request.PeriodEndDateUtc,
            TotalCrossingsCount = crossings.Count,
            InvoicedAmount = invoicedAmount,
            CalculatedTollAmount = calculatedAmount,
            AmountDiscrepancy = discrepancy,
            ReconciliationStatus = status,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _context.MonthlyTollPayableReconciliationRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<MonthlyTollPayableReconciliationItemLegacyDto>.Success(MapMonthlyTollReconciliationDto(entity));
    }

    public async Task<Result<MonthlyTollPayableReconciliationItemLegacyDto>> AuthorizeMonthlyTollPayableDiscrepancyAsync(
        AuthorizeMonthlyTollPayableDiscrepancyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AuthorizeMonthlyTollPayableDiscrepancyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<MonthlyTollPayableReconciliationItemLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.MonthlyTollPayableReconciliationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ReconciliationId, ct);

        if (entity == null)
            return Result<MonthlyTollPayableReconciliationItemLegacyDto>.Failure("Conciliación de peajes CxP no encontrada.", "NOT_FOUND");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        entity.ReconciliationStatus = "AUTORIZADO";
        entity.AuthorizedBy = actor;
        entity.AuthorizedAtUtc = nowUtc;
        entity.Notes = string.IsNullOrWhiteSpace(entity.Notes)
            ? request.Notes.Trim()
            : $"{entity.Notes} | {request.Notes.Trim()}";
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<MonthlyTollPayableReconciliationItemLegacyDto>.Success(MapMonthlyTollReconciliationDto(entity));
    }

    private static MonthlyTollPayableReconciliationItemLegacyDto MapMonthlyTollReconciliationDto(MonthlyTollPayableReconciliationRecord x)
        => new(
            x.Id,
            x.CompanyId,
            x.ReconciliationFolio,
            x.TagProvider,
            x.VendorInvoiceId,
            x.InvoiceUuid,
            x.PeriodStartDateUtc,
            x.PeriodEndDateUtc,
            x.TotalCrossingsCount,
            x.InvoicedAmount,
            x.CalculatedTollAmount,
            x.AmountDiscrepancy,
            x.ReconciliationStatus,
            x.AuthorizedBy,
            x.AuthorizedAtUtc,
            x.Notes);
}
