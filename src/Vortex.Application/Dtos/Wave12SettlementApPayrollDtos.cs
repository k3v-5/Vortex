using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record CancelTripLiquidationWave12Request(
    int CompanyId,
    int TripAdvanceRequestId,
    string CancellationReason,
    bool IsDeauthorization = false,
    bool HasLinkedBankDeposit = false,
    string PerformedBy = "SYSTEM");

public record TripBitacoraExceptionWave12Request(
    int CompanyId,
    int TripAdvanceRequestId,
    string ExceptionReason,
    decimal? RoundingAdjustmentAmount = null,
    string PerformedBy = "SYSTEM");

public record VendorInvoiceUnlinkReasonWave12Request(
    int CompanyId,
    int VendorPayableInvoiceId,
    string UnlinkReason,
    string Observations = "",
    bool RemoveInvoice = false,
    string PerformedBy = "SYSTEM");

public record LinkPurchaseOrderInvoiceWave12Request(
    int CompanyId,
    int PurchaseOrderId,
    int VendorPayableInvoiceId,
    bool AccountingPeriodIsOpen = true,
    string PerformedBy = "SYSTEM");

public record ManagePurchasePaymentComplementWave12Request(
    int CompanyId,
    int VendorPayableInvoiceId,
    string PaymentComplementUuid,
    decimal PaidAmount,
    bool IsRemove = false,
    string PerformedBy = "SYSTEM");

public record ManagePayrollMultiIncidentsWave12Request(
    int CompanyId,
    int EmployeeId,
    string IncidentType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal DeductionOrBonusAmount,
    string Comments = "",
    bool IsDelete = false,
    int? IncidentId = null,
    string PerformedBy = "SYSTEM");

public record UpdateOperatorTripWageWave12Request(
    int CompanyId,
    int AssignmentOrderId,
    decimal NewOperatorWageAmount,
    string PerformedBy = "SYSTEM");
