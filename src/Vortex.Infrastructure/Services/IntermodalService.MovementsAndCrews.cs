using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Intermodal.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class IntermodalService
{
    public async Task<IReadOnlyList<ForeignBoxMovementDto>> GetMovementsAsync(string? movementType, CancellationToken ct = default)
    {
        var query = _dbContext.ForeignBoxMovements.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(movementType) && movementType != "ALL")
        {
            if (Enum.TryParse<ForeignBoxMovementType>(movementType, true, out var mType))
            {
                query = query.Where(m => m.MovementType == mType);
            }
        }

        var list = await query
            .OrderByDescending(m => m.Id)
            .ToListAsync(ct);

        return list.Select(MapToMovementDto).ToList();
    }

    public async Task<Result<ForeignBoxMovementDto>> CreateMovementAsync(RegisterForeignBoxMovementPayload payload, CancellationToken ct = default)
    {
        var val = await _movementValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<ForeignBoxMovementDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var foreignUnit = await _dbContext.ForeignUnitInterchanges.FindAsync(new object[] { payload.ForeignUnitId }, ct);
        if (foreignUnit == null)
            return Result<ForeignBoxMovementDto>.Failure($"La caja o unidad extranjera con ID {payload.ForeignUnitId} no existe.");

        if (!Enum.TryParse<ForeignBoxMovementType>(payload.MovementType, true, out var movementType))
            movementType = ForeignBoxMovementType.COLOCACION;

        var folio = $"MOV-EXT-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}";

        var entity = new ForeignBoxMovement
        {
            CompanyId = CurrentCompanyId,
            MovementFolio = folio,
            ForeignUnitId = payload.ForeignUnitId,
            BoxEconomicNumber = payload.BoxEconomicNumber.Trim(),
            ForeignCarrierLine = payload.ForeignCarrierLine.Trim(),
            MovementType = movementType,
            MovementDateUtc = payload.MovementDateUtc,
            TripAssignmentId = payload.TripAssignmentId,
            TripFolio = payload.TripFolio?.Trim(),
            CustomerId = payload.CustomerId,
            CustomerName = payload.CustomerName.Trim(),
            SubCustomer = payload.SubCustomer.Trim(),
            DestinationWarehouse = payload.DestinationWarehouse.Trim(),
            TransferCarrierName = payload.TransferCarrierName?.Trim(),
            BorderCrossingDateUtc = payload.BorderCrossingDateUtc,
            PendingCustomsClearance = payload.PendingCustomsClearance,
            PendingDataSubmission = payload.PendingDataSubmission,
            MovementCostMxn = payload.MovementCostMxn,
            MovementCostUsd = payload.MovementCostUsd,
            Status = "COMPLETED",
            Comments = payload.Comments?.Trim()
        };

        _dbContext.ForeignBoxMovements.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ForeignBoxMovementDto>.Success(MapToMovementDto(entity));
    }

    public async Task<IReadOnlyList<TeamDriverCrewDto>> GetTeamCrewsAsync(bool? isActive, CancellationToken ct = default)
    {
        var query = _dbContext.TeamDriverCrews.AsNoTracking();
        if (isActive.HasValue)
        {
            query = query.Where(t => t.IsActive == isActive.Value);
        }

        var list = await query
            .OrderByDescending(t => t.Id)
            .ToListAsync(ct);

        return list.Select(MapToTeamCrewDto).ToList();
    }

    public async Task<Result<TeamDriverCrewDto>> GetTeamCrewByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.TeamDriverCrews.FindAsync(new object[] { id }, ct);
        if (entity == null)
            return Result<TeamDriverCrewDto>.Failure($"No se encontró la cuadrilla Team con ID {id}.");

        return Result<TeamDriverCrewDto>.Success(MapToTeamCrewDto(entity));
    }

    public async Task<Result<TeamDriverCrewDto>> CreateOrUpdateTeamCrewAsync(int? id, CreateOrUpdateTeamCrewPayload payload, CancellationToken ct = default)
    {
        var val = await _teamCrewValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<TeamDriverCrewDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        if (!Enum.TryParse<TeamDriverSplitType>(payload.SplitType, true, out var splitType))
            splitType = TeamDriverSplitType.EQUAL_50_50;

        TeamDriverCrew? entity;
        if (id.HasValue && id.Value > 0)
        {
            entity = await _dbContext.TeamDriverCrews.FindAsync(new object[] { id.Value }, ct);
            if (entity == null)
                return Result<TeamDriverCrewDto>.Failure($"No se encontró la cuadrilla Team con ID {id.Value}.");
        }
        else
        {
            entity = new TeamDriverCrew
            {
                CompanyId = CurrentCompanyId
            };
            _dbContext.TeamDriverCrews.Add(entity);
        }

        entity.TeamCode = payload.TeamCode.Trim().ToUpperInvariant();
        entity.TeamName = payload.TeamName.Trim();
        entity.PrimaryDriverEmployeeId = payload.PrimaryDriverEmployeeId;
        entity.PrimaryDriverName = payload.PrimaryDriverName.Trim();
        entity.SecondaryDriverEmployeeId = payload.SecondaryDriverEmployeeId;
        entity.SecondaryDriverName = payload.SecondaryDriverName.Trim();
        entity.AssignedTractorEconomicNumber = payload.AssignedTractorEconomicNumber.Trim().ToUpperInvariant();
        entity.SplitType = splitType;
        entity.PrimaryDriverSplitPercentage = payload.PrimaryDriverSplitPercentage;
        entity.SecondaryDriverSplitPercentage = payload.SecondaryDriverSplitPercentage;
        entity.BonusPerMileRate = payload.BonusPerMileRate;
        entity.IsCertifiedHazmat = payload.IsCertifiedHazmat;
        entity.IsCertifiedFastC_TPAT = payload.IsCertifiedFastC_TPAT;
        entity.Remarks = payload.Remarks?.Trim();

        var (allowed, reason) = Policy.ValidateTeamCrew(entity, payload.IsCertifiedHazmat, payload.IsCertifiedFastC_TPAT);
        if (!allowed)
        {
            return Result<TeamDriverCrewDto>.Failure($"Restricción de Política Team: {reason}");
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TeamDriverCrewDto>.Success(MapToTeamCrewDto(entity));
    }

    public async Task<IReadOnlyList<DollyTrailerLinkDto>> GetDollyLinksAsync(bool? isActive, CancellationToken ct = default)
    {
        var query = _dbContext.DollyTrailerLinks.AsNoTracking();
        if (isActive.HasValue)
        {
            query = query.Where(d => d.IsActive == isActive.Value);
        }

        var list = await query
            .OrderByDescending(d => d.Id)
            .ToListAsync(ct);

        return list.Select(MapToDollyLinkDto).ToList();
    }

    public async Task<Result<DollyTrailerLinkDto>> CreateOrUpdateDollyLinkAsync(int? id, CreateOrUpdateDollyLinkPayload payload, CancellationToken ct = default)
    {
        var val = await _dollyLinkValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<DollyTrailerLinkDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        DollyTrailerLink? entity;
        if (id.HasValue && id.Value > 0)
        {
            entity = await _dbContext.DollyTrailerLinks.FindAsync(new object[] { id.Value }, ct);
            if (entity == null)
                return Result<DollyTrailerLinkDto>.Failure($"No se encontró la configuración Full con ID {id.Value}.");
        }
        else
        {
            entity = new DollyTrailerLink
            {
                CompanyId = CurrentCompanyId
            };
            _dbContext.DollyTrailerLinks.Add(entity);
        }

        entity.ConfigurationCode = payload.ConfigurationCode.Trim().ToUpperInvariant();
        entity.DollyEconomicNumber = payload.DollyEconomicNumber.Trim().ToUpperInvariant();
        entity.LeadTrailerEconomicNumber = payload.LeadTrailerEconomicNumber.Trim().ToUpperInvariant();
        entity.RearTrailerEconomicNumber = payload.RearTrailerEconomicNumber.Trim().ToUpperInvariant();
        entity.SctFullPermitFolio = payload.SctFullPermitFolio.Trim();
        entity.SctPermitValidityDateUtc = payload.SctPermitValidityDateUtc;
        entity.TotalCombinationWeightTons = payload.TotalCombinationWeightTons;
        entity.TotalCombinationLengthMeters = payload.TotalCombinationLengthMeters;
        entity.HasAutomaticBrakingAbs = payload.HasAutomaticBrakingAbs;
        entity.HasElectronicStabilityControl = payload.HasElectronicStabilityControl;
        entity.Notes = payload.Notes?.Trim();

        var (allowed, reason) = Policy.ValidateDollyCombination(entity);
        if (!allowed)
        {
            return Result<DollyTrailerLinkDto>.Failure($"Restricción de Norma SCT: {reason}");
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<DollyTrailerLinkDto>.Success(MapToDollyLinkDto(entity));
    }

    private static ForeignBoxMovementDto MapToMovementDto(ForeignBoxMovement m) =>
        new(m.Id, m.CompanyId, m.MovementFolio, m.ForeignUnitId, m.BoxEconomicNumber, m.ForeignCarrierLine,
            m.MovementType.ToString(), m.MovementDateUtc, m.TripAssignmentId, m.TripFolio, m.CustomerId,
            m.CustomerName, m.SubCustomer, m.DestinationWarehouse, m.TransferCarrierName,
            m.BorderCrossingDateUtc, m.PendingCustomsClearance, m.PendingDataSubmission,
            m.MovementCostMxn, m.MovementCostUsd, m.Status, m.Comments, m.CreatedAtUtc);

    private static TeamDriverCrewDto MapToTeamCrewDto(TeamDriverCrew t) =>
        new(t.Id, t.CompanyId, t.TeamCode, t.TeamName, t.PrimaryDriverEmployeeId, t.PrimaryDriverName,
            t.SecondaryDriverEmployeeId, t.SecondaryDriverName, t.AssignedTractorEconomicNumber,
            t.SplitType.ToString(), t.PrimaryDriverSplitPercentage, t.SecondaryDriverSplitPercentage,
            t.BonusPerMileRate, t.IsCertifiedHazmat, t.IsCertifiedFastC_TPAT, t.IsActive,
            t.EffectiveStartDateUtc, t.EffectiveEndDateUtc, t.Remarks, t.CreatedAtUtc);

    private static DollyTrailerLinkDto MapToDollyLinkDto(DollyTrailerLink d) =>
        new(d.Id, d.CompanyId, d.ConfigurationCode, d.DollyEconomicNumber, d.LeadTrailerEconomicNumber,
            d.RearTrailerEconomicNumber, d.SctFullPermitFolio, d.SctPermitValidityDateUtc,
            d.TotalCombinationWeightTons, d.TotalCombinationLengthMeters, d.HasAutomaticBrakingAbs,
            d.HasElectronicStabilityControl, d.IsActive, d.Notes, d.CreatedAtUtc);
}
