using System.Collections.Generic;

namespace Vortex.Domain.Policies;

public interface IReportDistributionPolicy
{
    int MaxRecipientsPerSchedule { get; }
    long MaxAttachmentSizeBytes { get; }
    int MaxRetryAttempts { get; }
    int AsyncQueueRetentionDays { get; }
    bool EnforceCorporateDomainRestriction { get; }
    bool RequiresEncryptedFinancialAttachments { get; }

    (bool IsValid, string? ErrorMessage) ValidateRecipient(string emailAddress, string reportType);
    (bool IsValid, string? ErrorMessage) ValidateAttachmentSize(long totalBytes);
    (bool IsValid, string? ErrorMessage) ValidateScheduleFrequency(string frequency, int recipientCount);
}
