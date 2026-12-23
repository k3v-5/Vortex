using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Application.Features.Payroll.Dtos;

namespace Vortex.Application.Validators;

public sealed class ExportWorkersCoverWave03RequestValidator : AbstractValidator<ExportWorkersCoverWave03Request>
{
    public ExportWorkersCoverWave03RequestValidator()
    {
        RuleFor(x => x.EmployeeIds).NotNull().Must(x => x.Count > 0).WithMessage("No se selecciono ningun trabajador.");
    }
}

public sealed class ReturnSeveranceToolWave03RequestValidator : AbstractValidator<ReturnSeveranceToolWave03Request>
{
    public ReturnSeveranceToolWave03RequestValidator()
    {
        RuleFor(x => x.ToolLoanRecordId).GreaterThan(0).WithMessage("Identificador de herramienta inválido.");
        RuleFor(x => x.ReturnQuantity).GreaterThan(0m).WithMessage("Cantidad a ingresar en el almacén no es correcta");
    }
}

public sealed class ExportUnitsMasterWave03RequestValidator : AbstractValidator<ExportUnitsMasterWave03Request>
{
    public ExportUnitsMasterWave03RequestValidator()
    {
        RuleFor(x => x.UnitIds).NotNull().Must(x => x.Count > 0).WithMessage("No se selecciono ningun registro.");
    }
}

public sealed class UpdateTripControlDeskStatusWave03RequestValidator : AbstractValidator<UpdateTripControlDeskStatusWave03Request>
{
    public UpdateTripControlDeskStatusWave03RequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("Ocurrió un error al actualizar el Estatus Facturación, contacte a soporte.");
        RuleFor(x => x.BillingStatus).NotEmpty().WithMessage("EstatusFacturación");
    }
}

public sealed class GeneratePoFromRequisitionsWave03RequestValidator : AbstractValidator<GeneratePoFromRequisitionsWave03Request>
{
    public GeneratePoFromRequisitionsWave03RequestValidator()
    {
        RuleFor(x => x.RequisitionIds).NotNull().Must(x => x.Count > 0).WithMessage("No se Genero Orden de Compra");
        RuleFor(x => x.SupplierId).GreaterThan(0).WithMessage("Debe seleccionar un proveedor válido.");
    }
}

public sealed class DecidePartsRequisitionWave03RequestValidator : AbstractValidator<DecidePartsRequisitionWave03Request>
{
    public DecidePartsRequisitionWave03RequestValidator()
    {
        RuleFor(x => x.Action).NotEmpty().WithMessage("La acción de decisión es obligatoria.");
    }
}

public sealed class AddRequisitionItemsToPoWave03RequestValidator : AbstractValidator<AddRequisitionItemsToPoWave03Request>
{
    public AddRequisitionItemsToPoWave03RequestValidator()
    {
        RuleFor(x => x.PurchaseOrderId).GreaterThan(0).WithMessage("Orden de Compra inválida.");
        RuleFor(x => x.RequisitionIds).NotNull().Must(x => x.Count > 0).WithMessage("No se agrego a Orden de Compra");
    }
}

public sealed class ConvertViaticosToAgreementWave03RequestValidator : AbstractValidator<ConvertViaticosToAgreementWave03Request>
{
    public ConvertViaticosToAgreementWave03RequestValidator()
    {
        RuleFor(x => x.OperatorEmployeeId).GreaterThan(0).WithMessage("Operador inválido.");
        RuleFor(x => x.Amount).GreaterThan(0m).WithMessage("El importe del convenio debe ser mayor a cero.");
    }
}

public sealed class UpdateTripTrackingLogisticsWave03RequestValidator : AbstractValidator<UpdateTripTrackingLogisticsWave03Request>
{
    public UpdateTripTrackingLogisticsWave03RequestValidator()
    {
        RuleFor(x => x).Must(r => !string.IsNullOrWhiteSpace(r.ContainerNumber) || !string.IsNullOrWhiteSpace(r.SealsOrYardNotes) || !string.IsNullOrWhiteSpace(r.Status))
            .WithMessage("El registro no fue actualizado, intente más tarde o llame a soporte por favor.");
    }
}

public sealed class UpdateTrackingTrailerWave03RequestValidator : AbstractValidator<UpdateTrackingTrailerWave03Request>
{
    public UpdateTrackingTrailerWave03RequestValidator()
    {
        RuleFor(x => x.TrailerCode).NotEmpty().WithMessage("No fue posible actualizar el remolque, por favor intente de nuevo.");
    }
}

public sealed class TransitionTicketWave03RequestValidator : AbstractValidator<TransitionTicketWave03Request>
{
    public TransitionTicketWave03RequestValidator()
    {
        RuleFor(x => x.Action).NotEmpty().WithMessage("Ocurrió un error, contacte a soporte.");
    }
}
