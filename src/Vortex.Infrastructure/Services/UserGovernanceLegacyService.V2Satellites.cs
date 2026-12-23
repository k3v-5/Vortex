using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class UserGovernanceLegacyService
{
    private async Task UpsertV2SatellitesAsync(
        SaveUserLegacyV2Request request,
        int userId,
        int? resolvedRoleId,
        string? passwordHash,
        DateTime expiresAt,
        string actor,
        CancellationToken ct)
    {
        var profile = await _db.UserLegacyAccountProfiles.IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UserId == userId && !p.IsDeleted, ct);
        if (profile == null)
        {
            profile = new UserLegacyAccountProfile { CompanyId = request.CompanyId, UserId = userId, CreatedAtUtc = DateTime.UtcNow, CreatedBy = actor };
            _db.UserLegacyAccountProfiles.Add(profile);
        }

        profile.Username = request.Username.Trim();
        profile.FullName = request.FullName.Trim();
        profile.Email = request.Email.Trim();
        profile.ProfileRoleId = resolvedRoleId;
        profile.ProfileName = request.ProfileName.Trim();
        profile.BaseLocationId = request.BaseLocationId;
        profile.RelatedEmployeeId = request.RelatedEmployeeId;
        profile.MinPurchaseAmount = request.MinPurchaseAmount;
        profile.MaxPurchaseAmount = request.MaxPurchaseAmount;
        profile.MinPurchaseOrderAuth = request.MinPurchaseOrderAuth;
        profile.MaxPurchaseOrderAuth = request.MaxPurchaseOrderAuth;
        profile.PasswordExpiresAtUtc = expiresAt;
        profile.Status = "ACTIVO";
        profile.UpdatedAtUtc = DateTime.UtcNow;
        profile.UpdatedBy = actor;

        await UpsertV2SecurityExtensionAsync(request, userId, passwordHash, actor, ct);
        await UpsertV2DispatchFlagsAsync(request, userId, actor, ct);
        await UpsertV2FinanceFlagsAsync(request, userId, actor, ct);
        await UpsertV2BillingFlagsAsync(request, userId, actor, ct);

        if (passwordHash != null)
        {
            _db.UserPasswordHistoryLogs.Add(new UserPasswordHistoryLog
            {
                CompanyId = request.CompanyId,
                UserId = userId,
                Username = profile.Username,
                PasswordHash = passwordHash,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            });
        }

        await _db.SaveChangesAsync(ct);
    }

    private async Task UpsertV2SecurityExtensionAsync(
        SaveUserLegacyV2Request r,
        int userId,
        string? passwordHash,
        string actor,
        CancellationToken ct)
    {
        var sec = await _db.UserLegacySecurityExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == r.CompanyId && s.UserId == userId && !s.IsDeleted, ct);
        if (sec == null)
        {
            sec = new UserLegacySecurityExtension { CompanyId = r.CompanyId, UserId = userId, CreatedAtUtc = DateTime.UtcNow, CreatedBy = actor };
            _db.UserLegacySecurityExtensions.Add(sec);
        }

        if (passwordHash != null) sec.PasswordHash = passwordHash;
        sec.IsTemporaryPassword = r.IsTemporaryPassword;
        sec.IsAdminVortex = r.IsAdminVortex;
        sec.IsVortexUser = r.IsVortexUser;
        sec.IsExternalUser = r.IsExternalUser;
        sec.ExternalUserType = r.IsExternalUser ? r.ExternalUserType.Trim() : string.Empty;
        sec.ExternalProviderId = r.IsExternalUser ? r.ExternalProviderId : null;
        sec.ExternalOwnerId = r.IsExternalUser ? r.ExternalOwnerId : null;
        sec.ExternalClientId = r.IsExternalUser ? r.ExternalClientId : null;
        sec.OptionsProfileName = r.OptionsProfileName.Trim();
        sec.Phone = r.Phone.Trim();
        sec.Extension = r.Extension.Trim();
        sec.MobilePhone = r.MobilePhone.Trim();
        sec.LanguageId = r.LanguageId > 0 ? r.LanguageId : 1;
        sec.MobileAccessMode = r.MobileAccessMode;
        sec.IsMobileAiEnabled = r.IsMobileAiEnabled;
        sec.Observations = r.Observations.Trim();
        sec.UpdatedAtUtc = DateTime.UtcNow;
        sec.UpdatedBy = actor;
    }

    private async Task UpsertV2DispatchFlagsAsync(SaveUserLegacyV2Request r, int userId, string actor, CancellationToken ct)
    {
        var d = await _db.UserLegacyDispatchAndFleetFlags.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == r.CompanyId && x.UserId == userId && !x.IsDeleted, ct);
        if (d == null)
        {
            d = new UserLegacyDispatchAndFleetFlags { CompanyId = r.CompanyId, UserId = userId, CreatedBy = actor };
            _db.UserLegacyDispatchAndFleetFlags.Add(d);
        }

        var f = r.DispatchFlags;
        d.OthersAccess = f.OthersAccess;
        d.WorkshopAccess = f.WorkshopAccess;
        d.ReceiveCashierAccess = f.ReceiveCashierAccess;
        d.MasterMaintenance = f.MasterMaintenance;
        d.MasterBitacora = f.MasterBitacora;
        d.CanAddRouteSegments = f.CanAddRouteSegments;
        d.CanEditBookingReference = f.CanEditBookingReference;
        d.CanModifyRouteStart = f.CanModifyRouteStart;
        d.CanReturnTripFromHistory = f.CanReturnTripFromHistory;
        d.CanCaptureDamageComments = f.CanCaptureDamageComments;
        d.CanAuthorizeScheduledTrip = f.CanAuthorizeScheduledTrip;
        d.CanAssignAgreementPendingOrders = f.CanAssignAgreementPendingOrders;
        d.CanViewOrderPendingOrders = f.CanViewOrderPendingOrders;
        d.CanRelateFuelLoadBitacora = f.CanRelateFuelLoadBitacora;
        d.CanSkipFuelSlipBitacoraValidation = f.CanSkipFuelSlipBitacoraValidation;
        d.CanEditFuelSlips = f.CanEditFuelSlips;
        d.CanSafetyAccess = f.CanSafetyAccess;
        d.CanOnlyPartnersAccess = f.CanOnlyPartnersAccess;
        d.CanDiningAccess = f.CanDiningAccess;
        d.UpdatedAtUtc = DateTime.UtcNow;
        d.UpdatedBy = actor;
    }

    private async Task UpsertV2FinanceFlagsAsync(SaveUserLegacyV2Request r, int userId, string actor, CancellationToken ct)
    {
        var f = await _db.UserLegacyFinancePermissionFlags.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == r.CompanyId && x.UserId == userId && !x.IsDeleted, ct);
        if (f == null)
        {
            f = new UserLegacyFinancePermissionFlags { CompanyId = r.CompanyId, UserId = userId, CreatedBy = actor };
            _db.UserLegacyFinancePermissionFlags.Add(f);
        }

        var p = r.FinanceFlags;
        f.CanModifyOrderAmount = p.CanModifyOrderAmount;
        f.CanModifyOrderDetails = p.CanModifyOrderDetails;
        f.CanModifySettlementCheck = p.CanModifySettlementCheck;
        f.CanRemoveProviderReference = p.CanRemoveProviderReference;
        f.CanDeactivateBeneficiaries = p.CanDeactivateBeneficiaries;
        f.CanViewInactiveAgreements = p.CanViewInactiveAgreements;
        f.CanModifyInactiveAgreements = p.CanModifyInactiveAgreements;
        f.CanSettleTrips = p.CanSettleTrips;
        f.CanModifyTransfer = p.CanModifyTransfer;
        f.CanModifyAgreementAmount = p.CanModifyAgreementAmount;
        f.CanCancelTreasuryLayout = p.CanCancelTreasuryLayout;
        f.CanUploadDuplicateSale = p.CanUploadDuplicateSale;
        f.CanViewSaleAmountInOrder = p.CanViewSaleAmountInOrder;
        f.CanAuthorizePurchaseOrder = p.CanAuthorizePurchaseOrder;
        f.CanViewDeletedSettlements = p.CanViewDeletedSettlements;
        f.CanViewExpenses = p.CanViewExpenses;
        f.CanModifyPayrollWithReceipts = p.CanModifyPayrollWithReceipts;
        f.CanDeletePayrollReceipts = p.CanDeletePayrollReceipts;
        f.UpdatedAtUtc = DateTime.UtcNow;
        f.UpdatedBy = actor;
    }

    private async Task UpsertV2BillingFlagsAsync(SaveUserLegacyV2Request r, int userId, string actor, CancellationToken ct)
    {
        var b = await _db.UserLegacyBillingAndAutoReportFlags.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == r.CompanyId && x.UserId == userId && !x.IsDeleted, ct);
        if (b == null)
        {
            b = new UserLegacyBillingAndAutoReportFlags { CompanyId = r.CompanyId, UserId = userId, CreatedBy = actor };
            _db.UserLegacyBillingAndAutoReportFlags.Add(b);
        }

        var p = r.BillingAutoReportFlags;
        b.CanReleaseTripMc = p.CanReleaseTripMc;
        b.CanReleaseTripCxc = p.CanReleaseTripCxc;
        b.CanCaptureInvoiceObs = p.CanCaptureInvoiceObs;
        b.CanMarkTripsSettled = p.CanMarkTripsSettled;
        b.CanEditContraReceiptDate = p.CanEditContraReceiptDate;
        b.CanModifyWorkerTermination = p.CanModifyWorkerTermination;
        b.CanModifyOperatorPayAmount = p.CanModifyOperatorPayAmount;
        b.CanAuthorizeAutoReports = p.CanAuthorizeAutoReports;
        b.CanFollowTickets = p.CanFollowTickets;
        b.NotifyOnLogin = p.NotifyOnLogin;
        b.UsdB1 = p.UsdB1;
        b.MxnB1 = p.MxnB1;
        b.SettlementSummaryB1 = p.SettlementSummaryB1;
        b.AutoReportRecipientEmails = p.AutoReportRecipientEmails.Trim();
        b.AutoReportCcEmails = p.AutoReportCcEmails.Trim();
        b.AutoReportBccEmails = p.AutoReportBccEmails.Trim();
        b.UpdatedAtUtc = DateTime.UtcNow;
        b.UpdatedBy = actor;
    }
}
