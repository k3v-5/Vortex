using System;

namespace Vortex.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMQ";

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string Username { get; set; } = "vortex_rabbit";
    public string Password { get; set; } = string.Empty;
    public string VirtualHost { get; set; } = "vortex";
    public string ExchangeName { get; set; } = "vortex.events";
    public string DeadLetterExchangeName { get; set; } = "vortex.dlx";
    public string DeadLetterQueueName { get; set; } = "vortex.dlq";
    public string QueuePrefix { get; set; } = "vortex.";
    public ushort PrefetchCount { get; set; } = 16;
    public int MaxDeliveryAttempts { get; set; } = 5;
    public int PublishConfirmTimeoutSeconds { get; set; } = 5;

    public void ApplyEnvironmentFallbacks()
    {
        if (string.IsNullOrWhiteSpace(Host) || string.Equals(Host, "localhost", StringComparison.OrdinalIgnoreCase))
        {
            var envHost = Environment.GetEnvironmentVariable("RABBITMQ_HOST");
            if (!string.IsNullOrWhiteSpace(envHost)) Host = envHost.Trim();
        }

        if (Port <= 0 && int.TryParse(Environment.GetEnvironmentVariable("RABBITMQ_AMQP_PORT"), out int envPort) && envPort > 0)
        {
            Port = envPort;
        }
        else if (int.TryParse(Environment.GetEnvironmentVariable("RABBITMQ_PORT"), out int explicitPort) && explicitPort > 0)
        {
            Port = explicitPort;
        }

        var envUser = Environment.GetEnvironmentVariable("RABBITMQ_DEFAULT_USER") ?? Environment.GetEnvironmentVariable("RABBITMQ_USER");
        if (string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(envUser))
        {
            Username = envUser.Trim();
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            Password = Environment.GetEnvironmentVariable("RABBITMQ_DEFAULT_PASS")
                ?? Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD")
                ?? string.Empty;
        }

        var envVhost = Environment.GetEnvironmentVariable("RABBITMQ_DEFAULT_VHOST") ?? Environment.GetEnvironmentVariable("RABBITMQ_VHOST");
        if (string.IsNullOrWhiteSpace(VirtualHost) && !string.IsNullOrWhiteSpace(envVhost))
        {
            VirtualHost = envVhost.Trim();
        }
    }
}
