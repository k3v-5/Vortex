using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TravelExpenseConceptLegacyDto(
    int Id,
    int CompanyId,
    string ConceptName,
    decimal TopeInter,
    decimal TopeTransCar,
    bool RequiresReceipt,
    bool BreakDownTaxes,
    bool IsReimbursement,
    bool IsExpenseRequest,
    bool IsPettyCash,
    bool RelateToOperatorAccountingAccount,
    int? AccountingAccountId,
    string AccountingAccountCode,
    string AccountingAccountName,
    bool IsActive,
    DateTime CreatedAtUtc);

public record SaveTravelExpenseConceptLegacyRequest(
    int? Id,
    int CompanyId,
    string ConceptName,
    decimal TopeInter,
    decimal TopeTransCar,
    bool RequiresReceipt,
    bool BreakDownTaxes,
    bool IsReimbursement,
    bool IsExpenseRequest,
    bool IsPettyCash,
    bool RelateToOperatorAccountingAccount,
    int? AccountingAccountId,
    string? AccountingAccountCode,
    string? AccountingAccountName,
    bool IsActive = true,
    string? User = null);

public record StageViaticosDepositFromAdvanceRequest(
    int CompanyId,
    int TravelExpenseAdvanceId,
    int? WithdrawalBankAccountId,
    int DestinationBankId,
    string DestinationBankName,
    string? BeneficiaryBankAccount,
    string? BeneficiaryClabe,
    string? BeneficiaryCardNumber,
    decimal? OverrideAmount = null,
    string? User = null);

public record GenerateViaticosLayoutBatchLegacyRequest(
    int CompanyId,
    int WithdrawalBankAccountId,
    IReadOnlyList<int> DepositItemIds,
    bool ValidateSameCurrency = true,
    bool SendEmailNotifications = true,
    DateTime? ExecutionDateUtc = null,
    string? User = null);

public record ViaticosLayoutGeneratedBatchLegacyDto(
    TreasuryLayoutGeneratedBatchLegacyDto Batch,
    int NotificationsQueued);

public record ViaticosPolicyPrintItemDto(
    int DepositItemId,
    string Folio,
    int? LinkedJournalVoucherId,
    int? LinkedBankMovementId,
    string BeneficiaryName,
    decimal Amount,
    string Currency,
    string? ReferenceNumber,
    string? BatchToken,
    string Status);

public record MobileLinkedAppDeviceDto(
    int Id,
    int TelecomMobileAppAccessId,
    int WorkerId,
    string WorkerFullName,
    string ApplicationName,
    string DeviceIdentifier,
    string DeviceModel,
    bool IsLinked,
    DateTime LinkedAtUtc);

public record VortexMobileAccessDetailLegacyDto(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerNumber,
    string WorkerFullName,
    bool IsAccessGranted,
    string AppUsername,
    string UniqueDeviceToken,
    bool HasValidGuidToken,
    string LinkedDeviceSummary,
    DateTime? LastLoginUtc,
    string WhatsAppNotificationGroup,
    IReadOnlyList<MobileLinkedAppDeviceDto> LinkedDevices);

public record SaveVortexMobileAccessLegacyRequest(
    int CompanyId,
    int WorkerId,
    string? WorkerNumber,
    bool IsAccessGranted,
    string? AppUsername,
    string? AppPassword,
    string? WhatsAppNotificationGroup = null,
    bool AllowAutoGenerateMissingToken = false,
    string? User = null);

public record RegenerateMobileTokenResultDto(
    int Id,
    int WorkerId,
    string UniqueDeviceToken,
    bool IsAccessGranted);

public record UnlinkMobileDeviceResultDto(
    int WorkerId,
    int UnlinkedCount,
    string ResultCode);

public record SystemAboutInfoLegacyDto(
    int CompanyId,
    string ProductName,
    string BrandName,
    string CompanyBusinessName,
    string CompanyTradeName,
    string EnvironmentName,
    string Version,
    DateTime TimestampUtc);

public record SystemReleaseNoteLegacyDto(
    int Id,
    int CompanyId,
    string VersionNumber,
    string ReleaseTitle,
    string Summary,
    string ModuleTag,
    string ChangeType,
    string? VideoUrl,
    DateTime ReleasedAtUtc,
    bool IsPublished);

public record SaveSystemReleaseNoteLegacyRequest(
    int? Id,
    int CompanyId,
    string VersionNumber,
    string ReleaseTitle,
    string Summary,
    string ModuleTag,
    string ChangeType,
    string? VideoUrl = null,
    DateTime? ReleasedAtUtc = null,
    bool IsPublished = true,
    string? User = null);

public record UserPasswordUpdateContextLegacyDto(
    int UserId,
    int CompanyId,
    string Username,
    string ProfileName,
    bool IsAdminVortex,
    bool IsAdmin,
    string Email,
    bool IsEmailConfirmed,
    DateTime? EmailConfirmedAtUtc,
    string PrimaryAllowedDomains);

public record UpdatePasswordLegacyRequest(
    int CompanyId,
    int TargetUserId,
    int? ActorUserId,
    bool IsActorAdmin,
    bool IsActorAdminVortex,
    string? CurrentPassword,
    string NewPassword,
    string ConfirmPassword,
    string? User = null);

public record UpdatePasswordLegacyResultDto(
    int UserId,
    string Username,
    string ProfileName,
    DateTime UpdatedAtUtc,
    string Message);

public record SendEmailDomainConfirmationRequest(
    int CompanyId,
    int UserId,
    string Email,
    string? CallbackBaseUrl = null,
    string? User = null);

public record EmailDomainConfirmationResultDto(
    int UserId,
    string Email,
    string NotificationTrackingId,
    string Token,
    DateTime ExpiresAtUtc,
    string Message);

public record ConfirmEmailByTokenRequest(
    int CompanyId,
    int UserId,
    string Token);
