using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using Vortex.Application.Common.Communications;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Communications;

/// <summary>
/// Production SMTP email sender powered by MailKit 4.18.2.
/// Supports both Email:* and Email:Smtp:* configuration keys, automatic TLS detection (no TLS on port 1025 Mailpit),
/// and SpecifiedPickupDirectory .eml output.
/// </summary>
public sealed class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<EmailSendResult>> SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        if (message == null)
            return Result<EmailSendResult>.Failure("El mensaje de correo es requerido.", "VALIDATION_ERROR");

        if (ContainsHeaderInjection(message.ToEmail) || ContainsHeaderInjection(message.Subject) || ContainsHeaderInjection(message.FromEmail))
            return Result<EmailSendResult>.Failure("Caracteres inválidos de salto de línea detectados en encabezados del correo.", "EMAIL_HEADER_INJECTION");

        if (!MailboxAddress.TryParse(message.ToEmail?.Trim(), out var toAddress))
            return Result<EmailSendResult>.Failure("La dirección de correo destino no es válida.", "EMAIL_INVALID_RECIPIENT");

        string fromAddressRaw = !string.IsNullOrWhiteSpace(message.FromEmail)
            ? message.FromEmail.Trim()
            : ResolveConfig("Email:FromAddress", "Email:Smtp:FromAddress", "SMTP_FROM") ?? "notificaciones@vortex.mx";

        if (!MailboxAddress.TryParse(fromAddressRaw, out var parsedFrom))
            return Result<EmailSendResult>.Failure("La dirección de correo remitente no es válida.", "EMAIL_INVALID_SENDER");

        string fromName = ResolveConfig("Email:FromName", "Email:Smtp:FromName", "SMTP_FROM_NAME") ?? "Vortex ERP";
        string? pickupDir = ResolveConfig("Email:PickupDirectory", "Email:Smtp:PickupDirectory", "SMTP_PICKUP_DIR");
        string? host = ResolveConfig("Email:Host", "Email:Smtp:Host", "SMTP_HOST");

        if (string.IsNullOrWhiteSpace(pickupDir) && string.IsNullOrWhiteSpace(host))
        {
            return Result<EmailSendResult>.Failure(
                "El servidor SMTP no está configurado (Email:Host / Email:Smtp:Host / SMTP_HOST).",
                "EMAIL_SMTP_NOT_CONFIGURED");
        }

        string rawMessageId = $"{Guid.NewGuid():N}@vortex.mx";
        var mime = new MimeMessage();
        mime.MessageId = rawMessageId;
        mime.From.Add(new MailboxAddress(fromName, parsedFrom.Address));
        mime.To.Add(toAddress);
        mime.Subject = message.Subject?.Trim() ?? string.Empty;

        if (message.Cc != null)
        {
            foreach (string ccRaw in message.Cc)
            {
                if (ContainsHeaderInjection(ccRaw) || !MailboxAddress.TryParse(ccRaw?.Trim(), out var ccAddr))
                    return Result<EmailSendResult>.Failure($"Dirección CC inválida: '{ccRaw}'.", "EMAIL_INVALID_RECIPIENT");
                mime.Cc.Add(ccAddr);
            }
        }

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = message.BodyHtml ?? string.Empty
        };

        if (message.Attachments != null)
        {
            foreach (var att in message.Attachments)
            {
                if (att.Content == null || att.Content.Length == 0 || string.IsNullOrWhiteSpace(att.FileName))
                    continue;

                string safeName = Path.GetFileName(att.FileName);
                var contentType = ContentType.Parse(string.IsNullOrWhiteSpace(att.ContentType) ? "application/octet-stream" : att.ContentType);
                bodyBuilder.Attachments.Add(safeName, att.Content, contentType);
            }
        }

        mime.Body = bodyBuilder.ToMessageBody();
        string formattedMessageId = $"<{rawMessageId}>";

        try
        {
            if (!string.IsNullOrWhiteSpace(pickupDir))
            {
                Directory.CreateDirectory(pickupDir);
                string emlPath = Path.Combine(pickupDir, $"{Guid.NewGuid():N}.eml");
                await mime.WriteToAsync(emlPath, ct);
                return Result<EmailSendResult>.Success(new EmailSendResult(formattedMessageId, "SpecifiedPickupDirectory", DateTime.UtcNow, emlPath));
            }

            string? portRaw = ResolveConfig("Email:Port", "Email:Smtp:Port", "SMTP_PORT");
            int port = int.TryParse(portRaw, out int p) && p > 0 ? p : 587;
            int timeoutMs = int.TryParse(ResolveConfig("Email:TimeoutMs", "Email:Smtp:TimeoutMs", "SMTP_TIMEOUT_MS"), out int tMs) && tMs > 0 ? tMs : 15000;
            string? username = ResolveConfig("Email:Username", "Email:Smtp:Username", "SMTP_USER");
            string? password = ResolveConfig("Email:Password", "Email:Smtp:Password", "SMTP_PASSWORD");
            SecureSocketOptions socketOptions = ResolveSecureSocketOptions(port);

            using var client = new SmtpClient
            {
                Timeout = timeoutMs
            };

            await client.ConnectAsync(host!.Trim(), port, socketOptions, ct);

            if (!string.IsNullOrWhiteSpace(username))
            {
                await client.AuthenticateAsync(username, password ?? string.Empty, ct);
            }

            await client.SendAsync(mime, ct);
            await client.DisconnectAsync(true, ct);

            _logger.LogInformation("Correo enviado vía MailKit SMTP ({Host}:{Port}, TLS={TlsMode}) a {Recipient} (MessageId={MessageId}).",
                host.Trim(), port, socketOptions, toAddress.Address, formattedMessageId);

            return Result<EmailSendResult>.Success(new EmailSendResult(formattedMessageId, "Smtp", DateTime.UtcNow));
        }
        catch (Exception ex) when (ex is SmtpCommandException or SmtpProtocolException or AuthenticationException or SocketException or IOException)
        {
            _logger.LogError(ex, "Error SMTP al enviar correo a {Recipient}.", toAddress.Address);
            return Result<EmailSendResult>.Failure($"Error SMTP al enviar correo: {ex.Message}", "EMAIL_SMTP_FAILURE");
        }
    }

    private SecureSocketOptions ResolveSecureSocketOptions(int port)
    {
        string? startTlsRaw = ResolveConfig("Email:StartTls", "Email:Smtp:StartTls", "SMTP_STARTTLS");
        if (bool.TryParse(startTlsRaw, out bool startTls))
        {
            return startTls ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
        }

        string? useSslRaw = ResolveConfig("Email:UseSsl", "Email:Smtp:UseSsl", "SMTP_USE_SSL")
            ?? ResolveConfig("Email:EnableSsl", "Email:Smtp:EnableSsl", "SMTP_ENABLE_SSL");

        if (bool.TryParse(useSslRaw, out bool useSsl))
        {
            if (!useSsl) return SecureSocketOptions.None;
            return port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;
        }

        return port switch
        {
            465 => SecureSocketOptions.SslOnConnect,
            25 or 1025 => SecureSocketOptions.None,
            _ => SecureSocketOptions.StartTlsWhenAvailable
        };
    }

    private string? ResolveConfig(string primaryKey, string secondaryKey, string envKey)
    {
        var primary = _configuration[primaryKey];
        if (!string.IsNullOrWhiteSpace(primary)) return primary;

        var secondary = _configuration[secondaryKey];
        if (!string.IsNullOrWhiteSpace(secondary)) return secondary;

        var env = Environment.GetEnvironmentVariable(envKey);
        return string.IsNullOrWhiteSpace(env) ? null : env;
    }

    private static bool ContainsHeaderInjection(string? value)
        => !string.IsNullOrEmpty(value) && (value.Contains('\r') || value.Contains('\n'));
}
