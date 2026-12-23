using FluentValidation;
using Vortex.Application.Features.AdvancedFreightOrders.DTOs;

namespace Vortex.Application.Features.AdvancedFreightOrders.Validators;

public class UploadEdiBatchRequestValidator : AbstractValidator<UploadEdiBatchRequest>
{
    public UploadEdiBatchRequestValidator()
    {
        RuleFor(x => x.TradingPartnerCode)
            .NotEmpty().WithMessage("El código del socio comercial EDI es obligatorio.")
            .MaximumLength(50).WithMessage("El código de socio comercial no debe superar 50 caracteres.");

        RuleFor(x => x.TradingPartnerName)
            .NotEmpty().WithMessage("La razón social del socio comercial EDI es obligatoria.")
            .MaximumLength(150).WithMessage("El nombre de socio comercial no debe superar 150 caracteres.");

        RuleFor(x => x.OriginalFileName)
            .NotEmpty().WithMessage("El nombre del archivo EDI/SOIS es obligatorio.")
            .MaximumLength(255).WithMessage("El nombre del archivo no debe superar 255 caracteres.");

        RuleFor(x => x.FileSha256Checksum)
            .NotEmpty().WithMessage("El hash Integridad de integridad es obligatorio.")
            .Length(64).WithMessage("El hash Integridad debe contener exactamente 64 caracteres hexadecimales.");

        RuleFor(x => x.TotalRecordsCount)
            .GreaterThanOrEqualTo(0).WithMessage("El conteo de registros no puede ser negativo.");
    }
}

public class CreateFreightOrderPlanRequestValidator : AbstractValidator<CreateFreightOrderPlanRequest>
{
    public CreateFreightOrderPlanRequestValidator()
    {
        RuleFor(x => x.PlanName)
            .NotEmpty().WithMessage("El nombre del plan de carga es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del plan no debe superar 150 caracteres.");

        RuleFor(x => x.CommercialAccountId)
            .GreaterThan(0).WithMessage("Debe asociar un cliente comercial válido.");

        RuleFor(x => x.OriginHubName)
            .NotEmpty().WithMessage("El centro o hub de origen es obligatorio.")
            .MaximumLength(150).WithMessage("El origen no debe superar 150 caracteres.");

        RuleFor(x => x.DestinationHubName)
            .NotEmpty().WithMessage("El destino o hub de entrega es obligatorio.")
            .MaximumLength(150).WithMessage("El destino no debe superar 150 caracteres.");

        RuleFor(x => x.ProgrammedStartDateUtc)
            .NotEmpty().WithMessage("La fecha programada de inicio es obligatoria.");

        RuleFor(x => x.ProgrammedEndDateUtc)
            .GreaterThanOrEqualTo(x => x.ProgrammedStartDateUtc)
            .WithMessage("La fecha de fin programada no puede ser anterior a la fecha de inicio.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("El plan de carga debe contener al menos un embarque o partida.");
    }
}

public class CreateAdditionalChargeRequestValidator : AbstractValidator<CreateAdditionalChargeRequest>
{
    public CreateAdditionalChargeRequestValidator()
    {
        RuleFor(x => x.FreightOrderFolio)
            .NotEmpty().WithMessage("El folio del pedido de flete es obligatorio.")
            .MaximumLength(50).WithMessage("El folio no debe superar 50 caracteres.");

        RuleFor(x => x.CommercialAccountId)
            .GreaterThan(0).WithMessage("Debe asociar una cuenta comercial válida.");

        RuleFor(x => x.ChargeConceptCode)
            .NotEmpty().WithMessage("El código del concepto de cargo es obligatorio.")
            .MaximumLength(50).WithMessage("El código del concepto no debe superar 50 caracteres.");

        RuleFor(x => x.RequestedAmount)
            .GreaterThan(0).WithMessage("El importe del cargo adicional debe ser mayor a cero.");

        RuleFor(x => x.JustificationReason)
            .NotEmpty().WithMessage("La justificación operativa del cargo es obligatoria.")
            .MaximumLength(1000).WithMessage("La justificación no debe superar 1,000 caracteres.");

        RuleFor(x => x.RequestedBy)
            .NotEmpty().WithMessage("El usuario solicitante es obligatorio.")
            .MaximumLength(100).WithMessage("El usuario solicitante no debe superar 100 caracteres.");
    }
}

public class RegisterDispatchAuditItemRequestValidator : AbstractValidator<RegisterDispatchAuditItemRequest>
{
    public RegisterDispatchAuditItemRequestValidator()
    {
        RuleFor(x => x.FreightOrderFolio)
            .NotEmpty().WithMessage("El folio del pedido es obligatorio.")
            .MaximumLength(50).WithMessage("El folio no debe superar 50 caracteres.");

        RuleFor(x => x.AuditCategory)
            .NotEmpty().WithMessage("La categoría de auditoría es obligatoria.")
            .MaximumLength(50).WithMessage("La categoría no debe superar 50 caracteres.");

        RuleFor(x => x.CommercialAccountId)
            .GreaterThan(0).WithMessage("Debe asociar una cuenta comercial válida.");

        RuleFor(x => x.DispatchTractorUnitNumber)
            .NotEmpty().WithMessage("La unidad tractora de despacho es requerida.")
            .MaximumLength(50).WithMessage("El número económico de tractor no debe superar 50 caracteres.");

        RuleFor(x => x.OperatorFullName)
            .NotEmpty().WithMessage("El nombre del operador es requerido.")
            .MaximumLength(150).WithMessage("El nombre del operador no debe superar 150 caracteres.");

        RuleFor(x => x.FreightTotalAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El importe del flete no puede ser negativo.");

        RuleFor(x => x.RiskLevel)
            .NotEmpty().WithMessage("El nivel de riesgo es obligatorio.")
            .MaximumLength(20).WithMessage("El nivel de riesgo no debe superar 20 caracteres.");

        RuleFor(x => x.DetectionFindings)
            .NotEmpty().WithMessage("Los hallazgos de detección son obligatorios.")
            .MaximumLength(1000).WithMessage("Los hallazgos no deben superar 1,000 caracteres.");
    }
}
