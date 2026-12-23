using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services
{
    public partial class NormativeComplianceService : INormativeComplianceService
    {
        public async Task<Result<DriverElectronicLogRecordDto>> CreateDriverDutyStatusAsync(
            RegisterDriverDutyStatusRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                int companyId = _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;
                var policy = _policyProvider.GetPolicy<INormativeCompliancePolicy>(companyId);

                var (violation, isAlert, desc) = policy.EvaluateDriverDutyHours(
                    request.DutyStatus,
                    request.ContinuousDrivingMinutes,
                    request.Accumulated24hDrivingMinutes,
                    request.RestPeriodMinutes);

                int count = await _dbContext.DriverElectronicLogRecords
                    .IgnoreQueryFilters()
                    .CountAsync(cancellationToken);

                string folio = $"ELD-NOM087-{DateTime.UtcNow:yyyyMMdd}-{count + 1:D4}";

                var log = new DriverElectronicLogRecord
                {
                    CompanyId = companyId,
                    LogFolio = folio,
                    OperatorId = request.OperatorId,
                    OperatorName = request.OperatorName,
                    UnitId = request.UnitId,
                    EconomicNumber = request.EconomicNumber,
                    TripAssignmentFolio = request.TripAssignmentFolio ?? string.Empty,
                    DutyStatus = request.DutyStatus.ToUpperInvariant(),
                    StartTimeUtc = request.StartTimeUtc,
                    EndTimeUtc = request.StartTimeUtc.AddMinutes(request.DurationMinutes),
                    DurationMinutes = request.DurationMinutes,
                    ContinuousDrivingMinutes = request.ContinuousDrivingMinutes,
                    Accumulated24hDrivingMinutes = request.Accumulated24hDrivingMinutes,
                    RestPeriodMinutes = request.RestPeriodMinutes,
                    WeeklyAccumulatedHours = request.WeeklyAccumulatedHours,
                    LocationName = request.LocationName ?? "Carretera Federal",
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    ViolationType = violation,
                    IsAlertActive = isAlert,
                    SupervisorAcknowledgmentNotes = string.IsNullOrWhiteSpace(request.SupervisorAcknowledgmentNotes) ? desc : request.SupervisorAcknowledgmentNotes,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "ELD_TELEMETRY"
                };

                await _dbContext.DriverElectronicLogRecords.AddAsync(log, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return Result<DriverElectronicLogRecordDto>.Success(MapToLogDto(log));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar evento de bitácora electrónica Horas de Servicio.");
                return Result<DriverElectronicLogRecordDto>.Failure($"Error al registrar evento ELD: {ex.Message}");
            }
        }

        public async Task<Result<DriverElectronicLogRecordDto>> GetCurrentOperatorDutyStatusAsync(
            int operatorId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var latest = await _dbContext.DriverElectronicLogRecords
                    .AsNoTracking()
                    .Where(l => l.OperatorId == operatorId)
                    .OrderByDescending(l => l.StartTimeUtc)
                    .FirstOrDefaultAsync(cancellationToken);

                if (latest == null)
                {
                    return Result<DriverElectronicLogRecordDto>.Failure($"No hay registros de bitácora para el operador {operatorId}.");
                }

                return Result<DriverElectronicLogRecordDto>.Success(MapToLogDto(latest));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar estatus actual del operador {OperatorId}.", operatorId);
                return Result<DriverElectronicLogRecordDto>.Failure($"Error al consultar estatus ELD: {ex.Message}");
            }
        }

        public async Task<Result<IReadOnlyList<DriverElectronicLogRecordDto>>> GetDriverElectronicLogsAsync(
            int? operatorId = null,
            bool? onlyAlerts = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _dbContext.DriverElectronicLogRecords.AsNoTracking().AsQueryable();

                if (operatorId.HasValue)
                {
                    query = query.Where(l => l.OperatorId == operatorId.Value);
                }

                if (onlyAlerts.HasValue)
                {
                    query = query.Where(l => l.IsAlertActive == onlyAlerts.Value);
                }

                var list = await query
                    .OrderByDescending(l => l.StartTimeUtc)
                    .Take(500)
                    .Select(l => MapToLogDto(l))
                    .ToListAsync(cancellationToken);

                return Result<IReadOnlyList<DriverElectronicLogRecordDto>>.Success(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar bitácoras electrónicas Horas de Servicio.");
                return Result<IReadOnlyList<DriverElectronicLogRecordDto>>.Failure($"Error al consultar bitácoras ELD: {ex.Message}");
            }
        }

        public async Task<Result<DriverElectronicLogRecordDto>> AcknowledgeDriverLogAlertAsync(
            int logId,
            AcknowledgeDriverLogAlertRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var log = await _dbContext.DriverElectronicLogRecords
                    .FirstOrDefaultAsync(l => l.Id == logId, cancellationToken);

                if (log == null)
                {
                    return Result<DriverElectronicLogRecordDto>.Failure($"Registro de bitácora con ID {logId} no encontrado.");
                }

                log.IsAlertActive = false;
                log.AcknowledgedBy = request.AcknowledgedBy;
                log.SupervisorAcknowledgmentNotes = $"{log.SupervisorAcknowledgmentNotes} | ATENCIÓN: {request.Notes}";
                log.UpdatedAtUtc = DateTime.UtcNow;
                log.UpdatedBy = request.AcknowledgedBy;

                await _dbContext.SaveChangesAsync(cancellationToken);

                return Result<DriverElectronicLogRecordDto>.Success(MapToLogDto(log));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al atender alerta de bitácora electrónica {LogId}.", logId);
                return Result<DriverElectronicLogRecordDto>.Failure($"Error al atender alerta ELD: {ex.Message}");
            }
        }

        private static DriverElectronicLogRecordDto MapToLogDto(DriverElectronicLogRecord l) =>
            new(
                l.Id,
                l.LogFolio,
                l.OperatorId,
                l.OperatorName,
                l.UnitId,
                l.EconomicNumber,
                l.TripAssignmentFolio,
                l.DutyStatus,
                l.StartTimeUtc,
                l.EndTimeUtc,
                l.DurationMinutes,
                l.ContinuousDrivingMinutes,
                l.Accumulated24hDrivingMinutes,
                l.RestPeriodMinutes,
                l.WeeklyAccumulatedHours,
                l.LocationName,
                l.Latitude,
                l.Longitude,
                l.ViolationType,
                l.IsAlertActive,
                l.SupervisorAcknowledgmentNotes,
                l.AcknowledgedBy,
                l.CreatedAtUtc
            );
    }
}
