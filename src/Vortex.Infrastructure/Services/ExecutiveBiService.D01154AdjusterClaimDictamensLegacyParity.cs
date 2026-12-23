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
    public async Task<Result<List<InsuranceAdjusterDictamenLegacyDto>>> ListInsuranceAdjusterDictamensLegacyAsync(
        int companyId,
        string? claimFolio = null,
        string? adjusterName = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<InsuranceAdjusterDictamenLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.InsuranceAdjusterDictamenRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(claimFolio))
            query = query.Where(x => x.ClaimFolio.Contains(claimFolio.Trim()));

        if (!string.IsNullOrWhiteSpace(adjusterName))
            query = query.Where(x => x.AdjusterName.Contains(adjusterName.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.DictamenStatus == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.IncidentDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<InsuranceAdjusterDictamenLegacyDto>>.Success(rows.Select(MapAdjusterDictamenDto).ToList());
    }

    public async Task<Result<InsuranceAdjusterDictamenLegacyDto>> UpsertInsuranceAdjusterDictamenLegacyAsync(
        UpsertInsuranceAdjusterDictamenLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertInsuranceAdjusterDictamenLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<InsuranceAdjusterDictamenLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        decimal netExposure = Math.Max(0m, request.EstimatedDamageAmount - request.RecoveredAmount);
        var nowUtc = DateTime.UtcNow;
        var folio = request.ClaimFolio.Trim().ToUpperInvariant();
        var existing = await _dbContext.InsuranceAdjusterDictamenRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ClaimFolio == folio, ct);

        if (existing == null)
        {
            existing = new InsuranceAdjusterDictamenRecord
            {
                CompanyId = request.CompanyId,
                ClaimFolio = folio,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.InsuranceAdjusterDictamenRecords.Add(existing);
        }

        existing.BitacoraFolio = request.BitacoraFolio.Trim();
        existing.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
        existing.DriverName = request.DriverName.Trim();
        existing.AdjusterName = request.AdjusterName.Trim();
        existing.InsurerCompany = request.InsurerCompany.Trim();
        existing.PolicyNumber = request.PolicyNumber.Trim();
        existing.IncidentDateUtc = request.IncidentDateUtc;
        existing.DictamenDateUtc = request.DictamenDateUtc;
        existing.LiabilityDetermination = request.LiabilityDetermination.Trim().ToUpperInvariant();
        existing.EstimatedDamageAmount = request.EstimatedDamageAmount;
        existing.DeductibleAmount = request.DeductibleAmount;
        existing.RecoveredAmount = request.RecoveredAmount;
        existing.NetExposureAmount = netExposure;
        existing.DictamenStatus = request.DictamenStatus.Trim().ToUpperInvariant();
        existing.DictamenNotes = request.DictamenNotes?.Trim();
        existing.UpdatedBy = request.User.Trim();
        existing.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);
        return Result<InsuranceAdjusterDictamenLegacyDto>.Success(MapAdjusterDictamenDto(existing));
    }

    private static InsuranceAdjusterDictamenLegacyDto MapAdjusterDictamenDto(InsuranceAdjusterDictamenRecord x)
    {
        return new InsuranceAdjusterDictamenLegacyDto(
            x.Id, x.CompanyId, x.ClaimFolio, x.BitacoraFolio, x.UnitNumber, x.DriverName,
            x.AdjusterName, x.InsurerCompany, x.PolicyNumber, x.IncidentDateUtc, x.DictamenDateUtc,
            x.LiabilityDetermination, x.EstimatedDamageAmount, x.DeductibleAmount,
            x.RecoveredAmount, x.NetExposureAmount, x.DictamenStatus, x.DictamenNotes);
    }
}
