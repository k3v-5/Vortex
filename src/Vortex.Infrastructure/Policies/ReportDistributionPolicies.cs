using System;
using System.Linq;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultReportDistributionPolicy : IReportDistributionPolicy
{
    public int MaxRecipientsPerSchedule => 10;
    public long MaxAttachmentSizeBytes => 15 * 1024 * 1024; 
    public int MaxRetryAttempts => 3;
    public int AsyncQueueRetentionDays => 7;
    public bool EnforceCorporateDomainRestriction => false;
    public bool RequiresEncryptedFinancialAttachments => false;

    public (bool IsValid, string? ErrorMessage) ValidateRecipient(string emailAddress, string reportType)
    {
        if (string.IsNullOrWhiteSpace(emailAddress) || !emailAddress.Contains('@') || !emailAddress.Contains('.'))
        {
            return (false, "La dirección de correo electrónico no tiene un formato válido.");
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateAttachmentSize(long totalBytes)
    {
        if (totalBytes > MaxAttachmentSizeBytes)
        {
            return (false, $"El tamaño total de los adjuntos ({totalBytes / (1024 * 1024.0):F1} MB) excede el límite permitido de {MaxAttachmentSizeBytes / (1024 * 1024)} MB.");
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateScheduleFrequency(string frequency, int recipientCount)
    {
        if (recipientCount > MaxRecipientsPerSchedule)
        {
            return (false, $"La programación excede el máximo de {MaxRecipientsPerSchedule} destinatarios permitidos.");
        }

        var normalized = frequency.ToUpperInvariant();
        var allowed = new[] { "DIARIO", "SEMANAL", "MENSUAL", "QUINCENAL", "HORARIO" };
        if (!allowed.Contains(normalized))
        {
            return (false, $"La frecuencia '{frequency}' no es válida. Permitidas: {string.Join(", ", allowed)}.");
        }

        return (true, null);
    }
}

public class StrictProfileReportDistributionPolicy : IReportDistributionPolicy
{
    public int MaxRecipientsPerSchedule => 25;
    public long MaxAttachmentSizeBytes => 25 * 1024 * 1024; 
    public int MaxRetryAttempts => 5;
    public int AsyncQueueRetentionDays => 30;
    public bool EnforceCorporateDomainRestriction => true;
    public bool RequiresEncryptedFinancialAttachments => true;

    private static readonly string[] GenericFreeDomains = { "gmail.com", "hotmail.com", "yahoo.com", "outlook.com", "live.com" };

    public (bool IsValid, string? ErrorMessage) ValidateRecipient(string emailAddress, string reportType)
    {
        if (string.IsNullOrWhiteSpace(emailAddress) || !emailAddress.Contains('@') || !emailAddress.Contains('.'))
        {
            return (false, "La dirección de correo electrónico no tiene un formato válido.");
        }

        if (EnforceCorporateDomainRestriction && reportType.Equals("FINANCIERO", StringComparison.OrdinalIgnoreCase))
        {
            var domain = emailAddress.Split('@')[1].ToLowerInvariant();
            if (GenericFreeDomains.Contains(domain))
            {
                return (false, $"Para reportes de tipo FINANCIERO en Empresa Especializada, no se permiten dominios de correo genéricos/gratuitos (@{domain}). Use correo corporativo.");
            }
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateAttachmentSize(long totalBytes)
    {
        if (totalBytes > MaxAttachmentSizeBytes)
        {
            return (false, $"El tamaño total de los adjuntos ({totalBytes / (1024 * 1024.0):F1} MB) excede el límite corporativo de {MaxAttachmentSizeBytes / (1024 * 1024)} MB.");
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateScheduleFrequency(string frequency, int recipientCount)
    {
        if (recipientCount > MaxRecipientsPerSchedule)
        {
            return (false, $"La programación excede el máximo corporativo de {MaxRecipientsPerSchedule} destinatarios permitidos.");
        }

        var normalized = frequency.ToUpperInvariant();
        var allowed = new[] { "DIARIO", "SEMANAL", "MENSUAL", "QUINCENAL", "HORARIO" };
        if (!allowed.Contains(normalized))
        {
            return (false, $"La frecuencia '{frequency}' no es válida.");
        }

        return (true, null);
    }
}
