using Vortex.Common.Results;

namespace Vortex.Application.Common.Integrations;

public interface ITelemetryIntegrationClient
{
    Task<Result<TelemetrySyncResult>> SyncPositionsAsync(
        TelemetrySyncRequest request,
        CancellationToken ct = default);

    Task<Result<TelemetryUnitPositionDto>> GetUnitPositionAsync(
        int companyId,
        string unitCode,
        string? provider = null,
        CancellationToken ct = default);

    Task<Result<TelemetryWebhookAckDto>> IngestWebhookPingAsync(
        TelemetryWebhookPingRequest request,
        CancellationToken ct = default);
}

public interface ITollIntegrationClient
{
    Task<Result<TollCrossingsSyncResult>> SyncCrossingsAsync(
        TollCrossingsSyncRequest request,
        CancellationToken ct = default);

    Task<Result<TollDisputeResult>> SubmitDisputeAsync(
        TollDisputeRequest request,
        CancellationToken ct = default);

    Task<Result<TollTagBalanceDto>> GetTagBalanceAsync(
        int companyId,
        string tagNumber,
        string? provider = null,
        CancellationToken ct = default);
}

public interface IBankingIntegrationClient
{
    Task<Result<SpeiCepVerifyResult>> VerifySpeiCepAsync(
        SpeiCepVerifyRequest request,
        CancellationToken ct = default);

    Task<Result<SpeiDisbursementResult>> DisburseSpeiAsync(
        SpeiDisbursementRequest request,
        CancellationToken ct = default);

    Task<Result<BankStatementParseResult>> ParseStatementAsync(
        BankStatementParseRequest request,
        CancellationToken ct = default);
}

public interface IFuelCardIntegrationClient
{
    Task<Result<FuelTransactionsSyncResult>> SyncTransactionsAsync(
        FuelTransactionsSyncRequest request,
        CancellationToken ct = default);

    Task<Result<FuelCardAuthorizeResult>> AuthorizeCardAsync(
        FuelCardAuthorizeRequest request,
        CancellationToken ct = default);

    Task<Result<FuelCardBalanceDto>> GetCardBalanceAsync(
        int companyId,
        string cardNumber,
        string? provider = null,
        CancellationToken ct = default);
}

public interface IEdiIntegrationClient
{
    Task<Result<EdiOutboundDispatchResult>> DispatchOutboundAsync(
        EdiOutboundDispatchRequest request,
        CancellationToken ct = default);

    Task<Result<EdiInboundParseResult>> ParseInboundAsync(
        EdiInboundParseRequest request,
        CancellationToken ct = default);

    Task<Result<EdiBatchStatusDto>> GetBatchStatusAsync(
        int companyId,
        string batchId,
        string? provider = null,
        CancellationToken ct = default);
}

public interface IMapsRoutingIntegrationClient
{
    Task<Result<MapsRouteResult>> CalculateRouteAsync(
        MapsRouteRequest request,
        CancellationToken ct = default);

    Task<Result<MapsReverseGeocodeResult>> ReverseGeocodeAsync(
        MapsReverseGeocodeRequest request,
        CancellationToken ct = default);

    Task<Result<MapsTollEstimateResult>> EstimateTollsAsync(
        MapsTollEstimateRequest request,
        CancellationToken ct = default);
}

public interface IInstantMessagingIntegrationClient
{
    Task<Result<MessagingDispatchResult>> SendWhatsAppAsync(
        WhatsAppSendRequest request,
        CancellationToken ct = default);

    Task<Result<MessagingDispatchResult>> SendSmsAsync(
        SmsSendRequest request,
        CancellationToken ct = default);

    Task<Result<MessagingDeliveryStatusDto>> GetMessageStatusAsync(
        int companyId,
        string messageId,
        string? provider = null,
        CancellationToken ct = default);
}

public interface IExternalIntegrationGateway
{
    ITelemetryIntegrationClient Telemetry { get; }
    ITollIntegrationClient Tolls { get; }
    IBankingIntegrationClient Banking { get; }
    IFuelCardIntegrationClient Fuel { get; }
    IEdiIntegrationClient Edi { get; }
    IMapsRoutingIntegrationClient Maps { get; }
    IInstantMessagingIntegrationClient Messaging { get; }

    Task<Result<IReadOnlyDictionary<string, bool>>> CheckHealthAsync(CancellationToken ct = default);
}
