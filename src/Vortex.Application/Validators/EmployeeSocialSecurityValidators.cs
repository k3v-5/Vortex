using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateEmployeeSocialSecurityProfileRequestValidator : AbstractValidator<CreateEmployeeSocialSecurityProfileRequest>
{
    public CreateEmployeeSocialSecurityProfileRequestValidator()
    {
        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado es obligatorio.")
            .MaximumLength(30).WithMessage("El número de empleado no puede exceder 30 caracteres.");

        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("El nombre del colaborador es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.Nss)
            .NotEmpty().WithMessage("El Número de Seguridad Social (NSS) es obligatorio.")
            .Matches(@"^\d{11}$").WithMessage("El NSS debe contener exactamente 11 dígitos numéricos.");

        RuleFor(x => x.Curp)
            .NotEmpty().WithMessage("La CURP es obligatoria.")
            .Length(18).WithMessage("La CURP debe tener exactamente 18 caracteres.")
            .Matches(@"^[A-Z]{4}\d{6}[HM][A-Z]{5}[A-Z0-9]\d$").WithMessage("El formato de la CURP es inválido ante RENAPO.");

        RuleFor(x => x.Rfc)
            .NotEmpty().WithMessage("El RFC es obligatorio.")
            .MinimumLength(12).MaximumLength(13).WithMessage("El RFC debe contener entre 12 y 13 caracteres.");

        RuleFor(x => x.EmployerRegistrationNumber)
            .NotEmpty().WithMessage("El Registro Patronal ante el IMSS es obligatorio.")
            .MaximumLength(20).WithMessage("El Registro Patronal no puede exceder 20 caracteres.");

        RuleFor(x => x.DailySalary)
            .GreaterThan(0).WithMessage("El salario diario debe ser mayor a 0.");

        RuleFor(x => x.SeniorityYears)
            .GreaterThanOrEqualTo(0).WithMessage("La antigüedad no puede ser negativa.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
    }
}

public class CreateSocialSecurityMovementRequestValidator : AbstractValidator<CreateSocialSecurityMovementRequest>
{
    public CreateSocialSecurityMovementRequestValidator()
    {
        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado es obligatorio.");

        RuleFor(x => x.Nss)
            .NotEmpty().WithMessage("El NSS es obligatorio.")
            .Matches(@"^\d{11}$").WithMessage("El NSS debe contener exactamente 11 dígitos numéricos.");

        RuleFor(x => x.MovementDateUtc)
            .NotEmpty().WithMessage("La fecha del movimiento afiliatorio es obligatoria.");

        RuleFor(x => x.NewBaseContributionSalarySbc)
            .GreaterThanOrEqualTo(0).WithMessage("El salario base de cotización no puede ser negativo.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
    }
}

public class CreateImssMedicalDisabilityRequestValidator : AbstractValidator<CreateImssMedicalDisabilityRequest>
{
    public CreateImssMedicalDisabilityRequestValidator()
    {
        RuleFor(x => x.CertificateFolio)
            .NotEmpty().WithMessage("El folio del certificado de incapacidad es obligatorio.")
            .MinimumLength(6).MaximumLength(12).WithMessage("El folio de certificado debe tener entre 6 y 12 caracteres.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado es obligatorio.");

        RuleFor(x => x.AuthorizedDaysCount)
            .GreaterThan(0).WithMessage("Los días autorizados de incapacidad deben ser al menos 1.");

        RuleFor(x => x.EndDateUtc)
            .GreaterThanOrEqualTo(x => x.StartDateUtc).WithMessage("La fecha de término de la incapacidad debe ser igual o posterior a la fecha de inicio.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
    }
}

public class CreateInfonavitLoanRetentionRequestValidator : AbstractValidator<CreateInfonavitLoanRetentionRequest>
{
    public CreateInfonavitLoanRetentionRequestValidator()
    {
        RuleFor(x => x.LoanCreditNumber)
            .NotEmpty().WithMessage("El número de crédito INFONAVIT es obligatorio.")
            .Matches(@"^\d{10}$").WithMessage("El número de crédito INFONAVIT debe tener exactamente 10 dígitos numéricos.");

        RuleFor(x => x.NoticeRetentionFolio)
            .NotEmpty().WithMessage("El folio del aviso de retención es obligatorio.");

        RuleFor(x => x.DiscountValue)
            .GreaterThan(0).WithMessage("El valor del descuento debe ser mayor a 0.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
    }
}

public class CreateFonacotRetentionCreditRequestValidator : AbstractValidator<CreateFonacotRetentionCreditRequest>
{
    public CreateFonacotRetentionCreditRequestValidator()
    {
        RuleFor(x => x.CreditNumber)
            .NotEmpty().WithMessage("El número de crédito FONACOT es obligatorio.");

        RuleFor(x => x.TotalInstallmentsCount)
            .GreaterThan(0).WithMessage("El total de cuotas debe ser mayor a 0.");

        RuleFor(x => x.MonthlyRetentionAmount)
            .GreaterThan(0).WithMessage("El monto de retención mensual debe ser mayor a 0.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
    }
}

public class GenerateSocialSecurityTaxReportRequestValidator : AbstractValidator<GenerateSocialSecurityTaxReportRequest>
{
    public GenerateSocialSecurityTaxReportRequestValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2035).WithMessage("El año fiscal debe estar entre 2020 y 2035.");

        RuleFor(x => x.FiscalMonth)
            .InclusiveBetween(1, 12).WithMessage("El mes fiscal debe estar entre 1 y 12.");

        RuleFor(x => x.EmployerRegistrationNumber)
            .NotEmpty().WithMessage("El Registro Patronal es obligatorio para liquidar cuotas IMSS.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
    }
}
