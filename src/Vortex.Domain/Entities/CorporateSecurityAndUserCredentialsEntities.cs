using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("UserSecurityCredentials", Schema = "CorporateSecurity")]
public class UserSecurityCredential : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(100)]
    public string PasswordSalt { get; set; } = string.Empty;

    [MaxLength(50)]
    public string PasswordHashAlgorithm { get; set; } = "PBKDF2-SHA256";

    public DateTime LastPasswordChangedUtc { get; set; } = DateTime.UtcNow;

    public DateTime PasswordExpiresAtUtc { get; set; } = DateTime.UtcNow.AddDays(90);

    public int FailedLoginAttempts { get; set; }

    public bool IsLockedOut { get; set; }

    public DateTime? LockoutEndUtc { get; set; }

    [MaxLength(500)]
    public string SingleUseToken { get; set; } = string.Empty;

    [MaxLength(50)]
    public string SingleUseTokenType { get; set; } = "RESET_PASSWORD"; 

    public DateTime? TokenExpiresAtUtc { get; set; }

    public bool MustChangePasswordOnLogin { get; set; }

    public bool IsEmailConfirmed { get; set; } = true;

    [MaxLength(500)]
    public string EmailConfirmationToken { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";

    public DateTime? UpdatedAtUtc { get; set; }

    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("UserProfilePreferences", Schema = "CorporateSecurity")]
public class UserProfilePreference : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(30)]
    public string MobileNumber { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Extension { get; set; } = string.Empty;

    [MaxLength(100)]
    public string BaseLocation { get; set; } = "MATRIZ";

    [MaxLength(100)]
    public string JobTitle { get; set; } = string.Empty;

    [MaxLength(500)]
    public string AvatarUrl { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ThemePalette { get; set; } = "VTX-SYS-06-GLACIER"; 

    [MaxLength(50)]
    public string StatusColorPreset { get; set; } = "ESTANDAR"; 

    [MaxLength(50)]
    public string TimeZoneId { get; set; } = "America/Mexico_City";

    [MaxLength(10)]
    public string PreferredLanguage { get; set; } = "es-MX";

    public bool NotifyEmail { get; set; } = true;

    public bool NotifySms { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MinPurchaseApprovalLimit { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MaxPurchaseApprovalLimit { get; set; }

    public bool CanModifyProfiles { get; set; }

    public bool CanModifyOrderAmounts { get; set; }

    public bool WorkshopWarehouseAccess { get; set; }

    [MaxLength(500)]
    public string Observations { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";

    public DateTime? UpdatedAtUtc { get; set; }

    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("SystemEmailNotificationMessages", Schema = "CorporateSecurity")]
public class SystemEmailNotificationMessage : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(100)]
    public string MessageTrackingId { get; set; } = Guid.NewGuid().ToString("N");

    [Required]
    [MaxLength(200)]
    public string SenderEmail { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string RecipientEmails { get; set; } = string.Empty;

    [MaxLength(500)]
    public string CcEmails { get; set; } = string.Empty;

    [MaxLength(500)]
    public string BccEmails { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Subject { get; set; } = string.Empty;

    public string BodyHtml { get; set; } = string.Empty;

    public bool HasAttachments { get; set; }

    [MaxLength(1000)]
    public string AttachmentFileNames { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string DeliveryStatus { get; set; } = "ENVIADO"; 

    public DateTime? SentAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string SmtpResponseCode { get; set; } = "250 OK";

    [MaxLength(1000)]
    public string ErrorMessage { get; set; } = string.Empty;

    [MaxLength(100)]
    public string SourceScreen { get; set; } = "EnviaCorreo";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";

    public DateTime? UpdatedAtUtc { get; set; }

    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
