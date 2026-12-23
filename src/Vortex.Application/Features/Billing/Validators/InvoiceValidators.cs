using FluentValidation;
using Vortex.Application.Features.Billing.DTOs;
using Vortex.Common.Validation;

namespace Vortex.Application.Features.Billing.Validators;

public class CreateInvoiceValidator : AbstractValidator<CreateInvoiceDto>
{
    public CreateInvoiceValidator()
    {
        RuleFor(x => x.Folio)
            .NotEmpty().WithMessage("El folio es obligatorio.")
            .MaximumLength(50).WithMessage("El folio no debe exceder 50 caracteres.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");

        RuleFor(x => x.ClientRfc)
            .NotEmpty().WithMessage("El RFC del cliente es obligatorio.")
            .Must(rfc => TaxValidationHelper.ValidateRfc(rfc).IsSuccess)
            .WithMessage("El formato del RFC del cliente es inválido conforme al catálogo del SAT.");

        RuleFor(x => x.ClientBusinessName)
            .NotEmpty().WithMessage("La razón social del cliente es obligatoria.")
            .MaximumLength(250).WithMessage("La razón social no debe exceder 250 caracteres.");

        RuleFor(x => x.ClientPostalCode)
            .NotEmpty().WithMessage("El código postal del cliente es obligatorio.")
            .Length(5).WithMessage("El código postal debe ser de exactamente 5 dígitos.");

        RuleFor(x => x.ClientTaxRegime)
            .NotEmpty().WithMessage("El régimen fiscal del cliente es obligatorio.");

        RuleFor(x => x.CfdiUse)
            .NotEmpty().WithMessage("El uso de CFDI es obligatorio.");
    }
}

public class AddInvoiceItemValidator : AbstractValidator<AddInvoiceItemDto>
{
    public AddInvoiceItemValidator()
    {
        RuleFor(x => x.ProductServiceCode)
            .NotEmpty().WithMessage("La clave de producto/servicio SAT es obligatoria.")
            .Length(8).WithMessage("La clave de producto/servicio SAT debe tener 8 dígitos.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción del concepto es obligatoria.")
            .MaximumLength(250).WithMessage("La descripción no debe exceder 250 caracteres.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.");

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("El precio unitario no puede ser negativo.");

        RuleFor(x => x.TaxRate)
            .GreaterThanOrEqualTo(0).WithMessage("La tasa de IVA no puede ser negativa.");

        RuleFor(x => x.RetentionRate)
            .GreaterThanOrEqualTo(0).WithMessage("La tasa de retención no puede ser negativa.");
    }
}

public class CancelInvoiceValidator : AbstractValidator<CancelInvoiceRequestDto>
{
    public CancelInvoiceValidator()
    {
        RuleFor(x => x.MotivoCancelacion)
            .NotEmpty().WithMessage("El motivo de cancelación SAT es obligatorio.")
            .Must(m => m is "01" or "02" or "03" or "04")
            .WithMessage("El motivo de cancelación debe ser '01', '02', '03' o '04'.");

        When(x => x.MotivoCancelacion == "01", () =>
        {
            RuleFor(x => x.FolioSustitucion)
                .NotEmpty().WithMessage("El folio fiscal de sustitución (UUID) es obligatorio cuando el motivo es 01.");
        });
    }
}
