using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Vortex.Application.Common.Messaging;

namespace Vortex.Infrastructure.Messaging;

/// <summary>
/// Background consumer for RabbitMQ queues mapped to Vortex domain commands and integration events.
/// Supports manual ACK/NACK, retry headers, DLQ routing, and W3C traceparent extraction.
/// </summary>
public sealed class RabbitMqConsumerBackgroundService : BackgroundService
{
    private readonly RabbitMqOptions _options;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<RabbitMqConsumerBackgroundService> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    public RabbitMqConsumerBackgroundService(
        IOptions<RabbitMqOptions> options,
        IServiceScopeFactory scopeFactory,
        IHostEnvironment environment,
        ILogger<RabbitMqConsumerBackgroundService> logger)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _options.ApplyEnvironmentFallbacks();
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _environment = environment ?? throw new ArgumentNullException(nameof(environment));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_environment.IsEnvironment("Testing"))
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                EnsureConsumerStarted(stoppingToken);
                await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "RabbitMQ consumer connection failed ({Host}:{Port}). Retrying in 5s.",
                    _options.Host, _options.Port);
                CleanupChannel();
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }

        CleanupChannel();
    }

    private void EnsureConsumerStarted(CancellationToken stoppingToken)
    {
        var factory = RabbitMqMessageBus.CreateConnectionFactory(_options);
        _connection = factory.CreateConnection("vortex-erp-consumer");
        _channel = _connection.CreateModel();
        _channel.BasicQos(0, Math.Max((ushort)1, _options.PrefetchCount), false);

        RabbitMqMessageBus.DeclareCoreTopology(_channel, _options);

        var queueArgs = new Dictionary<string, object>
        {
            ["x-dead-letter-exchange"] = _options.DeadLetterExchangeName
        };

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += (_, ea) => HandleDeliveryAsync(ea, stoppingToken);

        foreach (var contractType in OutboxProcessorBackgroundService.AllowedContractTypes.Values)
        {
            string queueName = $"{_options.QueuePrefix}{contractType.Name}";
            _channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false, arguments: queueArgs);
            _channel.QueueBind(queueName, _options.ExchangeName, contractType.Name);
            _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
        }

        _logger.LogInformation("RabbitMQ consumer started for {Count} queues on {Host}:{Port}/{VHost}.",
            OutboxProcessorBackgroundService.AllowedContractTypes.Count, _options.Host, _options.Port, _options.VirtualHost);
    }

    private async Task HandleDeliveryAsync(BasicDeliverEventArgs ea, CancellationToken stoppingToken)
    {
        var channel = _channel;
        if (channel == null || !channel.IsOpen) return;

        string? typeName = ea.BasicProperties?.Type;
        Type? messageType = ResolveMessageType(typeName, ea.RoutingKey);
        if (messageType == null)
        {
            _logger.LogWarning("Rejected unknown RabbitMQ message type '{Type}' (routingKey={RoutingKey}) to DLQ.",
                typeName, ea.RoutingKey);
            channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
            return;
        }

        ActivityContext parentContext = ExtractTraceContext(ea.BasicProperties?.Headers);
        using var activity = RabbitMqMessageBus.MessagingActivitySource.StartActivity(
            $"consume {messageType.Name}", ActivityKind.Consumer, parentContext);
        activity?.SetTag("messaging.system", "rabbitmq");
        activity?.SetTag("messaging.operation", "process");

        try
        {
            object? payload = JsonSerializer.Deserialize(ea.Body.Span, messageType);
            if (payload == null)
            {
                _logger.LogWarning("Null payload deserialized for RabbitMQ message {MessageType}; routing to DLQ.", messageType.Name);
                channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
                return;
            }

            using var scope = _scopeFactory.CreateScope();
            var handlerInterface = typeof(IMessageHandler<>).MakeGenericType(messageType);
            var handlers = scope.ServiceProvider.GetServices(handlerInterface).Where(h => h != null).ToList();
            if (handlers.Count == 0)
            {
                _logger.LogWarning("No IMessageHandler<{MessageType}> registered; routing to DLQ.", messageType.Name);
                channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
                return;
            }

            var handleMethod = handlerInterface.GetMethod("HandleAsync")!;
            foreach (var handler in handlers)
            {
                await (Task)handleMethod.Invoke(handler, new[] { payload, stoppingToken })!;
            }

            channel.BasicAck(ea.DeliveryTag, multiple: false);
        }
        catch (Exception ex)
        {
            int attempts = ReadRetryCount(ea.BasicProperties?.Headers) + 1;
            int maxAttempts = Math.Max(1, _options.MaxDeliveryAttempts);

            if (attempts < maxAttempts)
            {
                _logger.LogWarning(ex, "RabbitMQ handler failed for {MessageType} (attempt {Attempt}/{Max}); republishing.",
                    messageType.Name, attempts, maxAttempts);

                var retryProps = channel.CreateBasicProperties();
                retryProps.Persistent = true;
                retryProps.DeliveryMode = 2;
                retryProps.ContentType = ea.BasicProperties?.ContentType ?? "application/json";
                retryProps.Type = ea.BasicProperties?.Type ?? messageType.FullName;
                retryProps.MessageId = ea.BasicProperties?.MessageId ?? Guid.NewGuid().ToString("N");
                retryProps.Headers = ea.BasicProperties?.Headers != null
                    ? new Dictionary<string, object>(ea.BasicProperties.Headers)
                    : new Dictionary<string, object>();
                retryProps.Headers["x-retry-count"] = attempts;

                channel.BasicPublish(_options.ExchangeName, ea.RoutingKey, false, retryProps, ea.Body);
                channel.BasicAck(ea.DeliveryTag, multiple: false);
            }
            else
            {
                _logger.LogError(ex, "RabbitMQ handler exhausted {MaxAttempts} attempts for {MessageType}; routing to DLQ.",
                    maxAttempts, messageType.Name);
                channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
            }
        }
    }

    private static Type? ResolveMessageType(string? typeName, string routingKey)
    {
        if (!string.IsNullOrWhiteSpace(typeName) &&
            OutboxProcessorBackgroundService.AllowedContractTypes.TryGetValue(typeName, out var exact))
        {
            return exact;
        }

        if (!string.IsNullOrWhiteSpace(routingKey))
        {
            return OutboxProcessorBackgroundService.AllowedContractTypes.Values
                .FirstOrDefault(t => string.Equals(t.Name, routingKey, StringComparison.OrdinalIgnoreCase));
        }

        return null;
    }

    private static ActivityContext ExtractTraceContext(IDictionary<string, object>? headers)
    {
        if (headers == null) return default;

        string? traceparent = ReadHeaderString(headers, "traceparent");
        string? tracestate = ReadHeaderString(headers, "tracestate");

        return !string.IsNullOrWhiteSpace(traceparent) &&
               ActivityContext.TryParse(traceparent, tracestate, out var context)
            ? context
            : default;
    }

    private static string? ReadHeaderString(IDictionary<string, object> headers, string key)
    {
        if (!headers.TryGetValue(key, out var raw) || raw == null) return null;
        return raw switch
        {
            byte[] bytes => Encoding.UTF8.GetString(bytes),
            string s => s,
            _ => raw.ToString()
        };
    }

    private static int ReadRetryCount(IDictionary<string, object>? headers)
    {
        if (headers == null || !headers.TryGetValue("x-retry-count", out var raw) || raw == null) return 0;
        return raw switch
        {
            int i => i,
            long l => (int)l,
            byte[] b when int.TryParse(Encoding.UTF8.GetString(b), out int p) => p,
            _ => int.TryParse(raw.ToString(), out int parsed) ? parsed : 0
        };
    }

    private void CleanupChannel()
    {
        try { _channel?.Close(); } catch { /* closing on cleanup */ }
        try { _connection?.Close(); } catch { /* closing on cleanup */ }
        _channel?.Dispose();
        _connection?.Dispose();
        _channel = null;
        _connection = null;
    }

    public override void Dispose()
    {
        CleanupChannel();
        base.Dispose();
    }
}
