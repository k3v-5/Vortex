using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateSecurityAndUserCredentialsService
{
    private static UserSecurityCredentialDto MapToCredentialDto(UserSecurityCredential c) => new(
        c.Id,
        c.CompanyId,
        c.UserId,
        c.Username,
        c.LastPasswordChangedUtc,
        c.PasswordExpiresAtUtc,
        c.FailedLoginAttempts,
        c.IsLockedOut,
        c.LockoutEndUtc,
        c.MustChangePasswordOnLogin,
        c.IsEmailConfirmed,
        c.Status,
        c.CreatedAtUtc
    );

    private static UserProfilePreferenceDto MapToProfileDto(UserProfilePreference p) => new(
        p.Id,
        p.CompanyId,
        p.UserId,
        p.Username,
        p.FullName,
        p.Email,
        p.PhoneNumber,
        p.MobileNumber,
        p.Extension,
        p.BaseLocation,
        p.JobTitle,
        p.AvatarUrl,
        p.ThemePalette,
        p.StatusColorPreset,
        p.TimeZoneId,
        p.PreferredLanguage,
        p.NotifyEmail,
        p.NotifySms,
        p.MinPurchaseApprovalLimit,
        p.MaxPurchaseApprovalLimit,
        p.CanModifyProfiles,
        p.CanModifyOrderAmounts,
        p.WorkshopWarehouseAccess,
        p.Observations,
        p.Status,
        p.CreatedAtUtc
    );

    private static SystemEmailNotificationMessageDto MapToEmailDto(SystemEmailNotificationMessage m) => new(
        m.Id,
        m.CompanyId,
        m.MessageTrackingId,
        m.SenderEmail,
        m.RecipientEmails,
        m.CcEmails,
        m.BccEmails,
        m.Subject,
        m.BodyHtml,
        m.HasAttachments,
        m.AttachmentFileNames,
        m.DeliveryStatus,
        m.SentAtUtc,
        m.SmtpResponseCode,
        m.ErrorMessage,
        m.SourceScreen,
        m.CreatedAtUtc
    );

    private static CorporateFileRepositoryItemDto MapToFileDto(CorporateFileRepositoryItem f) => new(
        f.Id,
        f.CompanyId,
        f.FileCode,
        f.FileName,
        f.OriginalFileName,
        f.ContentType,
        f.FileSizeBytes,
        f.StoragePathUri,
        f.Sha256Checksum,
        f.DestinationEntity,
        f.DestinationEntityId,
        f.Category,
        f.IsCompanyLogo,
        f.Status,
        f.CreatedAtUtc
    );

    private static CompanyShareholderRecordDto MapToShareholderDto(CompanyShareholderRecord s) => new(
        s.Id,
        s.CompanyId,
        s.ShareholderName,
        s.TaxIdRfc,
        s.PostalCode,
        s.Nationality,
        s.ParticipationPercentage,
        s.SharesCount,
        s.CapitalContribution,
        s.IsLegalRepresentative,
        s.Status,
        s.CreatedAtUtc
    );

    private static CorporateBranchBaseLocationDto MapToBranchDto(CorporateBranchBaseLocation b) => new(
        b.Id,
        b.CompanyId,
        b.BaseCode,
        b.BaseName,
        b.OperationalZone,
        b.StreetAddress,
        b.City,
        b.State,
        b.Country,
        b.PostalCode,
        b.ContactPhone,
        b.CoordinatorName,
        b.DisplayOrder,
        b.Status,
        b.CreatedAtUtc
    );
}
