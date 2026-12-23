using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<string>> ManageAgreementScheduleOrDocsWave16Async(
        int companyId, CustomerAgreementDocFlagWave16Request request, string user = "system", CancellationToken ct = default)
    {
        var agr = await _dbContext.CommercialAgreements
            .FirstOrDefaultAsync(x => x.Id == request.AgreementId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (agr == null)
            return Result<string>.Failure("Convenio no encontrado.", "AGREEMENT_NOT_FOUND");

        _dbContext.DigitalAttachmentRecords.Add(new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "CONVENIO_CLIENTE_DOC",
            EntityId = agr.Id.ToString(),
            Folio = request.DocumentCode.Trim(),
            DocumentCategory = request.PrintWithInvoice ? "IMPRESION_FACTURA" : "DOCUMENTO_CLIENTE",
            DocumentTypeName = request.DocumentCode.Trim(),
            FileName = $"{request.DocumentCode.Trim()}.pdf",
            FileExtension = ".pdf",
            ValidationStatus = request.IsRequired ? "Requerido" : "Opcional",
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        });
        agr.UpdatedAtUtc = DateTime.UtcNow;
        agr.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Configuracion de documento {request.DocumentCode.Trim()} aplicada en convenio {agr.AgreementFolio}.");
    }
}
