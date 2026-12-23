using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTransferCrossingValidator : AbstractValidator<CreateTransferCrossingDto>
{
    public CreateTransferCrossingValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa debe ser válida.");

        RuleFor(x => x.CustomsBridgeName)
            .NotEmpty().WithMessage("El nombre del puente o cruce aduanal es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre del puente no debe superar 200 caracteres.");

        RuleFor(x => x.CrossingCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo del cruce no puede ser negativo.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es obligatoria.")
            .Must(c => c == "USD" || c == "MXN").WithMessage("La moneda debe ser USD o MXN.");
    }
}

public class UpdateTransferCrossingStatusValidator : AbstractValidator<UpdateTransferCrossingStatusDto>
{
    public UpdateTransferCrossingStatusValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID del cruce transfer debe ser válido.");

        RuleFor(x => x.ReportedByUser)
            .NotEmpty().WithMessage("El usuario que reporta el cambio de estatus es obligatorio.");
    }
}

public class AddTransferCheckpointValidator : AbstractValidator<AddTransferCheckpointDto>
{
    public AddTransferCheckpointValidator()
    {
        RuleFor(x => x.TransferCrossingId)
            .GreaterThan(0).WithMessage("El ID del cruce transfer debe ser válido.");

        RuleFor(x => x.CheckpointStage)
            .NotEmpty().WithMessage("La etapa del punto de control es obligatoria.");

        RuleFor(x => x.ReportedByUser)
            .NotEmpty().WithMessage("El usuario que reporta el checkpoint es obligatorio.");
    }
}

public class CreateBridgeCrossingTariffValidator : AbstractValidator<CreateBridgeCrossingTariffDto>
{
    public CreateBridgeCrossingTariffValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa debe ser válida.");

        RuleFor(x => x.CustomsBridgeName)
            .NotEmpty().WithMessage("El puente aduanal es obligatorio.");

        RuleFor(x => x.BaseAmount)
            .GreaterThan(0).WithMessage("La tarifa base debe ser mayor a cero.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es obligatoria.")
            .Must(c => c == "USD" || c == "MXN").WithMessage("La moneda debe ser USD o MXN.");
    }
}

public class CreateCustomsManeuverVoucherValidator : AbstractValidator<CreateCustomsManeuverVoucherDto>
{
    public CreateCustomsManeuverVoucherValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa debe ser válida.");

        RuleFor(x => x.Subtotal)
            .GreaterThan(0).WithMessage("El subtotal del vale de maniobra debe ser mayor a cero.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es obligatoria.");

        RuleFor(x => x.IssuedByUser)
            .NotEmpty().WithMessage("El usuario emisor es obligatorio.");
    }
}

public class AuthorizeManeuverVoucherValidator : AbstractValidator<AuthorizeManeuverVoucherDto>
{
    public AuthorizeManeuverVoucherValidator()
    {
        RuleFor(x => x.VoucherId)
            .GreaterThan(0).WithMessage("El ID del vale es obligatorio.");

        RuleFor(x => x.AuthorizedBy)
            .NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class CancelManeuverVoucherValidator : AbstractValidator<CancelManeuverVoucherDto>
{
    public CancelManeuverVoucherValidator()
    {
        RuleFor(x => x.VoucherId)
            .GreaterThan(0).WithMessage("El ID del vale es obligatorio.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("El motivo de cancelación es obligatorio.");

        RuleFor(x => x.CancelledBy)
            .NotEmpty().WithMessage("El usuario que cancela es obligatorio.");
    }
}

public class CreateManeuverVoucherReconciliationValidator : AbstractValidator<CreateManeuverVoucherReconciliationDto>
{
    public CreateManeuverVoucherReconciliationValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa debe ser válida.");

        RuleFor(x => x.ProviderId)
            .GreaterThan(0).WithMessage("El proveedor es obligatorio.");

        RuleFor(x => x.InvoiceUuid)
            .NotEmpty().WithMessage("El UUID fiscal de la factura del proveedor es obligatorio.")
            .Length(36).WithMessage("El UUID fiscal debe tener 36 caracteres.");

        RuleFor(x => x.InvoiceTotalAmount)
            .GreaterThan(0).WithMessage("El total de la factura debe ser mayor a cero.");

        RuleFor(x => x.ManeuverVoucherId)
            .GreaterThan(0).WithMessage("El vale de maniobra a conciliar es obligatorio.");

        RuleFor(x => x.ReconciledBy)
            .NotEmpty().WithMessage("El usuario que realiza la conciliación es obligatorio.");
    }
}
