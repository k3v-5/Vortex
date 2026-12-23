using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class TripLogisticsService
{
    public async Task<Result<IReadOnlyList<TripLogisticsTrackingRecordDto>>> GetTrackingRecordsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default)
    {
        var records = await _dbContext.TripLogisticsTrackingRecords
            .AsNoTracking()
            .Where(x => tripMasterLogId == 0 || x.TripMasterLogId == tripMasterLogId)
            .OrderByDescending(x => x.EventTimestampUtc)
            .ToListAsync(cancellationToken);

        var dtos = records.Select(MapToTrackingDto).ToList();
        return Result<IReadOnlyList<TripLogisticsTrackingRecordDto>>.Success(dtos);
    }

    public async Task<Result<TripLogisticsTrackingRecordDto>> CreateTrackingRecordAsync(CreateTripTrackingRecordRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _trackingValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripLogisticsTrackingRecordDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var entity = new TripLogisticsTrackingRecord
        {
            CompanyId = CurrentCompanyId,
            TripMasterLogId = request.TripMasterLogId,
            AssignmentOrderId = request.AssignmentOrderId,
            FolioBitacora = request.FolioBitacora,
            UnitId = request.UnitId,
            CurrentLocation = request.CurrentLocation,
            OdometerKm = request.OdometerKm,
            Status = request.Status,
            SubStatus = request.SubStatus ?? string.Empty,
            EventTimestampUtc = request.EventTimestampUtc == default ? DateTime.UtcNow : request.EventTimestampUtc,
            DelayMinutes = request.DelayMinutes,
            DelayCauseId = request.DelayCauseId,
            DelayCauseDescription = request.DelayCauseDescription ?? string.Empty,
            IsCriticalTracking = request.IsCriticalTracking,
            NextReviewUtc = request.NextReviewUtc,
            HasRestPeriod = request.HasRestPeriod,
            RestStartUtc = request.RestStartUtc,
            RestEndUtc = request.RestEndUtc,
            Observations = request.Observations ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.TripLogisticsTrackingRecords.Add(entity);

        var masterLog = await _dbContext.TripMasterLogs.FirstOrDefaultAsync(x => x.Id == request.TripMasterLogId, cancellationToken);
        if (masterLog != null)
        {
            if (request.Status == "FIN_RUTA")
                masterLog.Status = "COMPLETADA";
            else if (request.Status == "EN_TRANSITO" && masterLog.Status == "PROGRAMADA")
                masterLog.Status = "EN_TRANSITO";

            masterLog.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripLogisticsTrackingRecordDto>.Success(MapToTrackingDto(entity));
    }

    public async Task<Result<IReadOnlyList<CargoLashingAssignmentDto>>> GetLashingAssignmentsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default)
    {
        var records = await _dbContext.CargoLashingAssignments
            .AsNoTracking()
            .Where(x => tripMasterLogId == 0 || x.TripMasterLogId == tripMasterLogId)
            .OrderByDescending(x => x.LashingDateUtc)
            .ToListAsync(cancellationToken);

        var dtos = records.Select(MapToLashingDto).ToList();
        return Result<IReadOnlyList<CargoLashingAssignmentDto>>.Success(dtos);
    }

    public async Task<Result<CargoLashingAssignmentDto>> CreateLashingAssignmentAsync(CreateCargoLashingAssignmentRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _lashingValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<CargoLashingAssignmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var entity = new CargoLashingAssignment
        {
            CompanyId = CurrentCompanyId,
            TripMasterLogId = request.TripMasterLogId,
            AssignmentOrderId = request.AssignmentOrderId,
            WorkerId = request.WorkerId,
            WorkerName = request.WorkerName,
            LashingDateUtc = request.LashingDateUtc == default ? DateTime.UtcNow : request.LashingDateUtc,
            ShiftType = request.ShiftType,
            DaytimeHours = request.DaytimeHours,
            NighttimeHours = request.NighttimeHours,
            MealAllowanceIncluded = request.MealAllowanceIncluded,
            IsForeignLashing = request.IsForeignLashing,
            IsHoliday = request.IsHoliday,
            LaborCost = request.LaborCost,
            Status = "APLICADO",
            Notes = request.Notes ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.CargoLashingAssignments.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<CargoLashingAssignmentDto>.Success(MapToLashingDto(entity));
    }

    public async Task<Result<IReadOnlyList<TripEmptyLegRecordDto>>> GetEmptyLegsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default)
    {
        var records = await _dbContext.TripEmptyLegRecords
            .AsNoTracking()
            .Where(x => tripMasterLogId == 0 || x.TripMasterLogId == tripMasterLogId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var dtos = records.Select(MapToEmptyLegDto).ToList();
        return Result<IReadOnlyList<TripEmptyLegRecordDto>>.Success(dtos);
    }

    public async Task<Result<TripEmptyLegRecordDto>> CreateEmptyLegAsync(CreateTripEmptyLegRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _emptyLegValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripEmptyLegRecordDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var entity = new TripEmptyLegRecord
        {
            CompanyId = CurrentCompanyId,
            TripMasterLogId = request.TripMasterLogId,
            AssignmentOrderId = request.AssignmentOrderId,
            ReasonConcept = request.ReasonConcept,
            OriginCity = request.OriginCity,
            DestinationCity = request.DestinationCity,
            AuthorizedKm = request.AuthorizedKm,
            ActualKm = request.ActualKm,
            AuthorizedFuelLiters = request.AuthorizedFuelLiters,
            AuthorizerUser = string.Empty,
            IsAuthorized = false,
            JustificationNotes = request.JustificationNotes ?? string.Empty,
            Status = "SOLICITADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        var policy = _policyProvider.GetPolicy<ITripLogisticsPolicy>(CurrentCompanyId);
        var isValid = policy.ValidateEmptyLegAuthorization(entity, out var emptyLegError);
        if (!isValid)
        {
            entity.Status = "SOLICITADO";
        }
        else
        {
            entity.IsAuthorized = true;
            entity.Status = "AUTORIZADO";
            entity.AuthorizedAtUtc = DateTime.UtcNow;
            entity.AuthorizerUser = "Auto-Policy";
        }

        _dbContext.TripEmptyLegRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripEmptyLegRecordDto>.Success(MapToEmptyLegDto(entity));
    }

    public async Task<Result<TripEmptyLegRecordDto>> AuthorizeEmptyLegAsync(int id, AuthorizeTripEmptyLegRequest request, CancellationToken cancellationToken = default)
    {
        var leg = await _dbContext.TripEmptyLegRecords.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (leg == null)
            return Result<TripEmptyLegRecordDto>.Failure($"No se encontró el registro de tramo en vacío con ID {id}.");

        leg.IsAuthorized = request.IsAuthorized;
        leg.AuthorizerUser = request.AuthorizerUser;
        leg.AuthorizedAtUtc = request.IsAuthorized ? DateTime.UtcNow : null;
        leg.Status = request.IsAuthorized ? "AUTORIZADO" : "RECHAZADO";
        if (!string.IsNullOrWhiteSpace(request.JustificationNotes))
        {
            leg.JustificationNotes = string.IsNullOrWhiteSpace(leg.JustificationNotes)
                ? request.JustificationNotes
                : $"{leg.JustificationNotes} | {request.JustificationNotes}";
        }
        leg.UpdatedAtUtc = DateTime.UtcNow;
        leg.UpdatedBy = request.AuthorizerUser;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripEmptyLegRecordDto>.Success(MapToEmptyLegDto(leg));
    }
}
