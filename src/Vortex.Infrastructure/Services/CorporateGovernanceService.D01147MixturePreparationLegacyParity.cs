using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<MixturePreparationLegacyDto>> GetMixturePreparationByIdLegacyAsync(
        int companyId,
        int mixtureId,
        CancellationToken ct = default)
    {
        if (mixtureId <= 0)
            return Result<MixturePreparationLegacyDto>.Failure("El ID de revoltura es requerido.", "VALIDATION_ERROR");

        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var entity = await _dbContext.MixturePreparationConfirmationRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.Id == mixtureId, ct);

        return entity == null
            ? Result<MixturePreparationLegacyDto>.Failure("Revoltura no encontrada.", "NOT_FOUND")
            : Result<MixturePreparationLegacyDto>.Success(MapMixturePreparationDto(entity));
    }

    public async Task<Result<MixturePreparationLegacyDto>> UpsertMixturePreparationLegacyAsync(
        UpsertMixturePreparationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertMixturePreparationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<MixturePreparationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var folio = request.MixtureFolio.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.MixturePreparationConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.MixtureFolio == folio, ct);

        if (entity == null)
        {
            entity = new MixturePreparationConfirmationRecord
            {
                CompanyId = request.CompanyId,
                MixtureFolio = folio,
                FormulaPreparer = request.FormulaPreparer.Trim(),
                ScheduledQuantity = request.ScheduledQuantity,
                ConfirmedQuantity = 0m,
                Status = "PENDIENTE",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.MixturePreparationConfirmationRecords.Add(entity);
        }
        else
        {
            entity.FormulaPreparer = request.FormulaPreparer.Trim();
            entity.ScheduledQuantity = request.ScheduledQuantity;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<MixturePreparationLegacyDto>.Success(MapMixturePreparationDto(entity));
    }

    public async Task<Result<MixturePreparationLegacyDto>> FinalizeMixturePreparationLegacyAsync(
        FinalizeMixturePreparationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new FinalizeMixturePreparationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<MixturePreparationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.MixturePreparationConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.MixtureId, ct);

        if (entity == null)
            return Result<MixturePreparationLegacyDto>.Failure("El registro no fue Actualizado! intente mas tarde o llame a soporte por favor.", "NOT_FOUND");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.ConfirmedQuantity = request.ConfirmedQuantity;
        entity.Status = "FINALIZADA";
        entity.FinalizedAtUtc = nowUtc;
        entity.FinalizedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<MixturePreparationLegacyDto>.Success(MapMixturePreparationDto(entity));
    }

    private static MixturePreparationLegacyDto MapMixturePreparationDto(MixturePreparationConfirmationRecord x) =>
        new(x.Id, x.CompanyId, x.MixtureFolio, x.FormulaPreparer, x.ScheduledQuantity, x.ConfirmedQuantity, x.Status, x.FinalizedAtUtc, x.FinalizedBy);
}
