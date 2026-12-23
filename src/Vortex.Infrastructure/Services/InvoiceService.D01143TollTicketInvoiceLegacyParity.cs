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
    public async Task<Result<List<TollTicketInvoiceLinkLegacyDto>>> ListPendingTollTicketsForInvoiceLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TollTicketInvoiceLinkLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var linkedTxIds = await _context.TollTicketInvoiceReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId)
            .Select(x => x.IaveTagTransactionId)
            .ToListAsync(ct);

        var linkedSet = linkedTxIds.ToHashSet();
        var pending = await _context.IaveTagTransactions
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && !linkedSet.Contains(t.Id))
            .OrderByDescending(t => t.CrossingDateTimeUtc)
            .Take(200)
            .ToListAsync(ct);

        var dtos = pending.Select(t => new TollTicketInvoiceLinkLegacyDto(
            0, t.CompanyId, 0, 0, string.Empty, t.Id, t.TagNumber, t.VehicleUnitNumber,
            t.TollBoothName, t.CrossingDateTimeUtc, t.DebitedAmount, null, "PENDIENTE")).ToList();

        return Result<List<TollTicketInvoiceLinkLegacyDto>>.Success(dtos);
    }

    public async Task<Result<List<TollTicketInvoiceLinkLegacyDto>>> ListLinkedTollTicketsForInvoiceLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vendorInvoiceId <= 0)
            return Result<List<TollTicketInvoiceLinkLegacyDto>>.Failure("CompanyId y VendorInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var rows = await _context.TollTicketInvoiceReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == vendorInvoiceId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<TollTicketInvoiceLinkLegacyDto>>.Success(rows.Select(MapTollTicketInvoiceDto).ToList());
    }

    public async Task<Result<List<TollTicketInvoiceLinkLegacyDto>>> LinkOrUnlinkTollTicketsInvoiceLegacyAsync(
        LinkOrUnlinkTollTicketsInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new LinkOrUnlinkTollTicketsInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<TollTicketInvoiceLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<List<TollTicketInvoiceLinkLegacyDto>>.Failure("Factura de proveedor de casetas no encontrada.", "NOT_FOUND");

        var invoiceLinks = await _context.TollTicketInvoiceReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = invoiceLinks.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<List<TollTicketInvoiceLinkLegacyDto>>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var ids = request.IaveTagTransactionIds.Distinct().ToList();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        if (request.ActionType == "Inserta")
        {
            var transactions = await _context.IaveTagTransactions
                .Where(t => !t.IsDeleted && t.CompanyId == request.CompanyId && ids.Contains(t.Id))
                .ToListAsync(ct);
            if (transactions.Count != ids.Count)
                return Result<List<TollTicketInvoiceLinkLegacyDto>>.Failure("Una o más casetas no fueron encontradas.", "NOT_FOUND");

            var alreadyLinked = await _context.TollTicketInvoiceReconciliationRecords
                .AsNoTracking()
                .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && ids.Contains(x.IaveTagTransactionId), ct);
            if (alreadyLinked)
                return Result<List<TollTicketInvoiceLinkLegacyDto>>.Failure("Una o más casetas ya están vinculadas a una factura.", "DUPLICATE_LINK");

            foreach (var tx in transactions)
            {
                var record = new TollTicketInvoiceReconciliationRecord
                {
                    CompanyId = request.CompanyId,
                    VendorInvoiceId = invoice.Id,
                    VendorId = invoice.VendorId,
                    InvoiceFolio = invoice.InvoiceNumber,
                    IaveTagTransactionId = tx.Id,
                    TagNumber = tx.TagNumber,
                    EconomicNumber = tx.VehicleUnitNumber,
                    TollBoothName = tx.TollBoothName,
                    CrossingDateUtc = tx.CrossingDateTimeUtc,
                    TollAmount = tx.DebitedAmount,
                    Status = "EN_FACTURA",
                    CreatedAtUtc = nowUtc,
                    CreatedBy = actor
                };
                tx.InvoiceNumber = invoice.InvoiceNumber;
                tx.InvoicedAmount = tx.DebitedAmount;
                tx.CfdiUuid = invoice.Uuid;
                tx.UpdatedAtUtc = nowUtc;
                tx.UpdatedBy = actor;
                _context.TollTicketInvoiceReconciliationRecords.Add(record);
                invoiceLinks.Add(record);
            }

            await _context.SaveChangesAsync(ct);
            return Result<List<TollTicketInvoiceLinkLegacyDto>>.Success(invoiceLinks.Select(MapTollTicketInvoiceDto).ToList());
        }

        var targetSet = ids.ToHashSet();
        var toDelete = invoiceLinks.Where(x => targetSet.Contains(x.IaveTagTransactionId)).ToList();
        if (toDelete.Count == 0)
            return Result<List<TollTicketInvoiceLinkLegacyDto>>.Failure("No se encontraron casetas vinculadas para eliminar.", "NOT_FOUND");

        var txToClear = await _context.IaveTagTransactions
            .Where(t => !t.IsDeleted && t.CompanyId == request.CompanyId && targetSet.Contains(t.Id))
            .ToListAsync(ct);

        foreach (var item in toDelete)
        {
            item.Status = "DESVINCULADO";
            item.IsDeleted = true;
            item.DeletedAtUtc = nowUtc;
            item.DeletedBy = actor;
            item.UpdatedAtUtc = nowUtc;
            item.UpdatedBy = actor;
        }
        foreach (var tx in txToClear)
        {
            tx.InvoiceNumber = null;
            tx.InvoicedAmount = null;
            tx.CfdiUuid = null;
            tx.UpdatedAtUtc = nowUtc;
            tx.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        var remaining = invoiceLinks.Where(x => !x.IsDeleted).Select(MapTollTicketInvoiceDto).ToList();
        return Result<List<TollTicketInvoiceLinkLegacyDto>>.Success(remaining);
    }

    public async Task<Result<int>> SendTollInvoiceToCxPLegacyAsync(
        SendTollInvoiceToCxPLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendTollInvoiceToCxPLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<int>.Failure("Factura de proveedor de casetas no encontrada.", "NOT_FOUND");

        var linked = await _context.TollTicketInvoiceReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<int>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "DUPLICATE_CXP");

        if (linked.Count == 0)
            return Result<int>.Failure("No existen casetas vinculadas a la factura para enviar a CXP.", "NO_LINKED_TOLLS");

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
        invoice.MatchingNotes = $"Conciliación de casetas enviada a CXP por {actor} ({linked.Count} cruces).";
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(linked.Count);
    }

    private static TollTicketInvoiceLinkLegacyDto MapTollTicketInvoiceDto(TollTicketInvoiceReconciliationRecord x) => new(
        x.Id, x.CompanyId, x.VendorInvoiceId, x.VendorId, x.InvoiceFolio,
        x.IaveTagTransactionId, x.TagNumber, x.EconomicNumber, x.TollBoothName,
        x.CrossingDateUtc, x.TollAmount, x.LinkedCxPId, x.Status);
}
