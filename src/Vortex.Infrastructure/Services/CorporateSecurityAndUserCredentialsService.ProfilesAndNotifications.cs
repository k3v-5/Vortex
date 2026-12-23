using Vortex.Common.Results;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CorporateSecurityAndUserCredentialsService
{
    public async Task<Result<UserProfilePreferenceDto>> GetUserProfileAsync(int userId, int companyId, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            var profile = await _dbContext.UserProfilePreferences
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UserId == userId, ct);

            if (profile == null)
            {
                profile = new UserProfilePreference
                {
                    CompanyId = companyId,
                    UserId = userId,
                    Username = $"usuario_{userId}",
                    FullName = "Usuario Corporativo Vortex",
                    Email = $"usuario_{userId}@vortex-logistics.com",
                    BaseLocation = "MATRIZ",
                    ThemePalette = "VTX-SYS-06-GLACIER",
                    StatusColorPreset = "ESTANDAR",
                    TimeZoneId = "America/Mexico_City",
                    PreferredLanguage = "es-MX",
                    NotifyEmail = true,
                    Status = "ACTIVO"
                };
                _dbContext.UserProfilePreferences.Add(profile);
                await _dbContext.SaveChangesAsync(ct);
            }

            return Result<UserProfilePreferenceDto>.Success(MapToProfileDto(profile));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener perfil para usuario {UserId}", userId);
            return Result<UserProfilePreferenceDto>.Failure("No fue posible cargar el perfil del usuario.");
        }
    }

    public async Task<Result<UserProfilePreferenceDto>> UpdateUserProfileAsync(UpdateUserProfilePreferenceRequest request, CancellationToken ct = default)
    {
        try
        {
            var profile = await _dbContext.UserProfilePreferences
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UserId == request.UserId, ct);

            if (profile == null)
            {
                return Result<UserProfilePreferenceDto>.Failure("Perfil de usuario no localizado.");
            }

            profile.FullName = request.FullName;
            profile.Email = request.Email;
            profile.PhoneNumber = request.PhoneNumber;
            profile.MobileNumber = request.MobileNumber;
            profile.Extension = request.Extension;
            profile.BaseLocation = request.BaseLocation;
            profile.JobTitle = request.JobTitle;
            profile.AvatarUrl = request.AvatarUrl;
            profile.ThemePalette = request.ThemePalette;
            profile.StatusColorPreset = request.StatusColorPreset;
            profile.TimeZoneId = request.TimeZoneId;
            profile.PreferredLanguage = request.PreferredLanguage;
            profile.NotifyEmail = request.NotifyEmail;
            profile.NotifySms = request.NotifySms;
            profile.MinPurchaseApprovalLimit = request.MinPurchaseApprovalLimit;
            profile.MaxPurchaseApprovalLimit = request.MaxPurchaseApprovalLimit;
            profile.Observations = request.Observations;
            profile.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<UserProfilePreferenceDto>.Success(MapToProfileDto(profile));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar perfil del usuario {UserId}", request.UserId);
            return Result<UserProfilePreferenceDto>.Failure("Error al guardar las modificaciones del perfil.");
        }
    }

    public async Task<Result<SystemEmailNotificationMessageDto>> SendEmailNotificationAsync(SendEmailNotificationRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICorporateSecurityAndUserCredentialsPolicy>(request.CompanyId);
            var (isValid, reason) = policy.ValidateEmailNotificationDispatch(request.RecipientEmails, request.Subject, request.CompanyId);
            if (!isValid)
            {
                return Result<SystemEmailNotificationMessageDto>.Failure(reason);
            }

            var message = new SystemEmailNotificationMessage
            {
                CompanyId = request.CompanyId,
                MessageTrackingId = "EML-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
                SenderEmail = request.SenderEmail,
                RecipientEmails = request.RecipientEmails,
                CcEmails = request.CcEmails ?? string.Empty,
                BccEmails = request.BccEmails ?? string.Empty,
                Subject = request.Subject,
                BodyHtml = request.BodyHtml,
                HasAttachments = request.HasAttachments,
                AttachmentFileNames = request.AttachmentFileNames ?? string.Empty,
                DeliveryStatus = "ENVIADO",
                SentAtUtc = DateTime.UtcNow,
                SmtpResponseCode = "250 2.0.0 OK Message accepted for delivery",
                SourceScreen = request.SourceScreen ?? "EnviaCorreo"
            };

            _dbContext.SystemEmailNotificationMessages.Add(message);
            await _dbContext.SaveChangesAsync(ct);

            return Result<SystemEmailNotificationMessageDto>.Success(MapToEmailDto(message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar notificación de correo en empresa {CompanyId}", request.CompanyId);
            return Result<SystemEmailNotificationMessageDto>.Failure("Error al procesar el envío de correo.");
        }
    }

    public async Task<Result<IReadOnlyList<SystemEmailNotificationMessageDto>>> GetEmailNotificationsAsync(EmailNotificationFilterRequest filter, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(filter.CompanyId, ct);

            var query = _dbContext.SystemEmailNotificationMessages
                .Where(m => m.CompanyId == filter.CompanyId);

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
            {
                string search = filter.SearchText.Trim().ToLower();
                query = query.Where(m => m.Subject.ToLower().Contains(search) ||
                                         m.RecipientEmails.ToLower().Contains(search) ||
                                         m.SenderEmail.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(filter.DeliveryStatus))
            {
                query = query.Where(m => m.DeliveryStatus == filter.DeliveryStatus);
            }

            if (filter.StartDateUtc.HasValue)
            {
                query = query.Where(m => m.SentAtUtc >= filter.StartDateUtc.Value);
            }

            if (filter.EndDateUtc.HasValue)
            {
                query = query.Where(m => m.SentAtUtc <= filter.EndDateUtc.Value);
            }

            var list = await query
                .OrderByDescending(m => m.SentAtUtc)
                .Take(100)
                .ToListAsync(ct);

            var dtos = list.Select(MapToEmailDto).ToList();
            return Result<IReadOnlyList<SystemEmailNotificationMessageDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar mensajes de correo para empresa {CompanyId}", filter.CompanyId);
            return Result<IReadOnlyList<SystemEmailNotificationMessageDto>>.Failure("Error al consultar la bandeja de correos.");
        }
    }

    public Task<Result<IReadOnlyList<StatusColorDefinitionDto>>> GetStatusColorDefinitionsAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        var colors = new List<StatusColorDefinitionDto>
        {
            new(1, "ACTIVO / EN_LINEA", "#10B981", "OPERATIVO_NORMAL"),
            new(2, "EN_RUTA / EN_TRANSITO", "#0EA5E9", "OPERATIVO_TRANSITO"),
            new(3, "DEMORADO / ADVERTENCIA", "#F59E0B", "PRECAUCION"),
            new(4, "CRITICO / PANICO", "#EF4444", "URGENCIA"),
            new(5, "INACTIVO / SUSPENDIDO", "#64748B", "SISTEMA")
        };

        if (!string.IsNullOrWhiteSpace(filter))
        {
            string search = filter.Trim().ToLower();
            colors = colors.Where(c => c.StatusName.ToLower().Contains(search) || c.Category.ToLower().Contains(search)).ToList();
        }

        return Task.FromResult(Result<IReadOnlyList<StatusColorDefinitionDto>>.Success((IReadOnlyList<StatusColorDefinitionDto>)colors));
    }
}
