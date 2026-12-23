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

public partial class ExecutiveBiService
{
    public async Task<Result<SatArt69BBlacklistSummaryLegacyDto>> QuerySatArt69BBlacklistLegacyAsync(
        int companyId,
        string? search = null,
        string? satSituation = null,
        bool? onlyBlocked = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SatArt69BBlacklistSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.SatArt69BBlacklistEntryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.TaxpayerRfc.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.TaxpayerName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(satSituation) && !string.Equals(satSituation, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var normalizedSit = satSituation.Trim().ToUpperInvariant();
            query = query.Where(x => x.SatSituation == normalizedSit);
        }

        if (onlyBlocked == true)
            query = query.Where(x => x.IsBlockedForPayments);

        var rows = await query.OrderByDescending(x => x.IsBlockedForPayments).ThenBy(x => x.TaxpayerRfc).ToListAsync(ct);
        var items = rows.Select(MapArt69BDto).ToList();

        return Result<SatArt69BBlacklistSummaryLegacyDto>.Success(new SatArt69BBlacklistSummaryLegacyDto(
            items.Count,
            items.Count(x => x.SatSituation == "DEFINITIVO"),
            items.Count(x => x.SatSituation == "PRESUNTO"),
            items.Count(x => x.SatSituation is "DESVIRTUADO" or "SENTENCIA_FAVORABLE"),
            items.Count(x => x.IsBlockedForPayments),
            items));
    }

    public async Task<Result<SatArt69BBlacklistEntryLegacyDto>> UpsertSatArt69BBlacklistEntryLegacyAsync(
        UpsertSatArt69BBlacklistEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSatArt69BBlacklistEntryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SatArt69BBlacklistEntryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var normalizedRfc = request.TaxpayerRfc.Trim().ToUpperInvariant();
        var situation = request.SatSituation.Trim().ToUpperInvariant();
        var isBlocked = situation is "DEFINITIVO" or "PRESUNTO";
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var entity = await _dbContext.SatArt69BBlacklistEntryRecords
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.TaxpayerRfc == normalizedRfc && !x.IsDeleted, ct);

        if (entity == null)
        {
            entity = new SatArt69BBlacklistEntryRecord
            {
                CompanyId = request.CompanyId,
                TaxpayerRfc = normalizedRfc,
                CreatedBy = actor
            };
            _dbContext.SatArt69BBlacklistEntryRecords.Add(entity);
        }

        entity.TaxpayerName = request.TaxpayerName.Trim();
        entity.SatSituation = situation;
        entity.PresumptionOfficialGazette = request.PresumptionOfficialGazette.Trim();
        entity.PresumptionDofDateUtc = request.PresumptionDofDateUtc;
        entity.DefinitiveOfficialGazette = request.DefinitiveOfficialGazette.Trim();
        entity.DefinitiveDofDateUtc = request.DefinitiveDofDateUtc;
        entity.IsBlockedForPayments = isBlocked;
        entity.LastValidatedUtc = DateTime.UtcNow;
        entity.Notes = request.Notes.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<SatArt69BBlacklistEntryLegacyDto>.Success(MapArt69BDto(entity));
    }

    public async Task<Result<SatArt69BRfcVerificationLegacyDto>> VerifySatArt69BRfcLegacyAsync(
        int companyId,
        string taxpayerRfc,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(taxpayerRfc))
            return Result<SatArt69BRfcVerificationLegacyDto>.Failure("CompanyId y TaxpayerRfc son obligatorios.", "VALIDATION_ERROR");

        var normalizedRfc = taxpayerRfc.Trim().ToUpperInvariant();
        var match = await _dbContext.SatArt69BBlacklistEntryRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.TaxpayerRfc == normalizedRfc && !x.IsDeleted, ct);

        if (match == null)
        {
            return Result<SatArt69BRfcVerificationLegacyDto>.Success(
                new SatArt69BRfcVerificationLegacyDto(normalizedRfc, false, false, "NO_ENCONTRADO", "SIN_RIESGO"));
        }

        var riskTier = match.IsBlockedForPayments ? "ALTO_FISCAL" : "LIBERADO";
        return Result<SatArt69BRfcVerificationLegacyDto>.Success(
            new SatArt69BRfcVerificationLegacyDto(normalizedRfc, true, match.IsBlockedForPayments, match.SatSituation, riskTier));
    }

    private static SatArt69BBlacklistEntryLegacyDto MapArt69BDto(SatArt69BBlacklistEntryRecord x) => new(
        x.Id, x.CompanyId, x.TaxpayerRfc, x.TaxpayerName, x.SatSituation,
        x.IsBlockedForPayments ? "ALTO_FISCAL" : "LIBERADO",
        x.PresumptionOfficialGazette, x.PresumptionDofDateUtc,
        x.DefinitiveOfficialGazette, x.DefinitiveDofDateUtc,
        x.IsBlockedForPayments, x.LastValidatedUtc, x.Notes);
}
