using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class AdvanceBonusExpenseWave16RequestValidator : AbstractValidator<AdvanceBonusExpenseWave16Request>
{
    public AdvanceBonusExpenseWave16RequestValidator()
    {
        RuleFor(x => x.TravelExpenseAdvanceId).GreaterThan(0);
        RuleFor(x => x.SubtotalAmount).GreaterThan(0m);
        RuleFor(x => x.VatPercentage).Must(v => v is 0m or 8m or 16m);
        RuleFor(x => x.VatRetentionPercentage).Must(v => v is 0m or 4m);
    }
}

public sealed class WarehouseProductStockDispatchWave16RequestValidator : AbstractValidator<WarehouseProductStockDispatchWave16Request>
{
    public WarehouseProductStockDispatchWave16RequestValidator()
    {
        RuleFor(x => x.StockItemId).NotNull().GreaterThan(0).WithMessage("Debe seleccionar un producto");
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(30);
    }
}

public sealed class RouteSegmentsBitacoraWave16RequestValidator : AbstractValidator<RouteSegmentsBitacoraWave16Request>
{
    public RouteSegmentsBitacoraWave16RequestValidator()
    {
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0);
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(40);
    }
}

public sealed class ReconcileBankDepositWave16RequestValidator : AbstractValidator<ReconcileBankDepositWave16Request>
{
    public ReconcileBankDepositWave16RequestValidator()
    {
        RuleFor(x => x.BankAccountId).GreaterThan(0);
        RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public sealed class ReconcileDieselVoucherWave16RequestValidator : AbstractValidator<ReconcileDieselVoucherWave16Request>
{
    public ReconcileDieselVoucherWave16RequestValidator()
    {
        RuleFor(x => x.FuelVoucherId).NotNull().GreaterThan(0).WithMessage("Debe seleccionar primero un factura.");
        RuleFor(x => x.Liters).GreaterThan(0m);
        RuleFor(x => x.UnitPrice).GreaterThan(0m);
    }
}

public sealed class YardGateEntryWave16RequestValidator : AbstractValidator<YardGateEntryWave16Request>
{
    public YardGateEntryWave16RequestValidator()
    {
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("Tracto es requerido.");
        RuleFor(x => x.Trailer1EconomicNumber).NotEmpty().WithMessage("Remolque 1 requerido.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("Operador requerido.");
    }
}

public sealed class SendVendorNotificationMailWave16RequestValidator : AbstractValidator<SendVendorNotificationMailWave16Request>
{
    public SendVendorNotificationMailWave16RequestValidator()
    {
        RuleFor(x => x.TargetEntityId).GreaterThan(0);
        RuleFor(x => x.RecipientEmail).NotEmpty().EmailAddress();
    }
}
