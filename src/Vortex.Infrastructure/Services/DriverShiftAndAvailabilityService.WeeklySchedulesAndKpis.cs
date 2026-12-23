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
    #region 5. Roles Semanales de Turnos

    public async Task<Result<DriverWeeklyShiftScheduleDto>> CreateWeeklyScheduleAsync(
        CreateDriverWeeklyShiftScheduleRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new CreateDriverWeeklyShiftScheduleValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<DriverWeeklyShiftScheduleDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var policy = _policyProvider.GetPolicy<IDriverShiftAndAvailabilityPolicy>(request.CompanyId);

            decimal totalHours = 0;
            if (request.MondayActive && request.MondayStartTime.HasValue && request.MondayEndTime.HasValue)
                totalHours += (decimal)(request.MondayEndTime.Value - request.MondayStartTime.Value).TotalHours;
            if (request.TuesdayActive && request.TuesdayStartTime.HasValue && request.TuesdayEndTime.HasValue)
                totalHours += (decimal)(request.TuesdayEndTime.Value - request.TuesdayStartTime.Value).TotalHours;
            if (request.WednesdayActive && request.WednesdayStartTime.HasValue && request.WednesdayEndTime.HasValue)
                totalHours += (decimal)(request.WednesdayEndTime.Value - request.WednesdayStartTime.Value).TotalHours;
            if (request.ThursdayActive && request.ThursdayStartTime.HasValue && request.ThursdayEndTime.HasValue)
                totalHours += (decimal)(request.ThursdayEndTime.Value - request.ThursdayStartTime.Value).TotalHours;
            if (request.FridayActive && request.FridayStartTime.HasValue && request.FridayEndTime.HasValue)
                totalHours += (decimal)(request.FridayEndTime.Value - request.FridayStartTime.Value).TotalHours;
            if (request.SaturdayActive && request.SaturdayStartTime.HasValue && request.SaturdayEndTime.HasValue)
                totalHours += (decimal)(request.SaturdayEndTime.Value - request.SaturdayStartTime.Value).TotalHours;
            if (request.SundayActive && request.SundayStartTime.HasValue && request.SundayEndTime.HasValue)
                totalHours += (decimal)(request.SundayEndTime.Value - request.SundayStartTime.Value).TotalHours;

            var rawSig = $"{policy.CryptoSealPrefix}:SCHEDULE:{request.CompanyId}:{request.DriverId}:{request.Year}-W{request.WeekNumber}:{totalHours:F1}";
            var sig = ComputeSha256(rawSig);

            var existing = await _dbContext.DriverWeeklyShiftSchedules
                .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId &&
                                         s.DriverId == request.DriverId &&
                                         s.Year == request.Year &&
                                         s.WeekNumber == request.WeekNumber &&
                                         !s.IsDeleted, ct);

            if (existing != null)
            {
                existing.ShiftPatternName = request.ShiftPatternName;
                existing.MondayActive = request.MondayActive;
                existing.MondayStartTime = request.MondayStartTime;
                existing.MondayEndTime = request.MondayEndTime;
                existing.TuesdayActive = request.TuesdayActive;
                existing.TuesdayStartTime = request.TuesdayStartTime;
                existing.TuesdayEndTime = request.TuesdayEndTime;
                existing.WednesdayActive = request.WednesdayActive;
                existing.WednesdayStartTime = request.WednesdayStartTime;
                existing.WednesdayEndTime = request.WednesdayEndTime;
                existing.ThursdayActive = request.ThursdayActive;
                existing.ThursdayStartTime = request.ThursdayStartTime;
                existing.ThursdayEndTime = request.ThursdayEndTime;
                existing.FridayActive = request.FridayActive;
                existing.FridayStartTime = request.FridayStartTime;
                existing.FridayEndTime = request.FridayEndTime;
                existing.SaturdayActive = request.SaturdayActive;
                existing.SaturdayStartTime = request.SaturdayStartTime;
                existing.SaturdayEndTime = request.SaturdayEndTime;
                existing.SundayActive = request.SundayActive;
                existing.SundayStartTime = request.SundayStartTime;
                existing.SundayEndTime = request.SundayEndTime;
                existing.TotalScheduledHours = totalHours;
                existing.DigitalSignatureSha256 = sig;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = request.CreatedBy;

                await _dbContext.SaveChangesAsync(ct);
                return Result<DriverWeeklyShiftScheduleDto>.Success(MapToDto(existing));
            }

            var schedule = new DriverWeeklyShiftSchedule
            {
                CompanyId = request.CompanyId,
                DriverId = request.DriverId,
                DriverName = request.DriverName,
                WeekNumber = request.WeekNumber,
                Year = request.Year,
                ShiftPatternName = request.ShiftPatternName,
                MondayActive = request.MondayActive,
                MondayStartTime = request.MondayStartTime,
                MondayEndTime = request.MondayEndTime,
                TuesdayActive = request.TuesdayActive,
                TuesdayStartTime = request.TuesdayStartTime,
                TuesdayEndTime = request.TuesdayEndTime,
                WednesdayActive = request.WednesdayActive,
                WednesdayStartTime = request.WednesdayStartTime,
                WednesdayEndTime = request.WednesdayEndTime,
                ThursdayActive = request.ThursdayActive,
                ThursdayStartTime = request.ThursdayStartTime,
                ThursdayEndTime = request.ThursdayEndTime,
                FridayActive = request.FridayActive,
                FridayStartTime = request.FridayStartTime,
                FridayEndTime = request.FridayEndTime,
                SaturdayActive = request.SaturdayActive,
                SaturdayStartTime = request.SaturdayStartTime,
                SaturdayEndTime = request.SaturdayEndTime,
                SundayActive = request.SundayActive,
                SundayStartTime = request.SundayStartTime,
                SundayEndTime = request.SundayEndTime,
                TotalScheduledHours = totalHours,
                IsApproved = true,
                ApprovedByUserName = request.CreatedBy,
                DigitalSignatureSha256 = sig,
                Status = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            _dbContext.DriverWeeklyShiftSchedules.Add(schedule);
            await _dbContext.SaveChangesAsync(ct);

            return Result<DriverWeeklyShiftScheduleDto>.Success(MapToDto(schedule));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar rol semanal para conductor {DriverId}", request.DriverId);
            return Result<DriverWeeklyShiftScheduleDto>.Failure($"Error al programar rol semanal: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<DriverWeeklyShiftScheduleDto>>> GetWeeklySchedulesAsync(
        int companyId,
        int? year = null,
        int? week = null,
        int? driverId = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.DriverWeeklyShiftSchedules
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && !s.IsDeleted);

            if (year.HasValue && year.Value > 0)
                query = query.Where(s => s.Year == year.Value);

            if (week.HasValue && week.Value > 0)
                query = query.Where(s => s.WeekNumber == week.Value);

            if (driverId.HasValue && driverId.Value > 0)
                query = query.Where(s => s.DriverId == driverId.Value);

            var schedules = await query
                .OrderByDescending(s => s.Year)
                .ThenByDescending(s => s.WeekNumber)
                .ThenBy(s => s.DriverName)
                .ToListAsync(ct);

            var dtos = schedules.Select(MapToDto).ToList();
            return Result<IReadOnlyList<DriverWeeklyShiftScheduleDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar roles semanales de turnos para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<DriverWeeklyShiftScheduleDto>>.Failure($"Error al consultar roles semanales: {ex.Message}");
        }
    }

    #endregion

    #region 6. KPIs Consolidados

    public async Task<Result<DriverAvailabilityKpisDto>> GetAvailabilityKpisAsync(
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var today = DateTime.UtcNow.Date;

            var availabilityList = await _dbContext.DriverDailyAvailabilityRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .ToListAsync(ct);

            var activeCells = await _dbContext.OperationalWorkCells
                .AsNoTracking()
                .CountAsync(c => c.CompanyId == companyId && c.IsActive && !c.IsDeleted, ct);

            var restCycles = await _dbContext.DriverRestCycleNom087s
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .ToListAsync(ct);

            var totalAvailable = availabilityList.Count(r => r.AvailabilityStatus == "DISPONIBLE");
            var inTransit = availabilityList.Count(r => r.AvailabilityStatus == "EN_TRANSITO");
            var inRest = availabilityList.Count(r => r.AvailabilityStatus == "DESCANSO_PROGRAMADO");
            var absences = availabilityList.Count(r => r.AvailabilityStatus == "INCAPACIDAD_MEDICA" ||
                                                      r.AvailabilityStatus == "PERMISO_ESPECIAL" ||
                                                      r.AvailabilityStatus == "FALTA_INJUSTIFICADA");
            var onCallGuards = availabilityList.Count(r => r.IsOnCallGuard && r.AvailabilityStatus == "DISPONIBLE");
            var teamDrivers = availabilityList.Count(r => r.IsTeamDrivingEligible);

            var nom087Violations = restCycles.Count(c => !c.IsNom087Compliant);
            var totalRestCycles = restCycles.Count;
            var complianceRate = totalRestCycles == 0 ? 100m :
                Math.Round((decimal)(totalRestCycles - nom087Violations) / totalRestCycles * 100m, 2);

            var kpis = new DriverAvailabilityKpisDto(
                TotalDriversAvailable: totalAvailable,
                DriversInTransit: inTransit,
                DriversInRest: inRest,
                DriversWithAbsence: absences,
                ActiveWorkCells: activeCells,
                Nom087ViolationsCount: nom087Violations,
                OnCallGuardsAvailable: onCallGuards,
                TeamDriversCount: teamDrivers,
                ComplianceRatePercentage: complianceRate
            );

            return Result<DriverAvailabilityKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de disponibilidad para empresa {CompanyId}", companyId);
            return Result<DriverAvailabilityKpisDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }

    #endregion

    private static DriverWeeklyShiftScheduleDto MapToDto(DriverWeeklyShiftSchedule entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.DriverId,
            entity.DriverName,
            entity.WeekNumber,
            entity.Year,
            entity.ShiftPatternName,
            entity.MondayActive,
            entity.MondayStartTime,
            entity.MondayEndTime,
            entity.TuesdayActive,
            entity.TuesdayStartTime,
            entity.TuesdayEndTime,
            entity.WednesdayActive,
            entity.WednesdayStartTime,
            entity.WednesdayEndTime,
            entity.ThursdayActive,
            entity.ThursdayStartTime,
            entity.ThursdayEndTime,
            entity.FridayActive,
            entity.FridayStartTime,
            entity.FridayEndTime,
            entity.SaturdayActive,
            entity.SaturdayStartTime,
            entity.SaturdayEndTime,
            entity.SundayActive,
            entity.SundayStartTime,
            entity.SundayEndTime,
            entity.TotalScheduledHours,
            entity.IsApproved,
            entity.ApprovedByUserName,
            entity.DigitalSignatureSha256,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );
}
