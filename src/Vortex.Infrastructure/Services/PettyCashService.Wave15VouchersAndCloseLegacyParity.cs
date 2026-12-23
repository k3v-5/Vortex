using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<int>> AttachPettyCashVoucherOrCloseWave15Async(
        int companyId, PettyCashVoucherAttachWave15Request request, string user = "system", CancellationToken ct = default)
    {
        var tx = await _context.PettyCashTransactions
            .FirstOrDefaultAsync(x => x.Id == request.TransactionId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (tx == null)
            return Result<int>.Failure("Movimiento de caja chica no encontrado.", "PETTY_CASH_TX_NOT_FOUND");

        var att = new PettyCashEvidenceAttachment
        {
            CompanyId = companyId,
            PettyCashTransactionId = tx.Id,
            FileName = request.FileName.Trim(),
            FileType = System.IO.Path.GetExtension(request.FileName.Trim()),
            FilePath = $"/attachments/petty-cash/{tx.Id}/{request.FileName.Trim()}",
            DocumentFolio = request.DocumentFolio?.Trim(),
            UserComments = request.Comments?.Trim(),
            Status = request.CloseCheck ? "CERRADA" : "ADJUNTADA",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _context.PettyCashEvidenceAttachments.Add(att);
        tx.UpdatedAtUtc = DateTime.UtcNow;
        tx.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<int>.Success(att.Id);
    }
}
