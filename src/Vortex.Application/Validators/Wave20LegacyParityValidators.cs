using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class TrackingLogisticsCutoverTariffWave20RequestValidator : AbstractValidator<TrackingLogisticsCutoverTariffWave20Request>
{
    public TrackingLogisticsCutoverTariffWave20RequestValidator()
    {
        RuleFor(x => x.TripLogId).GreaterThan(0);
        RuleFor(x => x.StageAction).NotEmpty().MaximumLength(40);
    }
}

public sealed class SplitCxpOrReadCfdiXmlWave20RequestValidator : AbstractValidator<SplitCxpOrReadCfdiXmlWave20Request>
{
    public SplitCxpOrReadCfdiXmlWave20RequestValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.ActionKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.SplitAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class PettyCashReplenishmentWave20RequestValidator : AbstractValidator<PettyCashReplenishmentWave20Request>
{
    public PettyCashReplenishmentWave20RequestValidator()
    {
        RuleFor(x => x.FundId).GreaterThan(0);
        RuleFor(x => x.RequestedAmount).GreaterThan(0m);
    }
}

public sealed class WorkerDeductionSaveWave20RequestValidator : AbstractValidator<WorkerDeductionSaveWave20Request>
{
    public WorkerDeductionSaveWave20RequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.DeductionCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ScheduledPeriodAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class TransferDriverExpenseDepositWave20RequestValidator : AbstractValidator<TransferDriverExpenseDepositWave20Request>
{
    public TransferDriverExpenseDepositWave20RequestValidator()
    {
        RuleFor(x => x.BitacoraTripId).NotNull().GreaterThan(0)
            .WithMessage("Favor de seleccionar una bitacora.");
        RuleFor(x => x.DepositAdvanceId).NotNull().GreaterThan(0)
            .WithMessage("Favor de seleccionar una deposito por favor");
    }
}

public sealed class WorkshopOperatorPartsWave20RequestValidator : AbstractValidator<WorkshopOperatorPartsWave20Request>
{
    public WorkshopOperatorPartsWave20RequestValidator()
    {
        RuleFor(x => x.WorkOrderId).GreaterThan(0);
        RuleFor(x => x.Quantity).NotNull().GreaterThan(0m)
            .WithMessage("La cantidad no debe estar vacia.");
        RuleFor(x => x.Quantity!.Value).LessThanOrEqualTo(x => x.AvailableStock)
            .When(x => x.Quantity.HasValue)
            .WithMessage("La cantidad debe ser menor o igual a la existencia.");
    }
}
