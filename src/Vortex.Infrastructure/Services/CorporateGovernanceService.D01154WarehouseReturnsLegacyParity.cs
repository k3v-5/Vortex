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

public partial class CorporateGovernanceService
{
    public async Task<Result<List<WarehouseEntryPendingReturnLegacyDto>>> ListEligibleWarehouseEntriesForReturnLegacyAsync(
        int companyId,
        string? supplierRfc = null,
        string? supplierName = null,
        int? entryFolio = null,
        string? productCode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<WarehouseEntryPendingReturnLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.WarehouseEntryPendingReturnRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(supplierRfc))
            query = query.Where(x => x.SupplierRfc.Contains(supplierRfc.Trim()));

        if (!string.IsNullOrWhiteSpace(supplierName))
            query = query.Where(x => x.SupplierName.Contains(supplierName.Trim()));

        if (entryFolio.HasValue && entryFolio.Value > 0)
            query = query.Where(x => x.EntryFolio == entryFolio.Value);

        if (!string.IsNullOrWhiteSpace(productCode))
            query = query.Where(x => x.ProductCode.Contains(productCode.Trim()));

        var rows = await query.OrderByDescending(x => x.EntryFolio).ToListAsync(ct);
        return Result<List<WarehouseEntryPendingReturnLegacyDto>>.Success(rows.Select(MapPendingEntryDto).ToList());
    }

    public async Task<Result<WarehouseEntryPendingReturnLegacyDto>> UpsertWarehouseEntryPendingReturnLegacyAsync(
        UpsertWarehouseEntryPendingReturnLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertWarehouseEntryPendingReturnLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WarehouseEntryPendingReturnLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var entity = new WarehouseEntryPendingReturnRecord
        {
            CompanyId = request.CompanyId,
            EntryFolio = request.EntryFolio,
            InvoiceId = request.InvoiceId,
            SupplierRfc = request.SupplierRfc.Trim().ToUpperInvariant(),
            SupplierName = request.SupplierName.Trim(),
            ProductCode = request.ProductCode.Trim(),
            ProductName = request.ProductName.Trim(),
            EntryDateUtc = request.EntryDateUtc,
            OriginalQuantity = request.OriginalQuantity,
            AvailableQuantity = request.OriginalQuantity,
            UnitPrice = request.UnitPrice,
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = nowUtc
        };

        _dbContext.WarehouseEntryPendingReturnRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehouseEntryPendingReturnLegacyDto>.Success(MapPendingEntryDto(entity));
    }

    public async Task<Result<WarehouseSupplierReturnSummaryLegacyDto>> QueryWarehouseSupplierReturnsLegacyAsync(
        int companyId,
        int creditNoteId,
        decimal initialCreditNoteBalance,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || creditNoteId <= 0)
            return Result<WarehouseSupplierReturnSummaryLegacyDto>.Failure("CompanyId y CreditNoteId son obligatorios.", "VALIDATION_ERROR");

        var returns = await _dbContext.WarehouseSupplierReturnRecords
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.CreditNoteId == creditNoteId)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);

        decimal totalReturned = returns.Sum(r => r.TotalReturnAmount);
        decimal remaining = Math.Max(0m, initialCreditNoteBalance - totalReturned);

        return Result<WarehouseSupplierReturnSummaryLegacyDto>.Success(new WarehouseSupplierReturnSummaryLegacyDto(
            creditNoteId,
            remaining,
            totalReturned,
            returns.Select(r => new WarehouseSupplierReturnItemLegacyDto(
                r.Id, r.CompanyId, r.EntryPendingReturnId, r.EntryFolio, r.InvoiceId, r.CreditNoteId,
                r.ReturnedQuantity, r.UnitPrice, r.TotalReturnAmount, r.ReturnReason, r.AppliedDateUtc)).ToList()));
    }

    public async Task<Result<WarehouseSupplierReturnSummaryLegacyDto>> SubmitWarehouseSupplierReturnLegacyAsync(
        SubmitWarehouseSupplierReturnLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SubmitWarehouseSupplierReturnLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WarehouseSupplierReturnSummaryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entryIds = request.Lines.Select(l => l.EntryPendingReturnId).Distinct().ToList();
        var entries = await _dbContext.WarehouseEntryPendingReturnRecords
            .Where(e => !e.IsDeleted && e.CompanyId == request.CompanyId && entryIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id, ct);

        foreach (var line in request.Lines)
        {
            if (!entries.TryGetValue(line.EntryPendingReturnId, out var entry))
                return Result<WarehouseSupplierReturnSummaryLegacyDto>.Failure($"Entrada {line.EntryPendingReturnId} no encontrada.", "NOT_FOUND");
            if (entry.InvoiceId <= 0)
                return Result<WarehouseSupplierReturnSummaryLegacyDto>.Failure("La entrada no tiene una factura relacionada.", "MISSING_INVOICE");
            if (line.ReturnQuantity > entry.AvailableQuantity)
                return Result<WarehouseSupplierReturnSummaryLegacyDto>.Failure($"La cantidad a devolución {line.ReturnQuantity} no puede ser mayor a la entrada disponible {entry.AvailableQuantity}.", "QUANTITY_EXCEEDS_AVAILABLE");
        }

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var line in request.Lines)
        {
            var entry = entries[line.EntryPendingReturnId];
            entry.AvailableQuantity -= line.ReturnQuantity;
            entry.UpdatedBy = actor;
            entry.UpdatedAtUtc = nowUtc;

            _dbContext.WarehouseSupplierReturnRecords.Add(new WarehouseSupplierReturnRecord
            {
                CompanyId = request.CompanyId,
                EntryPendingReturnId = entry.Id,
                EntryFolio = entry.EntryFolio,
                InvoiceId = entry.InvoiceId,
                CreditNoteId = request.CreditNoteId,
                InitialCreditNoteBalance = request.InitialCreditNoteBalance,
                ReturnedQuantity = line.ReturnQuantity,
                UnitPrice = line.UnitPrice,
                TotalReturnAmount = Math.Round(line.ReturnQuantity * line.UnitPrice, 4),
                ReturnReason = request.ReturnReason.Trim(),
                AppliedDateUtc = request.AppliedDateUtc,
                CreatedBy = actor,
                CreatedAtUtc = nowUtc
            });
        }

        await _dbContext.SaveChangesAsync(ct);
        return await QueryWarehouseSupplierReturnsLegacyAsync(request.CompanyId, request.CreditNoteId, request.InitialCreditNoteBalance, ct);
    }

    public async Task<Result<bool>> DeleteWarehouseSupplierReturnLegacyAsync(
        int companyId,
        int returnId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || returnId <= 0)
            return Result<bool>.Failure("CompanyId y ReturnId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.WarehouseSupplierReturnRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == returnId, ct);
        if (entity == null)
            return Result<bool>.Failure("No se encontró la devolución a eliminar.", "NOT_FOUND");

        var entry = await _dbContext.WarehouseEntryPendingReturnRecords
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.Id == entity.EntryPendingReturnId, ct);

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        if (entry != null)
        {
            entry.AvailableQuantity += entity.ReturnedQuantity;
            entry.UpdatedBy = actor;
            entry.UpdatedAtUtc = nowUtc;
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static WarehouseEntryPendingReturnLegacyDto MapPendingEntryDto(WarehouseEntryPendingReturnRecord x)
    {
        return new WarehouseEntryPendingReturnLegacyDto(
            x.Id, x.CompanyId, x.EntryFolio, x.InvoiceId, x.SupplierRfc, x.SupplierName,
            x.ProductCode, x.ProductName, x.EntryDateUtc, x.OriginalQuantity, x.AvailableQuantity, x.UnitPrice);
    }
}
