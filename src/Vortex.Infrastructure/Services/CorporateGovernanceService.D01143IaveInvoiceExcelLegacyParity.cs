using System;
using System.Collections.Generic;
using System.Globalization;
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
    private const string IaveTollMarginParamKey = "MARGEN_CONCILIACION_CASETA_FACTURA";

    public async Task<Result<IaveInvoiceMarginLegacyDto>> GetIaveInvoiceMarginSummaryLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        if (vendorInvoiceId <= 0)
            return Result<IaveInvoiceMarginLegacyDto>.Failure("VendorInvoiceId es obligatorio.", "VALIDATION_ERROR");

        var invoice = await _dbContext.VendorInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == resolvedCompanyId && v.Id == vendorInvoiceId, ct);
        if (invoice == null)
            return Result<IaveInvoiceMarginLegacyDto>.Failure("Factura IAVE no encontrada.", "NOT_FOUND");

        var linked = await _dbContext.IaveInvoiceExcelReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.VendorInvoiceId == vendorInvoiceId)
            .ToListAsync(ct);

        var tolerance = await ResolveGovernanceDecimalParamAsync(resolvedCompanyId, IaveTollMarginParamKey, ct);
        return Result<IaveInvoiceMarginLegacyDto>.Success(BuildIaveInvoiceMarginDto(invoice, linked, tolerance));
    }

    public async Task<Result<List<IaveInvoiceExcelLinkLegacyDto>>> ListIaveInvoiceLinksLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        if (vendorInvoiceId <= 0)
            return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Failure("VendorInvoiceId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _dbContext.IaveInvoiceExcelReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.VendorInvoiceId == vendorInvoiceId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Success(rows.Select(MapIaveInvoiceExcelDto).ToList());
    }

    public async Task<Result<List<IaveInvoiceExcelLinkLegacyDto>>> ReconcileIaveWithInvoiceBatchLegacyAsync(
        ReconcileIaveWithInvoiceBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ReconcileIaveWithInvoiceBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var invoice = await _dbContext.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Failure("Factura IAVE no encontrada.", "NOT_FOUND");

        var existingForInvoice = await _dbContext.IaveInvoiceExcelReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = existingForInvoice.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var ids = request.IaveTagTransactionIds.Distinct().ToList();
        var transactions = await _dbContext.IaveTagTransactions
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && ids.Contains(t.Id))
            .ToListAsync(ct);
        if (transactions.Count != ids.Count)
            return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Failure("Uno o más cruces IAVE no fueron encontrados.", "NOT_FOUND");

        var alreadyLinked = await _dbContext.IaveInvoiceExcelReconciliationRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && ids.Contains(x.IaveTagTransactionId), ct);
        if (alreadyLinked)
            return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Failure("Uno o más cruces IAVE ya están relacionados a una factura.", "DUPLICATE_LINK");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        var created = new List<IaveInvoiceExcelReconciliationRecord>();

        foreach (var tx in transactions)
        {
            var rec = new IaveInvoiceExcelReconciliationRecord
            {
                CompanyId = companyId,
                VendorInvoiceId = invoice.Id,
                InvoiceFolio = invoice.InvoiceNumber,
                IaveTagTransactionId = tx.Id,
                TagNumber = tx.TagNumber,
                VehicleUnitNumber = tx.VehicleUnitNumber,
                TollBoothName = tx.TollBoothName,
                CrossingDateTimeUtc = tx.CrossingDateTimeUtc,
                CrossingAmount = tx.DebitedAmount,
                SourceMode = "MANUAL",
                Status = "RELACIONADA",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            tx.InvoiceNumber = invoice.InvoiceNumber;
            tx.InvoicedAmount = tx.DebitedAmount;
            tx.CfdiUuid = invoice.Uuid;
            tx.UpdatedAtUtc = nowUtc;
            tx.UpdatedBy = actor;
            _dbContext.IaveInvoiceExcelReconciliationRecords.Add(rec);
            created.Add(rec);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Success(created.Select(MapIaveInvoiceExcelDto).ToList());
    }

    public async Task<Result<int>> UnlinkIaveFromInvoiceLegacyAsync(
        UnlinkIaveFromInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnlinkIaveFromInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var links = await _dbContext.IaveInvoiceExcelReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = links.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<int>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var targetSet = request.IaveTagTransactionIds.Distinct().ToHashSet();
        var toDelete = links.Where(x => targetSet.Contains(x.IaveTagTransactionId)).ToList();
        if (toDelete.Count == 0)
            return Result<int>.Failure("No se encontraron cruces IAVE vinculados para eliminar.", "NOT_FOUND");

        var txs = await _dbContext.IaveTagTransactions
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && targetSet.Contains(t.Id))
            .ToListAsync(ct);

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var item in toDelete)
        {
            item.Status = "DESVINCULADA";
            item.IsDeleted = true;
            item.DeletedAtUtc = nowUtc;
            item.DeletedBy = actor;
            item.UpdatedAtUtc = nowUtc;
            item.UpdatedBy = actor;
        }
        foreach (var tx in txs)
        {
            tx.InvoiceNumber = null;
            tx.InvoicedAmount = null;
            tx.CfdiUuid = null;
            tx.UpdatedAtUtc = nowUtc;
            tx.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(toDelete.Count);
    }

    public async Task<Result<List<IaveInvoiceExcelLinkLegacyDto>>> ImportIaveExcelToInvoiceLegacyAsync(
        ImportIaveExcelToInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ImportIaveExcelToInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var invoice = await _dbContext.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Failure("Factura IAVE no encontrada.", "NOT_FOUND");

        var existingLinks = await _dbContext.IaveInvoiceExcelReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId)
            .ToListAsync(ct);

        var existingCxP = existingLinks
            .FirstOrDefault(x => x.VendorInvoiceId == request.VendorInvoiceId && x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var alreadyLinkedTxIds = existingLinks.Select(x => x.IaveTagTransactionId).ToHashSet();
        var candidateTxs = await _dbContext.IaveTagTransactions
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && !alreadyLinkedTxIds.Contains(t.Id))
            .ToListAsync(ct);

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        var usedTxIds = new HashSet<int>();
        var createdPairs = new List<(IaveTagTransaction Tx, IaveExcelImportRowLegacyDto Row)>();

        foreach (var row in request.Rows)
        {
            var tag = row.TagNumber.Trim();
            var unit = row.VehicleUnitNumber.Trim();
            var matchedTx = candidateTxs.FirstOrDefault(t =>
                !usedTxIds.Contains(t.Id)
                && string.Equals(t.TagNumber, tag, StringComparison.OrdinalIgnoreCase)
                && string.Equals(t.VehicleUnitNumber, unit, StringComparison.OrdinalIgnoreCase)
                && t.DebitedAmount == row.CrossingAmount);

            if (matchedTx == null)
            {
                matchedTx = new IaveTagTransaction
                {
                    CompanyId = companyId,
                    TagNumber = tag,
                    VehicleUnitNumber = unit,
                    TollBoothName = string.IsNullOrWhiteSpace(row.TollBoothName) ? "CASETA_EXCEL" : row.TollBoothName.Trim(),
                    CrossingDateTimeUtc = row.CrossingDateTimeUtc,
                    DebitedAmount = row.CrossingAmount,
                    TagProvider = "IAVE",
                    ReconciliationStatus = "Conciliated",
                    InvoiceNumber = invoice.InvoiceNumber,
                    InvoicedAmount = row.CrossingAmount,
                    CfdiUuid = invoice.Uuid,
                    CreatedAtUtc = nowUtc,
                    CreatedBy = actor
                };
                _dbContext.IaveTagTransactions.Add(matchedTx);
            }
            else
            {
                usedTxIds.Add(matchedTx.Id);
                matchedTx.InvoiceNumber = invoice.InvoiceNumber;
                matchedTx.InvoicedAmount = row.CrossingAmount;
                matchedTx.CfdiUuid = invoice.Uuid;
                matchedTx.UpdatedAtUtc = nowUtc;
                matchedTx.UpdatedBy = actor;
            }
            createdPairs.Add((matchedTx, row));
        }

        await _dbContext.SaveChangesAsync(ct);

        var createdRecords = new List<IaveInvoiceExcelReconciliationRecord>();
        foreach (var (tx, row) in createdPairs)
        {
            var rec = new IaveInvoiceExcelReconciliationRecord
            {
                CompanyId = companyId,
                VendorInvoiceId = invoice.Id,
                InvoiceFolio = invoice.InvoiceNumber,
                IaveTagTransactionId = tx.Id,
                TagNumber = tx.TagNumber,
                VehicleUnitNumber = tx.VehicleUnitNumber,
                TollBoothName = tx.TollBoothName,
                CrossingDateTimeUtc = row.CrossingDateTimeUtc,
                CrossingAmount = row.CrossingAmount,
                SourceMode = "EXCEL_BATCH",
                Status = "RELACIONADA",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.IaveInvoiceExcelReconciliationRecords.Add(rec);
            createdRecords.Add(rec);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<List<IaveInvoiceExcelLinkLegacyDto>>.Success(createdRecords.Select(MapIaveInvoiceExcelDto).ToList());
    }

    public async Task<Result<IaveInvoiceMarginLegacyDto>> SendIaveInvoiceToCxPLegacyAsync(
        SendIaveInvoiceToCxPLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendIaveInvoiceToCxPLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<IaveInvoiceMarginLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var invoice = await _dbContext.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<IaveInvoiceMarginLegacyDto>.Failure("Factura IAVE no encontrada.", "NOT_FOUND");

        var linked = await _dbContext.IaveInvoiceExcelReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<IaveInvoiceMarginLegacyDto>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "DUPLICATE_CXP");

        if (linked.Count == 0)
            return Result<IaveInvoiceMarginLegacyDto>.Failure("No existen cruces IAVE relacionados para enviar a CXP.", "NO_LINKED_CROSSINGS");

        var tolerance = await ResolveGovernanceDecimalParamAsync(companyId, IaveTollMarginParamKey, ct);
        var eval = BuildIaveInvoiceMarginDto(invoice, linked, tolerance);
        if (!eval.CanSendToCxP)
            return Result<IaveInvoiceMarginLegacyDto>.Failure(eval.ValidationMessage, "MARGIN_EXCEEDED");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var item in linked)
        {
            item.LinkedCxPId = invoice.Id;
            item.Status = "ENVIADO_CXP";
            item.UpdatedAtUtc = nowUtc;
            item.UpdatedBy = actor;
        }

        invoice.IsThreeWayMatched = true;
        invoice.MatchingNotes = $"Conciliación IAVE enviada a CXP por {actor} ({linked.Count} cruces).";
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<IaveInvoiceMarginLegacyDto>.Success(BuildIaveInvoiceMarginDto(invoice, linked, tolerance));
    }

    private async Task<decimal> ResolveGovernanceDecimalParamAsync(int companyId, string key, CancellationToken ct)
    {
        var setting = await _dbContext.CompanyParameterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.ParameterKey == key, ct);
        if (setting != null && decimal.TryParse(setting.ParameterValue?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) && parsed >= 0m)
            return parsed;
        return 0m;
    }

    private static IaveInvoiceMarginLegacyDto BuildIaveInvoiceMarginDto(
        VendorInvoice invoice,
        List<IaveInvoiceExcelReconciliationRecord> linked,
        decimal tolerance)
    {
        var linkedTotal = linked.Sum(x => x.CrossingAmount);
        var variance = invoice.TotalAmount - linkedTotal;
        var linkedCxPId = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        var canSend = linked.Count > 0 && linkedCxPId == null && Math.Abs(variance) <= tolerance;
        var msg = linkedCxPId is > 0
            ? $"Factura ya relacionada en una CXP:{linkedCxPId}. Favor de Revisar."
            : linked.Count == 0
                ? "No existen cruces IAVE relacionados a la factura."
                : Math.Abs(variance) <= tolerance
                    ? "Monto IAVE dentro del margen permitido para envío a CXP."
                    : $"El total IAVE ({linkedTotal:N2}) excede la tolerancia ({tolerance:N2}) contra la factura ({invoice.TotalAmount:N2}).";

        return new IaveInvoiceMarginLegacyDto(
            invoice.Id, invoice.InvoiceNumber, invoice.TotalAmount, linkedTotal, tolerance, variance, canSend, msg, linkedCxPId);
    }

    private static IaveInvoiceExcelLinkLegacyDto MapIaveInvoiceExcelDto(IaveInvoiceExcelReconciliationRecord x) => new(
        x.Id, x.CompanyId, x.VendorInvoiceId, x.InvoiceFolio, x.IaveTagTransactionId,
        x.TagNumber, x.VehicleUnitNumber, x.TollBoothName, x.CrossingDateTimeUtc,
        x.CrossingAmount, x.SourceMode, x.LinkedCxPId, x.Status);
}
