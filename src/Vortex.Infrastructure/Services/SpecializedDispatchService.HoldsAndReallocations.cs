using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SpecializedDispatch.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedDispatchService
{
    public async Task<Result<List<UnitBaseReallocationDto>>> GetBaseReallocationsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var list = await _dbContext.UnitBaseReallocations
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .OrderByDescending(r => r.ReallocationDateUtc)
                .Select(r => new UnitBaseReallocationDto(
                    r.Id,
                    r.UnitId,
                    r.UnitEconomicNumber,
                    r.PreviousBaseId,
                    r.PreviousBaseName,
                    r.TargetBaseId,
                    r.TargetBaseName,
                    r.ReallocationDateUtc,
                    r.Reason,
                    r.Status,
                    r.AuthorizedBy,
                    r.CompanyId
                ))
                .ToListAsync(ct);

            return Result<List<UnitBaseReallocationDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar reasignaciones de base para empresa {CompanyId}", companyId);
            return Result<List<UnitBaseReallocationDto>>.Failure($"Error al listar reasignaciones: {ex.Message}");
        }
    }

    public async Task<Result<UnitBaseReallocationDto>> ReallocateUnitBaseAsync(int companyId, string user, ReallocateUnitBaseRequest req, CancellationToken ct = default)
    {
        try
        {
            var entity = new UnitBaseReallocation
            {
                UnitId = req.UnitId,
                UnitEconomicNumber = req.UnitEconomicNumber.Trim(),
                PreviousBaseId = req.PreviousBaseId,
                PreviousBaseName = req.PreviousBaseName.Trim(),
                TargetBaseId = req.TargetBaseId,
                TargetBaseName = req.TargetBaseName.Trim(),
                ReallocationDateUtc = DateTime.UtcNow,
                Reason = req.Reason?.Trim() ?? string.Empty,
                Status = "CONFIRMADO",
                AuthorizedBy = user,
                CompanyId = companyId,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.UnitBaseReallocations.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<UnitBaseReallocationDto>.Success(new UnitBaseReallocationDto(
                entity.Id,
                entity.UnitId,
                entity.UnitEconomicNumber,
                entity.PreviousBaseId,
                entity.PreviousBaseName,
                entity.TargetBaseId,
                entity.TargetBaseName,
                entity.ReallocationDateUtc,
                entity.Reason,
                entity.Status,
                entity.AuthorizedBy,
                entity.CompanyId
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al reasignar unidad {Unit} a base {Base}", req.UnitEconomicNumber, req.TargetBaseName);
            return Result<UnitBaseReallocationDto>.Failure($"Error al reasignar base: {ex.Message}");
        }
    }

    public async Task<Result<List<UnitClientRetentionHoldDto>>> GetRetentionHoldsAsync(int companyId, string? status = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.UnitClientRetentionHolds
                .AsNoTracking()
                .Where(h => h.CompanyId == companyId && !h.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                var normStatus = status.Trim().ToUpperInvariant();
                query = query.Where(h => h.ReleaseStatus.ToUpper() == normStatus);
            }

            var list = await query
                .OrderByDescending(h => h.ArrivalAtFacilityUtc)
                .Select(h => new UnitClientRetentionHoldDto(
                    h.Id,
                    h.UnitId,
                    h.UnitEconomicNumber,
                    h.CustomerId,
                    h.CustomerName,
                    h.DestinationFacility,
                    h.ArrivalAtFacilityUtc,
                    h.HoursOnSite,
                    h.MaxAllowedFreeHours,
                    h.HasDemurrageCharge,
                    h.DemurrageAmountEstimated,
                    h.ReleaseStatus,
                    h.SupervisorNotified,
                    h.ReleasedAtUtc,
                    h.ReleaseNotes,
                    h.CompanyId
                ))
                .ToListAsync(ct);

            return Result<List<UnitClientRetentionHoldDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar retenciones en cliente para empresa {CompanyId}", companyId);
            return Result<List<UnitClientRetentionHoldDto>>.Failure($"Error al consultar retenciones: {ex.Message}");
        }
    }

    public async Task<Result<UnitClientRetentionHoldDto>> CreateRetentionHoldAsync(int companyId, string user, RegisterUnitRetentionHoldRequest req, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISpecializedDispatchPolicy>(companyId);
            var maxFreeHours = policy.GetMaxAllowedFreeHoursAtClient(companyId);
            var hourlyRate = policy.GetHourlyDemurrageCharge(companyId);

            var excessHours = Math.Max(0m, req.HoursOnSite - maxFreeHours);
            var demurrage = excessHours * hourlyRate;
            var hasCharge = excessHours > 0m;

            var entity = new UnitClientRetentionHold
            {
                UnitId = req.UnitId,
                UnitEconomicNumber = req.UnitEconomicNumber.Trim(),
                CustomerId = req.CustomerId,
                CustomerName = req.CustomerName.Trim(),
                DestinationFacility = req.DestinationFacility.Trim(),
                ArrivalAtFacilityUtc = req.ArrivalAtFacilityUtc,
                HoursOnSite = req.HoursOnSite,
                MaxAllowedFreeHours = maxFreeHours,
                HasDemurrageCharge = hasCharge,
                DemurrageAmountEstimated = demurrage,
                ReleaseStatus = "RETENIDA",
                SupervisorNotified = hasCharge,
                CompanyId = companyId,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.UnitClientRetentionHolds.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<UnitClientRetentionHoldDto>.Success(new UnitClientRetentionHoldDto(
                entity.Id,
                entity.UnitId,
                entity.UnitEconomicNumber,
                entity.CustomerId,
                entity.CustomerName,
                entity.DestinationFacility,
                entity.ArrivalAtFacilityUtc,
                entity.HoursOnSite,
                entity.MaxAllowedFreeHours,
                entity.HasDemurrageCharge,
                entity.DemurrageAmountEstimated,
                entity.ReleaseStatus,
                entity.SupervisorNotified,
                entity.ReleasedAtUtc,
                entity.ReleaseNotes,
                entity.CompanyId
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar retención en cliente para unidad {Unit}", req.UnitEconomicNumber);
            return Result<UnitClientRetentionHoldDto>.Failure($"Error al registrar retención: {ex.Message}");
        }
    }

    public async Task<Result<UnitClientRetentionHoldDto>> ReleaseRetentionHoldAsync(int id, int companyId, string user, ReleaseUnitHoldRequest req, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.UnitClientRetentionHolds
                .FirstOrDefaultAsync(h => h.Id == id && h.CompanyId == companyId && !h.IsDeleted, ct);

            if (entity == null)
            {
                return Result<UnitClientRetentionHoldDto>.Failure("El registro de retención no existe.");
            }

            entity.ReleaseStatus = "LIBERADA";
            entity.ReleasedAtUtc = DateTime.UtcNow;
            entity.ReleaseNotes = req.ReleaseNotes?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            return Result<UnitClientRetentionHoldDto>.Success(new UnitClientRetentionHoldDto(
                entity.Id,
                entity.UnitId,
                entity.UnitEconomicNumber,
                entity.CustomerId,
                entity.CustomerName,
                entity.DestinationFacility,
                entity.ArrivalAtFacilityUtc,
                entity.HoursOnSite,
                entity.MaxAllowedFreeHours,
                entity.HasDemurrageCharge,
                entity.DemurrageAmountEstimated,
                entity.ReleaseStatus,
                entity.SupervisorNotified,
                entity.ReleasedAtUtc,
                entity.ReleaseNotes,
                entity.CompanyId
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al liberar unidad {Id} en empresa {CompanyId}", id, companyId);
            return Result<UnitClientRetentionHoldDto>.Failure($"Error al liberar unidad: {ex.Message}");
        }
    }
}
