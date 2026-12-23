using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MimeKit;
using Vortex.Application.Common.Communications;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Communications;

/// <summary>
/// Thread-safe in-memory email sender for local offline development and automated tests.
/// </summary>
public sealed class InMemoryEmailSender : IEmailSender
{
    private const int MaxRetainedMessages = 1_000;

    public sealed record CapturedEmail(EmailMessage Message, EmailSendResult Result);

    private readonly ConcurrentQueue<CapturedEmail> _sent = new();
    private readonly ILogger<InMemoryEmailSender> _logger;

    public InMemoryEmailSender(ILogger<InMemoryEmailSender> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IReadOnlyList<CapturedEmail> SentMessages => _sent.ToArray();

    public void Clear()
    {
        while (_sent.TryDequeue(out _)) { }
    }

    public Task<Result<EmailSendResult>> SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        if (message == null)
            return Task.FromResult(Result<EmailSendResult>.Failure("El mensaje de correo es requerido.", "VALIDATION_ERROR"));

        if (ContainsHeaderInjection(message.ToEmail) || ContainsHeaderInjection(message.Subject) || ContainsHeaderInjection(message.FromEmail))
            return Task.FromResult(Result<EmailSendResult>.Failure("Caracteres inválidos de salto de línea detectados en encabezados del correo.", "EMAIL_HEADER_INJECTION"));

        if (!MailboxAddress.TryParse(message.ToEmail?.Trim(), out var toAddress))
            return Task.FromResult(Result<EmailSendResult>.Failure("La dirección de correo destino no es válida.", "EMAIL_INVALID_RECIPIENT"));

        if (!string.IsNullOrWhiteSpace(message.FromEmail) && !MailboxAddress.TryParse(message.FromEmail.Trim(), out _))
            return Task.FromResult(Result<EmailSendResult>.Failure("La dirección de correo remitente no es válida.", "EMAIL_INVALID_SENDER"));

        if (message.Cc != null)
        {
            foreach (var cc in message.Cc)
            {
                if (ContainsHeaderInjection(cc) || !MailboxAddress.TryParse(cc?.Trim(), out _))
                    return Task.FromResult(Result<EmailSendResult>.Failure($"Dirección CC inválida: '{cc}'.", "EMAIL_INVALID_RECIPIENT"));
            }
        }

        string messageId = $"<{Guid.NewGuid():N}@vortex.local>";
        var sendResult = new EmailSendResult(messageId, "InMemory", DateTime.UtcNow);
        _sent.Enqueue(new CapturedEmail(message, sendResult));

        while (_sent.Count > MaxRetainedMessages && _sent.TryDequeue(out _)) { }

        _logger.LogInformation("Correo capturado en InMemoryEmailSender para {Recipient} (MessageId={MessageId}).",
            toAddress.Address, messageId);

        return Task.FromResult(Result<EmailSendResult>.Success(sendResult));
    }

    private static bool ContainsHeaderInjection(string? value)
        => !string.IsNullOrEmpty(value) && (value.Contains('\r') || value.Contains('\n'));
}
