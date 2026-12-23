using System;

namespace Vortex.Application.Dtos;

public record ReopenTripOrEditDatesWave18Request(
    int CompanyId,
    int TripLogId,
    bool IsInvoiced,
    DateTime NewStartDateUtc,
    DateTime? NewEndDateUtc,
    string? NewOperatorName = null,
    string? Reason = null);

public record ImssSuaMovementWave18Request(
    int CompanyId,
    int WorkerId,
    string WorkerFullName,
    string MovementKind,
    string Ssn,
    decimal IntegratedDailySalary);

public record WorkshopKioskTaskKitWave18Request(
    int CompanyId,
    int WorkOrderId,
    int TaskId,
    decimal? Quantity,
    decimal AvailableStock,
    string Description);

public record WorkshopInvoiceCxpReconcileWave18Request(
    int CompanyId,
    int WorkOrderId,
    int? SelectedInvoiceOrCxpId,
    bool Unlink);

public record QuickCreateTicketWave18Request(
    int CompanyId,
    string Title,
    string Description,
    string Priority = "Media");

public record FreightOrderAttachmentManageWave18Request(
    int CompanyId,
    int FreightOrderId,
    string ActionType,
    string? FileName = null,
    int? AttachmentId = null);

public record UserBankAccountPermissionWave18Request(
    int CompanyId,
    int BankAccountId,
    string TargetUserName,
    bool GrantAccess);

public record AuthorizeSavingsLoanWave18Request(
    int CompanyId,
    int LoanId,
    bool Approve,
    string? Reason = null);

public record TireConditionItemWave18Dto(
    int ConditionId,
    string ConditionCode,
    string ConditionName,
    bool IsActive);

public record ManagePricingQuoteOrAgreementWave18Request(
    int CompanyId,
    string ActionType,
    int? QuoteOrAgreementId,
    string CustomerOrOrigin,
    string DestinationName,
    decimal BaseRateAmount);
