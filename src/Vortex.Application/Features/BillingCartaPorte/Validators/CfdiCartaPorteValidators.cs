using FluentValidation;
using Vortex.Application.Features.BillingCartaPorte.Dtos;

namespace Vortex.Application.Features.BillingCartaPorte.Validators;

public class CreateCfdiCartaPorteRequestValidator : AbstractValidator<CreateCfdiCartaPorteRequest>
{
    public CreateCfdiCartaPorteRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.Folio).NotEmpty().WithMessage("El folio es obligatorio.");
        RuleFor(x => x.CcpVersion).Must(v => v == "3.0" || v == "3.1")
            .WithMessage("La versión de Carta Porte debe ser 3.0 o 3.1.");
        RuleFor(x => x.DocumentType).Must(t => t == "Ingreso" || t == "Traslado")
            .WithMessage("El tipo de comprobante debe ser Ingreso o Traslado.");
        RuleFor(x => x.EconomicNumber).NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.OperatorName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.ClientName).NotEmpty().WithMessage("El cliente es obligatorio.");
    }
}

public class CancelCartaPorteFiscalRequestValidator : AbstractValidator<CancelCartaPorteFiscalRequest>
{
    public CancelCartaPorteFiscalRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.CartaPorteId).GreaterThan(0).WithMessage("El ID del documento es obligatorio.");
        RuleFor(x => x.CancellationReasonCode)
            .Must(c => c == "01" || c == "02" || c == "03" || c == "04")
            .WithMessage("El motivo de cancelación SAT debe ser 01, 02, 03 o 04.");
        RuleFor(x => x.RequestedByUserName).NotEmpty().WithMessage("El usuario solicitante es obligatorio.");
    }
}

public class CreateInstructionLetterRequestValidator : AbstractValidator<CreateInstructionLetterRequest>
{
    public CreateInstructionLetterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.InstructionFolio).NotEmpty().WithMessage("El folio de la carta de instrucciones es obligatorio.");
        RuleFor(x => x.ClientName).NotEmpty().WithMessage("El nombre del cliente es obligatorio.");
        RuleFor(x => x.HandlingInstructions).NotEmpty().WithMessage("Las instrucciones de manejo son obligatorias.");
    }
}

public class CreateTransitDamageRecordRequestValidator : AbstractValidator<CreateTransitDamageRecordRequest>
{
    public CreateTransitDamageRecordRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.DamageFolio).NotEmpty().WithMessage("El folio de daño/siniestro es obligatorio.");
        RuleFor(x => x.EconomicNumber).NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.DamageDescription).NotEmpty().WithMessage("La descripción del daño es obligatoria.");
        RuleFor(x => x.EstimatedRepairCost).GreaterThanOrEqualTo(0).WithMessage("El costo de reparación no puede ser negativo.");
    }
}
