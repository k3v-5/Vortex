using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Application.Features.TripLogistics.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class TripLogisticsService : ITripLogisticsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateTripMasterLogRequest> _masterLogValidator;
    private readonly IValidator<CreateTripTrackingRecordRequest> _trackingValidator;
    private readonly IValidator<CreateCargoLashingAssignmentRequest> _lashingValidator;
    private readonly IValidator<CreateTripEmptyLegRequest> _emptyLegValidator;
    private readonly IValidator<CreateTripCancellationRequest> _cancellationValidator;
    private readonly IValidator<CreateTripFuelConciliationRequest> _fuelValidator;

    public TripLogisticsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateTripMasterLogRequest> masterLogValidator,
        IValidator<CreateTripTrackingRecordRequest> trackingValidator,
        IValidator<CreateCargoLashingAssignmentRequest> lashingValidator,
        IValidator<CreateTripEmptyLegRequest> emptyLegValidator,
        IValidator<CreateTripCancellationRequest> cancellationValidator,
        IValidator<CreateTripFuelConciliationRequest> fuelValidator)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _masterLogValidator = masterLogValidator ?? throw new ArgumentNullException(nameof(masterLogValidator));
        _trackingValidator = trackingValidator ?? throw new ArgumentNullException(nameof(trackingValidator));
        _lashingValidator = lashingValidator ?? throw new ArgumentNullException(nameof(lashingValidator));
        _emptyLegValidator = emptyLegValidator ?? throw new ArgumentNullException(nameof(emptyLegValidator));
        _cancellationValidator = cancellationValidator ?? throw new ArgumentNullException(nameof(cancellationValidator));
        _fuelValidator = fuelValidator ?? throw new ArgumentNullException(nameof(fuelValidator));
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId <= 0 ? 1 : _tenantContext.CurrentCompanyId;

    public async Task<Result<IReadOnlyList<TripMasterLogDto>>> GetMasterLogsAsync(CancellationToken cancellationToken = default)
    {
        var logs = await _dbContext.TripMasterLogs
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var dtos = logs.Select(MapToMasterLogDto).ToList();
        return Result<IReadOnlyList<TripMasterLogDto>>.Success(dtos);
    }

    public async Task<Result<TripMasterLogDto>> GetMasterLogByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var log = await _dbContext.TripMasterLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (log == null)
            return Result<TripMasterLogDto>.Failure($"No se encontró la bitácora de viaje con ID {id}.");

        return Result<TripMasterLogDto>.Success(MapToMasterLogDto(log));
    }

    public async Task<Result<TripMasterLogDto>> CreateMasterLogAsync(CreateTripMasterLogRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _masterLogValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripMasterLogDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var entity = new TripMasterLog
        {
            CompanyId = CurrentCompanyId,
            Folio = request.Folio,
            Series = string.IsNullOrWhiteSpace(request.Series) ? "BIT" : request.Series,
            AssignmentOrderId = request.AssignmentOrderId,
            UnitId = request.UnitId,
            UnitEconomicNumber = request.UnitEconomicNumber,
            Trailer1Id = request.Trailer1Id,
            Trailer1Number = request.Trailer1Number,
            DollyId = request.DollyId,
            Trailer2Id = request.Trailer2Id,
            Trailer2Number = request.Trailer2Number,
            PrimaryOperatorId = request.PrimaryOperatorId,
            PrimaryOperatorName = request.PrimaryOperatorName,
            TeamOperatorId = request.TeamOperatorId,
            TeamOperatorName = request.TeamOperatorName,
            IsTeamCrew = request.IsTeamCrew,
            TripType = string.IsNullOrWhiteSpace(request.TripType) ? "CARGADO" : request.TripType,
            MovementType = string.IsNullOrWhiteSpace(request.MovementType) ? "LOCAL" : request.MovementType,
            Corridor = request.Corridor ?? string.Empty,
            OriginTerminal = request.OriginTerminal,
            DestinationTerminal = request.DestinationTerminal,
            ScheduledDepartureUtc = request.ScheduledDepartureUtc == default ? DateTime.UtcNow : request.ScheduledDepartureUtc,
            ScheduledArrivalUtc = request.ScheduledArrivalUtc == default ? DateTime.UtcNow.AddHours(24) : request.ScheduledArrivalUtc,
            EstimatedTotalKm = request.EstimatedTotalKm,
            EstimatedFuelLiters = request.EstimatedFuelLiters,
            OperatorAdvanceAmount = request.OperatorAdvanceAmount,
            Status = "PROGRAMADA",
            Notes = request.Notes ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        var policy = _policyProvider.GetPolicy<ITripLogisticsPolicy>(CurrentCompanyId);
        var isValid = policy.ValidateMasterLogActivation(entity, out var policyError);
        if (!isValid)
            return Result<TripMasterLogDto>.Failure(policyError);

        _dbContext.TripMasterLogs.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TripMasterLogDto>.Success(MapToMasterLogDto(entity));
    }

    public async Task<Result<TripMasterLogDto>> UpdateMasterLogStatusAsync(int id, UpdateTripMasterLogStatusRequest request, CancellationToken cancellationToken = default)
    {
        var log = await _dbContext.TripMasterLogs.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (log == null)
            return Result<TripMasterLogDto>.Failure($"No se encontró la bitácora con ID {id}.");

        log.Status = request.Status;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            log.Notes = string.IsNullOrWhiteSpace(log.Notes) ? request.Notes : $"{log.Notes} | {request.Notes}";
        }
        log.UpdatedAtUtc = DateTime.UtcNow;
        log.UpdatedBy = "System";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripMasterLogDto>.Success(MapToMasterLogDto(log));
    }

    public async Task<Result<TripLogisticsSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var logs = await _dbContext.TripMasterLogs.AsNoTracking().ToListAsync(cancellationToken);
        var totalMasterLogs = logs.Count;
        var activeInTransitLogs = logs.Count(x => x.Status == "EN_TRANSITO" || x.Status == "PROGRAMADA");
        var completedLogs = logs.Count(x => x.Status == "COMPLETADA" || x.Status == "LIQUIDADA");

        var totalCargoLashings = await _dbContext.CargoLashingAssignments.CountAsync(cancellationToken);
        var totalEmptyLegs = await _dbContext.TripEmptyLegRecords.CountAsync(cancellationToken);

        var fuelRecords = await _dbContext.TripFuelConciliationRecords
            .AsNoTracking()
            .Where(x => x.IsConciliated)
            .ToListAsync(cancellationToken);

        var totalConciliatedFuelRecords = fuelRecords.Count;
        var totalConciliatedLiters = fuelRecords.Sum(x => x.Liters);
        var totalConciliatedAmount = fuelRecords.Sum(x => x.TotalAmount);

        var summary = new TripLogisticsSummaryDto(
            totalMasterLogs,
            activeInTransitLogs,
            completedLogs,
            totalCargoLashings,
            totalEmptyLegs,
            totalConciliatedFuelRecords,
            totalConciliatedLiters,
            totalConciliatedAmount
        );

        return Result<TripLogisticsSummaryDto>.Success(summary);
    }

    private static TripMasterLogDto MapToMasterLogDto(TripMasterLog x) => new(
        x.Id,
        x.CompanyId,
        x.Folio,
        x.Series,
        x.AssignmentOrderId,
        x.UnitId,
        x.UnitEconomicNumber,
        x.Trailer1Id,
        x.Trailer1Number,
        x.DollyId,
        x.Trailer2Id,
        x.Trailer2Number,
        x.PrimaryOperatorId,
        x.PrimaryOperatorName,
        x.TeamOperatorId,
        x.TeamOperatorName,
        x.IsTeamCrew,
        x.TripType,
        x.MovementType,
        x.Corridor,
        x.OriginTerminal,
        x.DestinationTerminal,
        x.ScheduledDepartureUtc,
        x.ScheduledArrivalUtc,
        x.EstimatedTotalKm,
        x.EstimatedFuelLiters,
        x.OperatorAdvanceAmount,
        x.Status,
        x.Notes,
        x.CreatedAtUtc
    );

    private static TripLogisticsTrackingRecordDto MapToTrackingDto(TripLogisticsTrackingRecord x) => new(
        x.Id,
        x.CompanyId,
        x.TripMasterLogId,
        x.AssignmentOrderId,
        x.FolioBitacora,
        x.UnitId,
        x.CurrentLocation,
        x.OdometerKm,
        x.Status,
        x.SubStatus,
        x.EventTimestampUtc,
        x.DelayMinutes,
        x.DelayCauseId,
        x.DelayCauseDescription,
        x.IsCriticalTracking,
        x.NextReviewUtc,
        x.HasRestPeriod,
        x.RestStartUtc,
        x.RestEndUtc,
        x.Observations
    );

    private static CargoLashingAssignmentDto MapToLashingDto(CargoLashingAssignment x) => new(
        x.Id,
        x.CompanyId,
        x.TripMasterLogId,
        x.AssignmentOrderId,
        x.WorkerId,
        x.WorkerName,
        x.LashingDateUtc,
        x.ShiftType,
        x.DaytimeHours,
        x.NighttimeHours,
        x.MealAllowanceIncluded,
        x.IsForeignLashing,
        x.IsHoliday,
        x.LaborCost,
        x.Status,
        x.Notes
    );

    private static TripEmptyLegRecordDto MapToEmptyLegDto(TripEmptyLegRecord x) => new(
        x.Id,
        x.CompanyId,
        x.TripMasterLogId,
        x.AssignmentOrderId,
        x.ReasonConcept,
        x.OriginCity,
        x.DestinationCity,
        x.AuthorizedKm,
        x.ActualKm,
        x.AuthorizedFuelLiters,
        x.AuthorizerUser,
        x.IsAuthorized,
        x.AuthorizedAtUtc,
        x.JustificationNotes,
        x.Status
    );

    private static TripLogCancellationRecordDto MapToCancellationDto(TripLogCancellationRecord x) => new(
        x.Id,
        x.CompanyId,
        x.TripMasterLogId,
        x.AssignmentOrderId,
        x.CancellationReason,
        x.DetailedComments,
        x.CancellationDateUtc,
        x.PenaltyAmount,
        x.IsCustomerPenalized,
        x.Status,
        x.DictamenNotes,
        x.DictaminedByUser
    );

    private static TripFuelConciliationRecordDto MapToFuelDto(TripFuelConciliationRecord x) => new(
        x.Id,
        x.CompanyId,
        x.TripMasterLogId,
        x.AssignmentOrderId,
        x.FuelVoucherFolio,
        x.GasStationName,
        x.FuelDateUtc,
        x.Liters,
        x.PricePerLiter,
        x.TotalAmount,
        x.OdometerAtRefuel,
        x.IsConciliated,
        x.ConciliatedAtUtc,
        x.ConciliatedBy,
        x.Status,
        x.Notes
    );

    private static TripCustomerOrderLinkDto MapToOrderLinkDto(TripCustomerOrderLink x) => new(
        x.Id,
        x.CompanyId,
        x.TripMasterLogId,
        x.AssignmentOrderId,
        x.CustomerOrderId,
        x.CustomerName,
        x.DistributorCode,
        x.DeliverySequence,
        x.PiecesCount,
        x.GrossWeightKg,
        x.DeliveryStatus,
        x.Notes
    );

    private static TripEventObservationRecordDto MapToObservationDto(TripEventObservationRecord x) => new(
        x.Id,
        x.CompanyId,
        x.TripMasterLogId,
        x.AssignmentOrderId,
        x.EventType,
        x.EventTimestampUtc,
        x.DelayMinutes,
        x.DelayChargedTo,
        x.Notes,
        x.AttachmentUrl,
        x.CreatedByUser
    );
}
