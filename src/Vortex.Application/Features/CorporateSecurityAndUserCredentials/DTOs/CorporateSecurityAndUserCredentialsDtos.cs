namespace Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;

public record CorporateSecurityKpiDto(
    int TotalActiveUsers,
    int LockedOutAccountsCount,
    int PendingPasswordRotationsCount,
    int EmailsSentTodayCount,
    int TotalRepositoryFilesCount,
    int TotalShareholdersCount,
    int ActiveBranchesCount,
    decimal StorageUsedMb
);

public record UserSecurityCredentialDto(
    int Id,
    int CompanyId,
    int UserId,
    string Username,
    DateTime LastPasswordChangedUtc,
    DateTime PasswordExpiresAtUtc,
    int FailedLoginAttempts,
    bool IsLockedOut,
    DateTime? LockoutEndUtc,
    bool MustChangePasswordOnLogin,
    bool IsEmailConfirmed,
    string Status,
    DateTime CreatedAtUtc
);

public record ChangePasswordRequest(
    int UserId,
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword,
    int CompanyId
);

public record AdminResetPasswordRequest(
    int UserId,
    string TemporaryPassword,
    bool RequireChangeOnNextLogin,
    int CompanyId
);

public record GenerateSingleUseTokenRequest(
    int UserId,
    string TokenType,
    string Email,
    int CompanyId
);

public record ValidateSingleUseTokenRequest(
    int UserId,
    string Token,
    string TokenType,
    int CompanyId
);

public record TokenValidationResultDto(
    bool IsValid,
    string Message,
    int? UserId,
    string? Username,
    string? Email
);

public record ConfirmEmailRequest(
    int UserId,
    string Email,
    string ConfirmationToken,
    int CompanyId
);

public record UnlockAccountRequest(
    int UserId,
    int CompanyId,
    string Reason
);

public record UserProfilePreferenceDto(
    int Id,
    int CompanyId,
    int UserId,
    string Username,
    string FullName,
    string Email,
    string PhoneNumber,
    string MobileNumber,
    string Extension,
    string BaseLocation,
    string JobTitle,
    string AvatarUrl,
    string ThemePalette,
    string StatusColorPreset,
    string TimeZoneId,
    string PreferredLanguage,
    bool NotifyEmail,
    bool NotifySms,
    decimal MinPurchaseApprovalLimit,
    decimal MaxPurchaseApprovalLimit,
    bool CanModifyProfiles,
    bool CanModifyOrderAmounts,
    bool WorkshopWarehouseAccess,
    string Observations,
    string Status,
    DateTime CreatedAtUtc
);

public record UpdateUserProfilePreferenceRequest(
    int UserId,
    string FullName,
    string Email,
    string PhoneNumber,
    string MobileNumber,
    string Extension,
    string BaseLocation,
    string JobTitle,
    string AvatarUrl,
    string ThemePalette,
    string StatusColorPreset,
    string TimeZoneId,
    string PreferredLanguage,
    bool NotifyEmail,
    bool NotifySms,
    decimal MinPurchaseApprovalLimit,
    decimal MaxPurchaseApprovalLimit,
    string Observations,
    int CompanyId
);

public record SystemEmailNotificationMessageDto(
    int Id,
    int CompanyId,
    string MessageTrackingId,
    string SenderEmail,
    string RecipientEmails,
    string CcEmails,
    string BccEmails,
    string Subject,
    string BodyHtml,
    bool HasAttachments,
    string AttachmentFileNames,
    string DeliveryStatus,
    DateTime? SentAtUtc,
    string SmtpResponseCode,
    string ErrorMessage,
    string SourceScreen,
    DateTime CreatedAtUtc
);

public record SendEmailNotificationRequest(
    int CompanyId,
    string SenderEmail,
    string RecipientEmails,
    string CcEmails,
    string BccEmails,
    string Subject,
    string BodyHtml,
    bool HasAttachments,
    string AttachmentFileNames,
    string SourceScreen
);

public record EmailNotificationFilterRequest(
    int CompanyId,
    string? SearchText,
    string? DeliveryStatus,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc
);

public record CorporateFileRepositoryItemDto(
    int Id,
    int CompanyId,
    string FileCode,
    string FileName,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    string StoragePathUri,
    string Sha256Checksum,
    string DestinationEntity,
    int DestinationEntityId,
    string Category,
    bool IsCompanyLogo,
    string Status,
    DateTime CreatedAtUtc
);

public record RegisterFileRepositoryItemRequest(
    int CompanyId,
    string FileCode,
    string FileName,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    string StoragePathUri,
    string Sha256Checksum,
    string DestinationEntity,
    int DestinationEntityId,
    string Category,
    bool IsCompanyLogo
);

public record FileRepositoryFilterRequest(
    int CompanyId,
    string? SearchText,
    string? Category,
    string? DestinationEntity,
    int? DestinationEntityId
);

public record CompanyShareholderRecordDto(
    int Id,
    int CompanyId,
    string ShareholderName,
    string TaxIdRfc,
    string PostalCode,
    string Nationality,
    decimal ParticipationPercentage,
    int SharesCount,
    decimal CapitalContribution,
    bool IsLegalRepresentative,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateShareholderRecordRequest(
    int CompanyId,
    string ShareholderName,
    string TaxIdRfc,
    string PostalCode,
    string Nationality,
    decimal ParticipationPercentage,
    int SharesCount,
    decimal CapitalContribution,
    bool IsLegalRepresentative
);

public record UpdateShareholderRecordRequest(
    int Id,
    string ShareholderName,
    string TaxIdRfc,
    string PostalCode,
    string Nationality,
    decimal ParticipationPercentage,
    int SharesCount,
    decimal CapitalContribution,
    bool IsLegalRepresentative,
    string Status,
    int CompanyId
);

public record CorporateBranchBaseLocationDto(
    int Id,
    int CompanyId,
    string BaseCode,
    string BaseName,
    string OperationalZone,
    string StreetAddress,
    string City,
    string State,
    string Country,
    string PostalCode,
    string ContactPhone,
    string CoordinatorName,
    int DisplayOrder,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateCorporateBranchBaseLocationRequest(
    int CompanyId,
    string BaseCode,
    string BaseName,
    string OperationalZone,
    string StreetAddress,
    string City,
    string State,
    string Country,
    string PostalCode,
    string ContactPhone,
    string CoordinatorName,
    int DisplayOrder
);

public record UpdateCorporateBranchBaseLocationRequest(
    int Id,
    string BaseCode,
    string BaseName,
    string OperationalZone,
    string StreetAddress,
    string City,
    string State,
    string Country,
    string PostalCode,
    string ContactPhone,
    string CoordinatorName,
    int DisplayOrder,
    string Status,
    int CompanyId
);

public record CorporateGroupCompanyDto(
    int Id,
    string CompanyType,
    string CompanyName,
    bool SharesData,
    string Description
);

public record StatusColorDefinitionDto(
    int Id,
    string StatusName,
    string ColorHex,
    string Category
);
