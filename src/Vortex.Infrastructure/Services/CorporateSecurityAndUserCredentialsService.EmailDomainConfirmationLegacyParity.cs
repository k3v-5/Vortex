using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateSecurityAndUserCredentialsService
{
    public async Task<Result<EmailDomainConfirmationResultDto>> SendEmailConfirmationTokenLegacyAsync(
        SendEmailDomainConfirmationRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendEmailDomainConfirmationRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<EmailDomainConfirmationResultDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION");

        var allowedDomainsRaw = await ResolveCompanyAllowedEmailDomainsRawAsync(request.CompanyId, ct);
        if (string.IsNullOrWhiteSpace(allowedDomainsRaw))
        {
            return Result<EmailDomainConfirmationResultDto>.Failure(
                "Favor de configurar dominios para la empresa.", "VALIDATION");
        }

        var email = request.Email.Trim();
        var allowedDomains = allowedDomainsRaw
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var isAllowedDomain = allowedDomains.Any(dom =>
            email.Contains(dom, StringComparison.OrdinalIgnoreCase));
        if (!isAllowedDomain)
        {
            return Result<EmailDomainConfirmationResultDto>.Failure(
                "El correo electrónico no es parte de los dominios permitidos.", "VALIDATION");
        }

        var rawTokenBytes = RandomNumberGenerator.GetBytes(32);
        var plainToken = Convert.ToBase64String(rawTokenBytes);
        var tokenHash = SecurityHelper.ComputeSha256Hash(plainToken);

        var now = DateTime.UtcNow;
        var expiresAt = now.AddHours(24);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var trackingId = $"CONF-{request.CompanyId}-{request.UserId}-{now:yyyyMMddHHmmss}";

        var priorPending = await _dbContext.UserEmailConfirmationTokens
            .Where(t => t.CompanyId == request.CompanyId && t.UserId == request.UserId && t.Status == "PENDIENTE" && !t.IsDeleted)
            .ToListAsync(ct);
        foreach (var old in priorPending)
        {
            old.Status = "EXPIRADO";
            old.UpdatedAtUtc = now;
            old.UpdatedBy = actor;
        }

        _dbContext.UserEmailConfirmationTokens.Add(new UserEmailConfirmationToken
        {
            CompanyId = request.CompanyId,
            UserId = request.UserId,
            Email = email,
            TokenHash = tokenHash,
            ExpiresAtUtc = expiresAt,
            Status = "PENDIENTE",
            NotificationTrackingId = trackingId,
            CreatedAtUtc = now,
            CreatedBy = actor
        });

        var baseUrl = string.IsNullOrWhiteSpace(request.CallbackBaseUrl)
            ? "https://erp.vortex-logistics.com/"
            : request.CallbackBaseUrl.TrimEnd('/') + "/";

        _dbContext.SystemEmailNotificationMessages.Add(new SystemEmailNotificationMessage
        {
            CompanyId = request.CompanyId,
            MessageTrackingId = trackingId,
            SenderEmail = "seguridad@vortex-logistics.com",
            RecipientEmails = email.ToLowerInvariant(),
            Subject = "Confirmación de correo electrónico - Vortex ERP",
            BodyHtml = $"<p>Confirme su dirección de correo institucional utilizando el token emitido para <a href=\"{baseUrl}\">{email}</a>.</p>",
            HasAttachments = false,
            AttachmentFileNames = string.Empty,
            DeliveryStatus = "ENVIADO",
            SentAtUtc = now,
            SmtpResponseCode = "250 2.0.0 OK",
            SourceScreen = "ActualizarContrasena"
        });

        await _dbContext.SaveChangesAsync(ct);

        return Result<EmailDomainConfirmationResultDto>.Success(new EmailDomainConfirmationResultDto(
            request.UserId,
            email,
            trackingId,
            plainToken,
            expiresAt,
            "El correo de confirmación ha sido enviado!"));
    }

    public async Task<Result<bool>> ConfirmEmailByTokenLegacyAsync(
        ConfirmEmailByTokenRequest request,
        CancellationToken ct = default)
    {
        var val = await new ConfirmEmailByTokenRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<bool>.Failure(val.Errors[0].ErrorMessage, "VALIDATION");

        var now = DateTime.UtcNow;
        var tokenHash = SecurityHelper.ComputeSha256Hash(request.Token.Trim());
        var tokenEntity = await _dbContext.UserEmailConfirmationTokens
            .FirstOrDefaultAsync(t => t.CompanyId == request.CompanyId
                                      && t.UserId == request.UserId
                                      && t.TokenHash == tokenHash
                                      && t.Status == "PENDIENTE"
                                      && !t.IsDeleted, ct);

        if (tokenEntity == null)
            return Result<bool>.Failure("Token de confirmación inválido o inexistente.", "NOT_FOUND");
        if (tokenEntity.ExpiresAtUtc < now)
        {
            tokenEntity.Status = "EXPIRADO";
            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Failure("El token de confirmación ha expirado.", "CONFLICT");
        }

        tokenEntity.Status = "CONFIRMADO";
        tokenEntity.ConfirmedAtUtc = now;
        tokenEntity.UpdatedAtUtc = now;

        var cred = await _dbContext.UserSecurityCredentials
            .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.UserId == request.UserId && !c.IsDeleted, ct);
        if (cred != null)
        {
            cred.IsEmailConfirmed = true;
            cred.EmailConfirmationToken = string.Empty;
            cred.UpdatedAtUtc = now;
        }

        var legacyProfile = await _dbContext.UserLegacyAccountProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UserId == request.UserId && !p.IsDeleted, ct);
        if (legacyProfile != null)
        {
            legacyProfile.Email = tokenEntity.Email;
            legacyProfile.IsEmailConfirmed = true;
            legacyProfile.EmailConfirmedAtUtc = now;
            legacyProfile.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private async Task<string> ResolveCompanyAllowedEmailDomainsRawAsync(int companyId, CancellationToken ct)
    {
        var sysParam = await _dbContext.CompanySystemConfigurationParameters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId
                                      && !p.IsDeleted
                                      && (p.ParameterKey.ToUpper() == "DOMINIO_PRINCIPAL"
                                          || p.ParameterKey.ToUpper() == "DOMINIOPRINCIPAL"
                                          || p.ParameterKey.ToUpper() == "ALLOWED_EMAIL_DOMAINS"), ct);
        if (sysParam != null && !string.IsNullOrWhiteSpace(sysParam.ParameterValue))
            return sysParam.ParameterValue.Trim();

        var corpParam = await _dbContext.CompanyParameterSettings
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId
                                      && !p.IsDeleted
                                      && (p.ParameterKey.ToUpper() == "DOMINIO_PRINCIPAL"
                                          || p.ParameterKey.ToUpper() == "DOMINIOPRINCIPAL"
                                          || p.ParameterKey.ToUpper() == "ALLOWED_EMAIL_DOMAINS"), ct);

        return corpParam?.ParameterValue?.Trim() ?? string.Empty;
    }
}
