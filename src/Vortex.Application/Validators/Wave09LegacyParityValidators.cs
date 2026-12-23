using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class ConvertQuoteToAgreementWave09RequestValidator : AbstractValidator<ConvertQuoteToAgreementWave09Request>
{
    public ConvertQuoteToAgreementWave09RequestValidator()
    {
        RuleFor(x => x.QuoteId).GreaterThan(0);
        RuleFor(x => x.PaymentCreditDays).GreaterThan(0);
    }
}

public sealed class ManualBankReconciliationWave09RequestValidator : AbstractValidator<ManualBankReconciliationWave09Request>
{
    public ManualBankReconciliationWave09RequestValidator()
    {
        RuleFor(x => x.BankMovementId).GreaterThan(0);
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(30);
    }
}

public sealed class ConfirmPettyCashDeliveryWave09RequestValidator : AbstractValidator<ConfirmPettyCashDeliveryWave09Request>
{
    public ConfirmPettyCashDeliveryWave09RequestValidator()
    {
        RuleFor(x => x.PettyCashTransactionId).GreaterThan(0);
        RuleFor(x => x.ConfirmationUser).NotEmpty().MaximumLength(100);
    }
}

public sealed class ConfirmFuelLitersWave09RequestValidator : AbstractValidator<ConfirmFuelLitersWave09Request>
{
    public ConfirmFuelLitersWave09RequestValidator()
    {
        RuleFor(x => x.FuelLoadingEventId).GreaterThan(0);
        RuleFor(x => x.ConfirmedLiters).GreaterThan(0m);
    }
}

public sealed class ConfirmSparePartQuantityWave09RequestValidator : AbstractValidator<ConfirmSparePartQuantityWave09Request>
{
    public ConfirmSparePartQuantityWave09RequestValidator()
    {
        RuleFor(x => x.RequisitionId).GreaterThan(0);
        RuleFor(x => x.QuantityDispatched).GreaterThanOrEqualTo(0m);
    }
}

public sealed class RemoveWarehouseProductStockWave09RequestValidator : AbstractValidator<RemoveWarehouseProductStockWave09Request>
{
    public RemoveWarehouseProductStockWave09RequestValidator()
    {
        RuleFor(x => x.StockItemId).GreaterThan(0);
        RuleFor(x => x.QuantityToRemove).GreaterThan(0m);
    }
}

public sealed class DismountUnitTireWave09RequestValidator : AbstractValidator<DismountUnitTireWave09Request>
{
    public DismountUnitTireWave09RequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.TireSerialOrPosition).NotEmpty().MaximumLength(60);
    }
}

public sealed class UpsertPnlGlAccountWave09RequestValidator : AbstractValidator<UpsertPnlGlAccountWave09Request>
{
    public UpsertPnlGlAccountWave09RequestValidator()
    {
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(180);
    }
}

public sealed class ClientUncollectibleBalanceWave09RequestValidator : AbstractValidator<ClientUncollectibleBalanceWave09Request>
{
    public ClientUncollectibleBalanceWave09RequestValidator()
    {
        RuleFor(x => x.CollectionForecastId).GreaterThan(0);
        RuleFor(x => x.UncollectibleReason).NotEmpty().MaximumLength(200);
    }
}

public sealed class EditTripAdvanceExpenseWave09RequestValidator : AbstractValidator<EditTripAdvanceExpenseWave09Request>
{
    public EditTripAdvanceExpenseWave09RequestValidator()
    {
        RuleFor(x => x.ExpenseId).GreaterThan(0);
        RuleFor(x => x.SubtotalAmount).GreaterThanOrEqualTo(0m);
    }
}
