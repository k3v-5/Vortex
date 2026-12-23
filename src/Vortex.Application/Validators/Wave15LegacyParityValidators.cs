using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class CancelCustomerBalanceWave15RequestValidator : AbstractValidator<CancelCustomerBalanceWave15Request>
{
    public CancelCustomerBalanceWave15RequestValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.CancelAmount).GreaterThan(0m);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(300);
    }
}

public sealed class FuelStationLayoutOrLoadWave15RequestValidator : AbstractValidator<FuelStationLayoutOrLoadWave15Request>
{
    public FuelStationLayoutOrLoadWave15RequestValidator()
    {
        RuleFor(x => x.StationName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Liters).GreaterThan(0m);
        RuleFor(x => x.UnitPrice).GreaterThan(0m);
    }
}

public sealed class ReconcileIaveTollWave15RequestValidator : AbstractValidator<ReconcileIaveTollWave15Request>
{
    public ReconcileIaveTollWave15RequestValidator()
    {
        RuleFor(x => x.TollTagId).NotNull().GreaterThan(0).WithMessage("Debe seleccionar un registro a Conciliar");
        RuleFor(x => x.TagNumber).NotEmpty().MaximumLength(60);
    }
}

public sealed class CartaPorteManageWave15RequestValidator : AbstractValidator<CartaPorteManageWave15Request>
{
    public CartaPorteManageWave15RequestValidator()
    {
        RuleFor(x => x.ComprobanteId).GreaterThan(0);
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(40);
    }
}

public sealed class ChartAccountManageWave15RequestValidator : AbstractValidator<ChartAccountManageWave15Request>
{
    public ChartAccountManageWave15RequestValidator()
    {
        RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Nature).Must(n => n is "D" or "A" or "DEUDORA" or "ACREEDORA");
    }
}

public sealed class ViaticoVoucherAttachWave15RequestValidator : AbstractValidator<ViaticoVoucherAttachWave15Request>
{
    public ViaticoVoucherAttachWave15RequestValidator()
    {
        RuleFor(x => x.TravelExpenseAdvanceId).GreaterThan(0);
        RuleFor(x => x.DocumentFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.SubtotalAmount).GreaterThan(0m);
        RuleFor(x => x.VatPercentage).Must(v => v is 0m or 8m or 16m);
    }
}

public sealed class CompanyPortalConfigWave15RequestValidator : AbstractValidator<CompanyPortalConfigWave15Request>
{
    public CompanyPortalConfigWave15RequestValidator()
    {
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ProfileOrUser).NotEmpty().MaximumLength(100);
    }
}
