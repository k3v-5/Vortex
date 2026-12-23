namespace Vortex.Domain.Policies;

public interface ICorporateSecurityAndUserCredentialsPolicy
{
        int GetMinimumPasswordLength(int companyId);

        bool RequireComplexPasswordCharacters(int companyId);

        int GetPasswordExpirationDays(int companyId);

        int GetMaxFailedLoginAttempts(int companyId);

        int GetLockoutDurationMinutes(int companyId);

        int GetSingleUseTokenValidityMinutes(int companyId);

        long GetMaxFileUploadSizeBytes(int companyId);

        (bool IsValid, string Reason) ValidatePasswordComplexity(string password, int companyId);

        (bool IsValid, string Reason) ValidateFileUpload(string fileName, long fileSizeBytes, string contentType, int companyId);

        (bool IsValid, string Reason) ValidateEmailNotificationDispatch(string recipientEmails, string subject, int companyId);
}
