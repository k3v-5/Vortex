using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CreditNoteAndRepService
{
    public async Task<Result<CancelCreditNoteWave08Response>> CancelCreditNoteWithSatGuardsWave08Async(
        int companyId, CancelCreditNoteWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var note = await _dbContext.CreditNotes
            .FirstOrDefaultAsync(n => n.Id == request.CreditNoteId && n.CompanyId == companyId && !n.IsDeleted, ct);
        if (note == null)
            return Result<CancelCreditNoteWave08Response>.Failure("Nota de credito no encontrada.", "CREDIT_NOTE_NOT_FOUND");

        if (!request.ForceSkipAppliedCheck)
        {
            var hasApplied = await _dbContext.CreditNoteApplications
                .AnyAsync(a => a.CreditNoteId == note.Id && a.CompanyId == companyId && a.AppliedAmount > 0m, ct);
            if (hasApplied)
            {
                return Result<CancelCreditNoteWave08Response>.Failure("La nota de crédito tiene aplicadas Facturas. Desaplique y vuelva a intentar", "CREDIT_NOTE_HAS_APPLIED_INVOICES");
            }
        }

        note.Status = CreditNoteStatus.Cancelled;
        note.ReasonNotes = $"[{request.CancellationReasonCode}] {request.ReasonNotes}".Trim();
        note.UpdatedAtUtc = DateTime.UtcNow;
        note.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;

        await _dbContext.SaveChangesAsync(ct);

        return Result<CancelCreditNoteWave08Response>.Success(new CancelCreditNoteWave08Response(
            note.Id, note.Folio, note.Status.ToString(), "Motivo de cancelacion registrado y nota cancelada."));
    }
}
