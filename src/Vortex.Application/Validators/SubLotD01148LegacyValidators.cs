using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L770 Validators
public class UpsertWarehouseItemReceiptLegacyRequestValidator : AbstractValidator<UpsertWarehouseItemReceiptLegacyRequest>
{
    public UpsertWarehouseItemReceiptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.WarehouseName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.RequesterName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ConfirmWarehouseItemReceiptsBatchLegacyRequestValidator : AbstractValidator<ConfirmWarehouseItemReceiptsBatchLegacyRequest>
{
    public ConfirmWarehouseItemReceiptsBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReceiptIds)
            .NotEmpty()
            .WithMessage("No has seleccionado ningún articulo! Por favor selecciona uno y vuelve a intentarlo.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L771 Validators
public class UpsertWorkshopPartReceiptLegacyRequestValidator : AbstractValidator<UpsertWorkshopPartReceiptLegacyRequest>
{
    public UpsertWorkshopPartReceiptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MaintenanceOrderId).GreaterThan(0);
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.WarehouseName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ConfirmWorkshopPartReceiptsBatchLegacyRequestValidator : AbstractValidator<ConfirmWorkshopPartReceiptsBatchLegacyRequest>
{
    public ConfirmWorkshopPartReceiptsBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReceiptIds)
            .NotEmpty()
            .WithMessage("No fue seleccionado ningun articulo!.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L772 Validators
public class UpsertCafeteriaTicketLegacyRequestValidator : AbstractValidator<UpsertCafeteriaTicketLegacyRequest>
{
    public UpsertCafeteriaTicketLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TicketFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MealAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ConfirmCafeteriaTicketsBatchLegacyRequestValidator : AbstractValidator<ConfirmCafeteriaTicketsBatchLegacyRequest>
{
    public ConfirmCafeteriaTicketsBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TicketIds)
            .NotEmpty()
            .WithMessage("Seleccione al menos un ticket para confirmar");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L773 Validators
public class UpsertInterWarehouseTransferLegacyRequestValidator : AbstractValidator<UpsertInterWarehouseTransferLegacyRequest>
{
    public UpsertInterWarehouseTransferLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TransferFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.DestinationWarehouseId).GreaterThan(0);
        RuleFor(x => x.DestinationWarehouseName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SentQuantity).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ConfirmInterWarehouseTransferLegacyRequestValidator : AbstractValidator<ConfirmInterWarehouseTransferLegacyRequest>
{
    public ConfirmInterWarehouseTransferLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TransferId).GreaterThan(0);
        RuleFor(x => x.ConfirmedQuantity).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L774 Validators
public class UpsertSelfConsumptionFuelTransferLegacyRequestValidator : AbstractValidator<UpsertSelfConsumptionFuelTransferLegacyRequest>
{
    public UpsertSelfConsumptionFuelTransferLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.DestinationWarehouseId).GreaterThan(0);
        RuleFor(x => x.DestinationWarehouseName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.RequestedLiters).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ConfirmSelfConsumptionFuelTransferLegacyRequestValidator : AbstractValidator<ConfirmSelfConsumptionFuelTransferLegacyRequest>
{
    public ConfirmSelfConsumptionFuelTransferLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestId).GreaterThan(0);
        RuleFor(x => x.ConfirmedLiters).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L775 Validators
public class UpsertElectronicAccountingTrialBalanceLineLegacyRequestValidator : AbstractValidator<UpsertElectronicAccountingTrialBalanceLineLegacyRequest>
{
    public UpsertElectronicAccountingTrialBalanceLineLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 13);
        RuleFor(x => x.CompanyRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class GenerateElectronicAccountingTrialBalanceFileLegacyRequestValidator : AbstractValidator<GenerateElectronicAccountingTrialBalanceFileLegacyRequest>
{
    public GenerateElectronicAccountingTrialBalanceFileLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.SendType).NotEmpty().Must(t => t.ToUpperInvariant() is "N" or "C");
        RuleFor(x => x.OutputFormat).NotEmpty().Must(f => f.ToUpperInvariant() is "XML" or "XLS");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
