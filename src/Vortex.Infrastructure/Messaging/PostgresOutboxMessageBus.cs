using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Messaging;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Messaging;

/// <summary>
/// Durable PostgreSQL transactional outbox implementation of IMessageBus.
/// Persists messages into "Messaging"."OutboxMessages" and wakes OutboxProcessorBackgroundService
/// for immediate dispatch without RabbitMQ or external brokers.
/// </summary>
public sealed class PostgresOutboxMessageBus : IMessageBus
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly OutboxProcessorBackgroundService _outboxProcessor;
    private readonly ILogger<PostgresOutboxMessageBus> _logger;

    public PostgresOutboxMessageBus(
        IServiceScopeFactory scopeFactory,
        OutboxProcessorBackgroundService outboxProcessor,
        ILogger<PostgresOutboxMessageBus> logger)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _outboxProcessor = outboxProcessor ?? throw new ArgumentNullException(nameof(outboxProcessor));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(message);
        return EnqueueAsync(message, "publish", null, ct);
    }

    public Task SendAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(message);
        return EnqueueAsync(message, "send", null, ct);
    }

    public Task ScheduleAsync<T>(T message, TimeSpan delay, CancellationToken ct = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(message);
        DateTime? scheduledUtc = delay > TimeSpan.Zero ? DateTime.UtcNow.Add(delay) : null;
        return EnqueueAsync(message, "schedule", scheduledUtc, ct);
    }

    private async Task EnqueueAsync<T>(T message, string operation, DateTime? scheduledUtc, CancellationToken ct) where T : class
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

        string messageType = typeof(T).FullName ?? typeof(T).Name;
        string payloadJson = JsonSerializer.Serialize(message, typeof(T));
        var entry = new OutboxMessage(messageType, payloadJson, operation, scheduledUtc);

        db.OutboxMessages.Add(entry);
        await db.SaveChangesAsync(ct);

        if (scheduledUtc == null || scheduledUtc <= DateTime.UtcNow)
        {
            _outboxProcessor.NotifyNewMessage();
        }

        _logger.LogDebug("Enqueued durable OutboxMessage {OutboxId} ({MessageType}, op={Operation}).",
            entry.Id, typeof(T).Name, operation);
    }
}
