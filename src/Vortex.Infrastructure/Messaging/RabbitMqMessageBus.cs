using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using Vortex.Application.Common.Messaging;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Messaging;

/// <summary>
/// Production RabbitMQ message bus using RabbitMQ.Client 6.8.1 with durable topic exchange,
/// publisher confirms, dead-letter exchange topology, transactional outbox tracking, and W3C traceparent propagation.
/// </summary>
public sealed class RabbitMqMessageBus : IMessageBus, IDisposable
{
    internal static readonly ActivitySource MessagingActivitySource = new("Vortex.Messaging", "1.0.0");

    private readonly RabbitMqOptions _options;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMqMessageBus> _logger;
    private readonly object _syncLock = new();
    private IConnection? _connection;
    private IModel? _publishChannel;
    private bool _topologyDeclared;
    private bool _disposed;

    public RabbitMqMessageBus(
        IOptions<RabbitMqOptions> options,
        IServiceProvider serviceProvider,
        ILogger<RabbitMqMessageBus> logger)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _options.ApplyEnvironmentFallbacks();
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        if (message == null) throw new ArgumentNullException(nameof(message));
        await DispatchInternalAsync(message, "publish", ct);
    }

    public async Task SendAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        if (message == null) throw new ArgumentNullException(nameof(message));
        await DispatchInternalAsync(message, "send", ct);
    }

    public async Task ScheduleAsync<T>(T message, TimeSpan delay, CancellationToken ct = default) where T : class
    {
        if (message == null) throw new ArgumentNullException(nameof(message));

        var effectiveDelay = delay > TimeSpan.Zero ? delay : TimeSpan.Zero;
        if (effectiveDelay == TimeSpan.Zero)
        {
            await DispatchInternalAsync(message, "schedule", ct);
            return;
        }

        var scheduledUtc = DateTime.UtcNow.Add(effectiveDelay);
        long? outboxId = await RecordOutboxAsync(message, "schedule", ct, scheduledUtc);

        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(effectiveDelay, CancellationToken.None);
                await PublishToBrokerAndUpdateOutboxAsync(message, outboxId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed scheduled RabbitMQ publish for {MessageType}.", typeof(T).Name);
            }
        }, CancellationToken.None);
    }

    private async Task DispatchInternalAsync<T>(T message, string operation, CancellationToken ct) where T : class
    {
        long? outboxId = await RecordOutboxAsync(message, operation, ct);
        await PublishToBrokerAndUpdateOutboxAsync(message, outboxId, ct);
    }

    private async Task PublishToBrokerAndUpdateOutboxAsync<T>(T message, long? outboxId, CancellationToken ct = default) where T : class
    {
        string contractFullName = typeof(T).FullName ?? typeof(T).Name;
        string routingKey = typeof(T).Name;
        byte[] body = JsonSerializer.SerializeToUtf8Bytes(message, typeof(T));

        using var activity = MessagingActivitySource.StartActivity($"publish {routingKey}", ActivityKind.Producer);
        activity?.SetTag("messaging.system", "rabbitmq");
        activity?.SetTag("messaging.destination.name", _options.ExchangeName);
        activity?.SetTag("messaging.rabbitmq.destination.routing_key", routingKey);

        try
        {
            lock (_syncLock)
            {
                ObjectDisposedException.ThrowIf(_disposed, this);
                var channel = EnsureChannelLocked();

                var props = channel.CreateBasicProperties();
                props.Persistent = true;
                props.DeliveryMode = 2;
                props.ContentType = "application/json";
                props.ContentEncoding = "utf-8";
                props.Type = contractFullName;
                props.MessageId = Guid.NewGuid().ToString("N");
                props.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                props.Headers = new Dictionary<string, object>();

                var currentActivity = activity ?? Activity.Current;
                if (!string.IsNullOrWhiteSpace(currentActivity?.Id))
                {
                    props.Headers["traceparent"] = Encoding.UTF8.GetBytes(currentActivity.Id);
                }
                if (!string.IsNullOrWhiteSpace(currentActivity?.TraceStateString))
                {
                    props.Headers["tracestate"] = Encoding.UTF8.GetBytes(currentActivity.TraceStateString);
                }
                if (outboxId.HasValue)
                {
                    props.Headers["x-outbox-id"] = outboxId.Value;
                }

                channel.BasicPublish(
                    exchange: _options.ExchangeName,
                    routingKey: routingKey,
                    mandatory: false,
                    basicProperties: props,
                    body: body);

                channel.WaitForConfirmsOrDie(TimeSpan.FromSeconds(Math.Max(1, _options.PublishConfirmTimeoutSeconds)));
            }

            if (outboxId.HasValue)
            {
                await MarkOutboxDispatchedAsync(outboxId.Value, ct);
            }

            _logger.LogDebug("Published {MessageType} to RabbitMQ exchange {Exchange} (routingKey={RoutingKey}).",
                routingKey, _options.ExchangeName, routingKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RabbitMQ publish failed for {MessageType} (OutboxId={OutboxId}).", routingKey, outboxId);
            throw;
        }
    }

    private IModel EnsureChannelLocked()
    {
        if (_connection is not { IsOpen: true })
        {
            _publishChannel?.Dispose();
            _publishChannel = null;
            _connection?.Dispose();
            _topologyDeclared = false;

            var factory = CreateConnectionFactory(_options);
            _connection = factory.CreateConnection("vortex-erp-publisher");
        }

        if (_publishChannel is not { IsOpen: true })
        {
            _publishChannel?.Dispose();
            _publishChannel = _connection.CreateModel();
            _publishChannel.ConfirmSelect();
            _topologyDeclared = false;
        }

        if (!_topologyDeclared)
        {
            DeclareCoreTopology(_publishChannel, _options);
            _topologyDeclared = true;
        }

        return _publishChannel;
    }

    internal static ConnectionFactory CreateConnectionFactory(RabbitMqOptions options)
    {
        options.ApplyEnvironmentFallbacks();
        return new ConnectionFactory
        {
            HostName = options.Host,
            Port = options.Port > 0 ? options.Port : 5672,
            UserName = string.IsNullOrWhiteSpace(options.Username) ? "guest" : options.Username,
            Password = options.Password ?? string.Empty,
            VirtualHost = string.IsNullOrWhiteSpace(options.VirtualHost) ? "/" : options.VirtualHost,
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(5),
            RequestedHeartbeat = TimeSpan.FromSeconds(30)
        };
    }

    internal static void DeclareCoreTopology(IModel channel, RabbitMqOptions options)
    {
        channel.ExchangeDeclare(options.ExchangeName, ExchangeType.Topic, durable: true, autoDelete: false);
        channel.ExchangeDeclare(options.DeadLetterExchangeName, ExchangeType.Fanout, durable: true, autoDelete: false);
        channel.QueueDeclare(options.DeadLetterQueueName, durable: true, exclusive: false, autoDelete: false);
        channel.QueueBind(options.DeadLetterQueueName, options.DeadLetterExchangeName, string.Empty);
    }

    private async Task<long?> RecordOutboxAsync<T>(T message, string operation, CancellationToken ct, DateTime? scheduledUtc = null)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetService<VortexDbContext>();
            if (db == null) return null;

            string payloadJson = JsonSerializer.Serialize(message, typeof(T));
            var outbox = new OutboxMessage(typeof(T).FullName ?? typeof(T).Name, payloadJson, operation, scheduledUtc);
            db.OutboxMessages.Add(outbox);
            await db.SaveChangesAsync(ct);
            return outbox.Id > 0 ? outbox.Id : null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not persist OutboxMessage before RabbitMQ publish for {MessageType}.", typeof(T).Name);
            return null;
        }
    }

    private async Task MarkOutboxDispatchedAsync(long outboxId, CancellationToken ct)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetService<VortexDbContext>();
            if (db == null) return;

            var entry = await db.OutboxMessages.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Id == outboxId, ct);
            if (entry == null) return;

            entry.Status = "Dispatched";
            entry.DispatchedAtUtc = DateTime.UtcNow;
            entry.LastError = null;
            entry.UpdatedAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not mark OutboxMessage {OutboxId} as Dispatched.", outboxId);
        }
    }

    public void Dispose()
    {
        lock (_syncLock)
        {
            if (_disposed) return;
            _disposed = true;
            try { _publishChannel?.Close(); } catch { /* closing on dispose */ }
            try { _connection?.Close(); } catch { /* closing on dispose */ }
            _publishChannel?.Dispose();
            _connection?.Dispose();
        }
    }
}
