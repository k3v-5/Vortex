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

public partial class WorkshopService
{
    // =========================================================================
    // L716: brwcertificacionnom068remolques.aspx (TrailerNom068InspectionCertificateRecords)
    // =========================================================================

    public async Task<Result<List<TrailerNom068InspectionCertificateItemLegacyDto>>> GetTrailerNom068CertificatesAsync(
        int companyId,
        string? trailerNumber = null,
        bool? isApproved = null,
        string? stickerNumber = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<TrailerNom068InspectionCertificateItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _dbContext.TrailerNom068InspectionCertificateRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO");

            if (!string.IsNullOrWhiteSpace(trailerNumber))
            {
                var term = trailerNumber.Trim().ToUpperInvariant();
                query = query.Where(x => x.TrailerNumber.ToUpper().Contains(term) || x.TrailerVin.ToUpper().Contains(term));
            }

            if (isApproved.HasValue)
                query = query.Where(x => x.IsApproved == isApproved.Value);

            if (!string.IsNullOrWhiteSpace(stickerNumber))
            {
                var st = stickerNumber.Trim().ToUpperInvariant();
                query = query.Where(x => x.StickerNumber.ToUpper().Contains(st));
            }

            var entities = await query
                .OrderByDescending(x => x.InspectionDateUtc)
                .ToListAsync(ct);

            var nowUtc = DateTime.UtcNow;
            var list = entities.Select(e => MapNom068Dto(e, nowUtc)).ToList();
            return Result<List<TrailerNom068InspectionCertificateItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<TrailerNom068InspectionCertificateItemLegacyDto>>.Failure(
                $"Error al consultar certificados NOM-068 de remolques: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<TrailerNom068InspectionCertificateItemLegacyDto>> SaveTrailerNom068CertificateAsync(
        SaveTrailerNom068InspectionCertificateLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SaveTrailerNom068InspectionCertificateLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<TrailerNom068InspectionCertificateItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            bool isApproved = request.BrakesScore >= 80m
                && request.SuspensionScore >= 80m
                && request.TiresScore >= 80m
                && request.LightsAndElectricalScore >= 90m;

            var nowUtc = DateTime.UtcNow;
            var actor = request.User.Trim();
            TrailerNom068InspectionCertificateRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _dbContext.TrailerNom068InspectionCertificateRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

                if (entity == null)
                    return Result<TrailerNom068InspectionCertificateItemLegacyDto>.Failure("Dictamen NOM-068 no encontrado.", "NOT_FOUND");
            }
            else
            {
                var count = await _dbContext.TrailerNom068InspectionCertificateRecords
                    .CountAsync(x => x.CompanyId == request.CompanyId, ct);
                entity = new TrailerNom068InspectionCertificateRecord
                {
                    CompanyId = request.CompanyId,
                    CertificateFolio = $"NOM068-REM-{nowUtc:yyyy}-{(count + 1):D4}",
                    InspectionDateUtc = nowUtc,
                    ExpirationDateUtc = nowUtc.AddMonths(6),
                    CreatedAtUtc = nowUtc,
                    CreatedBy = actor
                };
                _dbContext.TrailerNom068InspectionCertificateRecords.Add(entity);
            }

            entity.TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant();
            entity.TrailerVin = request.TrailerVin.Trim().ToUpperInvariant();
            entity.Plates = request.Plates.Trim().ToUpperInvariant();
            entity.AuthorizedInspectionUnit = request.AuthorizedInspectionUnit.Trim();
            entity.TechnicianLicense = request.TechnicianLicense.Trim();
            entity.StickerNumber = request.StickerNumber.Trim().ToUpperInvariant();
            entity.BrakesScore = request.BrakesScore;
            entity.SuspensionScore = request.SuspensionScore;
            entity.TiresScore = request.TiresScore;
            entity.LightsAndElectricalScore = request.LightsAndElectricalScore;
            entity.IsApproved = isApproved;
            entity.CertificatePdfPath = request.CertificatePdfPath?.Trim();
            entity.Observations = request.Observations?.Trim();
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(ct);
            return Result<TrailerNom068InspectionCertificateItemLegacyDto>.Success(MapNom068Dto(entity, nowUtc));
        }
        catch (Exception ex)
        {
            return Result<TrailerNom068InspectionCertificateItemLegacyDto>.Failure(
                $"Error al guardar dictamen NOM-068 de remolque: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> DeactivateTrailerNom068CertificateAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0 || id <= 0)
                return Result<bool>.Failure("Empresa e Id requeridos.", "VALIDATION_ERROR");

            var entity = await _dbContext.TrailerNom068InspectionCertificateRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, ct);

            if (entity == null)
                return Result<bool>.Failure("Dictamen NOM-068 no encontrado.", "NOT_FOUND");

            entity.IsDeleted = true;
            entity.Status = "INACTIVO";
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al dar de baja dictamen NOM-068: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    private static TrailerNom068InspectionCertificateItemLegacyDto MapNom068Dto(
        TrailerNom068InspectionCertificateRecord x,
        DateTime nowUtc) => new(
        x.Id, x.CompanyId, x.CertificateFolio, x.TrailerNumber, x.TrailerVin, x.Plates,
        x.InspectionDateUtc, x.ExpirationDateUtc, x.ExpirationDateUtc < nowUtc,
        x.AuthorizedInspectionUnit, x.TechnicianLicense, x.StickerNumber,
        x.BrakesScore, x.SuspensionScore, x.TiresScore, x.LightsAndElectricalScore,
        x.IsApproved, x.CertificatePdfPath, x.Observations, x.Status, x.CreatedAtUtc, x.CreatedBy);
}
