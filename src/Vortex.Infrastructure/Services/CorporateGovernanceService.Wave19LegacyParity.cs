using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<string>> RequestPasswordRecoveryOrRegisterWave19Async(
        PasswordRecoveryOrRegisterWave19Request request,
        CancellationToken cancellationToken = default)
    {
        if (!request.HasActiveMailbox)
            return Result<string>.Failure("favor de acercarse a su departamento de sistemas!");

        var kind = request.IsRegistration ? "SELF_REGISTER" : "PASSWORD_RECOVERY";
        _dbContext.UserAccessPortalRequests.Add(new UserAccessPortalRequest
        {
            CompanyId = request.CompanyId,
            UserNameOrEmail = request.UserNameOrEmail.Trim(),
            Folio = $"{kind}-{DateTime.UtcNow:yyyyMMddHHmmss}",
            RequestKind = kind,
            Status = "SOLICITADO",
            Notes = request.UserNameOrEmail.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Solicitud enviada por correo");
    }

    public async Task<Result<int>> ManageDocumentScaleOrIsoReportWave19Async(
        DocumentScaleIsoWave19Request request,
        CancellationToken cancellationToken = default)
    {
        if (request.ClearConfirmationDate)
        {
            var existing = await _dbContext.DocumentScaleIsoRecords
                .FirstOrDefaultAsync(d => d.CompanyId == request.CompanyId
                    && d.ReferenceFolio == request.ReferenceFolio.Trim()
                    && !d.IsDeleted, cancellationToken);
            if (existing is null)
                return Result<int>.Failure($"Documento {request.ReferenceFolio} no encontrado.");

            existing.ConfirmationDateUtc = null;
            existing.Status = "FECHA_ELIMINADA";
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = "system";
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<int>.Success(existing.Id);
        }

        var rec = new DocumentScaleIsoRecord
        {
            CompanyId = request.CompanyId,
            ReferenceFolio = request.ReferenceFolio.Trim(),
            RecordKind = request.RecordKind.Trim(),
            WeightKg = request.WeightKg ?? 0m,
            ConfirmationDateUtc = DateTime.UtcNow,
            Status = "REGISTRADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.DocumentScaleIsoRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
