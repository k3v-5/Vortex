using System.Text.RegularExpressions;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Domain.Entities;
using FluentValidation;

namespace Vortex.Application.Features.FreightBilling.Validators;

public class CreateFreightInvoiceCommandValidator : AbstractValidator<CreateFreightInvoiceCommand>
{
    private static readonly Regex RfcRegex = new(
        @"^[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{3}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex ZipRegex = new(@"^[0-9]{5}$", RegexOptions.Compiled);

    public CreateFreightInvoiceCommandValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("El identificador de empresa debe ser mayor a 0.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0)
            .WithMessage("El identificador de cliente es obligatorio.");

        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .MaximumLength(250)
            .WithMessage("La razón social del cliente no puede estar vacía.");

        RuleFor(x => x.CustomerRfc)
            .NotEmpty()
            .Matches(RfcRegex)
            .WithMessage("El RFC del receptor no cumple con el formato fiscal válido del SAT.");

        RuleFor(x => x.CustomerZipCode)
            .NotEmpty()
            .Matches(ZipRegex)
            .WithMessage("El código postal fiscal del receptor debe constar exactamente de 5 dígitos numéricos.");

        RuleFor(x => x.CustomerTaxRegime)
            .NotEmpty()
            .Length(3)
            .WithMessage("El régimen fiscal del receptor debe ser una clave SAT de 3 dígitos (ej. 601, 612).");

        RuleFor(x => x.CfdiUse)
            .NotEmpty()
            .Length(3)
            .WithMessage("El uso de CFDI debe tener 3 caracteres (ej. G03, S01, CP01).");
    }
}

public class StampFreightInvoiceCommandValidator : AbstractValidator<StampFreightInvoiceCommand>
{
    public StampFreightInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceId)
            .GreaterThan(0)
            .WithMessage("El identificador de factura a timbrar es obligatorio.");
    }
}

public class CancelFreightInvoiceCommandValidator : AbstractValidator<CancelFreightInvoiceCommand>
{
    private static readonly Regex UuidRegex = new(
        @"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$",
        RegexOptions.Compiled);

    public CancelFreightInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceId)
            .GreaterThan(0)
            .WithMessage("El identificador de factura a cancelar es obligatorio.");

        RuleFor(x => x.ReasonDescription)
            .NotEmpty()
            .MaximumLength(500)
            .WithMessage("La justificación de cancelación ante el SAT es obligatoria.");

        RuleFor(x => x.RequestedByUser)
            .NotEmpty()
            .WithMessage("El usuario solicitante de la cancelación es obligatorio.");

        When(x => x.ReasonCode == FreightInvoiceCancellationReason.Motivo01_ErroresConRelacion, () =>
        {
            RuleFor(x => x.SubstituteUuid)
                .NotEmpty()
                .WithMessage("Para el motivo 01 del SAT, el UUID de la factura sustituta es obligatorio.")
                .Matches(UuidRegex)
                .WithMessage("El UUID sustituto debe tener un formato válido RFC 4122.");
        });
    }
}

public class InjectAddendaCommandValidator : AbstractValidator<InjectAddendaCommand>
{
    public InjectAddendaCommandValidator()
    {
        RuleFor(x => x.InvoiceId)
            .GreaterThan(0)
            .WithMessage("El identificador de factura es obligatorio.");

        RuleFor(x => x.PurchaseOrderNumber)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("El número de orden de compra es requerido para procesar la Addenda.");
    }
}

public class UpdateFreightBillingConfigCommandValidator : AbstractValidator<UpdateFreightBillingConfigCommand>
{
    public UpdateFreightBillingConfigCommandValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("El identificador de empresa debe ser válido.");

        RuleFor(x => x.DefaultSeries)
            .NotEmpty()
            .MaximumLength(10)
            .WithMessage("La serie por defecto es requerida.");

        RuleFor(x => x.PrimaryPacUrl)
            .NotEmpty()
            .WithMessage("La URL del PAC primario es requerida.");

        RuleFor(x => x.PacTimeoutSeconds)
            .InclusiveBetween(1, 30)
            .WithMessage("El timeout de timbrado PAC debe ubicarse entre 1 y 30 segundos.");
    }
}
