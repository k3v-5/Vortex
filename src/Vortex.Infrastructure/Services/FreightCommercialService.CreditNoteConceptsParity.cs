using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightCommercialService
{
    public async Task<Result<CreditNoteConceptLegacyDto>> GetCreditNoteConceptByIdLegacyAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.CommercialCreditNoteReasons
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CurrentCompanyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<CreditNoteConceptLegacyDto>.Failure("Concepto de nota de crédito no encontrado.");

        return Result<CreditNoteConceptLegacyDto>.Success(new CreditNoteConceptLegacyDto(
            item.Id,
            item.CompanyId,
            item.ReasonDescription,
            item.SatConceptCode,
            string.Empty));
    }

    public async Task<Result<CreditNoteConceptLegacyDto>> SaveCreditNoteConceptLegacyAsync(
        SaveCreditNoteConceptLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.NombreConcepto))
            return Result<CreditNoteConceptLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var companyId = CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(request.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : request.User.Trim();
        CommercialCreditNoteReason entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.CommercialCreditNoteReasons
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<CreditNoteConceptLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            existing.ReasonDescription = request.NombreConcepto.Trim();
            existing.SatConceptCode = string.IsNullOrWhiteSpace(request.CodigoSat) ? existing.SatConceptCode : request.CodigoSat.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var count = await _dbContext.CommercialCreditNoteReasons.CountAsync(x => x.CompanyId == companyId, cancellationToken) + 1;
            entity = new CommercialCreditNoteReason
            {
                CompanyId = companyId,
                ReasonCode = $"NC-{count:D4}",
                ReasonDescription = request.NombreConcepto.Trim(),
                SatConceptCode = string.IsNullOrWhiteSpace(request.CodigoSat) ? "84111506" : request.CodigoSat.Trim(),
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.CommercialCreditNoteReasons.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<CreditNoteConceptLegacyDto>.Success(new CreditNoteConceptLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ReasonDescription,
            entity.SatConceptCode,
            $"El registro <b>{entity.Id}</b> fue guardado!."));
    }

    public async Task<Result<string>> DeleteCreditNoteConceptLegacyAsync(
        int id,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var companyId = CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();

        var existing = await _dbContext.CommercialCreditNoteReasons
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        existing.IsDeleted = true;
        existing.Status = "BAJA";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }
}
