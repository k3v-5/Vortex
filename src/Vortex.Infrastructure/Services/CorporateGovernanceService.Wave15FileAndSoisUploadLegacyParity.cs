using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<int>> ProcessGenericOrSoisUploadWave15Async(
        int companyId, GenericFileOrSoisUploadWave15Request request, string user = "system", CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(request.SoisBatchReference))
        {
            var wo = await _dbContext.WorkOrders
                .FirstOrDefaultAsync(x => x.Id == request.TargetEntityId && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (wo != null)
            {
                wo.UpdateStatus("SOIS_ACTUALIZADO", user);
            }
        }

        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = request.TargetEntityType.Trim().ToUpperInvariant(),
            EntityId = request.TargetEntityId.ToString(),
            Folio = request.SoisBatchReference?.Trim() ?? $"UP-{request.TargetEntityId}",
            DocumentCategory = "CargaArchivo",
            DocumentTypeName = string.IsNullOrWhiteSpace(request.SoisBatchReference) ? "CARGA_GENERICA" : "CARGA_SOIS",
            FileName = request.FileName.Trim(),
            FileExtension = System.IO.Path.GetExtension(request.FileName.Trim()),
            FilePath = $"/attachments/uploads/{request.TargetEntityId}/{request.FileName.Trim()}",
            ValidationStatus = "Validado",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.DigitalAttachmentRecords.Add(doc);
        await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success(doc.Id);
    }
}
