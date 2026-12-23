using System;
using System.Linq;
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
    public async Task<Result<PreBitacoraFerryTicketLegacyDto>> GetPreBitacoraFerryTicketLegacyAsync(
        int companyId,
        int preBitacoraId,
        string tripReference,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || preBitacoraId <= 0 || string.IsNullOrWhiteSpace(tripReference))
            return Result<PreBitacoraFerryTicketLegacyDto>.Failure("CompanyId, PreBitacoraId y TripReference son obligatorios.", "VALIDATION_ERROR");

        var normalizedTrip = tripReference.Trim().ToUpperInvariant();
        var entity = await _dbContext.PreBitacoraFerryTicketLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.PreBitacoraId == preBitacoraId && x.TripReference == normalizedTrip, ct);

        if (entity == null)
            return Result<PreBitacoraFerryTicketLegacyDto>.Failure($"Sin boleto de ferry registrado para viaje '{normalizedTrip}'.", "NOT_FOUND");

        return Result<PreBitacoraFerryTicketLegacyDto>.Success(MapFerryDto(entity));
    }

    public async Task<Result<PreBitacoraFerryTicketLegacyDto>> SavePreBitacoraFerryTicketLegacyAsync(
        SavePreBitacoraFerryTicketLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePreBitacoraFerryTicketLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PreBitacoraFerryTicketLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var normalizedTrip = request.TripReference.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.PreBitacoraFerryTicketLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PreBitacoraId == request.PreBitacoraId && x.TripReference == normalizedTrip, ct);

        if (entity == null)
        {
            entity = new PreBitacoraFerryTicketLegacyRecord
            {
                CompanyId = request.CompanyId,
                PreBitacoraId = request.PreBitacoraId,
                TripReference = normalizedTrip,
                CreatedBy = actor
            };
            _dbContext.PreBitacoraFerryTicketLegacyRecords.Add(entity);
        }

        entity.FerryTicketCode = request.FerryTicketCode.Trim().ToUpperInvariant();
        entity.Observations = request.Observations.Trim();
        entity.RegisteredByUser = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PreBitacoraFerryTicketLegacyDto>.Success(MapFerryDto(entity));
    }

    private static PreBitacoraFerryTicketLegacyDto MapFerryDto(PreBitacoraFerryTicketLegacyRecord x) => new(
        x.Id, x.CompanyId, x.PreBitacoraId, x.TripReference, x.FerryTicketCode, x.Observations, x.RegisteredByUser);
}
