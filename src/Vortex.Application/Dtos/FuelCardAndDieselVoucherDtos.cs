using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record ElectronicFuelCardDto(
    int Id,
    int CompanyId,
    string CardNumber,
    string CardProvider,
    string CardAlias,
    int? AssignedOperatorId,
    string? AssignedOperatorName,
    string? AssignedUnitCode,
    string DedicatedAccountName,
    string CardStatus,
    decimal CreditLimit,
    decimal DailyLimit,
    decimal BalanceAvailable,
    DateTime? ExpirationDateUtc,
    DateTime? AssignmentDateUtc,
    string? TokenId,
    string? CardNotes,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateElectronicFuelCardRequest(
    string CardNumber,
    string CardProvider,
    string CardAlias,
    int? AssignedOperatorId,
    string? AssignedOperatorName,
    string? AssignedUnitCode,
    string DedicatedAccountName,
    decimal CreditLimit,
    decimal DailyLimit,
    DateTime? ExpirationDateUtc,
    string? CardNotes
);

public class CreateElectronicFuelCardValidator : AbstractValidator<CreateElectronicFuelCardRequest>
{
    public CreateElectronicFuelCardValidator()
    {
        RuleFor(x => x.CardNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CardProvider).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CreditLimit).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DailyLimit).GreaterThanOrEqualTo(0);
    }
}

public record AssignFuelCardRequest(
    int? AssignedOperatorId,
    string? AssignedOperatorName,
    string? AssignedUnitCode,
    string DedicatedAccountName
);

public class AssignFuelCardValidator : AbstractValidator<AssignFuelCardRequest>
{
    public AssignFuelCardValidator()
    {
        RuleFor(x => x.DedicatedAccountName).MaximumLength(100);
    }
}

public record UpdateFuelCardStatusRequest(
    string Status,
    string? Notes
);

public record DieselFuelVoucherDto(
    int Id,
    int CompanyId,
    string Folio,
    string VoucherType,
    DateTime VoucherDateUtc,
    int? TripAssignmentId,
    string? WaybillNumber,
    int OperatorId,
    string OperatorName,
    string TractorUnitCode,
    string? ReeferUnitCode,
    string FuelType,
    decimal AuthorizedLiters,
    decimal DispatchedLiters,
    decimal PricePerLiter,
    decimal TotalAmount,
    decimal CurrentOdometerKm,
    decimal PreviousOdometerKm,
    decimal EstimatedYieldKmPerLiter,
    int? FuelAgreementId,
    string? StationOrVendorName,
    string? StationLocation,
    string Status,
    string? AuthorizationToken,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    DateTime? DispatchedAtUtc,
    string? DispatchedBy,
    string? VoidReason,
    string SecurityVerificationDigest,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateDieselFuelVoucherRequest(
    string VoucherType,
    int? TripAssignmentId,
    string? WaybillNumber,
    int OperatorId,
    string OperatorName,
    string TractorUnitCode,
    string? ReeferUnitCode,
    string FuelType,
    decimal AuthorizedLiters,
    decimal PricePerLiter,
    decimal CurrentOdometerKm,
    decimal PreviousOdometerKm,
    int? FuelAgreementId,
    string? StationOrVendorName,
    string? StationLocation,
    string? AuthorizationToken
);

public class CreateDieselFuelVoucherValidator : AbstractValidator<CreateDieselFuelVoucherRequest>
{
    public CreateDieselFuelVoucherValidator()
    {
        RuleFor(x => x.VoucherType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TractorUnitCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FuelType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AuthorizedLiters).GreaterThan(0);
        RuleFor(x => x.PricePerLiter).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CurrentOdometerKm).GreaterThanOrEqualTo(0);
    }
}

public record AuthorizeDieselFuelVoucherRequest(
    string AuthorizationToken,
    string? Notes
);

public record DispatchDieselFuelVoucherRequest(
    decimal DispatchedLiters,
    decimal PricePerLiter,
    string? StationOrVendorName,
    string? StationLocation
);

public record VoidDieselFuelVoucherRequest(
    string VoidReason
);

public record FuelDispensationReconciliationDto(
    int Id,
    int CompanyId,
    string Folio,
    int DieselFuelVoucherId,
    string VoucherFolio,
    string FuelInvoiceUuid,
    string InvoiceSeriesAndFolio,
    DateTime InvoiceDateUtc,
    string VendorName,
    string VendorRfc,
    decimal InvoicedLiters,
    decimal InvoicedUnitPrice,
    decimal InvoicedTotalAmount,
    decimal VolumeVarianceLiters,
    decimal AmountVariance,
    string ReconciliationStatus,
    string? DiscrepancyReason,
    string? ReconciledBy,
    DateTime? ReconciledAtUtc,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateFuelDispensationReconciliationRequest(
    int DieselFuelVoucherId,
    string FuelInvoiceUuid,
    string InvoiceSeriesAndFolio,
    DateTime InvoiceDateUtc,
    string VendorName,
    string VendorRfc,
    decimal InvoicedLiters,
    decimal InvoicedUnitPrice,
    decimal InvoicedTotalAmount
);

public class CreateFuelDispensationReconciliationValidator : AbstractValidator<CreateFuelDispensationReconciliationRequest>
{
    public CreateFuelDispensationReconciliationValidator()
    {
        RuleFor(x => x.DieselFuelVoucherId).GreaterThan(0);
        RuleFor(x => x.FuelInvoiceUuid).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.VendorRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.InvoicedLiters).GreaterThan(0);
        RuleFor(x => x.InvoicedTotalAmount).GreaterThan(0);
    }
}

public record ManeuverYardVoucherDto(
    int Id,
    int CompanyId,
    string Folio,
    DateTime VoucherDateUtc,
    int? TripAssignmentId,
    string? WaybillNumber,
    string YardOrStationLocation,
    int? OperatorId,
    string? OperatorName,
    string CrewLeaderName,
    string ManeuverCategory,
    string Description,
    decimal RateAmount,
    decimal TaxAmount,
    decimal TotalPayable,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateManeuverYardVoucherRequest(
    int? TripAssignmentId,
    string? WaybillNumber,
    string YardOrStationLocation,
    int? OperatorId,
    string? OperatorName,
    string CrewLeaderName,
    string ManeuverCategory,
    string Description,
    decimal RateAmount,
    decimal TaxAmount
);

public class CreateManeuverYardVoucherValidator : AbstractValidator<CreateManeuverYardVoucherRequest>
{
    public CreateManeuverYardVoucherValidator()
    {
        RuleFor(x => x.YardOrStationLocation).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CrewLeaderName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ManeuverCategory).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.RateAmount).GreaterThanOrEqualTo(0);
    }
}

public record AuthorizeManeuverVoucherRequest(
    string? Notes
);

public record FuelCardVoucherAuditLogDto(
    int Id,
    int CompanyId,
    string EntityType,
    int EntityId,
    string Folio,
    string ActionType,
    DateTime EventTimestampUtc,
    string PerformedByUser,
    string DetailsJson,
    string SecurityVerificationDigest
);

public record FuelCardsAndVouchersSummaryDto(
    int TotalActiveCards,
    decimal TotalCreditAssigned,
    int TotalVouchersIssued,
    decimal TotalLitersAuthorized,
    decimal TotalFuelExpenseAmount,
    int PendingReconciliationsCount,
    int TotalManeuverVouchersCount,
    decimal TotalManeuversAmount,
    decimal ReconciliationCompliancePercentage
);
