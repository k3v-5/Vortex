using System.Security.Cryptography;
using System.Text;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class LegalDebtCollectionService
{
    public async Task<PagedResult<PrecautionaryEmbargoAssetDto>> GetEmbargoAssetsAsync(
        int companyId, int pageNumber, int pageSize, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.PrecautionaryEmbargoAssets
                .AsNoTracking()
                .Include(e => e.LitigationCase)
                .Where(e => e.LitigationCase != null && e.LitigationCase.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(e => e.Status == status);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(e => e.EmbargoDateUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new PrecautionaryEmbargoAssetDto(
                    e.Id,
                    e.LitigationCaseId,
                    e.EmbargoFolio,
                    e.AssetType,
                    e.AssetDescription,
                    e.EstimatedAssetValueMxn,
                    e.EmbargoDateUtc,
                    e.OfficialActuatorName,
                    e.DepositaryTrusteeName,
                    e.CourtOrderFolio,
                    e.IsSecured,
                    e.ReleasedDateUtc,
                    e.ReleaseCourtOrderFolio,
                    e.DigitalSealSha256,
                    e.Status
                ))
                .ToListAsync(cancellationToken);

            return new PagedResult<PrecautionaryEmbargoAssetDto>(items, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar embargos precautorios de la empresa {CompanyId}", companyId);
            return new PagedResult<PrecautionaryEmbargoAssetDto>(new List<PrecautionaryEmbargoAssetDto>(), 0, pageNumber, pageSize);
        }
    }

    public async Task<Result<PrecautionaryEmbargoAssetDto>> CreatePrecautionaryEmbargoAsync(
        int litigationCaseId, RegisterPrecautionaryEmbargoRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var litigationCase = await _dbContext.CommercialLitigationCases
                .FirstOrDefaultAsync(c => c.Id == litigationCaseId && !c.IsDeleted, cancellationToken);

            if (litigationCase == null)
                return Result<PrecautionaryEmbargoAssetDto>.Failure($"Expediente judicial ID {litigationCaseId} no encontrado.");

            var count = await _dbContext.PrecautionaryEmbargoAssets.CountAsync(e => e.LitigationCaseId == litigationCaseId, cancellationToken);
            var embargoFolio = $"EMB-{litigationCase.CaseFolio}-{count + 1:D2}";

            var policy = _policyProvider.GetPolicy<ILegalDebtCollectionPolicy>(litigationCase.CompanyId);
            var rawSeal = $"{policy.CryptoSealPrefix}|EMBARGO:{embargoFolio}|CASE:{litigationCase.CaseFolio}|TYPE:{request.AssetType}|VAL:{request.EstimatedAssetValueMxn:F2}|OFICIO:{request.CourtOrderFolio}";
            var digitalSeal = ComputeSha256(rawSeal);

            var entity = new PrecautionaryEmbargoAsset
            {
                LitigationCaseId = litigationCaseId,
                EmbargoFolio = embargoFolio,
                AssetType = request.AssetType,
                AssetDescription = request.AssetDescription.Trim(),
                EstimatedAssetValueMxn = request.EstimatedAssetValueMxn,
                EmbargoDateUtc = request.EmbargoDateUtc,
                OfficialActuatorName = request.OfficialActuatorName?.Trim() ?? string.Empty,
                DepositaryTrusteeName = request.DepositaryTrusteeName?.Trim() ?? string.Empty,
                CourtOrderFolio = request.CourtOrderFolio.Trim(),
                IsSecured = true,
                DigitalSealSha256 = digitalSeal,
                Status = "SECURED",
                CreatedBy = "LEGAL_ACTUATOR"
            };

            if (litigationCase.LitigationStage == "FiledInCourt" || litigationCase.LitigationStage == "NotificationServed")
            {
                litigationCase.LitigationStage = "EmbargoExecuted";
                litigationCase.LastActionDateUtc = request.EmbargoDateUtc;
            }

            _dbContext.PrecautionaryEmbargoAssets.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new PrecautionaryEmbargoAssetDto(
                entity.Id,
                entity.LitigationCaseId,
                entity.EmbargoFolio,
                entity.AssetType,
                entity.AssetDescription,
                entity.EstimatedAssetValueMxn,
                entity.EmbargoDateUtc,
                entity.OfficialActuatorName,
                entity.DepositaryTrusteeName,
                entity.CourtOrderFolio,
                entity.IsSecured,
                entity.ReleasedDateUtc,
                entity.ReleaseCourtOrderFolio,
                entity.DigitalSealSha256,
                entity.Status
            );

            return Result<PrecautionaryEmbargoAssetDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar embargo precautorio en expediente {LitigationCaseId}", litigationCaseId);
            return Result<PrecautionaryEmbargoAssetDto>.Failure($"Error al registrar embargo precautorio: {ex.Message}");
        }
    }

    public async Task<Result<PrecautionaryEmbargoAssetDto>> ReleasePrecautionaryEmbargoAsync(
        int embargoId, ReleasePrecautionaryEmbargoRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.PrecautionaryEmbargoAssets
                .FirstOrDefaultAsync(e => e.Id == embargoId, cancellationToken);

            if (entity == null)
                return Result<PrecautionaryEmbargoAssetDto>.Failure($"Embargo precautorio ID {embargoId} no encontrado.");

            entity.IsSecured = false;
            entity.ReleasedDateUtc = request.ReleaseDateUtc;
            entity.ReleaseCourtOrderFolio = request.ReleaseCourtOrderFolio.Trim();
            entity.Status = "RELEASED";
            entity.UpdatedBy = "JUDICIAL_ACTUATOR";
            entity.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new PrecautionaryEmbargoAssetDto(
                entity.Id,
                entity.LitigationCaseId,
                entity.EmbargoFolio,
                entity.AssetType,
                entity.AssetDescription,
                entity.EstimatedAssetValueMxn,
                entity.EmbargoDateUtc,
                entity.OfficialActuatorName,
                entity.DepositaryTrusteeName,
                entity.CourtOrderFolio,
                entity.IsSecured,
                entity.ReleasedDateUtc,
                entity.ReleaseCourtOrderFolio,
                entity.DigitalSealSha256,
                entity.Status
            );

            return Result<PrecautionaryEmbargoAssetDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al levantar embargo precautorio ID {EmbargoId}", embargoId);
            return Result<PrecautionaryEmbargoAssetDto>.Failure($"Error al levantar embargo judicial: {ex.Message}");
        }
    }
}
