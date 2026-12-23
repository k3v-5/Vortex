using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Common.Integrations;
using Vortex.Infrastructure.Integrations;

namespace Vortex.Infrastructure;

public static partial class DependencyInjection
{
    private static readonly HttpClient IntegrationFallbackHttpClient = new(
        new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(2) })
    {
        Timeout = TimeSpan.FromSeconds(60)
    };

    public static IServiceCollection AddIntegrationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<IntegrationsOptions>(configuration.GetSection(IntegrationsOptions.SectionName));

        services.AddSingleton(sp => new IntegrationHttpClientBase(
            sp.GetService<HttpClient>() ?? IntegrationFallbackHttpClient,
            sp.GetRequiredService<IOptionsMonitor<IntegrationsOptions>>(),
            sp.GetRequiredService<ILogger<IntegrationHttpClientBase>>()));

        services.AddScoped<IValidator<TelemetrySyncRequest>, TelemetrySyncRequestValidator>();
        services.AddScoped<IValidator<TelemetryWebhookPingRequest>, TelemetryWebhookPingRequestValidator>();
        services.AddScoped<IValidator<TollCrossingsSyncRequest>, TollCrossingsSyncRequestValidator>();
        services.AddScoped<IValidator<TollDisputeRequest>, TollDisputeRequestValidator>();
        services.AddScoped<IValidator<SpeiCepVerifyRequest>, SpeiCepVerifyRequestValidator>();
        services.AddScoped<IValidator<SpeiDisbursementRequest>, SpeiDisbursementRequestValidator>();
        services.AddScoped<IValidator<BankStatementParseRequest>, BankStatementParseRequestValidator>();
        services.AddScoped<IValidator<FuelTransactionsSyncRequest>, FuelTransactionsSyncRequestValidator>();
        services.AddScoped<IValidator<FuelCardAuthorizeRequest>, FuelCardAuthorizeRequestValidator>();
        services.AddScoped<IValidator<EdiOutboundDispatchRequest>, EdiOutboundDispatchRequestValidator>();
        services.AddScoped<IValidator<EdiInboundParseRequest>, EdiInboundParseRequestValidator>();
        services.AddScoped<IValidator<MapsRouteRequest>, MapsRouteRequestValidator>();
        services.AddScoped<IValidator<MapsReverseGeocodeRequest>, MapsReverseGeocodeRequestValidator>();
        services.AddScoped<IValidator<MapsTollEstimateRequest>, MapsTollEstimateRequestValidator>();
        services.AddScoped<IValidator<WhatsAppSendRequest>, WhatsAppSendRequestValidator>();
        services.AddScoped<IValidator<SmsSendRequest>, SmsSendRequestValidator>();

        services.AddScoped<ITelemetryIntegrationClient, TelemetryIntegrationClient>();
        services.AddScoped<ITollIntegrationClient, TollIntegrationClient>();
        services.AddScoped<IBankingIntegrationClient, BankingIntegrationClient>();
        services.AddScoped<IFuelCardIntegrationClient, FuelCardIntegrationClient>();
        services.AddScoped<IEdiIntegrationClient, EdiIntegrationClient>();
        services.AddScoped<IMapsRoutingIntegrationClient, MapsRoutingIntegrationClient>();
        services.AddScoped<IInstantMessagingIntegrationClient, InstantMessagingIntegrationClient>();
        services.AddScoped<IExternalIntegrationGateway, ExternalIntegrationGateway>();

        return services;
    }
}
