using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DriverShiftAndAvailabilityService
{
    #region 2. Control de Descansos NOM-087 y DOT HOS

    public async Task<Result<DriverRestCycleNom087Dto>> EvaluateRestCycleAsync(
        EvaluateDriverRestCycleRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new EvaluateDriverRestCycleValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<DriverRestCycleNom087Dto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var policy = _policyProvider.GetPolicy<IDriverShiftAndAvailabilityPolicy>(request.CompanyId);
            bool isCompliant = policy.ValidateRestCycleCompliance(
                request.DrivingHoursAccumulated,
                request.ContinuousDrivingHoursWithoutBreak,
                request.LastBreakDurationMinutes,
                out string violationReason);

            string violationCode = "NONE";
            if (!isCompliant)
            {
                if (request.DrivingHoursAccumulated > policy.MaxDailyDrivingHoursAllowed)
                    violationCode = "EXCEEDED_MAX_DRIVING";
                else if (request.ContinuousDrivingHoursWithoutBreak > policy.MaxContinuousDrivingHoursWithoutBreak)
                    violationCode = "INSUFFICIENT_BREAK";
                else
                    violationCode = "INSUFFICIENT_DAILY_REST";
            }

            var rawSeal = $"{policy.CryptoSealPrefix}:REST:{request.CompanyId}:{request.DriverId}:{request.ShiftDateUtc:yyyyMMdd}:{isCompliant}:{violationCode}";
            var auditSeal = ComputeSha256(rawSeal);

            var restCycle = new DriverRestCycleNom087
            {
                CompanyId = request.CompanyId,
                DriverId = request.DriverId,
                DriverName = request.DriverName,
                ShiftDateUtc = request.ShiftDateUtc,
                DrivingHoursAccumulated = request.DrivingHoursAccumulated,
                RestHoursAccumulated = request.RestHoursAccumulated,
                LastBreakStartUtc = request.LastBreakStartUtc,
                LastBreakDurationMinutes = request.LastBreakDurationMinutes,
                ContinuousDrivingHoursWithoutBreak = request.ContinuousDrivingHoursWithoutBreak,
                IsNom087Compliant = isCompliant,
                ViolationCode = violationCode,
                ViolationNotes = violationReason,
                DigitalAuditSealSha256 = auditSeal,
                Status = isCompliant ? "COMPLIANT" : "VIOLATION",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.AuditorUser
            };

            _dbContext.DriverRestCycleNom087s.Add(restCycle);
            await _dbContext.SaveChangesAsync(ct);

            return Result<DriverRestCycleNom087Dto>.Success(MapToDto(restCycle));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al evaluar ciclo de descanso para operador {DriverId}", request.DriverId);
            return Result<DriverRestCycleNom087Dto>.Failure($"Error al evaluar descanso Horas de Servicio: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<DriverRestCycleNom087Dto>>> GetRestCyclesAsync(
        int companyId,
        int? driverId = null,
        bool? onlyViolations = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.DriverRestCycleNom087s
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted);

            if (driverId.HasValue && driverId.Value > 0)
            {
                query = query.Where(c => c.DriverId == driverId.Value);
            }

            if (onlyViolations.HasValue && onlyViolations.Value)
            {
                query = query.Where(c => !c.IsNom087Compliant);
            }

            var list = await query
                .OrderByDescending(c => c.ShiftDateUtc)
                .ToListAsync(ct);

            var dtos = list.Select(MapToDto).ToList();
            return Result<IReadOnlyList<DriverRestCycleNom087Dto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar bitácoras de descanso para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<DriverRestCycleNom087Dto>>.Failure($"Error al consultar descansos: {ex.Message}");
        }
    }

    #endregion

    #region 3. Incidencias de Ausencia, Permisos e Incapacidades

    public async Task<Result<DriverAbsenceIncidentDto>> CreateAbsenceIncidentAsync(
        RegisterDriverAbsenceIncidentRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new RegisterDriverAbsenceIncidentValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<DriverAbsenceIncidentDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var policy = _policyProvider.GetPolicy<IDriverShiftAndAvailabilityPolicy>(request.CompanyId);

            int advanceHours = 0;
            string warningNote = string.Empty;
            if (request.IsPreNotified && request.NoticeDateUtc.HasValue)
            {
                advanceHours = (int)(request.StartDateUtc - request.NoticeDateUtc.Value).TotalHours;
                if (!policy.ValidateAdvanceNoticeCompliance(advanceHours, out string reason))
                {
                    warningNote = $" [ALERTA POLÍTICA: {reason}]";
                }
            }

            var folio = $"INC-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(1000, 9999)}";
            var rawSig = $"{policy.CryptoSealPrefix}:ABSENCE:{folio}:{request.DriverId}:{request.StartDateUtc:yyyyMMdd}:{request.AbsenceTypeCode}";
            var sig = ComputeSha256(rawSig);

            var incident = new DriverAbsenceIncident
            {
                CompanyId = request.CompanyId,
                IncidentFolio = folio,
                DriverId = request.DriverId,
                DriverName = request.DriverName,
                AbsenceTypeCode = request.AbsenceTypeCode,
                AbsenceTypeName = request.AbsenceTypeName,
                StartDateUtc = request.StartDateUtc,
                EndDateUtc = request.EndDateUtc,
                TotalDaysCount = request.TotalDaysCount,
                IsPreNotified = request.IsPreNotified,
                NoticeDateUtc = request.NoticeDateUtc,
                NoticeAdvanceHours = advanceHours,
                SupportingDocumentFolio = request.SupportingDocumentFolio,
                Reason = request.Reason + warningNote,
                ResolutionNotes = string.Empty,
                DigitalSignatureSha256 = sig,
                Status = "PENDING",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            _dbContext.DriverAbsenceIncidents.Add(incident);
            await _dbContext.SaveChangesAsync(ct);

            return Result<DriverAbsenceIncidentDto>.Success(MapToDto(incident));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar incidencia de ausencia para operador {DriverId}", request.DriverId);
            return Result<DriverAbsenceIncidentDto>.Failure($"Error al registrar incidencia: {ex.Message}");
        }
    }

    public async Task<Result<DriverAbsenceIncidentDto>> ApproveAbsenceIncidentAsync(
        ApproveDriverAbsenceIncidentRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new ApproveDriverAbsenceIncidentValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<DriverAbsenceIncidentDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var incident = await _dbContext.DriverAbsenceIncidents
                .FirstOrDefaultAsync(i => i.Id == request.IncidentId &&
                                         i.CompanyId == request.CompanyId &&
                                         !i.IsDeleted, ct);

            if (incident == null)
            {
                return Result<DriverAbsenceIncidentDto>.Failure("No se encontró la incidencia de ausencia especificada.");
            }

            incident.Status = "APPROVED";
            incident.ApprovedByUserId = request.ApprovedByUserId;
            incident.ApprovedByUserName = request.ApprovedByUserName;
            incident.ApprovedAtUtc = DateTime.UtcNow;
            incident.ResolutionNotes = request.ResolutionNotes;
            incident.UpdatedAtUtc = DateTime.UtcNow;
            incident.UpdatedBy = request.ApprovedByUserName;

            var statusAvailability = incident.AbsenceTypeCode switch
            {
                "INCAPACIDAD_IMSS" => "INCAPACIDAD_MEDICA",
                "PERMISO_GOCE" or "PERMISO_SIN_GOCE" => "PERMISO_ESPECIAL",
                "FALTA_INJUSTIFICADA" => "FALTA_INJUSTIFICADA",
                "SUSPENSION_DISCIPLINARIA" => "SUSPENSION_DISCIPLINARIA",
                _ => "PERMISO_ESPECIAL"
            };

            for (var d = incident.StartDateUtc.Date; d <= incident.EndDateUtc.Date; d = d.AddDays(1))
            {
                var avail = await _dbContext.DriverDailyAvailabilityRecords
                    .FirstOrDefaultAsync(a => a.CompanyId == incident.CompanyId &&
                                             a.DriverId == incident.DriverId &&
                                             a.AvailabilityDateUtc.Date == d &&
                                             !a.IsDeleted, ct);
                if (avail != null)
                {
                    avail.AvailabilityStatus = statusAvailability;
                    avail.Notes = $"Ausencia autorizada {incident.IncidentFolio}: {incident.AbsenceTypeName}";
                    avail.UpdatedAtUtc = DateTime.UtcNow;
                    avail.UpdatedBy = request.ApprovedByUserName;
                }
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<DriverAbsenceIncidentDto>.Success(MapToDto(incident));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar incidencia de ausencia {IncidentId}", request.IncidentId);
            return Result<DriverAbsenceIncidentDto>.Failure($"Error al autorizar incidencia: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<DriverAbsenceIncidentDto>>> GetAbsenceIncidentsAsync(
        int companyId,
        string? status = null,
        string? absenceType = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.DriverAbsenceIncidents
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId && !i.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(i => i.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(absenceType))
            {
                query = query.Where(i => i.AbsenceTypeCode == absenceType);
            }

            var list = await query
                .OrderByDescending(i => i.StartDateUtc)
                .ToListAsync(ct);

            var dtos = list.Select(MapToDto).ToList();
            return Result<IReadOnlyList<DriverAbsenceIncidentDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar incidencias de ausencia para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<DriverAbsenceIncidentDto>>.Failure($"Error al consultar incidencias: {ex.Message}");
        }
    }

    #endregion

    private static DriverRestCycleNom087Dto MapToDto(DriverRestCycleNom087 entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.DriverId,
            entity.DriverName,
            entity.ShiftDateUtc,
            entity.DrivingHoursAccumulated,
            entity.RestHoursAccumulated,
            entity.LastBreakStartUtc,
            entity.LastBreakDurationMinutes,
            entity.ContinuousDrivingHoursWithoutBreak,
            entity.IsNom087Compliant,
            entity.ViolationCode,
            entity.ViolationNotes,
            entity.DigitalAuditSealSha256,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

    private static DriverAbsenceIncidentDto MapToDto(DriverAbsenceIncident entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.IncidentFolio,
            entity.DriverId,
            entity.DriverName,
            entity.AbsenceTypeCode,
            entity.AbsenceTypeName,
            entity.StartDateUtc,
            entity.EndDateUtc,
            entity.TotalDaysCount,
            entity.IsPreNotified,
            entity.NoticeDateUtc,
            entity.NoticeAdvanceHours,
            entity.ApprovedByUserId,
            entity.ApprovedByUserName,
            entity.ApprovedAtUtc,
            entity.SupportingDocumentFolio,
            entity.Reason,
            entity.ResolutionNotes,
            entity.DigitalSignatureSha256,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );
}
