using FluentValidation;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Integrations;

public sealed class InstantMessagingIntegrationClient : IInstantMessagingIntegrationClient
{
    private const string DomainKey = "Messaging";
    private readonly IntegrationHttpClientBase _http;
    private readonly IValidator<WhatsAppSendRequest> _whatsAppValidator;
    private readonly IValidator<SmsSendRequest> _smsValidator;

    public InstantMessagingIntegrationClient(
        IntegrationHttpClientBase http,
        IValidator<WhatsAppSendRequest>? whatsAppValidator = null,
        IValidator<SmsSendRequest>? smsValidator = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _whatsAppValidator = whatsAppValidator ?? new WhatsAppSendRequestValidator();
        _smsValidator = smsValidator ?? new SmsSendRequestValidator();
    }

    public Task<Result<MessagingDispatchResult>> SendWhatsAppAsync(WhatsAppSendRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_whatsAppValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<MessagingDispatchResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<MessagingDispatchResult>.Failure("Integración de mensajería deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<MessagingDispatchResult>.Success(
                InProcessIntegrationSimulatorsPart2.SimulateWhatsAppSend(request, provider)));
        }

        return _http.PostAsync<WhatsAppSendRequest, MessagingDispatchResult>(
            DomainKey, "/api/integrations/messaging/whatsapp/send", request, request.CompanyId, idempotent: false, ct: ct);
    }

    public Task<Result<MessagingDispatchResult>> SendSmsAsync(SmsSendRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_smsValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<MessagingDispatchResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<MessagingDispatchResult>.Failure("Integración de mensajería deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<MessagingDispatchResult>.Success(
                InProcessIntegrationSimulatorsPart2.SimulateSmsSend(request, provider)));
        }

        return _http.PostAsync<SmsSendRequest, MessagingDispatchResult>(
            DomainKey, "/api/integrations/messaging/sms/send", request, request.CompanyId, idempotent: false, ct: ct);
    }

    public Task<Result<MessagingDeliveryStatusDto>> GetMessageStatusAsync(
        int companyId, string messageId, string? provider = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Task.FromResult(Result<MessagingDeliveryStatusDto>.Failure("CompanyId debe ser mayor a cero.", "VALIDATION_ERROR"));
        if (string.IsNullOrWhiteSpace(messageId))
            return Task.FromResult(Result<MessagingDeliveryStatusDto>.Failure("El MessageId es obligatorio.", "VALIDATION_ERROR"));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<MessagingDeliveryStatusDto>.Failure("Integración de mensajería deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            return Task.FromResult(Result<MessagingDeliveryStatusDto>.Success(
                InProcessIntegrationSimulatorsPart2.SimulateMessageStatus(messageId)));
        }

        string path = $"/api/integrations/messaging/status/{Uri.EscapeDataString(messageId.Trim())}";
        if (!string.IsNullOrWhiteSpace(provider))
            path += $"?provider={Uri.EscapeDataString(provider.Trim())}";

        return _http.GetAsync<MessagingDeliveryStatusDto>(DomainKey, path, companyId, ct: ct);
    }
}
