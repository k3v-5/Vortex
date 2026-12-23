using System;
using System.Collections.Generic;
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
    public async Task<Result<UvaVerificationDictamenSummaryLegacyDto>> QueryUvaVerificationDictamensLegacyAsync(
        int companyId,
        string? economicNumber = null,
        string? verificationCenter = null,
        string? hologramNumber = null,
        string? overallResult = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UvaVerificationDictamenSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.UvaVerificationDictamenRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(economicNumber))
            query = query.Where(x => x.EconomicNumber.Contains(economicNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(verificationCenter))
            query = query.Where(x => x.UvaVerificationCenter.Contains(verificationCenter.Trim()));

        if (!string.IsNullOrWhiteSpace(hologramNumber))
            query = query.Where(x => x.UvaHologramNumber.Contains(hologramNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(overallResult))
            query = query.Where(x => x.OverallResult == overallResult.Trim().ToUpperInvariant());

        var nowUtc = DateTime.UtcNow;
        var rows = await query.OrderByDescending(x => x.InspectionDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);

        var dtos = rows.Select(x => new UvaVerificationDictamenLegacyDto(
            x.Id,
            x.CompanyId,
            x.InspectionFolio,
            x.EconomicNumber,
            x.UvaDictamenFolio,
            x.UvaVerificationCenter,
            x.UvaHologramNumber,
            x.InspectionDateUtc,
            x.UvaValidityExpirationDateUtc,
            x.OverallResult,
            x.InspectionType,
            x.InspectorName,
            x.UvaValidityExpirationDateUtc < nowUtc,
            x.Notes)).ToList();

        return Result<UvaVerificationDictamenSummaryLegacyDto>.Success(new UvaVerificationDictamenSummaryLegacyDto(
            dtos.Count,
            dtos.Count(d => d.OverallResult == "APROBADO"),
            dtos.Count(d => d.OverallResult == "RECHAZADO"),
            dtos.Count(d => d.IsExpired),
            dtos));
    }

    public async Task<Result<UvaVerificationDictamenLegacyDto>> UpsertUvaVerificationDictamenLegacyAsync(
        UpsertUvaVerificationDictamenLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertUvaVerificationDictamenLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<UvaVerificationDictamenLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var dictamenFolio = request.UvaDictamenFolio.Trim().ToUpperInvariant();
        var existing = await _dbContext.UvaVerificationDictamenRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.UvaDictamenFolio == dictamenFolio, ct);

        if (existing == null)
        {
            existing = new UvaVerificationDictamenRecord
            {
                CompanyId = request.CompanyId,
                UvaDictamenFolio = dictamenFolio,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.UvaVerificationDictamenRecords.Add(existing);
        }

        existing.InspectionFolio = request.InspectionFolio.Trim().ToUpperInvariant();
        existing.EconomicNumber = request.EconomicNumber.Trim().ToUpperInvariant();
        existing.UvaVerificationCenter = request.UvaVerificationCenter.Trim();
        existing.UvaHologramNumber = request.UvaHologramNumber.Trim().ToUpperInvariant();
        existing.InspectionDateUtc = request.InspectionDateUtc;
        existing.UvaValidityExpirationDateUtc = request.UvaValidityExpirationDateUtc;
        existing.OverallResult = request.OverallResult.Trim().ToUpperInvariant();
        existing.InspectionType = request.InspectionType.Trim().ToUpperInvariant();
        existing.InspectorName = request.InspectorName.Trim();
        existing.Notes = request.Notes?.Trim();
        existing.UpdatedBy = request.User.Trim();
        existing.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);

        return Result<UvaVerificationDictamenLegacyDto>.Success(new UvaVerificationDictamenLegacyDto(
            existing.Id,
            existing.CompanyId,
            existing.InspectionFolio,
            existing.EconomicNumber,
            existing.UvaDictamenFolio,
            existing.UvaVerificationCenter,
            existing.UvaHologramNumber,
            existing.InspectionDateUtc,
            existing.UvaValidityExpirationDateUtc,
            existing.OverallResult,
            existing.InspectionType,
            existing.InspectorName,
            existing.UvaValidityExpirationDateUtc < nowUtc,
            existing.Notes));
    }
}
