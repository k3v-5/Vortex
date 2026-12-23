using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Observability;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Messaging.Handlers;

/// <summary>
/// Persists incoming telemetry GPS fixes and raises TelemetryAlertEvents when AlertCode is present.
/// </summary>
public sealed class TelemetryPingReceivedEventHandler : IMessageHandler<TelemetryPingReceivedEvent>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TelemetryPingReceivedEventHandler> _logger;

    public TelemetryPingReceivedEventHandler(
        IServiceProvider serviceProvider,
        ILogger<TelemetryPingReceivedEventHandler> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(TelemetryPingReceivedEvent message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var unit = await db.Units.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(u => u.CompanyId == message.CompanyId && u.EconomicNumber == message.UnitCode && !u.IsDeleted, ct);

            var fix = new VehiclePositionFix
            {
                CompanyId = message.CompanyId,
                UnitId = unit?.Id ?? 0,
                UnitEconomicNumber = message.UnitCode,
                DeviceId = message.UnitCode,
                ProviderName = message.Provider,
                FixTimestampUtc = message.FixTimestampUtc,
                ReceivedTimestampUtc = DateTime.UtcNow,
                Latitude = message.Latitude,
                Longitude = message.Longitude,
                SpeedKmH = message.SpeedKmh,
                IsMoving = message.SpeedKmh > 2.0,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "INTEGRATION_BUS"
            };

            db.VehiclePositionFixes.Add(fix);
            await db.SaveChangesAsync(ct);

            if (!string.IsNullOrWhiteSpace(message.AlertCode))
            {
                db.TelemetryAlertEvents.Add(new TelemetryAlertEvent
                {
                    CompanyId = message.CompanyId,
                    UnitId = unit?.Id ?? 0,
                    UnitEconomicNumber = message.UnitCode,
                    VehiclePositionFixId = fix.Id,
                    AlertType = message.AlertCode,
                    Severity = "ADVERTENCIA",
                    TimestampUtc = message.FixTimestampUtc,
                    Latitude = message.Latitude,
                    Longitude = message.Longitude,
                    SpeedKmH = message.SpeedKmh,
                    Message = $"Alerta {message.AlertCode} desde {message.Provider} (CorrelationId={message.CorrelationId})",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "INTEGRATION_BUS"
                });
                await db.SaveChangesAsync(ct);
            }

            sw.Stop();
            VortexMetrics.RecordMessageHandled("telemetry_ping_event", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("telemetry_ping_event", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to handle TelemetryPingReceivedEvent for unit {UnitCode}.", message.UnitCode);
            throw;
        }
    }
}

/// <summary>
/// Persists synchronized toll crossing transactions idempotently by AuthorizationFolio.
/// </summary>
public sealed class TollCrossingSyncedEventHandler : IMessageHandler<TollCrossingSyncedEvent>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TollCrossingSyncedEventHandler> _logger;

    public TollCrossingSyncedEventHandler(
        IServiceProvider serviceProvider,
        ILogger<TollCrossingSyncedEventHandler> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(TollCrossingSyncedEvent message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            bool exists = await db.TollCrossingTransactions.IgnoreQueryFilters()
                .AnyAsync(t => t.CompanyId == message.CompanyId && t.AuthorizationFolio == message.ExternalCrossingId && !t.IsDeleted, ct);

            if (!exists)
            {
                var tag = await db.VehicleTollTags.IgnoreQueryFilters().AsNoTracking()
                    .FirstOrDefaultAsync(t => t.CompanyId == message.CompanyId && t.TagCardNumber == message.TagNumber && !t.IsDeleted, ct);

                db.TollCrossingTransactions.Add(new TollCrossingTransaction
                {
                    CompanyId = message.CompanyId,
                    TransactionFolio = $"TAG-{message.ExternalCrossingId}",
                    VehicleTollTagId = tag?.Id ?? 0,
                    TagCardNumber = message.TagNumber,
                    UnitId = tag?.UnitId ?? 0,
                    EconomicNumber = tag?.EconomicNumber ?? string.Empty,
                    BoothCode = message.TollBoothCode,
                    BoothName = message.TollBoothCode,
                    CrossingTimestampUtc = message.CrossingTimestampUtc,
                    ExpectedAmount = message.AmountMxn,
                    ChargedAmount = message.AmountMxn,
                    AuthorizationFolio = message.ExternalCrossingId,
                    TagProvider = message.Provider,
                    AuditStatus = "CONCILIADO_CONFORME",
                    AuditRemarks = $"CorrelationId={message.CorrelationId}",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "INTEGRATION_BUS"
                });

                await db.SaveChangesAsync(ct);
            }

            sw.Stop();
            VortexMetrics.RecordMessageHandled("toll_crossing_event", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("toll_crossing_event", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to handle TollCrossingSyncedEvent {CrossingId}.", message.ExternalCrossingId);
            throw;
        }
    }
}

/// <summary>
/// Updates matching BankMovement status or records a ControlTowerAlert audit for SPEI updates.
/// </summary>
public sealed class SpeiDisbursementUpdatedEventHandler : IMessageHandler<SpeiDisbursementUpdatedEvent>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SpeiDisbursementUpdatedEventHandler> _logger;

    public SpeiDisbursementUpdatedEventHandler(
        IServiceProvider serviceProvider,
        ILogger<SpeiDisbursementUpdatedEventHandler> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(SpeiDisbursementUpdatedEvent message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var movement = await db.BankMovements.IgnoreQueryFilters()
                .FirstOrDefaultAsync(m => m.CompanyId == message.CompanyId &&
                    (m.ReferenceNumber == message.ReferenceCode || m.MovementFolio == message.TrackingKey) &&
                    !m.IsDeleted, ct);

            if (movement != null)
            {
                movement.Status = message.Status;
                movement.UpdatedAtUtc = DateTime.UtcNow;
                movement.UpdatedBy = "INTEGRATION_BUS";
            }

            db.ControlTowerAlerts.Add(new ControlTowerAlert
            {
                CompanyId = message.CompanyId,
                AlertCode = $"SPEI_{message.Status}",
                Title = $"Actualización SPEI {message.TrackingKey}",
                Description = $"Referencia {message.ReferenceCode} ({message.Provider}): {message.Status} por ${message.AmountMxn:N2} MXN",
                Category = "TESORERIA_SPEI",
                Severity = message.Status.Contains("ERROR", StringComparison.OrdinalIgnoreCase) ? "CRITICA" : "INFO",
                RelatedEntity = "BankMovement",
                RelatedEntityId = message.TrackingKey,
                TriggeredAtUtc = message.UpdatedAtUtc,
                IsResolved = !message.Status.Contains("ERROR", StringComparison.OrdinalIgnoreCase),
                ActionTaken = $"CorrelationId={message.CorrelationId}",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "INTEGRATION_BUS"
            });

            await db.SaveChangesAsync(ct);

            sw.Stop();
            VortexMetrics.RecordMessageHandled("spei_disbursement_event", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("spei_disbursement_event", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to handle SpeiDisbursementUpdatedEvent {TrackingKey}.", message.TrackingKey);
            throw;
        }
    }
}

/// <summary>
/// Persists or updates ExternalEdiOrderLegacyRecord status on EDI transaction processing events.
/// </summary>
public sealed class EdiTransactionProcessedEventHandler : IMessageHandler<EdiTransactionProcessedEvent>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<EdiTransactionProcessedEventHandler> _logger;

    public EdiTransactionProcessedEventHandler(
        IServiceProvider serviceProvider,
        ILogger<EdiTransactionProcessedEventHandler> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(EdiTransactionProcessedEvent message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var ediRecord = await db.ExternalEdiOrderLegacyRecords.IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.CompanyId == message.CompanyId && e.EdiReference == message.BatchId && !e.IsDeleted, ct);

            if (ediRecord == null)
            {
                db.ExternalEdiOrderLegacyRecords.Add(new ExternalEdiOrderLegacyRecord
                {
                    CompanyId = message.CompanyId,
                    EdiReference = message.BatchId,
                    ClientName = message.TradingPartnerCode,
                    ReceivedAtUtc = message.ProcessedAtUtc,
                    Status = message.Status,
                    MerchandiseSummary = $"{message.TransactionSet} ({message.Direction}) x{message.ItemCount}",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "INTEGRATION_BUS"
                });
            }
            else
            {
                ediRecord.Status = message.Status;
                ediRecord.UpdatedAtUtc = DateTime.UtcNow;
                ediRecord.UpdatedBy = "INTEGRATION_BUS";
            }

            await db.SaveChangesAsync(ct);

            sw.Stop();
            VortexMetrics.RecordMessageHandled("edi_transaction_event", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("edi_transaction_event", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to handle EdiTransactionProcessedEvent {BatchId}.", message.BatchId);
            throw;
        }
    }
}
