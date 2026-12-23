using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record TripCashAdvanceDisbursementDto(
    int Id,
    int CompanyId,
    string AdvanceNumber,
    int AssignmentOrderId,
    string TripReference,
    int OperatorId,
    string OperatorName,
    int? SecondaryOperatorId,
    string? SecondaryOperatorName,
    int ConceptId,
    string ConceptName,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string DisbursementMethod,
    string RecipientAccount,
    string RecipientBank,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    int? TreasuryDisbursementBatchId,
    string? BankReference,
    DateTime? BankDisbursedAtUtc,
    string? VoucherToken,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateTripCashAdvanceDisbursementRequest(
    int CompanyId,
    int AssignmentOrderId,
    string TripReference,
    int OperatorId,
    string OperatorName,
    int? SecondaryOperatorId,
    string? SecondaryOperatorName,
    int ConceptId,
    string ConceptName,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string DisbursementMethod,
    string RecipientAccount,
    string RecipientBank,
    string? Notes,
    decimal EstimatedFreightAmount
);

public class CreateTripCashAdvanceDisbursementRequestValidator : AbstractValidator<CreateTripCashAdvanceDisbursementRequest>
{
    public CreateTripCashAdvanceDisbursementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("Debe asociarse a una bitácora/viaje válido.");
        RuleFor(x => x.TripReference).NotEmpty().MaximumLength(100).WithMessage("La referencia de viaje es obligatoria.");
        RuleFor(x => x.OperatorId).GreaterThan(0).WithMessage("El ID de operador es obligatorio.");
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(150).WithMessage("El nombre de operador es requerido.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El monto del anticipo debe ser mayor a $0.00.");
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(10);
        RuleFor(x => x.DisbursementMethod).NotEmpty().MaximumLength(50);
    }
}

public record AuthorizeCashAdvanceRequest(
    int AdvanceId,
    bool Approve,
    string? RejectionReason,
    string AuthorizedBy
);

public class AuthorizeCashAdvanceRequestValidator : AbstractValidator<AuthorizeCashAdvanceRequest>
{
    public AuthorizeCashAdvanceRequestValidator()
    {
        RuleFor(x => x.AdvanceId).GreaterThan(0).WithMessage("AdvanceId inválido.");
        RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
        When(x => !x.Approve, () =>
        {
            RuleFor(x => x.RejectionReason).NotEmpty().MaximumLength(300)
                .WithMessage("Debe especificar el motivo del rechazo.");
        });
    }
}

public record TreasuryDisbursementBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    string BankCode,
    string OriginAccountNumber,
    decimal TotalAmount,
    int ItemCount,
    string Status,
    string GenerationToken,
    string GeneratedBy,
    DateTime GeneratedAtUtc,
    DateTime? ProcessedAtUtc,
    string? BankResponseFolio,
    string? LayoutPayload,
    string? Notes
);

public record GenerateTreasuryLayoutBatchRequest(
    int CompanyId,
    string BankCode,
    string OriginAccountNumber,
    List<int> AdvanceIds,
    string GeneratedBy,
    string? Notes
);

public class GenerateTreasuryLayoutBatchRequestValidator : AbstractValidator<GenerateTreasuryLayoutBatchRequest>
{
    public GenerateTreasuryLayoutBatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BankCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OriginAccountNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AdvanceIds).NotEmpty().WithMessage("Debe seleccionar al menos un anticipo para el lote.");
        RuleFor(x => x.GeneratedBy).NotEmpty().MaximumLength(100);
    }
}

public record ApplyBankDisbursementConfirmationRequest(
    int BatchId,
    string BankResponseFolio,
    DateTime ProcessedAtUtc,
    string UpdatedBy,
    string? Notes
);

public class ApplyBankDisbursementConfirmationRequestValidator : AbstractValidator<ApplyBankDisbursementConfirmationRequest>
{
    public ApplyBankDisbursementConfirmationRequestValidator()
    {
        RuleFor(x => x.BatchId).GreaterThan(0);
        RuleFor(x => x.BankResponseFolio).NotEmpty().MaximumLength(100);
        RuleFor(x => x.UpdatedBy).NotEmpty().MaximumLength(100);
    }
}

