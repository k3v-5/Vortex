using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class ManagePendingOrderCcpDocWave14RequestValidator : AbstractValidator<ManagePendingOrderCcpDocWave14Request>
{
    public ManagePendingOrderCcpDocWave14RequestValidator()
    {
        RuleFor(x => x.FreightOrderId).GreaterThan(0);
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateUnitAttachmentValidityWave14RequestValidator : AbstractValidator<UpdateUnitAttachmentValidityWave14Request>
{
    public UpdateUnitAttachmentValidityWave14RequestValidator()
    {
        RuleFor(x => x.AttachmentId).GreaterThan(0);
        RuleFor(x => x.ValidationStatus).NotEmpty().MaximumLength(50);
    }
}

public sealed class AssignWorkshopTaskWorkerWave14RequestValidator : AbstractValidator<AssignWorkshopTaskWorkerWave14Request>
{
    public AssignWorkshopTaskWorkerWave14RequestValidator()
    {
        RuleFor(x => x.WorkOrderId).GreaterThan(0);
        RuleFor(x => x.TaskId).GreaterThan(0);
        RuleFor(x => x.WorkerEmployeeId).GreaterThan(0);
        RuleFor(x => x.WorkerFullName).NotEmpty().MaximumLength(150);
    }
}

public sealed class CalculateViaticosTaxWave14RequestValidator : AbstractValidator<CalculateViaticosTaxWave14Request>
{
    public CalculateViaticosTaxWave14RequestValidator()
    {
        RuleFor(x => x.TravelExpenseAdvanceId).GreaterThan(0);
        RuleFor(x => x.BaseAmount).GreaterThan(0m);
        RuleFor(x => x.TaxPercentage).GreaterThan(0m).WithMessage("No se Genero ningúna Impuesto");
    }
}

public sealed class UpdateProductLocationWave14RequestValidator : AbstractValidator<UpdateProductLocationWave14Request>
{
    public UpdateProductLocationWave14RequestValidator()
    {
        RuleFor(x => x.StockItemId).GreaterThan(0);
        RuleFor(x => x.Aisle).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Rack).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Shelf).NotEmpty().MaximumLength(40);
    }
}

public sealed class TireInspectionWave14RequestValidator : AbstractValidator<TireInspectionWave14Request>
{
    public TireInspectionWave14RequestValidator()
    {
        RuleFor(x => x.TireAssetId).GreaterThan(0);
        RuleFor(x => x.InspectorName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.MeasuredTreadDepthMm).InclusiveBetween(0m, 40m);
        RuleFor(x => x.MeasuredPressurePsi).InclusiveBetween(0m, 160m);
    }
}

public sealed class RelateInvoiceCfdiWave14RequestValidator : AbstractValidator<RelateInvoiceCfdiWave14Request>
{
    public RelateInvoiceCfdiWave14RequestValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.FiscalUuid).NotEmpty().WithMessage("Es necesario seleccionar un documento.");
    }
}

public sealed class RegisterYardVinDamageWave14RequestValidator : AbstractValidator<RegisterYardVinDamageWave14Request>
{
    public RegisterYardVinDamageWave14RequestValidator()
    {
        RuleFor(x => x.Vin).NotEmpty().MaximumLength(50);
    }
}
