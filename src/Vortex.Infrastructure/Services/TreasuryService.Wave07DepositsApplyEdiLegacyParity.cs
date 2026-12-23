using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<IReadOnlyList<BankDepositAttachmentRowWave07Dto>>> GetBankDepositsForAttachmentsWave07Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _context.PaymentReceiptComplements.AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c => c.Folio.ToLower().Contains(term) || c.CustomerName.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(c => c.Id).Take(300)
            .Select(c => new BankDepositAttachmentRowWave07Dto(
                c.Id, c.Folio, c.CustomerName, c.CustomerRfc,
                c.TotalAmountPaid, c.PaymentDateUtc, c.OperationReference))
            .ToListAsync(ct);
        return Result<IReadOnlyList<BankDepositAttachmentRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> AttachBankDepositComplementWave07Async(
        int companyId, AttachBankDepositComplementWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var complement = new PaymentReceiptComplement
        {
            CompanyId = companyId,
            Folio = request.Folio.Trim(),
            Serie = "REP",
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName.Trim(),
            CustomerRfc = request.CustomerRfc.Trim().ToUpperInvariant(),
            CustomerTaxRegime = "601",
            CustomerZipCode = "64000",
            PaymentDateUtc = now,
            PaymentFormSat = string.IsNullOrWhiteSpace(request.PaymentFormSat) ? "03" : request.PaymentFormSat.Trim(),
            Currency = "MXN",
            ExchangeRate = 1m,
            TotalAmountPaid = request.AmountPaid,
            OperationReference = request.OperationReference.Trim(),
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.PaymentReceiptComplements.Add(complement);
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(
            new LegacyPickActionResultWave07Dto(true, complement.Id, "Archivo Cargado Correctamente"));
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> ApplyInvoicesToDepositWave07Async(
        int companyId, ApplyInvoicesToDepositWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var invoice = await _context.FreightInvoices
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (invoice is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Factura no encontrada para aplicación de depósito.");

        var prevApps = await _context.CustomerPaymentApplications.AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.InvoiceId == invoice.Id && !a.IsDeleted)
            .ToListAsync(ct);
        var alreadyPaid = prevApps.Sum(a => a.AmountApplied);
        var prevBal = Math.Max(0m, invoice.TotalAmount - alreadyPaid);

        if (request.AmountToApply > prevBal && prevBal > 0m)
            return Result<LegacyPickActionResultWave07Dto>.Failure("El importe aplicado excede el saldo pendiente de la factura.");

        var app = new CustomerPaymentApplication(
            0, companyId, request.CustomerId, invoice.Id,
            string.IsNullOrWhiteSpace(request.InvoiceFolio) ? invoice.Folio : request.InvoiceFolio.Trim(),
            $"APL-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            DateTime.UtcNow, prevBal, request.AmountToApply, 1, "03", "DEP-APP", request.BankMovementId);

        _context.CustomerPaymentApplications.Add(app);
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(
            new LegacyPickActionResultWave07Dto(true, app.Id, "Factura aplicada al depósito correctamente."));
    }

    public async Task<Result<IReadOnlyList<EdiErrorBatchRowWave07Dto>>> GetEdiErrorBatchesWave07Async(
        int companyId, bool? onlyUnresolved = null, CancellationToken ct = default)
    {
        var query = from err in _context.EdiTransactionErrors.AsNoTracking()
                    join batch in _context.EdiTransactionBatches.AsNoTracking() on err.EdiBatchId equals batch.Id
                    where !err.IsDeleted && !batch.IsDeleted && err.CompanyId == companyId
                    select new { Err = err, Batch = batch };

        if (onlyUnresolved == true)
            query = query.Where(x => !x.Err.IsResolved);

        var rows = await query.OrderByDescending(x => x.Err.Id).Take(300)
            .Select(x => new EdiErrorBatchRowWave07Dto(
                x.Err.Id, x.Batch.Id, x.Batch.BatchFolio, x.Batch.TradingPartnerCode,
                x.Err.RecordLineNumber, x.Err.SegmentIdentifier, x.Err.ErrorCode,
                x.Err.ErrorDescription, x.Err.IsResolved))
            .ToListAsync(ct);
        return Result<IReadOnlyList<EdiErrorBatchRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> ReprocessEdiErrorBatchesWave07Async(
        int companyId, ReprocessEdiErrorsWave07Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.ErrorIds is null || request.ErrorIds.Count == 0)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Debe seleccionar al menos un registro EDI con error.");

        var errs = await _context.EdiTransactionErrors
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && request.ErrorIds.Contains(e.Id))
            .ToListAsync(ct);
        if (errs.Count == 0)
            return Result<LegacyPickActionResultWave07Dto>.Failure("No se encontraron registros EDI.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        foreach (var e in errs)
        {
            e.IsResolved = true;
            e.ResolvedAtUtc = now;
            e.ResolutionNotes = request.ResolutionNotes ?? "Reprocesado manualmente";
            e.UpdatedAtUtc = now;
            e.UpdatedBy = actor;
        }
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(
            new LegacyPickActionResultWave07Dto(true, errs.Count, $"Reprocesados {errs.Count} errores EDI."));
    }
}