public record VendorSubcontractorAdvanceDto(
    int Id,
    int CompanyId,
    string AdvanceNumber,
    int VendorId,
    string VendorBusinessName,
    int? AssignmentOrderId,
    string? TripFolio,
    string BankName,
    string BankAccountNumber,
    string Clabe,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? AuthorizationToken,
    string? RejectionReason,
    string? BankDisbursementReference,
    string? Notes,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateVendorSubcontractorAdvanceRequest(
    int CompanyId,
    int VendorId,
    string VendorBusinessName,
    int? AssignmentOrderId,
    string? TripFolio,
    string BankName,
    string BankAccountNumber,
    string Clabe,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string? Notes
);

public class CreateVendorSubcontractorAdvanceRequestValidator : AbstractValidator<CreateVendorSubcontractorAdvanceRequest>
{
    public CreateVendorSubcontractorAdvanceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("ID de proveedor requerido.");
        RuleFor(x => x.VendorBusinessName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El monto del anticipo debe ser mayor a cero.");
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(10);
    }
}

public record AuthorizeVendorAdvanceRequest(
    int AdvanceId,
    bool Approve,
    string? RejectionReason,
    string AuthorizedBy
);

public class AuthorizeVendorAdvanceRequestValidator : AbstractValidator<AuthorizeVendorAdvanceRequest>
{
    public AuthorizeVendorAdvanceRequestValidator()
    {
        RuleFor(x => x.AdvanceId).GreaterThan(0);
        RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
        When(x => !x.Approve, () =>
        {
            RuleFor(x => x.RejectionReason).NotEmpty().MaximumLength(300)
                .WithMessage("Especifique motivo de rechazo.");
        });
    }
}

public record TeamDriverAdvanceSettlementDto(
    int Id,
    int CompanyId,
    string SettlementNumber,
    int AssignmentOrderId,
    string TripFolio,
    int ConceptId,
    string ConceptName,
    int PrimaryDriverId,
    string PrimaryDriverName,
    int SecondaryDriverId,
    string SecondaryDriverName,
    decimal TotalAdvanceAmount,
    decimal PrimaryDriverSplitPercentage,
    decimal SecondaryDriverSplitPercentage,
    decimal PrimaryDriverDeductionAmount,
    decimal SecondaryDriverDeductionAmount,
    string Status,
    DateTime? SettledAtUtc,
    string? SettledBy,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateTeamDriverAdvanceSettlementRequest(
    int CompanyId,
    int AssignmentOrderId,
    string TripFolio,
    int ConceptId,
    string ConceptName,
    int PrimaryDriverId,
    string PrimaryDriverName,
    int SecondaryDriverId,
    string SecondaryDriverName,
    decimal TotalAdvanceAmount,
    decimal PrimaryDriverSplitPercentage,
    decimal SecondaryDriverSplitPercentage,
    string? Notes
);

public class CreateTeamDriverAdvanceSettlementRequestValidator : AbstractValidator<CreateTeamDriverAdvanceSettlementRequest>
{
    public CreateTeamDriverAdvanceSettlementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0);
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PrimaryDriverId).GreaterThan(0);
        RuleFor(x => x.SecondaryDriverId).GreaterThan(0);
        RuleFor(x => x.TotalAdvanceAmount).GreaterThan(0);
        RuleFor(x => x.PrimaryDriverSplitPercentage).InclusiveBetween(0, 100);
        RuleFor(x => x.SecondaryDriverSplitPercentage).InclusiveBetween(0, 100);
    }
}

public record RouteFixedCashAdvancePolicyDto(
    int Id,
    int CompanyId,
    string PolicyCode,
    int RouteId,
    string RouteName,
    string OriginCity,
    string DestinationCity,
    int? VehicleTypeId,
    string VehicleTypeName,
    string CargoType,
    decimal FixedAdvanceAmount,
    decimal MaxAdvanceAllowed,
    string Currency,
    bool IsActive,
    DateTime EffectiveStartDate,
    DateTime? EffectiveEndDate,
    string? Notes,
    int ExpenseConceptId = 0,
    bool LoadedCondition = false,
    bool EmptyCondition = false,
    string AppliesTo = "AMBOS",
    string CalculationBasis = "POR_VIAJE",
    int? DistributorId = null,
    int? RequesterId = null,
    int? LocationId = null,
    bool IsAuthorized = false,
    int? AuthorizerUserId = null
);

public record UpsertRouteFixedCashAdvancePolicyRequest(
    int? Id,
    int CompanyId,
    string PolicyCode,
    int RouteId,
    string RouteName,
    string OriginCity,
    string DestinationCity,
    int? VehicleTypeId,
    string VehicleTypeName,
    string CargoType,
    decimal FixedAdvanceAmount,
    decimal MaxAdvanceAllowed,
    string Currency,
    bool IsActive,
    string? Notes,
    int ExpenseConceptId = 0,
    bool LoadedCondition = false,
    bool EmptyCondition = false,
    string AppliesTo = "AMBOS",
    string CalculationBasis = "POR_VIAJE",
    int? DistributorId = null,
    int? RequesterId = null,
    int? LocationId = null,
    bool IsAuthorized = false,
    int? AuthorizerUserId = null
);

public class UpsertRouteFixedCashAdvancePolicyRequestValidator : AbstractValidator<UpsertRouteFixedCashAdvancePolicyRequest>
{
    public UpsertRouteFixedCashAdvancePolicyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PolicyCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.RouteName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.OriginCity).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DestinationCity).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FixedAdvanceAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxAdvanceAllowed).GreaterThanOrEqualTo(x => x.FixedAdvanceAmount)
            .WithMessage("El tope máximo no puede ser menor al anticipo fijo.");
    }
}

public record CashAdvanceAuditLogDto(
    int Id,
    int CompanyId,
    string EntityName,
    int EntityId,
    string Action,
    string Details,
    string PerformedBy,
    DateTime PerformedAtUtc,
    string? IpAddress
);

public record TripCashAdvanceKpisDto(
    int PendingOperatorAdvancesCount,
    decimal PendingOperatorAdvancesAmount,
    int DisbursedBatchesThisMonthCount,
    decimal DisbursedBatchesThisMonthAmount,
    int PendingVendorAdvancesCount,
    decimal PendingVendorAdvancesAmount,
    int TeamDriverSettlementsPendingCount,
    decimal TeamDriverSettlementsPendingAmount,
    int ActiveFixedPoliciesCount
);
