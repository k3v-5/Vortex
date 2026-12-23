using System;
using System.Threading;
using System.Threading.Tasks;

namespace Vortex.Application.Common.Messaging;

/// <summary>
/// Asynchronous message bus abstraction supporting publish/subscribe,
/// point-to-point command sending, and scheduled delivery.
/// Backed by Wolverine + RabbitMQ with PostgreSQL transactional outbox.
/// </summary>
public interface IMessageBus
{
    /// <summary>
    /// Publishes an event to all interested subscribers.
    /// </summary>
    Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class;

    /// <summary>
    /// Sends a command to a single designated consumer.
    /// </summary>
    Task SendAsync<T>(T message, CancellationToken ct = default) where T : class;

    /// <summary>
    /// Schedules a message for delayed delivery.
    /// </summary>
    Task ScheduleAsync<T>(T message, TimeSpan delay, CancellationToken ct = default) where T : class;
}
