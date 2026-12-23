using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateVehicleCargoInsurancePolicyValidator : AbstractValidator<CreateVehicleCargoInsurancePolicyDto>
{
    public CreateVehicleCargoInsurancePolicyValidator()
    {
        RuleFor(x => x.PolicyFolio)
            .NotEmpty().WithMessage("El folio o número de póliza es obligatorio.")
            .MaximumLength(50).WithMessage("El folio de la póliza no puede exceder 50 caracteres.");

        RuleFor(x => x.InsuranceCarrierName)
            .NotEmpty().WithMessage("El nombre de la aseguradora es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre de la aseguradora no puede exceder 100 caracteres.");

        RuleFor(x => x.PolicyType)
            .NotEmpty().WithMessage("El tipo de cobertura de póliza es obligatorio.");

        RuleFor(x => x.PolicyExpirationUtc)
            .GreaterThan(x => x.PolicyStartUtc)
            .WithMessage("La fecha de vencimiento debe ser posterior a la fecha de inicio de vigencia.");

        RuleFor(x => x.InsuredSumAmount)
            .GreaterThan(0).WithMessage("La suma asegurada debe ser mayor a $0.");

        RuleFor(x => x.AnnualPremiumAmount)
            .GreaterThan(0).WithMessage("La prima anual debe ser mayor a $0.");

        RuleFor(x => x.DeductiveMaterialDamagePercent)
            .GreaterThanOrEqualTo(0).WithMessage("El deducible de daños materiales no puede ser negativo.");

        RuleFor(x => x.DeductiveTotalTheftPercent)
            .GreaterThanOrEqualTo(0).WithMessage("El deducible de robo total no puede ser negativo.");

        RuleFor(x => x.DeductiveCargoPercent)
            .GreaterThanOrEqualTo(0).WithMessage("El deducible de carga no puede ser negativo.");
    }
}

public class CreateAccidentSiniestroRecordValidator : AbstractValidator<CreateAccidentSiniestroRecordDto>
{
    public CreateAccidentSiniestroRecordValidator()
    {
        RuleFor(x => x.InsuranceReportNumber)
            .NotEmpty().WithMessage("El número de reporte emitido por la cabina de la aseguradora es obligatorio.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad tractocamión es obligatorio.");

        RuleFor(x => x.OperatorName)
            .NotEmpty().WithMessage("El nombre del operador asignado es obligatorio.");

        RuleFor(x => x.SiniestroType)
            .NotEmpty().WithMessage("El tipo de siniestro vial es obligatorio.");

        RuleFor(x => x.IncidentDateUtc)
            .LessThanOrEqualTo(DateTime.UtcNow.AddMinutes(30))
            .WithMessage("La fecha del siniestro no puede ser en el futuro.");
    }
}

public class CreateCargoDamageClaimRecordValidator : AbstractValidator<CreateCargoDamageClaimRecordDto>
{
    public CreateCargoDamageClaimRecordValidator()
    {
        RuleFor(x => x.AssignmentOrderId)
            .GreaterThan(0).WithMessage("La orden de asignación es obligatoria.");

        RuleFor(x => x.AssignmentOrderFolio)
            .NotEmpty().WithMessage("El folio de la orden de asignación es obligatorio.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El cliente remitente o destinatario es obligatorio.");

        RuleFor(x => x.CustomerBusinessName)
            .NotEmpty().WithMessage("La razón social del cliente es obligatoria.");

        RuleFor(x => x.GoodsDescription)
            .NotEmpty().WithMessage("La descripción de la mercancía reclamada es obligatoria.");

        RuleFor(x => x.DamageOrigin)
            .NotEmpty().WithMessage("El origen del daño o avería es obligatorio.");

        RuleFor(x => x.ClaimedDamageAmount)
            .GreaterThan(0).WithMessage("El importe reclamado debe ser mayor a $0.");
    }
}

public class RegisterAdjusterAssessmentValidator : AbstractValidator<RegisterAdjusterAssessmentDto>
{
    public RegisterAdjusterAssessmentValidator()
    {
        RuleFor(x => x.AccidentSiniestroRecordId)
            .GreaterThan(0).WithMessage("El ID del siniestro vial es obligatorio.");

        RuleFor(x => x.AdjusterFullName)
            .NotEmpty().WithMessage("El nombre completo del ajustador es obligatorio.");

        RuleFor(x => x.InsuranceCompanyName)
            .NotEmpty().WithMessage("La compañía aseguradora del ajustador es obligatoria.");

        RuleFor(x => x.ResponsibilityVerdict)
            .NotEmpty().WithMessage("El dictamen de responsabilidad es obligatorio.");

        RuleFor(x => x.DeductiblePayableAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El deducible a pagar no puede ser negativo.");
    }
}

public class RegisterIndemnificationRecoveryValidator : AbstractValidator<RegisterIndemnificationRecoveryDto>
{
    public RegisterIndemnificationRecoveryValidator()
    {
        RuleFor(x => x.AccidentSiniestroRecordId)
            .GreaterThan(0).WithMessage("El ID del siniestro vial es obligatorio.");

        RuleFor(x => x.InsuranceCarrierName)
            .NotEmpty().WithMessage("La aseguradora que emite la indemnización es obligatoria.");

        RuleFor(x => x.PaymentConcept)
            .NotEmpty().WithMessage("El concepto de pago de la indemnización es obligatorio.");

        RuleFor(x => x.IndemnifiedGrossAmount)
            .GreaterThan(0).WithMessage("El monto bruto indemnizado debe ser mayor a $0.");

        RuleFor(x => x.DeductibleSubtractedAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El deducible descontado no puede ser negativo.");

        RuleFor(x => x.BankReferenceTrackingNumber)
            .NotEmpty().WithMessage("La referencia o clave de rastreo bancario es obligatoria.");
    }
}
