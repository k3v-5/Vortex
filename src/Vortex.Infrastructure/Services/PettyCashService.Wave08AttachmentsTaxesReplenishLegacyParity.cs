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

public partial class PettyCashService
{
    public async Task<Result<IReadOnlyList<PettyCashAttachmentWave08Dto>>> GetPettyCashAttachmentsWave08Async(
        int companyId, int transactionId, CancellationToken ct = default)
    {
        var items = await _context.PettyCashEvidenceAttachments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.PettyCashTransactionId == transactionId && !a.IsDeleted)
            .OrderByDescending(a => a.CreatedAtUtc)
            .Select(a => new PettyCashAttachmentWave08Dto(
                a.Id, a.PettyCashTransactionId, a.FileName, a.FileType, a.FilePath, a.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PettyCashAttachmentWave08Dto>>.Success(items);
    }

    public async Task<Result<PettyCashAttachmentWave08Dto>> ManagePettyCashAttachmentWave08Async(
        int companyId, PettyCashAttachmentWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var att = await _context.PettyCashEvidenceAttachments
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (att == null)
                return Result<PettyCashAttachmentWave08Dto>.Failure("Adjunto de caja chica no encontrado.", "ATTACHMENT_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = now;
            att.DeletedBy = user;
            att.Status = "ELIMINADO";
            await _context.SaveChangesAsync(ct);

            return Result<PettyCashAttachmentWave08Dto>.Success(new PettyCashAttachmentWave08Dto(
                att.Id, att.PettyCashTransactionId, att.FileName, att.FileType, att.FilePath, att.Status));
        }

        var entity = new PettyCashEvidenceAttachment
        {
            CompanyId = companyId,
            PettyCashTransactionId = request.PettyCashTransactionId,
            FileName = request.FileName,
            FileType = request.FileType,
            FilePath = request.FilePath,
            DocumentFolio = request.DocumentFolio,
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.PettyCashEvidenceAttachments.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<PettyCashAttachmentWave08Dto>.Success(new PettyCashAttachmentWave08Dto(
            entity.Id, entity.PettyCashTransactionId, entity.FileName, entity.FileType, entity.FilePath, entity.Status));
    }

    public async Task<Result<PettyCashTaxesComputeWave08Response>> ComputeOrClearTaxesWave08Async(
        int companyId, PettyCashTaxesComputeWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var tx = await _context.PettyCashTransactions
            .FirstOrDefaultAsync(t => t.Id == request.PettyCashTransactionId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (tx == null)
            return Result<PettyCashTaxesComputeWave08Response>.Failure("Movimiento de caja chica no encontrado.", "TX_NOT_FOUND");

        if (request.ClearTaxes)
        {
            tx.Subtotal = request.Subtotal;
            tx.TaxAmount = 0m;
            tx.RetainedTaxAmount = 0m;
            tx.TotalAmount = request.Subtotal;
            tx.UpdatedAtUtc = DateTime.UtcNow;
            tx.UpdatedBy = user;
            await _context.SaveChangesAsync(ct);

            return Result<PettyCashTaxesComputeWave08Response>.Success(new PettyCashTaxesComputeWave08Response(
                tx.Id, tx.Subtotal, tx.TaxAmount, tx.RetainedTaxAmount, tx.TotalAmount, "Impuestos eliminados."));
        }

        var tax = decimal.Round(request.Subtotal * request.VatRate, 2);
        var ret = decimal.Round(request.Subtotal * request.RetentionRate, 2);
        tx.Subtotal = request.Subtotal;
        tx.TaxAmount = tax;
        tx.RetainedTaxAmount = ret;
        tx.TotalAmount = request.Subtotal + tax - ret;
        tx.UpdatedAtUtc = DateTime.UtcNow;
        tx.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<PettyCashTaxesComputeWave08Response>.Success(new PettyCashTaxesComputeWave08Response(
            tx.Id, tx.Subtotal, tx.TaxAmount, tx.RetainedTaxAmount, tx.TotalAmount, "Impuestos generados"));
    }

    public async Task<Result<PettyCashReplenishmentAuthWave08Response>> RequestOrAuthorizeReplenishmentWave08Async(
        int companyId, PettyCashReplenishmentAuthWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var fund = await _context.PettyCashFunds
            .FirstOrDefaultAsync(f => f.Id == request.PettyCashFundId && f.CompanyId == companyId && !f.IsDeleted, ct);
        if (fund == null)
            return Result<PettyCashReplenishmentAuthWave08Response>.Failure("Fondo de caja chica no encontrado.", "FUND_NOT_FOUND");

        if (request.RequestedAmount <= 0m)
            return Result<PettyCashReplenishmentAuthWave08Response>.Failure("El importe de reposicion debe ser mayor a cero.", "INVALID_AMOUNT");

        var now = DateTime.UtcNow;
        var auth = new PettyCashMovementAuthRecord
        {
            CompanyId = companyId,
            MovementFolio = $"REP-{fund.FundCode}-{now:yyyyMMddHHmmss}",
            PettyCashBoxName = fund.FundName,
            ApplicantName = fund.CustodianFullName,
            ConceptName = request.ConceptName,
            Amount = request.RequestedAmount,
            MovementDateUtc = now.Date,
            Status = request.AuthorizeImmediately ? "AUTORIZADA" : "SOLICITADA",
            DecisionBy = request.AuthorizeImmediately ? user : string.Empty,
            DecisionAtUtc = request.AuthorizeImmediately ? now : null,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.PettyCashMovementAuthRecords.Add(auth);
        fund.PendingReplenishmentAmount += request.RequestedAmount;
        if (request.AuthorizeImmediately)
            fund.CurrentBalance += request.RequestedAmount;
        fund.UpdatedAtUtc = now;
        fund.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);

        return Result<PettyCashReplenishmentAuthWave08Response>.Success(
            new PettyCashReplenishmentAuthWave08Response(auth.Id, fund.Id, fund.PendingReplenishmentAmount, auth.Status));
    }
}
