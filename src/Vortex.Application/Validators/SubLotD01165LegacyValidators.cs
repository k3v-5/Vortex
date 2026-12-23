using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertInvoiceStartDateReleaseLegacyRequestValidator : AbstractValidator<UpsertInvoiceStartDateReleaseLegacyRequest>
{
    public UpsertInvoiceStartDateReleaseLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.Serie).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Folio).GreaterThan(0);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.Currency).Must(c => c is "PESOS" or "DOLARES" or "MXN" or "USD");
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertGeneralLedgerMayorEntryLegacyRequestValidator : AbstractValidator<UpsertGeneralLedgerMayorEntryLegacyRequest>
{
    public UpsertGeneralLedgerMayorEntryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MajorAccountId).GreaterThan(0);
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.AccountDescription).NotEmpty().MaximumLength(180);
        RuleFor(x => x.VoucherNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DebitAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.CreditAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertCarrierRigVinLegacyRequestValidator : AbstractValidator<UpsertCarrierRigVinLegacyRequest>
{
    public UpsertCarrierRigVinLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.VinCode).NotEmpty().MaximumLength(40);
    }
}

public sealed class UpsertDriverTripSettlementControlLegacyRequestValidator : AbstractValidator<UpsertDriverTripSettlementControlLegacyRequest>
{
    public UpsertDriverTripSettlementControlLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OperatorId).GreaterThan(0);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.BitacoraId).GreaterThan(0);
        RuleFor(x => x.BitacoraFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.EstimatedKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.RealKm).GreaterThanOrEqualTo(0m);
    }
}

public sealed class UpsertPriorSettlementBalanceLegacyRequestValidator : AbstractValidator<UpsertPriorSettlementBalanceLegacyRequest>
{
    public UpsertPriorSettlementBalanceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.SettlementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PendingBalanceAmount).GreaterThan(0m);
    }
}

public sealed class UpsertSettlementFuelBonusAuditLegacyRequestValidator : AbstractValidator<UpsertSettlementFuelBonusAuditLegacyRequest>
{
    public UpsertSettlementFuelBonusAuditLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettlementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OperatorId).GreaterThan(0);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.TotalDistanceKm).GreaterThan(0m);
        RuleFor(x => x.TotalDieselLitersReal).GreaterThan(0m);
        RuleFor(x => x.TotalDieselLitersExpected).GreaterThan(0m);
        RuleFor(x => x.UnitBonusRatePerLiter).GreaterThanOrEqualTo(0m);
    }
}
