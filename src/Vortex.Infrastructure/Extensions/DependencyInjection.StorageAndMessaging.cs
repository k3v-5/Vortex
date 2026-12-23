using System;
using System.Collections.Generic;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Vortex.Application.Common.Caching;
using Vortex.Application.Common.Communications;
using Vortex.Application.Common.Documents;
using Vortex.Application.Common.Fiscal;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Common.Messaging.Contracts;
using Vortex.Application.Common.Storage;
using Vortex.Infrastructure.Caching;
using Vortex.Infrastructure.Communications;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Documents;
using Vortex.Infrastructure.Fiscal;
using Vortex.Infrastructure.Messaging;
using Vortex.Infrastructure.Messaging.Handlers;
using Vortex.Infrastructure.Storage;

namespace Vortex.Infrastructure;

public static partial class DependencyInjection
{
    internal static IServiceCollection AddStorageAndMessagingServices(
        this IServiceCollection services,
        IConfiguration configuration,
        DatabaseOptions dbOptions)
    {
        ConfigureCaching(services, configuration, dbOptions);
        ConfigureObjectStorage(services, configuration);
        ConfigureMessaging(services, configuration);
        ConfigureCommunicationsAndFiscalClients(services, configuration);
        RegisterMessageHandlers(services);

        return services;
    }

