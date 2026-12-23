using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class TripInTransitAuditService
{
    public async Task<Result<IReadOnlyList<TripInTransitModificationDto>>> GetModificationsAsync(
        int companyId, 
        int? tripAssignmentId = null, 
        string? status = null, 
        CancellationToken ct = default)
    {
        var query = _dbContext.TripInTransitModifications
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (tripAssignmentId.HasValue && tripAssignmentId.Value > 0)
        {
            query = query.Where(m => m.TripAssignmentId == tripAssignmentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(m => m.OperationalStatus == status);
        }

        var list = await query
            .OrderByDescending(m => m.CreatedAtUtc)
            .Select(m => MapToModificationDto(m))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripInTransitModificationDto>>.Success(list);
    }

    public async Task<Result<TripInTransitModificationDto>> RequestTripModificationAsync(
        CreateTripInTransitModificationRequest request, 
        string currentUser, 
        CancellationToken ct = default)
    {
        var validation = await _modificationValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TripInTransitModificationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _policyProvider.GetPolicy<ITripInTransitAuditPolicy>(request.CompanyId);
        var policyCheck = policy.CanModifyAssignedEquipmentInTransit(request.HasCustomsClearance, request.IsUnderActiveGpsEscort);
        if (!policyCheck.IsAllowed)
        {
            return Result<TripInTransitModificationDto>.Failure(policyCheck.Message);
        }

        var payload = $"{request.CompanyId}|{request.TripAssignmentId}|{request.WaybillNumber}|{request.ModificationType}|{request.NewTractorCode}|{request.NewTrailerCode}|{request.NewOperatorName}|{DateTime.UtcNow:yyyyMMddHHmmss}";
        var digest = policy.GenerateAuditIntegrityDigest(payload);

        var modification = new TripInTransitModification
        {
            CompanyId = request.CompanyId,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber,
            OrderId = request.OrderId,
            PreviousTractorId = request.PreviousTractorId,
            PreviousTractorCode = request.PreviousTractorCode,
            PreviousTrailerId = request.PreviousTrailerId,
            PreviousTrailerCode = request.PreviousTrailerCode,
            PreviousSecondaryTrailerId = request.PreviousSecondaryTrailerId,
            PreviousSecondaryTrailerCode = request.PreviousSecondaryTrailerCode,
            PreviousOperatorId = request.PreviousOperatorId,
            PreviousOperatorName = request.PreviousOperatorName,
            PreviousRouteId = request.PreviousRouteId,
            PreviousRouteName = request.PreviousRouteName,
            NewTractorId = request.NewTractorId,
            NewTractorCode = request.NewTractorCode,
            NewTrailerId = request.NewTrailerId,
            NewTrailerCode = request.NewTrailerCode,
            NewSecondaryTrailerId = request.NewSecondaryTrailerId,
            NewSecondaryTrailerCode = request.NewSecondaryTrailerCode,
            NewOperatorId = request.NewOperatorId,
            NewOperatorName = request.NewOperatorName,
            NewRouteId = request.NewRouteId,
            NewRouteName = request.NewRouteName,
            ModificationType = request.ModificationType,
            Reason = request.Reason,
            OperationalStatus = "EN_TRANSITO",
            RequiresSupervisorAuthorization = true,
            IsAuthorized = false,
            AuditDigestSha256 = digest,
            CreatedBy = currentUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TripInTransitModifications.Add(modification);

        var auditLog = new TripInTransitAuditLog
        {
            CompanyId = request.CompanyId,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber,
            FieldName = request.ModificationType,
            PreviousValue = $"{request.PreviousTractorCode} / {request.PreviousTrailerCode} / {request.PreviousOperatorName}",
            NewValue = $"{request.NewTractorCode} / {request.NewTrailerCode} / {request.NewOperatorName}",
            ActionType = "MODIFICATION_REQUESTED",
            PerformedBy = currentUser,
            EventTimestampUtc = DateTime.UtcNow,
            Comments = request.Reason,
            IntegrityHash = digest,
            CreatedBy = currentUser
        };
        _dbContext.TripInTransitAuditLogs.Add(auditLog);

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Modificación de viaje {WaybillNumber} registrada por {User} con digest {Digest}", request.WaybillNumber, currentUser, digest);

        return Result<TripInTransitModificationDto>.Success(MapToModificationDto(modification));
    }

    public async Task<Result<TripInTransitModificationDto>> AuthorizeTripModificationAsync(
        AuthorizeTripModificationRequest request, 
        CancellationToken ct = default)
    {
        var validation = await _authorizeModificationValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TripInTransitModificationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var modification = await _dbContext.TripInTransitModifications
            .FirstOrDefaultAsync(m => m.Id == request.ModificationId && !m.IsDeleted, ct);

        if (modification == null)
        {
            return Result<TripInTransitModificationDto>.Failure("No se encontró la modificación solicitada.");
        }

        if (modification.IsAuthorized || !string.IsNullOrEmpty(modification.RejectionReason))
        {
            return Result<TripInTransitModificationDto>.Failure("La modificación ya ha sido procesada anteriormente.");
        }

        if (request.Approve)
        {
            modification.IsAuthorized = true;
            modification.AuthorizedBy = request.PerformedBy;
            modification.AuthorizationTimestampUtc = DateTime.UtcNow;
            modification.OperationalStatus = "MODIFICACION_APLICADA";

            var assignment = await _dbContext.AssignmentOrders
                .Include(a => a.Resources)
                .FirstOrDefaultAsync(a => a.Id == modification.TripAssignmentId && a.CompanyId == modification.CompanyId, ct);

            if (assignment != null)
            {
                var unitId = (modification.NewTractorId.HasValue && modification.NewTractorId > 0)
                    ? modification.NewTractorId.Value
                    : (assignment.Resources?.UnitId ?? 0);
                var driverId = (modification.NewOperatorId.HasValue && modification.NewOperatorId > 0)
                    ? modification.NewOperatorId.Value
                    : (assignment.Resources?.PrimaryDriverId ?? 0);
                var tr1 = !string.IsNullOrEmpty(modification.NewTrailerCode) ? modification.NewTrailerCode : assignment.Resources?.Trailer1Number;
                var tr2 = !string.IsNullOrEmpty(modification.NewSecondaryTrailerCode) ? modification.NewSecondaryTrailerCode : assignment.Resources?.Trailer2Number;
                assignment.AssignResources(unitId, driverId, tr1, tr2);
                assignment.UpdatedAtUtc = DateTime.UtcNow;
                assignment.UpdatedBy = request.PerformedBy;
            }
        }
        else
        {
            modification.IsAuthorized = false;
            modification.RejectionReason = request.RejectionReason;
            modification.OperationalStatus = "MODIFICACION_RECHAZADA";
        }

        modification.UpdatedAtUtc = DateTime.UtcNow;
        modification.UpdatedBy = request.PerformedBy;

        var auditLog = new TripInTransitAuditLog
        {
            CompanyId = modification.CompanyId,
            TripAssignmentId = modification.TripAssignmentId,
            WaybillNumber = modification.WaybillNumber,
            FieldName = "AUTHORIZATION",
            PreviousValue = "PENDIENTE",
            NewValue = request.Approve ? "AUTORIZADA" : "RECHAZADA",
            ActionType = request.Approve ? "MODIFICATION_APPROVED" : "MODIFICATION_REJECTED",
            PerformedBy = request.PerformedBy,
            EventTimestampUtc = DateTime.UtcNow,
            Comments = request.Approve ? "Modificación aprobada por supervisor de tráfico." : $"Rechazada: {request.RejectionReason}",
            IntegrityHash = modification.AuditDigestSha256,
            CreatedBy = request.PerformedBy
        };
        _dbContext.TripInTransitAuditLogs.Add(auditLog);

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripInTransitModificationDto>.Success(MapToModificationDto(modification));
    }

    public async Task<Result<IReadOnlyList<TripScheduleAdjustmentDto>>> GetScheduleAdjustmentsAsync(
        int companyId, 
        int? tripAssignmentId = null, 
        CancellationToken ct = default)
    {
        var query = _dbContext.TripScheduleAdjustments
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (tripAssignmentId.HasValue && tripAssignmentId.Value > 0)
        {
            query = query.Where(a => a.TripAssignmentId == tripAssignmentId.Value);
        }

        var list = await query
            .OrderByDescending(a => a.AdjustedDateTimeUtc)
            .Select(a => MapToScheduleAdjustmentDto(a))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripScheduleAdjustmentDto>>.Success(list);
    }

    public async Task<Result<TripScheduleAdjustmentDto>> AdjustTripScheduleAsync(
        CreateTripScheduleAdjustmentRequest request, 
        string currentUser, 
        CancellationToken ct = default)
    {
        var validation = await _scheduleAdjustmentValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TripScheduleAdjustmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var originTime = request.OriginalDateTimeUtc ?? DateTime.UtcNow;
        var diff = (decimal)Math.Abs((request.AdjustedDateTimeUtc - originTime).TotalHours);

        var policy = _policyProvider.GetPolicy<ITripInTransitAuditPolicy>(request.CompanyId);
        var policyCheck = policy.ValidateScheduleAdjustment(diff, request.DelayReasonCode, request.ClientNotified);
        if (!policyCheck.IsAllowed)
        {
            return Result<TripScheduleAdjustmentDto>.Failure(policyCheck.Message);
        }

        var payload = $"{request.CompanyId}|{request.TripAssignmentId}|{request.ScheduleEventType}|{request.AdjustedDateTimeUtc:s}|{diff}|{request.DelayReasonCode}";
        var digest = policy.GenerateAuditIntegrityDigest(payload);

        var adjustment = new TripScheduleAdjustment
        {
            CompanyId = request.CompanyId,
            TripAssignmentId = request.TripAssignmentId,
            TripLogId = request.TripLogId,
            SegmentId = request.SegmentId,
            WaybillNumber = request.WaybillNumber,
            ScheduleEventType = request.ScheduleEventType,
            OriginalDateTimeUtc = request.OriginalDateTimeUtc,
            AdjustedDateTimeUtc = request.AdjustedDateTimeUtc,
            DeviationHours = Math.Round(diff, 2),
            AdjustmentLocationType = request.AdjustmentLocationType,
            Justification = request.Justification,
            DelayReasonCode = request.DelayReasonCode,
            ClientNotified = request.ClientNotified,
            ClientNotificationMethod = request.ClientNotificationMethod,
            AuditDigestSha256 = digest,
            CreatedBy = currentUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TripScheduleAdjustments.Add(adjustment);

        var auditLog = new TripInTransitAuditLog
        {
            CompanyId = request.CompanyId,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber,
            FieldName = request.ScheduleEventType,
            PreviousValue = request.OriginalDateTimeUtc?.ToString("yyyy-MM-dd HH:mm") ?? "N/A",
            NewValue = request.AdjustedDateTimeUtc.ToString("yyyy-MM-dd HH:mm"),
            ActionType = "SCHEDULE_ADJUSTMENT",
            PerformedBy = currentUser,
            EventTimestampUtc = DateTime.UtcNow,
            Comments = $"{request.Justification} (Desviación: {diff:N1}h, Causa: {request.DelayReasonCode})",
            IntegrityHash = digest,
            CreatedBy = currentUser
        };
        _dbContext.TripInTransitAuditLogs.Add(auditLog);

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripScheduleAdjustmentDto>.Success(MapToScheduleAdjustmentDto(adjustment));
    }
}
