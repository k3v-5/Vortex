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
    public async Task<Result<IReadOnlyList<TripLogCancellationRecordDto>>> GetCancellationsAsync(CancellationToken cancellationToken = default)
    {
        var records = await _dbContext.TripLogCancellationRecords
            .AsNoTracking()
            .OrderByDescending(x => x.CancellationDateUtc)
            .ToListAsync(cancellationToken);

        var dtos = records.Select(MapToCancellationDto).ToList();
        return Result<IReadOnlyList<TripLogCancellationRecordDto>>.Success(dtos);
    }

    public async Task<Result<TripLogCancellationRecordDto>> CreateCancellationAsync(CreateTripCancellationRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _cancellationValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripLogCancellationRecordDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var entity = new TripLogCancellationRecord
        {
            CompanyId = CurrentCompanyId,
            TripMasterLogId = request.TripMasterLogId,
            AssignmentOrderId = request.AssignmentOrderId,
            CancellationReason = request.CancellationReason,
            DetailedComments = request.DetailedComments,
            CancellationDateUtc = request.CancellationDateUtc == default ? DateTime.UtcNow : request.CancellationDateUtc,
            PenaltyAmount = request.PenaltyAmount,
            IsCustomerPenalized = request.IsCustomerPenalized,
            Status = "PENDIENTE_DICTAMEN",
            DictamenNotes = string.Empty,
            DictaminedByUser = string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        var log = await _dbContext.TripMasterLogs.FirstOrDefaultAsync(x => x.Id == request.TripMasterLogId, cancellationToken);
        if (log != null)
        {
            log.Status = "CANCELADA";
            log.UpdatedAtUtc = DateTime.UtcNow;
        }

        _dbContext.TripLogCancellationRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripLogCancellationRecordDto>.Success(MapToCancellationDto(entity));
    }

    public async Task<Result<TripLogCancellationRecordDto>> DictamineCancellationAsync(int id, DictamineTripCancellationRequest request, CancellationToken cancellationToken = default)
    {
        var cancellation = await _dbContext.TripLogCancellationRecords.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (cancellation == null)
            return Result<TripLogCancellationRecordDto>.Failure($"No se encontró la solicitud de cancelación con ID {id}.");

        cancellation.Status = request.Status;
        cancellation.DictamenNotes = request.DictamenNotes ?? string.Empty;
        cancellation.DictaminedByUser = request.DictaminedByUser ?? "Supervisor";
        cancellation.UpdatedAtUtc = DateTime.UtcNow;
        cancellation.UpdatedBy = request.DictaminedByUser;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripLogCancellationRecordDto>.Success(MapToCancellationDto(cancellation));
    }

    public async Task<Result<IReadOnlyList<TripFuelConciliationRecordDto>>> GetFuelConciliationsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default)
    {
        var records = await _dbContext.TripFuelConciliationRecords
            .AsNoTracking()
            .Where(x => tripMasterLogId == 0 || x.TripMasterLogId == tripMasterLogId)
            .OrderByDescending(x => x.FuelDateUtc)
            .ToListAsync(cancellationToken);

        var dtos = records.Select(MapToFuelDto).ToList();
        return Result<IReadOnlyList<TripFuelConciliationRecordDto>>.Success(dtos);
    }

    public async Task<Result<TripFuelConciliationRecordDto>> CreateFuelConciliationAsync(CreateTripFuelConciliationRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _fuelValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TripFuelConciliationRecordDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var masterLog = await _dbContext.TripMasterLogs.FirstOrDefaultAsync(x => x.Id == request.TripMasterLogId, cancellationToken);
        decimal expectedLiters = masterLog?.EstimatedFuelLiters ?? 0m;

        var policy = _policyProvider.GetPolicy<ITripLogisticsPolicy>(CurrentCompanyId);
        var isValid = policy.ValidateFuelConciliationDiscrepancy(expectedLiters, request.Liters, out var fuelError);

        var entity = new TripFuelConciliationRecord
        {
            CompanyId = CurrentCompanyId,
            TripMasterLogId = request.TripMasterLogId,
            AssignmentOrderId = request.AssignmentOrderId,
            FuelVoucherFolio = request.FuelVoucherFolio,
            GasStationName = request.GasStationName,
            FuelDateUtc = request.FuelDateUtc == default ? DateTime.UtcNow : request.FuelDateUtc,
            Liters = request.Liters,
            PricePerLiter = request.PricePerLiter,
            TotalAmount = request.TotalAmount,
            OdometerAtRefuel = request.OdometerAtRefuel,
            IsConciliated = isValid,
            ConciliatedAtUtc = DateTime.UtcNow,
            ConciliatedBy = "System",
            Status = isValid ? "CONCILIADO" : "OBSERVADO",
            Notes = isValid ? (request.Notes ?? string.Empty) : $"[OBSERVACIÓN DE POLÍTICA]: {fuelError} | {request.Notes}",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.TripFuelConciliationRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripFuelConciliationRecordDto>.Success(MapToFuelDto(entity));
    }

    public async Task<Result<IReadOnlyList<TripCustomerOrderLinkDto>>> GetCustomerOrderLinksByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default)
    {
        var records = await _dbContext.TripCustomerOrderLinks
            .AsNoTracking()
            .Where(x => tripMasterLogId == 0 || x.TripMasterLogId == tripMasterLogId)
            .OrderBy(x => x.DeliverySequence)
            .ToListAsync(cancellationToken);

        var dtos = records.Select(MapToOrderLinkDto).ToList();
        return Result<IReadOnlyList<TripCustomerOrderLinkDto>>.Success(dtos);
    }

    public async Task<Result<TripCustomerOrderLinkDto>> CreateCustomerOrderLinkAsync(CreateTripCustomerOrderLinkRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new TripCustomerOrderLink
        {
            CompanyId = CurrentCompanyId,
            TripMasterLogId = request.TripMasterLogId,
            AssignmentOrderId = request.AssignmentOrderId,
            CustomerOrderId = request.CustomerOrderId,
            CustomerName = request.CustomerName,
            DistributorCode = request.DistributorCode ?? string.Empty,
            DeliverySequence = request.DeliverySequence <= 0 ? 1 : request.DeliverySequence,
            PiecesCount = request.PiecesCount,
            GrossWeightKg = request.GrossWeightKg,
            DeliveryStatus = request.DeliveryStatus ?? "PROGRAMADO",
            Notes = request.Notes ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.TripCustomerOrderLinks.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripCustomerOrderLinkDto>.Success(MapToOrderLinkDto(entity));
    }

    public async Task<Result<IReadOnlyList<TripEventObservationRecordDto>>> GetObservationsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default)
    {
        var records = await _dbContext.TripEventObservationRecords
            .AsNoTracking()
            .Where(x => tripMasterLogId == 0 || x.TripMasterLogId == tripMasterLogId)
            .OrderByDescending(x => x.EventTimestampUtc)
            .ToListAsync(cancellationToken);

        var dtos = records.Select(MapToObservationDto).ToList();
        return Result<IReadOnlyList<TripEventObservationRecordDto>>.Success(dtos);
    }

    public async Task<Result<TripEventObservationRecordDto>> CreateObservationAsync(CreateTripEventObservationRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new TripEventObservationRecord
        {
            CompanyId = CurrentCompanyId,
            TripMasterLogId = request.TripMasterLogId,
            AssignmentOrderId = request.AssignmentOrderId,
            EventType = request.EventType,
            EventTimestampUtc = request.EventTimestampUtc == default ? DateTime.UtcNow : request.EventTimestampUtc,
            DelayMinutes = request.DelayMinutes,
            DelayChargedTo = request.DelayChargedTo ?? "NINGUNO",
            Notes = request.Notes ?? string.Empty,
            AttachmentUrl = request.AttachmentUrl ?? string.Empty,
            CreatedByUser = request.CreatedByUser ?? "TrafficOperator",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _dbContext.TripEventObservationRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TripEventObservationRecordDto>.Success(MapToObservationDto(entity));
    }
}
