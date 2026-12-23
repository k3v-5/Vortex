using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class UserGovernanceLegacyService
{
    private static UserLegacyListItemDto MapListItemDto(
        UserLegacyAccountProfile p,
        UserLegacySecurityExtension? s) => new(
        p.UserId,
        p.CompanyId,
        p.Username,
        p.FullName,
        p.Email,
        p.IsEmailConfirmed,
        p.ProfileName,
        p.ProfileRoleId,
        p.BaseLocationId,
        p.RelatedEmployeeId,
        p.MinPurchaseAmount,
        p.MaxPurchaseAmount,
        p.PasswordExpiresAtUtc,
        s?.IsAdminVortex ?? false,
        s?.IsExternalUser ?? false,
        s?.ExternalUserType ?? string.Empty,
        p.Status);

    private static UserLegacyV2DetailDto MapDetailDto(
        UserLegacyAccountProfile p,
        UserLegacySecurityExtension? s,
        UserLegacyDispatchAndFleetFlags? d,
        UserLegacyFinancePermissionFlags? f,
        UserLegacyBillingAndAutoReportFlags? b) => new(
        p.UserId,
        p.CompanyId,
        p.Username,
        p.FullName,
        p.Email,
        p.IsEmailConfirmed,
        p.EmailConfirmedAtUtc,
        p.ProfileRoleId,
        p.ProfileName,
        s?.OptionsProfileName ?? string.Empty,
        p.BaseLocationId,
        p.RelatedEmployeeId,
        p.MinPurchaseAmount,
        p.MaxPurchaseAmount,
        p.MinPurchaseOrderAuth,
        p.MaxPurchaseOrderAuth,
        p.PasswordExpiresAtUtc,
        s?.IsTemporaryPassword ?? false,
        s?.IsAdminVortex ?? false,
        s?.IsVortexUser ?? false,
        s?.IsExternalUser ?? false,
        s?.ExternalUserType ?? string.Empty,
        s?.ExternalProviderId,
        s?.ExternalOwnerId,
        s?.ExternalClientId,
        s?.Phone ?? string.Empty,
        s?.Extension ?? string.Empty,
        s?.MobilePhone ?? string.Empty,
        s?.LanguageId ?? 1,
        s?.MobileAccessMode ?? 0,
        s?.IsMobileAiEnabled ?? false,
        s?.Observations ?? string.Empty,
        p.Status,
        d == null ? DefaultDispatchFlags() : new UserOperationalFlagsPayload(
            d.OthersAccess, d.WorkshopAccess, d.ReceiveCashierAccess, d.MasterMaintenance, d.MasterBitacora,
            d.CanAddRouteSegments, d.CanEditBookingReference, d.CanModifyRouteStart, d.CanReturnTripFromHistory,
            d.CanCaptureDamageComments, d.CanAuthorizeScheduledTrip, d.CanAssignAgreementPendingOrders,
            d.CanViewOrderPendingOrders, d.CanRelateFuelLoadBitacora, d.CanSkipFuelSlipBitacoraValidation,
            d.CanEditFuelSlips, d.CanSafetyAccess, d.CanOnlyPartnersAccess, d.CanDiningAccess),
        f == null ? DefaultFinanceFlags() : new UserFinanceFlagsPayload(
            f.CanModifyOrderAmount, f.CanModifyOrderDetails, f.CanModifySettlementCheck, f.CanRemoveProviderReference,
            f.CanDeactivateBeneficiaries, f.CanViewInactiveAgreements, f.CanModifyInactiveAgreements, f.CanSettleTrips,
            f.CanModifyTransfer, f.CanModifyAgreementAmount, f.CanCancelTreasuryLayout, f.CanUploadDuplicateSale,
            f.CanViewSaleAmountInOrder, f.CanAuthorizePurchaseOrder, f.CanViewDeletedSettlements, f.CanViewExpenses,
            f.CanModifyPayrollWithReceipts, f.CanDeletePayrollReceipts),
        b == null ? DefaultBillingFlags() : new UserBillingAutoReportPayload(
            b.CanReleaseTripMc, b.CanReleaseTripCxc, b.CanCaptureInvoiceObs, b.CanMarkTripsSettled,
            b.CanEditContraReceiptDate, b.CanModifyWorkerTermination, b.CanModifyOperatorPayAmount,
            b.CanAuthorizeAutoReports, b.CanFollowTickets, b.NotifyOnLogin, b.UsdB1, b.MxnB1,
            b.SettlementSummaryB1, b.AutoReportRecipientEmails, b.AutoReportCcEmails, b.AutoReportBccEmails));

    private static UserAlertSettingDto MapAlertDto(UserAlertConfigurationRecord x) => new(
        x.Id, x.CompanyId, x.UserId, x.AlertId, x.AlertCode, x.AlertName, x.IsEnabled, x.ParameterValue);

    private static UserRuleOverrideDto MapRuleDto(UserBusinessRuleOverrideRecord x) => new(
        x.Id, x.CompanyId, x.UserId, x.RuleId, x.RuleCode, x.RuleDescription, x.MenuOption, x.IsEnabled);

    private static UserNotificationChannelDto MapNotificationDto(UserNotificationChannelRecord x) => new(
        x.Id, x.CompanyId, x.UserId, x.NotificationId, x.ChannelMedium, x.Description, x.IsEnabled);

    private static UserAutoReportSubscriptionDto MapAutoReportDto(UserAutoReportSubscriptionRecord x) => new(
        x.Id, x.CompanyId, x.UserId, x.AutoReportId, x.ReportName, x.RecipientTo, x.Status);
}
