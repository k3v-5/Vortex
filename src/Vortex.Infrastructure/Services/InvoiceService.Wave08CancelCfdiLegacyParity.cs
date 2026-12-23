using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<CancelCfdiWave08Response>> CancelCfdiWithGuardsWave08Async(
        long companyId, CancelCfdiWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var doc = await _context.CfdiBillingDocuments
            .FirstOrDefaultAsync(d => d.Id == request.CfdiDocumentId && d.CompanyId == companyId && !d.IsDeleted, ct);
        if (doc == null)
            return Result<CancelCfdiWave08Response>.Failure("Comprobante fiscal CFDI no encontrado.", "CFDI_NOT_FOUND");

        if (request.HasActiveRelatedDocuments)
        {
            return Result<CancelCfdiWave08Response>.Failure("Tiene documentos relacionados con estatus en el SAT = Vigente", "RELATED_CFDI_ACTIVE");
        }

        if (request.CancellationReasonCode.Trim() == "01" && string.IsNullOrWhiteSpace(request.SubstitutionUuid))
        {
            return Result<CancelCfdiWave08Response>.Failure("El motivo SAT 01 requiere UUID de comprobante sustituto.", "SUBSTITUTION_UUID_REQUIRED");
        }

        doc.EstadoTimbrado = "Cancelado";
        doc.MensajePac = string.IsNullOrWhiteSpace(request.SubstitutionUuid)
            ? $"Cancelado motivo {request.CancellationReasonCode}"
            : $"Cancelado motivo {request.CancellationReasonCode} sustituye:{request.SubstitutionUuid}";
        doc.UpdatedAtUtc = DateTime.UtcNow;
        doc.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;

        await _context.SaveChangesAsync(ct);

        return Result<CancelCfdiWave08Response>.Success(new CancelCfdiWave08Response(
            doc.Id, $"{doc.Serie}-{doc.Folio}", doc.EstadoTimbrado, "CFDI cancelado correctamente."));
    }
}
