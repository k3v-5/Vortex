using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class TripInTransitAuditService : ITripInTransitAuditService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateTripInTransitModificationRequest> _modificationValidator;
    private readonly IValidator<AuthorizeTripModificationRequest> _authorizeModificationValidator;
    private readonly IValidator<ReopenTripRequest> _reopenValidator;
    private readonly IValidator<CreateTripScheduleAdjustmentRequest> _scheduleAdjustmentValidator;
    private readonly IValidator<CancelRealArrivalRequest> _cancelArrivalValidator;
    private readonly IValidator<CreateTripRequiredSupplyRequest> _supplyValidator;
    private readonly IValidator<DisperseSupplyToTripRequest> _dispersionValidator;
    private readonly IValidator<CreateTripMovementTypeRequest> _movementTypeValidator;
    private readonly IValidator<CreateTripEmptyConceptRequest> _emptyConceptValidator;
    private readonly IValidator<RecordTripAuditLogRequest> _auditLogValidator;
    private readonly ILogger<TripInTransitAuditService> _logger;

    public TripInTransitAuditService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateTripInTransitModificationRequest>? modificationValidator = null,
        IValidator<AuthorizeTripModificationRequest>? authorizeModificationValidator = null,
        IValidator<ReopenTripRequest>? reopenValidator = null,
        IValidator<CreateTripScheduleAdjustmentRequest>? scheduleAdjustmentValidator = null,
        IValidator<CancelRealArrivalRequest>? cancelArrivalValidator = null,
        IValidator<CreateTripRequiredSupplyRequest>? supplyValidator = null,
        IValidator<DisperseSupplyToTripRequest>? dispersionValidator = null,
        IValidator<CreateTripMovementTypeRequest>? movementTypeValidator = null,
        IValidator<CreateTripEmptyConceptRequest>? emptyConceptValidator = null,
        IValidator<RecordTripAuditLogRequest>? auditLogValidator = null,
        ILogger<TripInTransitAuditService>? logger = null)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _modificationValidator = modificationValidator ?? new CreateTripInTransitModificationValidator();
        _authorizeModificationValidator = authorizeModificationValidator ?? new AuthorizeTripModificationValidator();
        _reopenValidator = reopenValidator ?? new ReopenTripValidator();
        _scheduleAdjustmentValidator = scheduleAdjustmentValidator ?? new CreateTripScheduleAdjustmentValidator();
        _cancelArrivalValidator = cancelArrivalValidator ?? new CancelRealArrivalValidator();
        _supplyValidator = supplyValidator ?? new CreateTripRequiredSupplyValidator();
        _dispersionValidator = dispersionValidator ?? new DisperseSupplyToTripValidator();
        _movementTypeValidator = movementTypeValidator ?? new CreateTripMovementTypeValidator();
        _emptyConceptValidator = emptyConceptValidator ?? new CreateTripEmptyConceptValidator();
        _auditLogValidator = auditLogValidator ?? new RecordTripAuditLogValidator();
        _logger = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<TripInTransitAuditService>.Instance;
    }

    public async Task<Result<TripInTransitSummaryDto>> GetTransitSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<ITripInTransitAuditPolicy>(companyId);

        var totalModifications = await _dbContext.TripInTransitModifications
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .ToListAsync(ct);

        var pendingModifications = totalModifications.Count(m => !m.IsAuthorized && string.IsNullOrEmpty(m.RejectionReason));
        var authorizedModifications = totalModifications.Count(m => m.IsAuthorized);

        var adjustments = await _dbContext.TripScheduleAdjustments
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .ToListAsync(ct);

        var delaysOver4h = adjustments.Count(a => a.DeviationHours > 4.0m);

        var activeSealsDispersed = await _dbContext.TripSupplyDispersions
            .Where(s => s.CompanyId == companyId && s.DispersionStatus == "DISPERSED" && !s.IsDeleted)
            .CountAsync(ct);

        var unassignedUnits = await _dbContext.AssignmentOrders
            .Where(o => o.CompanyId == companyId && o.Status == "PROGRAMADO")
            .CountAsync(ct);

        var totalTripsInTransit = await _dbContext.AssignmentOrders
            .Where(o => o.CompanyId == companyId && (o.Status == "EN_RUTA" || o.Status == "EN_TRANSITO"))
            .CountAsync(ct);

        var summary = new TripInTransitSummaryDto(
            TotalTripsInTransit: totalTripsInTransit,
            PendingModificationsCount: pendingModifications,
            AuthorizedModificationsCount: authorizedModifications,
            ScheduleAdjustmentsCount: adjustments.Count,
            DelaysOver4HoursCount: delaysOver4h,
            ActiveSealsDispersedCount: activeSealsDispersed,
            UnassignedUnitsCount: unassignedUnits,
            ActivePolicyName: policy.PolicyName,
            MaxScheduleDeviationTolerated: policy.MaxAllowedScheduleDeviationHours,
            RequiresCtpatProtocol: policy.RequiresMandatorySecurityInspectionCheck
        );

        return Result<TripInTransitSummaryDto>.Success(summary);
    }

    public async Task<Result<bool>> ReopenTripAsync(
        ReopenTripRequest request, 
        int companyId, 
        CancellationToken ct = default)
    {
        var validation = await _reopenValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<bool>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _policyProvider.GetPolicy<ITripInTransitAuditPolicy>(companyId);
        var policyCheck = policy.CanReopenFinishedTrip(request.DaysSinceCompletion, request.IsSettledOrInvoiced);
        if (!policyCheck.IsAllowed)
        {
            return Result<bool>.Failure(policyCheck.Message);
        }

        var assignment = await _dbContext.AssignmentOrders
            .FirstOrDefaultAsync(a => a.Id == request.TripAssignmentId && a.CompanyId == companyId, ct);

        if (assignment != null)
        {
            assignment.UpdateStatus("EN_RUTA", request.PerformedBy);
        }

        var hash = policy.GenerateAuditIntegrityDigest($"REOPEN|{companyId}|{request.TripAssignmentId}|{request.WaybillNumber}|{DateTime.UtcNow:yyyyMMddHHmmss}");

        var auditLog = new TripInTransitAuditLog
        {
            CompanyId = companyId,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber,
            FieldName = "STATUS",
            PreviousValue = "FINALIZADO",
            NewValue = "EN_TRANSITO",
            ActionType = "TRIP_REOPENED",
            PerformedBy = request.PerformedBy,
            EventTimestampUtc = DateTime.UtcNow,
            Comments = request.Reason,
            IntegrityHash = hash,
            CreatedBy = request.PerformedBy
        };
        _dbContext.TripInTransitAuditLogs.Add(auditLog);

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> CancelRealArrivalAsync(
        CancelRealArrivalRequest request, 
        int companyId, 
        CancellationToken ct = default)
    {
        var validation = await _cancelArrivalValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<bool>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _policyProvider.GetPolicy<ITripInTransitAuditPolicy>(companyId);
        var digest = policy.GenerateAuditIntegrityDigest($"CANCEL_ARRIVAL|{companyId}|{request.TripAssignmentId}|{request.WaybillNumber}|{DateTime.UtcNow:yyyyMMddHHmmss}");

        var adjustment = new TripScheduleAdjustment
        {
            CompanyId = companyId,
            TripAssignmentId = request.TripAssignmentId,
            TripLogId = request.TripLogId,
            WaybillNumber = request.WaybillNumber,
            ScheduleEventType = "CANCEL_REAL_ARRIVAL",
            AdjustedDateTimeUtc = DateTime.UtcNow,
            DeviationHours = 0,
            AdjustmentLocationType = "IN_TRANSIT",
            Justification = request.Reason,
            DelayReasonCode = "CLIENT_WAIT",
            IsCancelledArrival = true,
            CancellationReason = request.Reason,
            AuditDigestSha256 = digest,
            CreatedBy = request.PerformedBy,
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.TripScheduleAdjustments.Add(adjustment);

        var auditLog = new TripInTransitAuditLog
        {
            CompanyId = companyId,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber,
            FieldName = "LlegadaReal",
            PreviousValue = "REGISTRADA",
            NewValue = "CANCELADA",
            ActionType = "ARRIVAL_CANCELLED",
            PerformedBy = request.PerformedBy,
            EventTimestampUtc = DateTime.UtcNow,
            Comments = request.Reason,
            IntegrityHash = digest,
            CreatedBy = request.PerformedBy
        };
        _dbContext.TripInTransitAuditLogs.Add(auditLog);

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> ReleaseResourceAsync(
        ReleaseTripResourceRequest request, 
        CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<ITripInTransitAuditPolicy>(request.CompanyId);
        var hash = policy.GenerateAuditIntegrityDigest($"RELEASE|{request.CompanyId}|{request.TripAssignmentId}|{request.ResourceType}|{request.ResourceCode}|{DateTime.UtcNow:s}");

        var auditLog = new TripInTransitAuditLog
        {
            CompanyId = request.CompanyId,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber,
            FieldName = request.ResourceType,
            PreviousValue = request.ResourceCode,
            NewValue = "LIBERADO_SIN_VIAJE_ACTIVO",
            ActionType = "RESOURCE_RELEASE",
            PerformedBy = request.PerformedBy,
            EventTimestampUtc = DateTime.UtcNow,
            Comments = request.Reason,
            IntegrityHash = hash,
            CreatedBy = request.PerformedBy
        };

        _dbContext.TripInTransitAuditLogs.Add(auditLog);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Recurso {ResourceType} {ResourceCode} liberado para viaje {TripId} por {User}",
            request.ResourceType, request.ResourceCode, request.TripAssignmentId, request.PerformedBy);

        return Result<bool>.Success(true);
    }

    private static TripInTransitModificationDto MapToModificationDto(TripInTransitModification m) =>
        new(
            m.Id,
            m.CompanyId,
            m.TripAssignmentId,
            m.WaybillNumber,
            m.OrderId,
            m.PreviousTractorId,
            m.PreviousTractorCode,
            m.PreviousTrailerId,
            m.PreviousTrailerCode,
            m.PreviousSecondaryTrailerId,
            m.PreviousSecondaryTrailerCode,
            m.PreviousOperatorId,
            m.PreviousOperatorName,
            m.PreviousRouteId,
            m.PreviousRouteName,
            m.NewTractorId,
            m.NewTractorCode,
            m.NewTrailerId,
            m.NewTrailerCode,
            m.NewSecondaryTrailerId,
            m.NewSecondaryTrailerCode,
            m.NewOperatorId,
            m.NewOperatorName,
            m.NewRouteId,
            m.NewRouteName,
            m.ModificationType,
            m.Reason,
            m.OperationalStatus,
            m.RequiresSupervisorAuthorization,
            m.IsAuthorized,
            m.AuthorizedBy,
            m.AuthorizationTimestampUtc,
            m.RejectionReason,
            m.AuditDigestSha256,
            m.CreatedAtUtc,
            m.CreatedBy
        );

    private static TripScheduleAdjustmentDto MapToScheduleAdjustmentDto(TripScheduleAdjustment a) =>
        new(
            a.Id,
            a.CompanyId,
            a.TripAssignmentId,
            a.TripLogId,
            a.SegmentId,
            a.WaybillNumber,
            a.ScheduleEventType,
            a.OriginalDateTimeUtc,
            a.AdjustedDateTimeUtc,
            a.DeviationHours,
            a.AdjustmentLocationType,
            a.Justification,
            a.DelayReasonCode,
            a.ClientNotified,
            a.ClientNotificationMethod,
            a.IsCancelledArrival,
            a.CancellationReason,
            a.AuditDigestSha256,
            a.CreatedAtUtc,
            a.CreatedBy
        );

    private static TripRequiredSupplyDto MapToSupplyDto(TripRequiredSupply s) =>
        new(
            s.Id,
            s.CompanyId,
            s.ProductId,
            s.ItemCode,
            s.ItemName,
            s.DefaultRequiredQuantity,
            s.UnitOfMeasure,
            s.ItemCategory,
            s.RequiresSerialNumberAudit,
            s.IsActive,
            s.Remarks,
            s.CreatedAtUtc,
            s.CreatedBy
        );

    private static TripSupplyDispersionDto MapToDispersionDto(TripSupplyDispersion d) =>
        new(
            d.Id,
            d.CompanyId,
            d.TripAssignmentId,
            d.WaybillNumber,
            d.RequiredSupplyId,
            d.SupplyName,
            d.DispersedQuantity,
            d.UnitOfMeasure,
            d.SerialNumbersOrTags,
            d.DispersedToOperatorId,
            d.DispersedToOperatorName,
            d.DispersedToSubcontractorVendorId,
            d.SubcontractorVendorName,
            d.DispersionStatus,
            d.DispersionDateUtc,
            d.DispersedBy,
            d.AuditNotes,
            d.CreatedAtUtc,
            d.CreatedBy
        );

    private static TripMovementTypeDto MapToMovementTypeDto(TripMovementType m) =>
        new(
            m.Id,
            m.CompanyId,
            m.MovementCode,
            m.Description,
            m.OperatorRateAmount,
            m.IsLoaded,
            m.RequiresCustomerOrder,
            m.IsActive,
            m.CreatedAtUtc,
            m.CreatedBy
        );

    private static TripEmptyConceptDto MapToEmptyConceptDto(TripEmptyConcept c) =>
        new(
            c.Id,
            c.CompanyId,
            c.ConceptCode,
            c.Description,
            c.IsPayableToDriver,
            c.IsBillableToCustomer,
            c.DefaultRate,
            c.IsActive,
            c.CreatedAtUtc,
            c.CreatedBy
        );

    private static TripInTransitAuditLogDto MapToAuditLogDto(TripInTransitAuditLog l) =>
        new(
            l.Id,
            l.CompanyId,
            l.TripAssignmentId,
            l.WaybillNumber,
            l.FieldName,
            l.PreviousValue,
            l.NewValue,
            l.ActionType,
            l.PerformedBy,
            l.EventTimestampUtc,
            l.Comments,
            l.IntegrityHash
        );
}
