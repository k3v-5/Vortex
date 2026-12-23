using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public Task<Result<int>> ManageInspectionImageWave10Async(
        int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default)
        => ManageInspectionImageCoreWave10Async(_context, companyId, request, user, ct);

    internal static async Task<Result<int>> ManageInspectionImageCoreWave10Async(
        VortexDbContext db, int companyId, ManageDigitalAttachmentWave10Request request, string user, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var img = await db.DigitalAttachmentRecords
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (img == null)
                return Result<int>.Failure("Imagen de inspeccion no encontrada.", "IMAGE_NOT_FOUND");

            img.IsDeleted = true;
            img.DeletedAtUtc = now;
            img.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await db.SaveChangesAsync(ct);
            return Result<int>.Success(img.Id);
        }

        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "INSPECCION_IMAGEN",
            EntityId = request.EntityId,
            Folio = $"IMG-{request.EntityId}",
            DocumentCategory = "InspeccionPatioImagen",
            DocumentTypeName = request.DocumentTypeName,
            FileName = request.FileName,
            FilePath = request.FilePath,
            ValidationStatus = "Vigente",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        db.DigitalAttachmentRecords.Add(doc);
        await db.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }
}
