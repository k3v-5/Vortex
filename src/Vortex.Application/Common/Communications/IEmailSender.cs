using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Common.Communications;

public sealed record EmailAttachment(
    string FileName,
    byte[] Content,
    string ContentType = "application/octet-stream");

public sealed record EmailMessage(
    string ToEmail,
    string Subject,
    string BodyHtml,
    string? FromEmail = null,
    IReadOnlyList<string>? Cc = null,
    IReadOnlyList<EmailAttachment>? Attachments = null);

public sealed record EmailSendResult(
    string MessageId,
    string ProviderMode,
    DateTime SentAtUtc,
    string? PickupFilePath = null);

public interface IEmailSender
{
    Task<Result<EmailSendResult>> SendAsync(EmailMessage message, CancellationToken ct = default);
}
