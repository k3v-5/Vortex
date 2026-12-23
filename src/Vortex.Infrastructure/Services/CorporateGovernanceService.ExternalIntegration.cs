using Microsoft.EntityFrameworkCore;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<MessagingDispatchResult>> SendWhatsAppRuleAlertAsync(
        int companyId,
        string ruleCode,
        string messageText,
        string? provider = null,
        CancellationToken cancellationToken = default)
    {
        if (_messagingClient is null)
            return Result<MessagingDispatchResult>.Failure(
                "El cliente de integración de mensajería no está registrado.",
                "INTEGRATION_NOT_CONFIGURED");

        if (string.IsNullOrWhiteSpace(ruleCode) || string.IsNullOrWhiteSpace(messageText))
            return Result<MessagingDispatchResult>.Failure(
                "RuleCode y MessageText son obligatorios.",
                "VALIDATION_ERROR");

        int resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        string normalizedRule = ruleCode.Trim().ToUpperInvariant();

        var target = await _dbContext.UserValidationRuleWhatsAppGroupRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.IsActive && x.CompanyId == resolvedCompanyId && x.RuleCode == normalizedRule, cancellationToken);

        if (target is null || string.IsNullOrWhiteSpace(target.WhatsAppGroupId))
            return Result<MessagingDispatchResult>.Failure(
                $"No existe grupo de WhatsApp activo configurado para la regla '{normalizedRule}'.",
                "WHATSAPP_RULE_GROUP_NOT_FOUND");

        return await _messagingClient.SendWhatsAppAsync(
            new WhatsAppSendRequest(resolvedCompanyId, target.WhatsAppGroupId, messageText.Trim(), Provider: provider),
            cancellationToken);
    }

    public Task<Result<MessagingDispatchResult>> SendExternalSmsAlertAsync(
        SmsSendRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_messagingClient is null)
            return Task.FromResult(Result<MessagingDispatchResult>.Failure(
                "El cliente de integración de mensajería no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _messagingClient.SendSmsAsync(request, cancellationToken);
    }
}
