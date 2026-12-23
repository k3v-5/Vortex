using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Common.Messaging;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Messaging;

public sealed record QueuedMessage(object Message, Type MessageType, DateTime? ScheduledAtUtc = null, long? OutboxId = null);

/// <summary>
/// High-throughput in-memory message bus powered by System.Threading.Channels.
/// Supports zero-infrastructure local execution, tests, and transactional outbox recording.
/// </summary>
public class InMemoryMessageBus : IMessageBus
{
    private readonly Channel<QueuedMessage> _channel;
    private readonly ILogger<InMemoryMessageBus> _logger;
    private readonly IServiceProvider _serviceProvider;

    public InMemoryMessageBus(
        Channel<QueuedMessage> channel,
        IServiceProvider serviceProvider,
        ILogger<InMemoryMessageBus> logger)
    {
        _channel = channel ?? throw new ArgumentNullException(nameof(channel));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        if (message == null) throw new ArgumentNullException(nameof(message));

        long? outboxId = await RecordOutboxAsync(message, "publish", ct);
        await _channel.Writer.WriteAsync(new QueuedMessage(message, typeof(T), null, outboxId), ct);
        _logger.LogDebug("Published message of type {MessageType} to in-memory bus.", typeof(T).Name);
    }

    public async Task SendAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        if (message == null) throw new ArgumentNullException(nameof(message));

        long? outboxId = await RecordOutboxAsync(message, "send", ct);
        await _channel.Writer.WriteAsync(new QueuedMessage(message, typeof(T), null, outboxId), ct);
        _logger.LogDebug("Sent command of type {MessageType} to in-memory bus.", typeof(T).Name);
    }

    public async Task ScheduleAsync<T>(T message, TimeSpan delay, CancellationToken ct = default) where T : class
    {
        if (message == null) throw new ArgumentNullException(nameof(message));

        var effectiveDelay = delay > TimeSpan.Zero ? delay : TimeSpan.Zero;
        var scheduledUtc = DateTime.UtcNow.Add(effectiveDelay);
        long? outboxId = await RecordOutboxAsync(message, "schedule", ct, scheduledUtc);

        // Detach background delay from caller/HTTP CancellationToken so request completion does not cancel scheduled work.
        _ = Task.Run(async () =>
        {
            try
            {
                if (effectiveDelay > TimeSpan.Zero)
                {
                    await Task.Delay(effectiveDelay, CancellationToken.None);
                }
                await _channel.Writer.WriteAsync(new QueuedMessage(message, typeof(T), scheduledUtc, outboxId), CancellationToken.None);
            }
            catch (OperationCanceledException)
            {
                _logger.LogDebug("Scheduled message {MessageType} canceled.", typeof(T).Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deliver scheduled message {MessageType}.", typeof(T).Name);
            }
        }, CancellationToken.None);
    }

    private async Task<long?> RecordOutboxAsync<T>(T message, string operation, CancellationToken ct, DateTime? scheduledUtc = null)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetService<VortexDbContext>();
            if (db != null)
            {
                string payloadJson = JsonSerializer.Serialize(message, typeof(T));
                var outbox = new OutboxMessage(typeof(T).FullName ?? typeof(T).Name, payloadJson, operation, scheduledUtc);
                db.OutboxMessages.Add(outbox);
                await db.SaveChangesAsync(ct);
                return outbox.Id > 0 ? outbox.Id : null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not record outbox entry for {MessageType}. Proceeding with in-memory channel dispatch.", typeof(T).Name);
        }

        return null;
    }
}

/// <summary>
/// Background processor consuming in-memory channel messages and executing registered handlers.
/// </summary>
public class ChannelMessageProcessorService : BackgroundService
{
    private readonly Channel<QueuedMessage> _channel;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ChannelMessageProcessorService> _logger;

    public ChannelMessageProcessorService(
        Channel<QueuedMessage> channel,
        IServiceProvider serviceProvider,
        ILogger<ChannelMessageProcessorService> logger)
    {
        _channel = channel;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Vortex Channel Message Processor Service started.");

        try
        {
            await foreach (var queued in _channel.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var handlerType = typeof(IMessageHandler<>).MakeGenericType(queued.MessageType);
                    var handler = scope.ServiceProvider.GetService(handlerType);

                    if (handler != null)
                    {
                        var method = handlerType.GetMethod("HandleAsync");
                        if (method != null)
                        {
                            var task = (Task)method.Invoke(handler, new[] { queued.Message, stoppingToken })!;
                            await task;
                        }
                    }
                    else
                    {
                        _logger.LogDebug("No handler registered for message type {MessageType}.", queued.MessageType.Name);
                    }

                    if (queued.OutboxId.HasValue)
                    {
                        await UpdateOutboxStateAsync(scope.ServiceProvider, queued.OutboxId.Value, true, null, stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message of type {MessageType}.", queued.MessageType.Name);
                    if (queued.OutboxId.HasValue)
                    {
                        using var errScope = _serviceProvider.CreateScope();
                        await UpdateOutboxStateAsync(errScope.ServiceProvider, queued.OutboxId.Value, false, ex.Message, stoppingToken);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Graceful shutdown
        }
    }

    private async Task UpdateOutboxStateAsync(
        IServiceProvider provider,
        long outboxId,
        bool dispatched,
        string? error,
        CancellationToken ct)
    {
        try
        {
            var db = provider.GetService<VortexDbContext>();
            if (db == null) return;

            var entry = await db.OutboxMessages.IgnoreQueryFilters()
                .FirstOrDefaultAsync(m => m.Id == outboxId, ct);
            if (entry == null) return;

            if (dispatched)
            {
                entry.Status = "Dispatched";
                entry.DispatchedAtUtc = DateTime.UtcNow;
                entry.LastError = null;
            }
            else
            {
                entry.RetryCount++;
                entry.LastError = error != null && error.Length > 500 ? error[..500] : error;
                entry.Status = entry.RetryCount >= OutboxProcessorBackgroundService.MaxRetries ? "DeadLetter" : "Pending";
                if (entry.Status == "Pending")
                {
                    entry.ScheduledAtUtc = DateTime.UtcNow.AddSeconds(Math.Pow(2, entry.RetryCount) * 15);
                }
            }
            entry.UpdatedAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not update OutboxMessage {OutboxId} status.", outboxId);
        }
    }
}
