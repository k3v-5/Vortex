using System.Text.RegularExpressions;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCorporateSecurityAndUserCredentialsPolicy : ICorporateSecurityAndUserCredentialsPolicy
{
    public virtual int GetMinimumPasswordLength(int companyId) => 8;

    public virtual bool RequireComplexPasswordCharacters(int companyId) => true;

    public virtual int GetPasswordExpirationDays(int companyId) => 90;

    public virtual int GetMaxFailedLoginAttempts(int companyId) => 5;

    public virtual int GetLockoutDurationMinutes(int companyId) => 15;

    public virtual int GetSingleUseTokenValidityMinutes(int companyId) => 60;

    public virtual long GetMaxFileUploadSizeBytes(int companyId) => 10 * 1024 * 1024; 

    public virtual (bool IsValid, string Reason) ValidatePasswordComplexity(string password, int companyId)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return (false, "La contraseña no puede estar vacía.");
        }

        int minLength = GetMinimumPasswordLength(companyId);
        if (password.Length < minLength)
        {
            return (false, $"La contraseña debe contener al menos {minLength} caracteres.");
        }

        if (RequireComplexPasswordCharacters(companyId))
        {
            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));

            if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
            {
                return (false, "La contraseña debe incluir al menos una letra mayúscula, una minúscula, un dígito numérico y un carácter especial.");
            }
        }

        return (true, "Contraseña cumple con las directivas de seguridad corporativa.");
    }

    public virtual (bool IsValid, string Reason) ValidateFileUpload(string fileName, long fileSizeBytes, string contentType, int companyId)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return (false, "El nombre del archivo no puede ser nulo o vacío.");
        }

        if (fileSizeBytes <= 0)
        {
            return (false, "El archivo proporcionado no contiene bytes válidos.");
        }

        long maxSize = GetMaxFileUploadSizeBytes(companyId);
        if (fileSizeBytes > maxSize)
        {
            long maxMb = maxSize / (1024 * 1024);
            return (false, $"El archivo excede el tamaño máximo permitido de {maxMb} MB.");
        }

        var forbiddenExtensions = new[] { ".exe", ".bat", ".cmd", ".sh", ".msi", ".dll", ".ps1", ".vbs" };
        string ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (forbiddenExtensions.Contains(ext))
        {
            return (false, $"La extensión de archivo '{ext}' no está permitida por políticas de seguridad corporativa.");
        }

        return (true, "Archivo aprobado para almacenamiento y procesamiento.");
    }

    public virtual (bool IsValid, string Reason) ValidateEmailNotificationDispatch(string recipientEmails, string subject, int companyId)
    {
        if (string.IsNullOrWhiteSpace(recipientEmails))
        {
            return (false, "Se debe especificar al menos una dirección de correo electrónico destinataria.");
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            return (false, "El asunto del correo no puede estar vacío.");
        }

        var emails = recipientEmails.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        foreach (var email in emails)
        {
            if (!emailRegex.IsMatch(email))
            {
                return (false, $"La dirección de correo '{email}' no tiene un formato válido.");
            }
        }

        return (true, "Destinatarios y formato de correo verificados exitosamente.");
    }
}

public class StrictProfileCorporateSecurityAndUserCredentialsPolicy : DefaultCorporateSecurityAndUserCredentialsPolicy
{
    public override int GetMinimumPasswordLength(int companyId) => 12;

    public override bool RequireComplexPasswordCharacters(int companyId) => true;

    public override int GetPasswordExpirationDays(int companyId) => 60; 

    public override int GetMaxFailedLoginAttempts(int companyId) => 3; 

    public override int GetLockoutDurationMinutes(int companyId) => 30; 

    public override int GetSingleUseTokenValidityMinutes(int companyId) => 30; 

    public override long GetMaxFileUploadSizeBytes(int companyId) => 25 * 1024 * 1024; 

    public override (bool IsValid, string Reason) ValidatePasswordComplexity(string password, int companyId)
    {
        var baseResult = base.ValidatePasswordComplexity(password, companyId);
        if (!baseResult.IsValid)
            return baseResult;

        if (password.Contains("1234") || password.Contains("abcd") || password.ToLowerInvariant().Contains("vortex"))
        {
            return (false, "La contraseña no debe contener secuencias obvias ni palabras clave del sistema.");
        }

        return (true, "Contraseña validada con estándares de alta seguridad.");
    }

    public override (bool IsValid, string Reason) ValidateFileUpload(string fileName, long fileSizeBytes, string contentType, int companyId)
    {
        var baseResult = base.ValidateFileUpload(fileName, fileSizeBytes, contentType, companyId);
        if (!baseResult.IsValid)
            return baseResult;

        var allowedExtensions = new[] { ".pdf", ".png", ".jpg", ".jpeg", ".xlsx", ".csv", ".xml", ".zip", ".docx" };
        string ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(ext))
        {
            return (false, $"La extensión '{ext}' no está en la lista blanca de documentos autorizados para el tenant corporativo.");
        }

        return (true, "Archivo validado bajo protocolo de alta seguridad.");
    }
}
