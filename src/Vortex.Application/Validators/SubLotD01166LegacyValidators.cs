using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveTeamDriverSettlementCalculationLegacyRequestValidator : AbstractValidator<SaveTeamDriverSettlementCalculationLegacyRequest>
{
    public SaveTeamDriverSettlementCalculationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TokenLiquidacion).NotEmpty().MaximumLength(80);
        RuleFor(x => x.PrimaryOperatorId).GreaterThan(0);
        RuleFor(x => x.PrimaryOperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.ExchangeRate).GreaterThan(0m);
    }
}

public sealed class UpsertSettlementDeductionDetailLegacyRequestValidator : AbstractValidator<UpsertSettlementDeductionDetailLegacyRequest>
{
    public UpsertSettlementDeductionDetailLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementId).GreaterThan(0);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.DeductionType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public sealed class UpsertTripSettlementMarginBiLegacyRequestValidator : AbstractValidator<UpsertTripSettlementMarginBiLegacyRequest>
{
    public UpsertTripSettlementMarginBiLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.RouteName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.TotalDistanceKm).GreaterThan(0m);
        RuleFor(x => x.TotalRevenueMxn).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.TotalDirectCostsMxn).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertOperatorSettlementSummaryLegacyRequestValidator : AbstractValidator<UpsertOperatorSettlementSummaryLegacyRequest>
{
    public UpsertOperatorSettlementSummaryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.TotalPerceptionsAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.TotalDeductionsAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertSettlementPayrollSatReceiptLegacyRequestValidator : AbstractValidator<UpsertSettlementPayrollSatReceiptLegacyRequest>
{
    public UpsertSettlementPayrollSatReceiptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.NetPayableAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.StampingStatus).Must(s => s is "PENDIENTE" or "TIMBRADO" or "CANCELADO" or "ERROR");
    }
}

public sealed class UpsertOperatorSettlementRouteLegLegacyRequestValidator : AbstractValidator<UpsertOperatorSettlementRouteLegLegacyRequest>
{
    public UpsertOperatorSettlementRouteLegLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DriverTripSettlementId).GreaterThan(0);
        RuleFor(x => x.AssignmentOrderFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.RouteOrigin).NotEmpty().MaximumLength(120);
        RuleFor(x => x.RouteDestination).NotEmpty().MaximumLength(120);
        RuleFor(x => x.CalculationMode).Must(m => m is "KM" or "PORCENTAJE");
    }
}
