using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.TrafficControlAndTripTracking.DTOs;
using Vortex.Application.Features.TrafficControlAndTripTracking.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TrafficControlAndTripTrackingService : ITrafficControlAndTripTrackingService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<TrafficControlAndTripTrackingService> _logger;

    public TrafficControlAndTripTrackingService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<TrafficControlAndTripTrackingService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<TrafficControlKpiDto>> GetKpiMetricsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var monitoringItems = await _dbContext.MasterTrafficMonitoringItems
                .Where(m => m.CompanyId == companyId && !m.IsDeleted)
                .ToListAsync(cancellationToken);

            int activeTrips = monitoringItems.Count(m => m.CurrentStatus != "ENTREGADO");
            int delayedTrips = monitoringItems.Count(m => m.IsLate || m.DelayMinutes > 0);
            int totalMonitored = monitoringItems.Select(m => m.UnitCode).Distinct().Count();

            decimal onTimeRate = monitoringItems.Count > 0
                ? Math.Round(((decimal)(monitoringItems.Count - delayedTrips) / monitoringItems.Count) * 100m, 2)
                : 100.00m;

            int activeAlerts = await _dbContext.TripOperationalAlerts
                .Where(a => a.CompanyId == companyId && !a.IsDeleted && !a.IsResolved && a.AlertSeverity == "CRITICA")
                .CountAsync(cancellationToken);

            int scheduledReShipments = await _dbContext.TripReShipmentConfigurations
                .Where(r => r.CompanyId == companyId && !r.IsDeleted && (r.Status == "PROGRAMADO" || r.Status == "EN_PROCESO"))
                .CountAsync(cancellationToken);

            int pendingPods = await _dbContext.TripProofOfDeliveryDocuments
                .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.ValidationStatus == "PENDIENTE_AUDITORIA")
                .CountAsync(cancellationToken);

            int equipmentPlacements = await _dbContext.FleetEquipmentPlacements
                .Where(e => e.CompanyId == companyId && !e.IsDeleted && (e.Status == "PROGRAMADO" || e.Status == "COLOCADO"))
                .CountAsync(cancellationToken);

            var kpi = new TrafficControlKpiDto(
                ActiveTripsInTransit: activeTrips,
                DelayedTripsCount: delayedTrips,
                ActiveCriticalAlerts: activeAlerts,
                ScheduledReShipments: scheduledReShipments,
                PendingPodAudits: pendingPods,
                OnTimeArrivalRatePercent: onTimeRate,
                FleetEquipmentPlacementsActive: equipmentPlacements,
                TotalMonitoredUnits: totalMonitored
            );

            return Result<TrafficControlKpiDto>.Success(kpi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de Torre de Control de Tráfico para empresa {CompanyId}", companyId);
            return Result<TrafficControlKpiDto>.Failure($"Error al obtener métricas de tráfico: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<TripTrackingLogEntryDto>>> GetTripTrackingLogsAsync(TripTrackingFilterDto filter, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.TripTrackingLogEntries
                .Where(l => l.CompanyId == filter.CompanyId && !l.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filter.TripFolio))
            {
                query = query.Where(l => l.TripFolio.Contains(filter.TripFolio.Trim()));
            }

            if (!string.IsNullOrWhiteSpace(filter.UnitCode))
            {
                query = query.Where(l => l.UnitCode == filter.UnitCode.Trim());
            }

            if (!string.IsNullOrWhiteSpace(filter.EventType))
            {
                query = query.Where(l => l.EventType == filter.EventType.Trim());
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(l => l.EventTimestampUtc >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(l => l.EventTimestampUtc <= filter.ToDate.Value);
            }

            var logs = await query
                .OrderByDescending(l => l.EventTimestampUtc)
                .Select(l => new TripTrackingLogEntryDto(
                    l.Id,
                    l.CompanyId,
                    l.TripFolio,
                    l.AssignmentOrderId,
                    l.UnitCode,
                    l.OperatorName,
                    l.CheckpointName,
                    l.EventType,
                    l.EventTimestampUtc,
                    l.Latitude,
                    l.Longitude,
                    l.OdometerKm,
                    l.SpeedKmh,
                    l.FuelLevelPercent,
                    l.Comments,
                    l.SeverityLevel,
                    l.ReportedBySource,
                    l.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TripTrackingLogEntryDto>>.Success(logs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar bitácora de seguimiento de viajes para empresa {CompanyId}", filter.CompanyId);
            return Result<IReadOnlyList<TripTrackingLogEntryDto>>.Failure($"Error al consultar bitácora de seguimiento: {ex.Message}");
        }
    }

    public async Task<Result<TripTrackingLogEntryDto>> CreateTripTrackingLogAsync(RecordTripTrackingLogRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entry = new TripTrackingLogEntry
            {
                CompanyId = request.CompanyId,
                TripFolio = request.TripFolio.Trim(),
                AssignmentOrderId = request.AssignmentOrderId,
                UnitCode = request.UnitCode.Trim(),
                OperatorName = request.OperatorName?.Trim() ?? string.Empty,
                CheckpointName = request.CheckpointName?.Trim() ?? string.Empty,
                EventType = request.EventType.Trim().ToUpperInvariant(),
                EventTimestampUtc = DateTime.UtcNow,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                OdometerKm = request.OdometerKm,
                SpeedKmh = request.SpeedKmh,
                FuelLevelPercent = request.FuelLevelPercent,
                Comments = request.Comments?.Trim() ?? string.Empty,
                SeverityLevel = string.IsNullOrWhiteSpace(request.SeverityLevel) ? "NORMAL" : request.SeverityLevel.Trim().ToUpperInvariant(),
                ReportedBySource = string.IsNullOrWhiteSpace(request.ReportedBySource) ? "MONITOR_TRAFICO" : request.ReportedBySource.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "MonitorTrafico"
            };

            await _dbContext.TripTrackingLogEntries.AddAsync(entry, cancellationToken);

            var monitorItem = await _dbContext.MasterTrafficMonitoringItems
                .FirstOrDefaultAsync(m => m.CompanyId == request.CompanyId && m.TripFolio == request.TripFolio.Trim() && !m.IsDeleted, cancellationToken);

            if (monitorItem != null)
            {
                monitorItem.LastReportUtc = DateTime.UtcNow;
                if (!string.IsNullOrWhiteSpace(request.CheckpointName))
                {
                    monitorItem.LastReportLocation = request.CheckpointName.Trim();
                }

                if (request.EventType.Equals("LLEGADA_DESTINO", StringComparison.OrdinalIgnoreCase) ||
                    request.EventType.Equals("ENTREGA_CONCLUIDA", StringComparison.OrdinalIgnoreCase))
                {
                    monitorItem.CurrentStatus = "ENTREGADO";
                    monitorItem.ActualArrivalTimeUtc = DateTime.UtcNow;
                    monitorItem.ProgressPercent = 100m;
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TripTrackingLogEntryDto(
                entry.Id,
                entry.CompanyId,
                entry.TripFolio,
                entry.AssignmentOrderId,
                entry.UnitCode,
                entry.OperatorName,
                entry.CheckpointName,
                entry.EventType,
                entry.EventTimestampUtc,
                entry.Latitude,
                entry.Longitude,
                entry.OdometerKm,
                entry.SpeedKmh,
                entry.FuelLevelPercent,
                entry.Comments,
                entry.SeverityLevel,
                entry.ReportedBySource,
                entry.CreatedAtUtc
            );

            return Result<TripTrackingLogEntryDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar evento de bitácora de seguimiento para viaje {TripFolio}", request.TripFolio);
            return Result<TripTrackingLogEntryDto>.Failure($"Error al registrar evento en bitácora: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<MasterTrafficMonitoringItemDto>>> GetMasterTrafficMonitoringAsync(TrafficControlTowerFilterDto filter, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.MasterTrafficMonitoringItems
                .Where(m => m.CompanyId == filter.CompanyId && !m.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(m => m.CurrentStatus == filter.Status.Trim());
            }

            if (!string.IsNullOrWhiteSpace(filter.CustomerName))
            {
                query = query.Where(m => m.CustomerName.Contains(filter.CustomerName.Trim()));
            }

            if (filter.OnlyLate == true)
            {
                query = query.Where(m => m.IsLate || m.DelayMinutes > 0);
            }

            if (filter.OnlyAlerts == true)
            {
                query = query.Where(m => m.IsPanicTriggered || m.CurrentStatus == "ALERTA_ACTIVA");
            }

            var items = await query
                .OrderByDescending(m => m.DepartureTimeUtc)
                .Select(m => new MasterTrafficMonitoringItemDto(
                    m.Id,
                    m.CompanyId,
                    m.TripFolio,
                    m.AssignmentOrderId,
                    m.CustomerName,
                    m.OriginCity,
                    m.DestinationCity,
                    m.UnitCode,
                    m.TrailerCode,
                    m.OperatorName,
                    m.OperatorPhone,
                    m.CurrentStatus,
                    m.DepartureTimeUtc,
                    m.EtaUtc,
                    m.ActualArrivalTimeUtc,
                    m.DelayMinutes,
                    m.LastReportUtc,
                    m.LastReportLocation,
                    m.ProgressPercent,
                    m.IsLoaded,
                    m.IsLate,
                    m.IsPanicTriggered
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<MasterTrafficMonitoringItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar ítems de torre de control de tráfico para empresa {CompanyId}", filter.CompanyId);
            return Result<IReadOnlyList<MasterTrafficMonitoringItemDto>>.Failure($"Error al consultar torre de control: {ex.Message}");
        }
    }

    public async Task<Result<MasterTrafficMonitoringItemDto>> UpdateTrafficMonitoringStatusAsync(UpdateTrafficMonitoringStatusRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _dbContext.MasterTrafficMonitoringItems
                .FirstOrDefaultAsync(m => m.Id == request.Id && m.CompanyId == request.CompanyId && !m.IsDeleted, cancellationToken);

            if (item == null)
            {
                return Result<MasterTrafficMonitoringItemDto>.Failure($"No se encontró el registro de monitoreo de tráfico con ID {request.Id}.");
            }

            var policy = _tenantPolicyProvider.GetPolicy<ITrafficControlAndTripTrackingPolicy>(request.CompanyId);
            var alertValidation = policy.ValidateTripTrackingAlert(request.CurrentStatus, request.DelayMinutes, request.CompanyId);

            item.CurrentStatus = request.CurrentStatus.Trim().ToUpperInvariant();
            item.DelayMinutes = request.DelayMinutes;
            item.IsLate = request.DelayMinutes > policy.GetCheckpointArrivalToleranceMinutes(request.CompanyId);
            item.ProgressPercent = request.ProgressPercent;
            item.IsPanicTriggered = request.IsPanicTriggered;
            item.LastReportUtc = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(request.LastReportLocation))
            {
                item.LastReportLocation = request.LastReportLocation.Trim();
            }

            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = "OperadorTrafico";

            if (request.IsPanicTriggered)
            {
                var alert = new TripOperationalAlert
                {
                    CompanyId = request.CompanyId,
                    AlertCode = $"ALT-PANIC-{DateTime.UtcNow:yyyyMMddHHmmss}",
                    TripFolio = item.TripFolio,
                    UnitCode = item.UnitCode,
                    AlertCategory = "BOTON_PANICO",
                    AlertSeverity = "CRITICA",
                    Description = $"Pánico detonado en unidad {item.UnitCode} en viaje {item.TripFolio} en ubicación: {item.LastReportLocation}",
                    Location = item.LastReportLocation,
                    TriggeredAtUtc = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "AutoTelemetry"
                };
                await _dbContext.TripOperationalAlerts.AddAsync(alert, cancellationToken);
            }
            else if (item.IsLate && item.DelayMinutes > policy.GetCheckpointArrivalToleranceMinutes(request.CompanyId) * 2)
            {
                var alert = new TripOperationalAlert
                {
                    CompanyId = request.CompanyId,
                    AlertCode = $"ALT-DELAY-{DateTime.UtcNow:yyyyMMddHHmmss}",
                    TripFolio = item.TripFolio,
                    UnitCode = item.UnitCode,
                    AlertCategory = "RETRASO_VENTANA_CITA",
                    AlertSeverity = "ALTA",
                    Description = alertValidation.Reason,
                    Location = item.LastReportLocation,
                    TriggeredAtUtc = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "AutoTelemetry"
                };
                await _dbContext.TripOperationalAlerts.AddAsync(alert, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new MasterTrafficMonitoringItemDto(
                item.Id,
                item.CompanyId,
                item.TripFolio,
                item.AssignmentOrderId,
                item.CustomerName,
                item.OriginCity,
                item.DestinationCity,
                item.UnitCode,
                item.TrailerCode,
                item.OperatorName,
                item.OperatorPhone,
                item.CurrentStatus,
                item.DepartureTimeUtc,
                item.EtaUtc,
                item.ActualArrivalTimeUtc,
                item.DelayMinutes,
                item.LastReportUtc,
                item.LastReportLocation,
                item.ProgressPercent,
                item.IsLoaded,
                item.IsLate,
                item.IsPanicTriggered
            );

            return Result<MasterTrafficMonitoringItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estatus de monitoreo para ítem {ItemId}", request.Id);
            return Result<MasterTrafficMonitoringItemDto>.Failure($"Error al actualizar estatus: {ex.Message}");
        }
    }
}
