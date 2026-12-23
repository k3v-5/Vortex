using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Common.Messaging.Contracts;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Messaging;

/// <summary>
/// Worker durable que procesa mensajes pendientes o con reintento programado en "Messaging"."OutboxMessages".
/// Garantiza entrega al menos una vez entre reinicios del servicio y envío a DeadLetter al agotar reintentos.
/// </summary>
public sealed class OutboxProcessorBackgroundService : BackgroundService
{
    public const int PollingIntervalSeconds = 10;
    public const int BatchSize = 50;
    public const int MaxRetries = 5;

    internal static readonly IReadOnlyDictionary<string, Type> AllowedContractTypes =
        new Dictionary<string, Type>(StringComparer.Ordinal)
        {
            [typeof(RecordSecurityAuditLogCommand).FullName!] = typeof(RecordSecurityAuditLogCommand),
            [typeof(SendTransactionalEmailCommand).FullName!] = typeof(SendTransactionalEmailCommand),
            [typeof(GenerateReportCommand).FullName!] = typeof(GenerateReportCommand),
            [typeof(DispatchNotificationCommand).FullName!] = typeof(DispatchNotificationCommand),
            [typeof(ProcessUploadedFileCommand).FullName!] = typeof(ProcessUploadedFileCommand),
            [typeof(IngestFrontendTelemetryCommand).FullName!] = typeof(IngestFrontendTelemetryCommand),
            [typeof(RecordErrorIncidentCommand).FullName!] = typeof(RecordErrorIncidentCommand),
            [typeof(TelemetryPingReceivedEvent).FullName!] = typeof(TelemetryPingReceivedEvent),
            [typeof(TollCrossingSyncedEvent).FullName!] = typeof(TollCrossingSyncedEvent),
            [typeof(SpeiDisbursementUpdatedEvent).FullName!] = typeof(SpeiDisbursementUpdatedEvent),
            [typeof(EdiTransactionProcessedEvent).FullName!] = typeof(EdiTransactionProcessedEvent),
        };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<OutboxProcessorBackgroundService> _logger;
    private readonly SemaphoreSlim _wakeSignal = new(0, 1);
    private readonly object _signalLock = new();

    public OutboxProcessorBackgroundService(
        IServiceScopeFactory scopeFactory,
        IHostEnvironment environment,
        ILogger<OutboxProcessorBackgroundService> logger)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _environment = environment ?? throw new ArgumentNullException(nameof(environment));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void NotifyNewMessage()
    {
        lock (_signalLock)
        {
            if (_wakeSignal.CurrentCount == 0)
            {
                _wakeSignal.Release();
            }
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_environment.IsEnvironment("Testing"))
        {
            return;
        }

        _logger.LogInformation("OutboxProcessorBackgroundService iniciado (intervalo {Seconds}s, lote {BatchSize}).",
            PollingIntervalSeconds, BatchSize);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                int totalProcessed = 0;
                int batchProcessed;
                do
                {
                    batchProcessed = await ProcessPendingBatchAsync(stoppingToken);
                    totalProcessed += batchProcessed;
                }
                while (batchProcessed == BatchSize && !stoppingToken.IsCancellationRequested);

                if (totalProcessed > 0)
                {
                    _logger.LogInformation("OutboxProcessorBackgroundService procesó {Count} mensajes pendientes.", totalProcessed);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en ciclo de sondeo de OutboxProcessorBackgroundService.");
            }

            try
            {
                await _wakeSignal.WaitAsync(TimeSpan.FromSeconds(PollingIntervalSeconds), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    public override void Dispose()
    {
        _wakeSignal.Dispose();
        base.Dispose();
    }

    public async Task<int> ProcessPendingBatchAsync(CancellationToken ct = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetService<VortexDbContext>();
        if (db == null)
            return 0;

        DateTime nowUtc = DateTime.UtcNow;
        var pending = await db.OutboxMessages
            .IgnoreQueryFilters()
            .Where(m => !m.IsDeleted && m.Status == "Pending" && (m.ScheduledAtUtc == null || m.ScheduledAtUtc <= nowUtc))
            .OrderBy(m => m.CreatedAtUtc)
            .Take(BatchSize)
            .ToListAsync(ct);

        if (pending.Count == 0)
            return 0;

        int processedCount = 0;
        foreach (var entry in pending)
        {
            await DispatchOutboxEntryAsync(scope.ServiceProvider, entry, nowUtc, ct);
            processedCount++;
        }

        await db.SaveChangesAsync(ct);
        return processedCount;
    }

    private async Task DispatchOutboxEntryAsync(
        IServiceProvider scopedProvider,
        OutboxMessage entry,
        DateTime nowUtc,
        CancellationToken ct)
    {
        if (!AllowedContractTypes.TryGetValue(entry.MessageType, out var messageType))
        {
            entry.Status = "DeadLetter";
            entry.LastError = "Tipo de mensaje no autorizado en el registro de contratos.";
            entry.UpdatedAtUtc = nowUtc;
            entry.UpdatedBy = nameof(OutboxProcessorBackgroundService);
            return;
        }

        try
        {
            object? payload = JsonSerializer.Deserialize(entry.PayloadJson, messageType);
            if (payload == null)
            {
                entry.Status = "DeadLetter";
                entry.LastError = "El PayloadJson se deserializó como null.";
                entry.UpdatedAtUtc = nowUtc;
                entry.UpdatedBy = nameof(OutboxProcessorBackgroundService);
                return;
            }

            var handlerType = typeof(IMessageHandler<>).MakeGenericType(messageType);
            var handlers = scopedProvider.GetServices(handlerType).Where(h => h != null).ToList();
            if (handlers.Count == 0)
            {
                MarkRetryOrDeadLetter(entry, $"No hay IMessageHandler registrado para {messageType.Name}.", nowUtc);
                return;
            }

            var method = handlerType.GetMethod("HandleAsync");
            if (method == null)
            {
                MarkRetryOrDeadLetter(entry, $"El handler de {messageType.Name} no expone HandleAsync.", nowUtc);
                return;
            }

            foreach (var handler in handlers)
            {
                await (Task)method.Invoke(handler, new[] { payload, ct })!;
            }
            entry.Status = "Dispatched";
            entry.DispatchedAtUtc = DateTime.UtcNow;
            entry.LastError = null;
            entry.UpdatedAtUtc = DateTime.UtcNow;
            entry.UpdatedBy = nameof(OutboxProcessorBackgroundService);
        }
        catch (Exception ex)
        {
            string message = ex.InnerException?.Message ?? ex.Message;
            MarkRetryOrDeadLetter(entry, message, nowUtc);
            _logger.LogWarning(ex, "Fallo al despachar OutboxMessage {OutboxId} (intento {RetryCount}/{MaxRetries}).",
                entry.Id, entry.RetryCount, MaxRetries);
        }
    }

    private static void MarkRetryOrDeadLetter(OutboxMessage entry, string error, DateTime nowUtc)
    {
        entry.RetryCount++;
        entry.LastError = error.Length > 500 ? error[..500] : error;
        entry.UpdatedAtUtc = nowUtc;
        entry.UpdatedBy = nameof(OutboxProcessorBackgroundService);

        if (entry.RetryCount >= MaxRetries)
        {
            entry.Status = "DeadLetter";
        }
        else
        {
            entry.Status = "Pending";
            entry.ScheduledAtUtc = nowUtc.AddSeconds(Math.Pow(2, entry.RetryCount) * 15);
        }
    }
}