    private static void ConfigureCaching(
        IServiceCollection services,
        IConfiguration configuration,
        DatabaseOptions dbOptions)
    {
        string cacheProvider = configuration["Cache:Provider"]
            ?? Environment.GetEnvironmentVariable("CACHE_PROVIDER")
            ?? "InMemory";

        if (string.Equals(cacheProvider, "Valkey", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(cacheProvider, "Redis", StringComparison.OrdinalIgnoreCase))
        {
            string redisConn = configuration["Cache:ConnectionString"]
                ?? configuration["Valkey:ConnectionString"]
                ?? Environment.GetEnvironmentVariable("CACHE_CONNECTION_STRING")
                ?? Environment.GetEnvironmentVariable("VALKEY_CONNECTION_STRING")
                ?? "localhost:6379";

            var configOptions = ConfigurationOptions.Parse(redisConn, ignoreUnknown: true);
            if (!redisConn.Contains("abortConnect", StringComparison.OrdinalIgnoreCase))
            {
                configOptions.AbortOnConnectFail = false;
            }

            services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(configOptions));
            services.AddStackExchangeRedisCache(opt =>
            {
                opt.ConfigurationOptions = configOptions;
                opt.InstanceName = "vtx:";
            });
            services.AddOptions<RedisCacheOptions>()
                .Configure<IConnectionMultiplexer>((opt, mux) =>
                {
                    opt.ConnectionMultiplexerFactory = () => Task.FromResult(mux);
                });
            services.AddSingleton<ICacheTagVersionStore>(sp =>
                new CacheTagVersionStore(
                    sp.GetRequiredService<IConnectionMultiplexer>(),
                    sp.GetRequiredService<ILogger<CacheTagVersionStore>>()));
        }
        else if (string.Equals(cacheProvider, "PostgreSQL", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(cacheProvider, "Postgres", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IDistributedCache>(sp =>
                new PostgresDistributedCache(dbOptions, sp.GetRequiredService<ILogger<PostgresDistributedCache>>()));
            services.AddSingleton<ICacheTagVersionStore>(sp =>
                new CacheTagVersionStore(
                    dbOptions.ConnectionString,
                    sp.GetRequiredService<ILogger<CacheTagVersionStore>>()));
        }
        else
        {
            services.AddDistributedMemoryCache();
            services.AddSingleton<ICacheTagVersionStore>(sp =>
                new CacheTagVersionStore(sp.GetRequiredService<ILogger<CacheTagVersionStore>>()));
        }

        services.AddMemoryCache();
        services.AddSingleton<ICacheService, HybridCacheService>();
    }

    private static void ConfigureObjectStorage(IServiceCollection services, IConfiguration configuration)
    {
        string storageProvider = configuration["ObjectStorage:Provider"]
            ?? Environment.GetEnvironmentVariable("OBJECT_STORAGE_PROVIDER")
            ?? "InMemory";

        if (string.Equals(storageProvider, "S3", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(storageProvider, "SeaweedFS", StringComparison.OrdinalIgnoreCase))
        {
            string serviceUrl = configuration["ObjectStorage:ServiceUrl"]
                ?? Environment.GetEnvironmentVariable("S3_ENDPOINT")
                ?? Environment.GetEnvironmentVariable("SEAWEEDFS_S3_ENDPOINT")
                ?? "http://localhost:8333";

            string accessKey = configuration["ObjectStorage:AccessKey"]
                ?? Environment.GetEnvironmentVariable("S3_ACCESS_KEY")
                ?? Environment.GetEnvironmentVariable("SEAWEEDFS_ACCESS_KEY")
                ?? throw new InvalidOperationException("ObjectStorage:AccessKey (S3_ACCESS_KEY) is required when ObjectStorage:Provider is S3/SeaweedFS.");

            string secretKey = configuration["ObjectStorage:SecretKey"]
                ?? Environment.GetEnvironmentVariable("S3_SECRET_KEY")
                ?? Environment.GetEnvironmentVariable("SEAWEEDFS_SECRET_KEY")
                ?? throw new InvalidOperationException("ObjectStorage:SecretKey (S3_SECRET_KEY) is required when ObjectStorage:Provider is S3/SeaweedFS.");

            var s3Config = new Amazon.S3.AmazonS3Config
            {
                ServiceURL = serviceUrl,
                ForcePathStyle = true,
                UseHttp = serviceUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            };

            services.AddSingleton<Amazon.S3.IAmazonS3>(_ => new Amazon.S3.AmazonS3Client(accessKey, secretKey, s3Config));
            services.AddSingleton<IFileStorageService, S3FileStorageService>();
        }
        else if (string.Equals(storageProvider, "LocalFile", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(storageProvider, "FileSystem", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IFileStorageService, LocalFileStorageService>();
        }
        else
        {
            services.AddSingleton<IFileStorageService, InMemoryFileStorageService>();
        }
    }

    private static void ConfigureMessaging(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));

        string transport = configuration["Messaging:Transport"]
            ?? Environment.GetEnvironmentVariable("MESSAGING_TRANSPORT")
            ?? "InMemory";

        if (string.Equals(transport, "RabbitMQ", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IMessageBus, RabbitMqMessageBus>();
            services.AddHostedService<RabbitMqConsumerBackgroundService>();
        }
        else if (string.Equals(transport, "PostgresOutbox", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(transport, "PostgreSQL", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IMessageBus, PostgresOutboxMessageBus>();
        }
        else
        {
            var messageChannel = Channel.CreateBounded<QueuedMessage>(new BoundedChannelOptions(10_000)
            {
                FullMode = BoundedChannelFullMode.Wait
            });
            services.AddSingleton(messageChannel);
            services.AddSingleton<IMessageBus, InMemoryMessageBus>();
            services.AddHostedService<ChannelMessageProcessorService>();
        }

        services.AddSingleton<OutboxProcessorBackgroundService>();
        services.AddHostedService(sp => sp.GetRequiredService<OutboxProcessorBackgroundService>());
    }

    private static void ConfigureCommunicationsAndFiscalClients(IServiceCollection services, IConfiguration configuration)
    {
        string emailProvider = configuration["Email:Provider"]
            ?? Environment.GetEnvironmentVariable("EMAIL_PROVIDER")
            ?? "InMemory";

        if (string.Equals(emailProvider, "Smtp", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(emailProvider, "MailKit", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IEmailSender, SmtpEmailSender>();
        }
        else if (string.Equals(emailProvider, "LocalFile", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(emailProvider, "PickupDirectory", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IEmailSender>(sp =>
            {
                var baseConfig = sp.GetRequiredService<IConfiguration>();
                bool hasPickup = !string.IsNullOrWhiteSpace(baseConfig["Email:PickupDirectory"])
                    || !string.IsNullOrWhiteSpace(baseConfig["Email:Smtp:PickupDirectory"])
                    || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SMTP_PICKUP_DIR"));

                IConfiguration effectiveConfig = hasPickup
                    ? baseConfig
                    : new ConfigurationBuilder()
                        .AddConfiguration(baseConfig)
                        .AddInMemoryCollection(new Dictionary<string, string?>
                        {
                            ["Email:PickupDirectory"] = "./data/emails"
                        })
                        .Build();

                return new SmtpEmailSender(effectiveConfig, sp.GetRequiredService<ILogger<SmtpEmailSender>>());
            });
        }
        else
        {
            services.AddSingleton<InMemoryEmailSender>();
            services.AddSingleton<IEmailSender>(sp => sp.GetRequiredService<InMemoryEmailSender>());
        }

        services.AddSingleton<IPdfDocumentService, VortexPdfDocumentService>();
        services.AddSingleton(_ => new System.Net.Http.HttpClient(new System.Net.Http.SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(2)
        })
        {
            Timeout = TimeSpan.FromSeconds(20)
        });
        services.AddScoped<ISatCfdiStatusClient, SatCfdiStatusSoapClient>();
        services.AddSingleton<SatFielXmlSigner>();
        services.AddSingleton<SatMassivePackageParser>();
        services.AddScoped<ISatMassiveDownloadClient, SatMassiveDownloadSoapClient>();
        services.AddScoped<ISatMassiveDownloadOrchestrator, SatMassiveDownloadOrchestrator>();
    }

    private static void RegisterMessageHandlers(IServiceCollection services)
    {
        services.AddScoped<IMessageHandler<RecordSecurityAuditLogCommand>, SecurityAuditLogHandler>();
        services.AddScoped<IMessageHandler<SendTransactionalEmailCommand>, SendTransactionalEmailHandler>();
        services.AddScoped<IMessageHandler<GenerateReportCommand>, GenerateReportHandler>();
        services.AddScoped<IMessageHandler<DispatchNotificationCommand>, DispatchNotificationHandler>();
        services.AddScoped<IMessageHandler<ProcessUploadedFileCommand>, ProcessUploadedFileHandler>();
        services.AddScoped<IMessageHandler<IngestFrontendTelemetryCommand>, IngestFrontendTelemetryHandler>();
        services.AddScoped<IMessageHandler<RecordErrorIncidentCommand>, RecordErrorIncidentHandler>();

        services.AddScoped<IMessageHandler<TelemetryPingReceivedEvent>, TelemetryPingReceivedEventHandler>();
        services.AddScoped<IMessageHandler<TollCrossingSyncedEvent>, TollCrossingSyncedEventHandler>();
        services.AddScoped<IMessageHandler<SpeiDisbursementUpdatedEvent>, SpeiDisbursementUpdatedEventHandler>();
        services.AddScoped<IMessageHandler<EdiTransactionProcessedEvent>, EdiTransactionProcessedEventHandler>();
    }
}
