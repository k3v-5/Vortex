using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<string>> UpdateUnitAttachmentValidityWave14Async(
        int companyId, UpdateUnitAttachmentValidityWave14Request request, string user = "system", CancellationToken ct = default)
    {
        var doc = await _context.DigitalAttachmentRecords
            .FirstOrDefaultAsync(x => x.Id == request.AttachmentId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (doc == null)
            return Result<string>.Failure("Documento adjunto de unidad no encontrado.", "UNIT_ATTACHMENT_NOT_FOUND");

        doc.ExpirationDate = request.ExpirationDateUtc;
        doc.ValidationStatus = request.ValidationStatus.Trim();
        doc.ValidatedBy = user;
        doc.ValidationDate = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Notes))
            doc.Notes = request.Notes.Trim();
        doc.UpdatedAtUtc = DateTime.UtcNow;
        doc.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Vigencia de documento {doc.Id} actualizada ({doc.ValidationStatus}).");
    }
}
