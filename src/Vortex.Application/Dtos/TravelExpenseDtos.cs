using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record TravelExpenseAdvanceDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string VehicleUnitCode,
    string TrailerNumber,
    string TripAssignmentFolio,
    string OriginCity,
    string DestinationCity,
    int EstimatedTripDays,
    decimal RequestedAmount,
    decimal AuthorizedAmount,
    decimal DisbursedAmount,
    decimal TotalVoucherExpenses,
    decimal TotalDeductibleAmount,
    decimal TotalNonDeductibleAmount,
    decimal BalanceDifference,
    TravelExpenseStatus Status,
    DateTime DepartureDateUtc,
    DateTime EstimatedReturnDateUtc,
    DateTime? ActualReturnDateUtc,
    string Purpose,
    bool RequiresDualAuthorization,
    string FirstAuthorizer,
    string SecondAuthorizer,
    DateTime? AuthorizationTimestampUtc,
    string DigitalSignatureSha256,
    string Notes,
    DateTime CreatedAtUtc,
    IReadOnlyList<TravelExpenseDisbursementDto> Disbursements,
    IReadOnlyList<TravelExpenseExpenseVoucherDto> ExpenseVouchers
);

public record CreateTravelExpenseAdvanceRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string VehicleUnitCode,
    string TrailerNumber,
    string TripAssignmentFolio,
    string OriginCity,
    string DestinationCity,
    int EstimatedTripDays,
    decimal RequestedAmount,
    DateTime DepartureDateUtc,
    DateTime EstimatedReturnDateUtc,
    string Purpose,
    string Notes
);

public record AuthorizeTravelExpenseAdvanceRequest(
    decimal AuthorizedAmount,
    string FirstAuthorizer,
    string? SecondAuthorizer,
    string? Notes
);

public record TravelExpenseDisbursementDto(
    int Id,
    int CompanyId,
    int TravelExpenseAdvanceId,
    string DisbursementFolio,
    DisbursementMethod PaymentMethod,
    string BankKey,
    string BankAccountNumber,
    decimal DisbursedAmount,
    DateTime DisbursementDateUtc,
    string TransactionReference,
    string DisbursedBy,
    string Notes
);

public record CreateTravelExpenseDisbursementRequest(
    DisbursementMethod PaymentMethod,
    string BankKey,
    string BankAccountNumber,
    decimal DisbursedAmount,
    string TransactionReference,
    string DisbursedBy,
    string Notes
);

public record VoucherTaxDetailDto(
    string TaxType,
    decimal TaxRate,
    decimal BaseAmount,
    decimal TaxAmount
);

public record TravelExpenseExpenseVoucherDto(
    int Id,
    int CompanyId,
    int TravelExpenseAdvanceId,
    string ExpenseConceptCode,
    string ExpenseConceptName,
    TravelExpenseCategory Category,
    ExpenseDocumentType DocumentType,
    string DocumentFolio,
    string VendorRfc,
    string VendorName,
    DateTime ExpenseDateUtc,
    decimal SubtotalAmount,
    decimal TaxAmount,
    decimal TotalAmount,
    bool IsDeductible,
    string NonDeductibleReason,
    string FiscalUuid,
    string XmlVerificationStatus,
    VerificationStatus OperationalVerificationStatus,
    string OperationalVerifiedBy,
    DateTime? OperationalVerifiedAtUtc,
    VerificationStatus AccountingVerificationStatus,
    string AccountingVerifiedBy,
    DateTime? AccountingVerifiedAtUtc,
    string Notes,
    IReadOnlyList<VoucherTaxDetailDto> Taxes
);

public record RegisterTravelExpenseVoucherRequest(
    string ExpenseConceptCode,
    string ExpenseConceptName,
    TravelExpenseCategory Category,
    ExpenseDocumentType DocumentType,
    string DocumentFolio,
    string VendorRfc,
    string VendorName,
    DateTime ExpenseDateUtc,
    decimal SubtotalAmount,
    decimal TaxAmount,
    decimal TotalAmount,
    bool IsDeductible,
    string? NonDeductibleReason,
    string? FiscalUuid,
    string? Notes,
    List<VoucherTaxDetailDto>? Taxes
);

public record VerifyVoucherOperationalRequest(
    bool Approved,
    string VerifiedBy,
    string? RejectionReason
);

public record VerifyVoucherAccountingRequest(
    bool Approved,
    string VerifiedBy,
    bool IsDeductibleSat,
    string? NonDeductibleReason
);

public record LiquidateTravelExpenseAdvanceRequest(
    DateTime ActualReturnDateUtc,
    string LiquidatedBy,
    string? Notes
);

public record TravelExpenseConceptPolicyDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    TravelExpenseCategory Category,
    decimal DailyCapAmount,
    bool RequiresFiscalInvoice,
    string AccountingAccountCode,
    bool IsActive
);

public record TravelExpenseDashboardSummaryDto(
    int TotalAdvancesRequested,
    int TotalAdvancesAuthorized,
    int TotalAdvancesDisbursed,
    int TotalAdvancesInReconciliation,
    int TotalAdvancesLiquidated,
    decimal TotalAmountDisbursed,
    decimal TotalAmountVouchersSubmitted,
    decimal TotalAmountDeductible,
    decimal TotalAmountNonDeductible,
    decimal TotalOutstandingBalance,
    string ActivePolicyName,
    decimal DailyPerDiemCap,
    decimal MaxNonDeductiblePercentage
);
