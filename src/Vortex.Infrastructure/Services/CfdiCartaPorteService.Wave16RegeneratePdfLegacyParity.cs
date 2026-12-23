using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CfdiCartaPorteService
{
    public async Task<Result<string>> RegenerateCartaPortePdfWave16Async(
        int companyId, RegenerateCartaPortePdfWave16Request request, string user = "system", CancellationToken ct = default)
    {
        var cp = await _context.CartaPorteComprobantes
            .FirstOrDefaultAsync(x => x.Id == request.ComprobanteId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (cp == null)
            return Result<string>.Failure("Carta Porte no encontrada.", "CARTA_PORTE_NOT_FOUND");

        _context.DigitalAttachmentRecords.Add(new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "CARTA_PORTE_PDF",
            EntityId = cp.Id.ToString(),
            Folio = cp.Folio,
            DocumentCategory = "CartaPortePDF",
            DocumentTypeName = "PDF_REGENERADO",
            FileName = request.PdfFileName.Trim(),
            FileExtension = ".pdf",
            FilePath = $"/attachments/carta-porte/{cp.Id}/{request.PdfFileName.Trim()}",
            ValidationStatus = "Validado",
            Notes = request.TrackingNotes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        });
        cp.UpdatedAtUtc = DateTime.UtcNow;
        cp.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"PDF {request.PdfFileName.Trim()} regenerado para Carta Porte {cp.Folio}.");
    }
}
